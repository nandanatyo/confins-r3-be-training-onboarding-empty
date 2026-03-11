# LAPORAN PENILAIAN: MarcelloAlvinskie
# NILAI AKHIR: 50/100

---

## A. Skor Per Task

| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 10/15 | 15% | Entity dibuat dengan beberapa kesalahan relasi |
| Task 2 (API Room) | 15/20 | 20% | CRUD Room ada, validasi kurang lengkap |
| Task 3 (API Guest) | 20/20 | 20% | CRUD Guest lengkap dengan validasi |
| Task 4 (Reservation) | 5/45 | 45% | API Reservation tidak ditemukan |

---

## B. Detail Evaluasi Per Task

### **TASK 1: Entity & Migration (10/15)**

#### ❌ **SALAH - Relasi Room dan Reservation**

**Kunci Jawaban (BENAR):**
```csharp
// Di Entity Room.cs
[Column("ROOM_ID")]
public long RoomId { get; set; }

// Tidak ada RESERVATION_ID di Room
// Relasi one-to-many: 1 Room bisa punya banyak Reservation

[InverseProperty(nameof(Reservation.Reservation_Room))]
public virtual ICollection<Reservation> Room_Reservation { get; set; }
```

```csharp
// Di Entity Reservation.cs
[Column("ROOM_ID")]
[Required]
public long RoomId { get; set; }

[ForeignKey(nameof(RoomId))]
[InverseProperty(nameof(Room.Room_Reservation))]
public virtual Room Reservation_Room { get; set; }
```

**Peserta (SALAH):**
```csharp
// Di Entity Room.cs - SALAH menambahkan RESERVATION_ID
[Column("RESERVATION_ID")]
public long ReservationId { get; set; }

[ForeignKey(nameof(ReservationId))]
[InverseProperty(nameof(Reservation.Rooms))]
public virtual Reservation Reservations { get; set; }
```

**Penjelasan:** Berdasarkan ERD, tabel ROOM tidak memiliki kolom RESERVATION_ID. Relasi antara Room dan Reservation adalah one-to-many (1 Room bisa memiliki banyak Reservation), bukan one-to-one. Foreign Key ROOM_ID seharusnya ada di tabel RESERVATION, bukan sebaliknya.

---

#### ✅ **BENAR - Entity Lainnya**
- ✅ Entity Guest sudah sesuai dengan ERD
- ✅ Entity RoomType sudah sesuai
- ✅ Entity MasterSequence sudah sesuai
- ✅ Entity RefZipcode sudah sesuai
- ✅ Entity RoomService sudah sesuai
- ✅ Entity Payment sudah sesuai
- ✅ Migration berhasil dibuat (20260303052524_migration1.cs)

---

### **TASK 2: API Room (15/20)**

#### ✅ **BENAR - CRUD Room**
- ✅ AddRoom API tersedia
- ✅ EditRoom API tersedia
- ✅ DeleteRoom API tersedia
- ✅ GetAllRooms API tersedia

#### ✅ **BENAR - Validasi Max Capacity**
```csharp
// Validasi sudah ada di RoomTrService.cs
if(req.MaxCapacity > 4)
{
    throw new AdInsCustomException(ExceptionConstant.MAX_CAPACITY);
}
```

#### ❌ **SALAH - Validasi Connected Room**

**Kunci Jawaban (BENAR):**
```csharp
// Validasi: Jika room sudah terkoneksi ke room lain, tidak boleh ada room ketiga yang connect
Room parentRoom = await context.Room
    .Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId)
    .AsNoTracking()
    .FirstOrDefaultAsync();

if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}
```

**Peserta (SALAH):**
```csharp
// Hanya menghitung jumlah, tidak mencegah koneksi lebih dari 2 kamar
int countConnectedRoom = context.Room
    .Where(x=>x.ConnectedRoomId == req.ConnectedRoomId)
    .Count();

if (countConnectedRoom > 2)
{
    // throw error - logika ini tidak tepat
}
```

**Penjelasan:** Logika validasi connected room kurang tepat. Seharusnya memastikan bahwa jika sebuah room sudah terkoneksi ke room lain, maka tidak boleh ada room ketiga yang connect ke salah satu dari mereka (maksimal 2 kamar saling terkoneksi).

---

### **TASK 3: API Guest (20/20)**

#### ✅ **BENAR - CRUD Guest**
- ✅ AddGuest API tersedia
- ✅ EditGuest API tersedia
- ✅ DeleteGuest API tersedia
- ✅ GetAllGuests API tersedia
- ✅ GetGuestById API tersedia

#### ✅ **BENAR - Validasi ID NO Duplikat**
```csharp
// Di AddGuest
Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByName).Result;
if (existingGuest != null)
{
    throw new AdInsCustomException(ExceptionConstant.DUPL_IDNO);
}
```

#### ✅ **BENAR - Validasi ID NO Not Found**
```csharp
// Di EditGuest dan DeleteGuest
Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByName).Result;
if (existingGuest == null)
{
    throw new AdInsCustomException(ExceptionConstant.ID_NOT_FOUND);
}
```

---

### **TASK 4: API Reservation (5/45)**

#### ❌ **LOGIKA ABSEN - API Reservation Tidak Ditemukan**

**Kunci Jawaban (BENAR):**
File yang seharusnya ada:
- `ReservationController.cs` - TIDAK DITEMUKAN
- `ReservationTrService.cs` - TIDAK DITEMUKAN
- `ReservationTrObService.cs` - TIDAK DITEMUKAN
- `IReservationTrService.cs` - TIDAK DITEMUKAN
- `IReservationTrObService.cs` - TIDAK DITEMUKAN

**Peserta:** Tidak ada implementasi API Reservation sama sekali.

**Penjelasan:** Task 4 adalah task terbesar dengan bobot 45%. Peserta tidak mengimplementasikan API Reservation yang merupakan inti dari sistem hotel reservation. Berikut fitur yang seharusnya ada:

1. **AddNewReservation** - Membuat reservasi baru dengan:
   - Validasi status room harus "AV" (Available)
   - Generate Reservation No dengan format RSV + yymmdd + 0001 menggunakan Master Sequence
   - Input Check-in dan Check-out date
   - Input multiple Room Service
   - Kalkulasi Total Price = (Room Price × jumlah hari) + Total Room Service Price
   - Validasi tanggal Room Service harus di antara Check-in dan Check-out

2. **EditReservation** - Edit reservasi existing

3. **CancelReservation** - Cancel reservasi

4. **GetReservationListByGuestId** - Ambil list reservasi berdasarkan Guest

5. **GetReservationDetailByReservationNo** - Ambil detail reservasi

**Contoh implementasi yang seharusnya ada (dari Kunci Jawaban):**

```csharp
// ReservationController.cs
[Route("[action]")]
[HttpPost]
[ValidateDTO]
[MapToApiVersion("1")]
[AllowAnonymous]
public async Task<JsonResult> AddNewReservation(ReqReservationObj request)
{
    await this.iReservationTrService.AddNewReservation(request);
    return new JsonResult(new ResponseSuccessObj());
}
```

```csharp
// ReservationTrService.cs - AddNewReservation
public async Task AddNewReservation(ReqReservationObj request)
{
    // 1. Validasi Room Status = AV
    if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
    {
        throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
    }

    // 2. Generate Reservation No
    ReservationNo = await iReservationTrObService.GenerateReservationNo(),

    // 3. Validasi Check-in/Check-out
    if (request.CheckInDt.Date > request.CheckOutDt.Date)
    {
        throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE);
    }

    // 4. Kalkulasi Total Price
    TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
    sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

    // 5. Tambah Room Services dengan validasi tanggal
    foreach (RoomServiceObj service in request.ListRoomServices)
    {
        if (service.ServiceDt.Date > request.CheckOutDt.Date || 
            service.ServiceDt.Date < request.CheckInDt.Date)
        {
            throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE);
        }
        sumPrice += service.ServicePrice;
        // Add service to reservation
    }

    newReservation.TotalPrice = sumPrice;
}
```

---

## C. Catatan Pemeriksa

### Kelebihan:
1. **API Guest sangat baik** - Implementasi CRUD Guest lengkap dengan semua validasi yang diminta (ID NO duplikat, ID NO not found)
2. **Struktur Entity cukup baik** - Sebagian besar entity sudah sesuai dengan ERD
3. **Migration berhasil** - Database migration sudah dibuat dan bisa dijalankan
4. **Validasi Max Capacity** - Sudah diimplementasikan dengan benar di API Room

### Kekurangan Kritis:
1. **Task 4 tidak dikerjakan** - API Reservation yang merupakan core functionality (45% bobot) tidak ada sama sekali. Ini adalah kekurangan paling fatal karena sistem hotel reservation tidak bisa berfungsi tanpa fitur reservasi.

2. **Kesalahan Relasi Entity Room-Reservation** - Menambahkan RESERVATION_ID di tabel ROOM yang tidak sesuai ERD. Ini menyebabkan relasi database tidak benar dan akan menimbulkan masalah di implementasi.

3. **Validasi Connected Room kurang tepat** - Logika validasi hanya menghitung jumlah, tidak memastikan maksimal 2 kamar yang saling terkoneksi.

### Rekomendasi:
- Prioritaskan implementasi Task 4 (API Reservation) karena ini adalah fitur utama dengan bobot terbesar
- Perbaiki relasi Entity Room dan Reservation sesuai ERD
- Perbaiki logika validasi Connected Room agar benar-benar mencegah lebih dari 2 kamar terkoneksi
