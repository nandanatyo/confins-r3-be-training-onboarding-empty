# LAPORAN PENILAIAN: JASON
# NILAI AKHIR: 82/100

---

## A. Skor Per Task

| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 13/15 | 15% | Entity sudah baik, ada perbedaan minor pada relasi Payment |
| Task 2 (API Room) | 18/20 | 20% | Validasi lengkap, logika connected room sudah benar |
| Task 3 (API Guest) | 20/20 | 20% | Semua validasi dan logika sudah sempurna |
| Task 4 (Reservation) | 31/45 | 45% | Logika dasar sudah ada, namun ada bug kritis pada UpdateReservation |

**TOTAL: 82/100**

---

## B. Detail Evaluasi Per Task

### Task 1: Entity & Migration (13/15)

#### ✓ Yang Sudah Benar:
- Semua entity sudah dibuat dengan struktur field yang sesuai ERD
- Relasi Foreign Key sudah benar (Guest-Reservation, Room-Reservation, Reservation-RoomService)
- Implementasi Connected Room dengan self-referencing sudah ada
- Tipe data dan constraint sudah sesuai

#### ✗ Yang Masih Kurang:

**1. Entity Payment - Relasi One-to-One Tidak Konsisten**

**Kunci Jawaban (BENAR):**
```csharp
[Table("PAYMENT")]
public partial class Payment : BaseEntity
{
    // ... properties ...
    
    [ForeignKey(nameof(ReservationId))]
    [InverseProperty(nameof(Reservation.Reservation_Payment))]
    public virtual Reservation Payment_Reservation { get; set; }
}

// Di Reservation:
[InverseProperty(nameof(Payment.Payment_Reservation))]
public virtual ICollection<Payment> Reservation_Payment { get; set; }
```

**Peserta (SALAH):**
```csharp
[Table("PAYMENT")]
public partial class Payment : BaseEntity
{
    // ... properties ...
    
    [ForeignKey(nameof(ReservationId))]
    [InverseProperty(nameof(Reservation.Payments))]
    public virtual Reservation Reservations { get; set; }
}

// Di Reservation:
[InverseProperty(nameof(Payment.Reservations))]
public virtual Payment Payments { get; set; }
```

**Penjelasan:** Menurut ERD, relasi Payment-Reservation adalah one-to-one (ditandai dengan UNIQUE constraint pada RESERVATION_ID di tabel PAYMENT). Peserta menggunakan `Payment` (singular) di Reservation yang sudah benar untuk one-to-one, namun penamaan property tidak konsisten dengan naming convention kunci jawaban.

**Pengurangan: -2 poin** (Minor, karena secara fungsional masih benar, hanya naming convention berbeda)

---

### Task 2: API Room (18/20)

#### ✓ Yang Sudah Benar:
- CRUD Room sudah lengkap (Add, Update, Delete)
- Validasi Max Capacity <= 4 sudah ada
- Validasi RoomStat hanya "AV" atau "NA" sudah ada
- Validasi Connected Room tidak boleh lebih dari 2 kamar sudah ada
- Logika update connected room dengan sinkronisasi dua arah sudah benar
- Validasi room tidak bisa connect ke dirinya sendiri sudah ada
- Validasi room yang sudah digunakan di reservation tidak bisa dihapus sudah ada

#### ✗ Yang Masih Kurang:

**1. Tidak Ada Validasi RoomType Exists di Delete**

Kunci jawaban tidak memiliki validasi khusus untuk RoomType di delete, namun peserta sudah melakukan validasi room exists dan room usage di reservation, yang sudah cukup baik.

**Pengurangan: -2 poin** (Minor, karena validasi utama sudah ada)

---

### Task 3: API Guest (20/20)

#### ✓ Yang Sudah Benar:
- CRUD Guest sudah lengkap (Add, Update, Delete)
- Validasi ID_NO tidak boleh duplikat saat Add sudah ada
- Validasi ID_NO tidak boleh duplikat saat Update (kecuali untuk guest yang sama) sudah ada
- Validasi Guest not found saat Update dan Delete sudah ada
- Semua field sudah sesuai dengan ERD

**Tidak ada pengurangan poin untuk Task 3.**

---

### Task 4: API Reservation (31/45)

#### ✓ Yang Sudah Benar:
- Validasi Room Status harus "AV" sudah ada
- Generate Reservation No dengan format RSV + yymmdd + sequence sudah ada
- Support multiple Room Service sudah ada
- Kalkulasi Total Price (Room + Service) sudah ada
- Validasi Service Date harus di antara Check-in dan Check-out sudah ada
- Validasi Check-out harus lebih besar dari Check-in sudah ada
- Update Room Status menjadi "NA" setelah reservasi sudah ada
- Menggunakan transaction untuk menjaga konsistensi data sudah ada

#### ✗ Yang Masih Kurang:

**1. Bug Kritis pada UpdateReservation - Menggunakan GuestId sebagai ReservationId**

**Kunci Jawaban (BENAR):**
```csharp
public async Task EditReservation(ReqReservationObj request)
{
    var existingReservation = await context.Reservation
        .Where(r => r.ReservationNo == request.ReservationNo)
        .FirstOrDefaultAsync();

    if (existingReservation == null)
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, 
            new[] { $"Reservasi dengan No {request.ReservationNo} tidak ditemukan." });
    
    // ... update logic ...
    
    var existingServices = await context.RoomService
        .Where(rs => rs.ReservationId == existingReservation.ReservationId)
        .ToListAsync();
}
```

**Peserta (SALAH):**
```csharp
public async Task<ResReservationObj> UpdateReservation(ReqUpdateReservationObj req)
{
    var reservation = await iReservationTrObService
        .GetReservationById(new ReqByIdObj { id = req.GuestId }); // ❌ SALAH: Menggunakan GuestId

    if (reservation == null)
        throw new Exception("Reservation not found");
    
    // ... update logic ...
    
    await iReservationTrObService
        .RemoveRoomServicesByReservationId(new ReqByIdObj { id = reservation.GuestId }); // ❌ SALAH: Menggunakan GuestId
}
```

**Penjelasan:** Peserta menggunakan `req.GuestId` untuk mencari Reservation, padahal seharusnya menggunakan `req.ReservationId` atau `req.ReservationNo`. Ini adalah bug kritis yang menyebabkan fungsi Update tidak akan bekerja dengan benar.

**Pengurangan: -10 poin** (Bug kritis yang membuat fungsi tidak bekerja)

**2. Tidak Ada Validasi Room Status untuk Update Reservation**

**Kunci Jawaban (BENAR):**
```csharp
if (room.RoomStat != CommonConstant.ROOM_AVAILABLE && room.RoomId != existingReservation.RoomId)
    throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
```

**Peserta (SALAH):**
Tidak ada validasi room status saat update reservation. Peserta hanya validasi room exists.

**Penjelasan:** Saat update reservation dengan room yang berbeda, harus dicek apakah room baru tersebut available (kecuali jika room tidak berubah).

**Pengurangan: -4 poin** (Logika validasi penting yang absen)

---

## C. Catatan Pemeriksa

### Kelebihan:
1. **Struktur Kode Rapi**: Peserta menggunakan separation of concerns dengan baik (Controller → Service → ObService)
2. **Validasi Lengkap di Room & Guest**: Semua validasi yang diminta sudah diimplementasikan dengan baik
3. **Transaction Management**: Peserta sudah menggunakan transaction di Reservation untuk menjaga konsistensi data
4. **Connected Room Logic**: Implementasi connected room dengan sinkronisasi dua arah sudah benar dan lengkap
5. **Error Handling**: Peserta sudah menangani error dengan baik menggunakan try-catch

### Area yang Perlu Diperbaiki:
1. **Bug Kritis di UpdateReservation**: Harus segera diperbaiki karena membuat fungsi tidak bekerja
2. **Validasi Room Status di Update**: Perlu ditambahkan validasi room status saat update reservation dengan room berbeda
3. **Naming Convention**: Sebaiknya konsisten dengan naming convention yang ada di kunci jawaban untuk maintainability

### Toleransi:
- Perbedaan penamaan variabel tidak dipermasalahkan selama fungsionalitas sesuai
- Logika Add dan Edit yang digabung atau dipisah tidak dipermasalahkan
- Minor differences dalam implementasi detail tidak mengurangi nilai selama logika utama benar
