# LAPORAN PENILAIAN: MUHAMMADDHITANIMAMSAKTI
## NILAI AKHIR: 80/100

---

## A. Skor Per Task

| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 13/15 | 15% | Entity sudah baik, ada minor issue pada relasi Room self-referencing |
| Task 2 (API Room) | 16/20 | 20% | CRUD lengkap, validasi ada tapi kurang optimal pada connected room |
| Task 3 (API Guest) | 20/20 | 20% | CRUD lengkap, validasi ID NO duplikat dan not found sudah ada |
| Task 4 (Reservation) | 31/45 | 45% | Format No Reservasi ada bug, kalkulasi harga kurang tepat (tidak hitung per malam), validasi service date sudah benar |

---

## B. Detail Evaluasi Per Task

### TASK 1: Entity & Migration (13/15)

#### ❌ SALAH - Entity Room: Relasi Self-Referencing untuk Connected Room

**Kunci Jawaban (BENAR):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
[InverseProperty(nameof(ChildRoom))]
public virtual Room ParentRoom { get; set; }

[InverseProperty(nameof(ParentRoom))]
public virtual ICollection<Room> ChildRoom { get; set; }
```

**Peserta (SALAH):**
```csharp
// Tidak ada implementasi relasi self-referencing untuk ConnectedRoomId
// Hanya ada property ConnectedRoomId tanpa navigation property
```

**Penjelasan:** Peserta tidak mengimplementasikan relasi self-referencing untuk connected room. Seharusnya ada ParentRoom dan ChildRoom navigation properties untuk mendukung relasi many-to-one pada tabel Room itu sendiri.

---

#### ❌ SALAH - Entity Reservation: Relasi dengan Payment

**Kunci Jawaban (BENAR):**
```csharp
[InverseProperty(nameof(Payment.Payment_Reservation))]
public virtual ICollection<Payment> Reservation_Payment { get; set; }
```

**Peserta (SALAH):**
```csharp
[InverseProperty(nameof(Payment.PaymentReservation))]
public virtual Payment ReservationPayment { get; set; }
```

**Penjelasan:** Peserta menggunakan relasi one-to-one (Payment) padahal seharusnya one-to-many (ICollection<Payment>) sesuai ERD. Meskipun secara bisnis mungkin satu reservasi hanya punya satu payment, struktur ERD menunjukkan relasi one-to-many.

---

#### ✅ BENAR:
- Semua tabel dari ERD sudah diimplementasikan
- Field dan tipe data sudah sesuai dengan ERD
- Migration sudah dilakukan (2 migration files ditemukan)
- Relasi Guest-Reservation, Room-Reservation, Reservation-RoomService sudah benar

---

### TASK 2: API Room (16/20)

#### ❌ SALAH - Validasi Connected Room: Logika Tidak Lengkap

**Kunci Jawaban (BENAR):**
```csharp
if (request.ConnectedRoomId != 0)
{
    Room roomExist = await context.Room.Where(Q => Q.RoomId == request.ConnectedRoomId).FirstOrDefaultAsync();
    if (roomExist == null)
    {
        string[] err = { request.ConnectedRoomId.ToString() };
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
    }

    Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
    if (parentRoom != null)
    {
        throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
    }

    newRoom.ParentRoom = roomExist;
    roomExist.ParentRoom = newRoom;
}
```

**Peserta (KURANG LENGKAP):**
```csharp
if(request.ConnectedRoomId.HasValue)
{
    int connectionCount = await context.Room
        .CountAsync(x => x.ConnectedRoomId == request.ConnectedRoomId);
    if (connectionCount >= 2)
    {
        throw new AdInsCustomException(ExceptionConstant.INVALID_DATA);
    }
}
```

**Penjelasan:** Peserta hanya mengecek jumlah koneksi, tetapi tidak:
1. Memvalidasi apakah ConnectedRoomId yang direferensikan benar-benar ada
2. Tidak membuat relasi bidirectional (ParentRoom dan ChildRoom)
3. Logika validasi kurang tepat karena hanya menghitung berdasarkan ConnectedRoomId

---

#### ✅ BENAR:
- CRUD Room sudah lengkap (Add, Edit, Delete)
- Validasi Max Capacity <= 4 sudah ada
- Validasi Room Status "AV" atau "NA" sudah ada
- Delete by ID dan by Room Number sudah ada

---

### TASK 3: API Guest (20/20)

#### ✅ BENAR:
- CRUD Guest sudah lengkap (Add, Edit, Delete)
- Validasi ID NO duplikat sudah ada (menggunakan ExceptionConstant.DUPL_IDNO)
- Validasi "ID NO is not found" saat Edit dan Delete sudah ada
- Semua field Guest sudah sesuai dengan ERD

---

### TASK 4: API Reservation (31/45)

#### ❌ SALAH - Generate Reservation No: Bug pada Increment Sequence

**Kunci Jawaban (BENAR):**
```csharp
public async Task<string> GenerateReservationNo()
{
    string datePart = DateTime.Now.ToString("yyMMdd");
    string prefix = $"RSV";
    
    MasterSequence ms = await context.MasterSequence
        .Where(x => x.MasterSequenceCode == prefix)
        .FirstOrDefaultAsync();
    
    int nextSequenceNo;
    if (ms == null)
    {
        nextSequenceNo = 1;
        ms = new MasterSequence
        {
            SequenceName = prefix,
            SequenceNo = nextSequenceNo,
            MasterSequenceCode = prefix
        };
        await context.AddAsync(ms);
    }
    else
    {
        nextSequenceNo = ms.SequenceNo + 1; // Increment dulu
        ms.SequenceNo = nextSequenceNo;
    }
    
    string orderNo = $"{prefix}{datePart}{nextSequenceNo:D4}";
    await repository.SaveChangesAsync();
    return orderNo;
}
```

**Peserta (SALAH):**
```csharp
string orderNo = $"{prefix}{datePart}{nextSequenceNo:D4}";
ms.SequenceNo = ms.SequenceNo++; // BUG: Post-increment tidak mengubah nilai
await repository.SaveChangesAsync();
return orderNo;
```

**Penjelasan:** Bug kritis pada `ms.SequenceNo = ms.SequenceNo++`. Ini akan menyebabkan sequence tidak pernah bertambah karena post-increment mengembalikan nilai lama sebelum di-assign. Seharusnya `ms.SequenceNo++` atau `ms.SequenceNo = ms.SequenceNo + 1`.

---

#### ❌ SALAH - Kalkulasi Total Harga: Tidak Menghitung Harga Kamar Per Malam

**Kunci Jawaban (BENAR):**
```csharp
TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

foreach (RoomServiceObj service in request.ListRoomServices)
{
    sumPrice += service.ServicePrice;
    // ... add service
}
newReservation.TotalPrice = sumPrice;
```

**Peserta (SALAH):**
```csharp
decimal totalHarga = room.PricePerNight; // Hanya harga 1 malam

foreach(ReqRoomServiceObj roomServiceObj in listReq)
{
    totalHarga += roomServiceObj.ServicePrice;
}
newReservation.TotalPrice = totalHarga;
```

**Penjelasan:** Peserta hanya menghitung harga kamar untuk 1 malam, tidak mengalikan dengan jumlah hari menginap. Seharusnya: `PricePerNight * (CheckOutDt - CheckInDt).Days + Total Service Price`.

---

#### ❌ MINOR - Tidak Ada Validasi Tanggal Check-in Tidak Boleh di Masa Lalu

**Kunci Jawaban (BENAR):**
```csharp
if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
{
    string[] err = { "Check In" };
    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
}
```

**Peserta:**
Tidak ada validasi untuk memastikan CheckInDt tidak di masa lalu.

---

#### ✅ BENAR:
- API Add dan Edit Reservation sudah ada
- Validasi status kamar "AV" sudah ada
- Format Reservation No menggunakan master sequence dengan format RSV + yymmdd + 0001
- Dukungan multiple Room Service sudah ada
- Validasi tanggal service harus di antara Check-in dan Check-out sudah benar
- Delete Reservation sudah ada dengan cascade delete untuk Room Service

---

## C. Catatan Pemeriksa

### Kelebihan:
1. Struktur kode rapi dan mengikuti pattern yang benar (Controller → Service → Repository)
2. Exception handling sudah baik dengan menggunakan custom exception
3. Validasi-validasi utama sudah diimplementasikan
4. Migration sudah dilakukan dengan benar
5. Relasi antar entity sebagian besar sudah benar

### Area yang Perlu Diperbaiki:
1. **Bug Kritis pada Generate Reservation No** - Sequence tidak akan pernah bertambah karena bug `ms.SequenceNo = ms.SequenceNo++`
2. **Kalkulasi Total Harga Salah** - Tidak menghitung jumlah hari menginap, hanya harga 1 malam
3. **Relasi Connected Room Tidak Lengkap** - Tidak ada ParentRoom dan ChildRoom navigation properties
4. **Validasi Connected Room Kurang Optimal** - Tidak memvalidasi keberadaan room yang direferensikan
5. **Relasi Reservation-Payment** - Menggunakan one-to-one padahal seharusnya one-to-many

### Toleransi:
- Perbedaan penamaan variabel (misalnya: ZipCode vs Zipcode) tidak dipermasalahkan
- Penggabungan atau pemisahan method Add/Edit tidak dipermasalahkan
- Perbedaan pada CHECK_OUT_DT (nullable vs required) tidak dipermasalahkan sesuai instruksi

---

**Tanggal Penilaian:** 2025
**Penilai:** AI Evaluator
