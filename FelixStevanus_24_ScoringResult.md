### **LAPORAN PENILAIAN: FELIX STEVANUS**
### **NILAI AKHIR: 24/100**

---

#### **A. Skor Per Task**

| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 14/15 | 15% | Entity sudah dibuat dengan baik, ada migration, namun ada kesalahan minor pada entity Guest (column EMAIL) |
| Task 2 (API Room) | 10/20 | 20% | API Room sudah ada (Add/Edit/Delete), validasi Max Capacity sudah ada, namun validasi Connected Room kurang tepat dan tidak ada validasi status room |
| Task 3 (API Guest) | 0/20 | 20% | API Guest tidak ditemukan (tidak ada GuestController), logika validasi ID NO duplikat ada di service namun implementasinya salah |
| Task 4 (Reservation) | 0/45 | 45% | API Reservation tidak ditemukan, tidak ada implementasi sama sekali untuk add/edit reservation |

**TOTAL: 24/100**

---

#### **B. Detail Evaluasi Per Task**

### **TASK 1: Entity & Migration (14/15)**

**❌ SALAH - Entity Guest (Column EMAIL)**

**Kunci Jawaban (BENAR):**
```csharp
[Column("EMAIL")]
[Required, StringLength(100)]
public string Email { get; set; }
```

**Peserta (SALAH):**
```csharp
[Column("Email")]  // ❌ Seharusnya "EMAIL" (uppercase)
[Required, StringLength(100)]
public string Email { get; set; }
```

**Penjelasan:** Berdasarkan ERD, nama column harus "EMAIL" (uppercase), bukan "Email". Ini akan menyebabkan inkonsistensi dengan database schema.

**✓ BENAR:**
- Semua tabel ERD sudah diimplementasikan (ROOM_TYPE, MASTER_SEQUENCE, REF_ZIPCODE, GUEST, ROOM, RESERVATION, ROOM_SERVICE, PAYMENT)
- Relasi antar entity sudah benar (ForeignKey, InverseProperty)
- Migration sudah dilakukan (4 migration files ditemukan)
- Tipe data sudah sesuai dengan ERD
- Column ID_NO dengan StringLength(15) sudah sesuai dengan ERD yang mendefinisikan VARCHAR(15)

---

### **TASK 2: API Room (10/20)**

**✓ BENAR:**
- API AddEditRoom sudah ada dan bisa digunakan untuk Add dan Edit
- API DeleteRoom sudah ada
- Validasi Max Capacity <= 4 sudah diimplementasikan

**❌ SALAH - Validasi Connected Room**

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

    // ✓ Validasi: Cek apakah sudah ada room lain yang connect ke ConnectedRoomId ini
    Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
    if (parentRoom != null)
    {
        throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
    }

    newRoom.ParentRoom = roomExist;
    roomExist.ParentRoom = newRoom;
}
```

**Peserta (SALAH):**
```csharp
if(req.ConnectedRoomId != 0)
{
    // ❌ Query ini salah: menghitung room yang ConnectedRoomId-nya sama dengan req.ConnectedRoomId
    // atau RoomId-nya sama dengan req.ConnectedRoomId
    int connectedCount = await context.Room.CountAsync
        (r => r.ConnectedRoomId == req.ConnectedRoomId 
        ||r.RoomId == req.ConnectedRoomId && r.ConnectedRoomId != null);

    if (connectedCount >= 2)
        throw new AdInsCustomException(ExceptionConstant.DATA_OUT_OF_RANGE);
}
```

**Penjelasan:** Logika validasi Connected Room peserta tidak tepat. Seharusnya memastikan bahwa tidak ada room lain yang sudah terkoneksi ke ConnectedRoomId yang sama (maksimal 2 kamar saling terkoneksi). Peserta tidak menggunakan relasi ParentRoom dan ChildRoom yang sudah ada di entity.

**❌ SALAH - Validasi Status Room (ABSEN)**

**Kunci Jawaban (BENAR):**
```csharp
if (request.RoomStat.ToUpper() != CommonConstant.ROOM_AVAILABLE && 
    request.RoomStat.ToUpper() != CommonConstant.ROOM_NOT_AVAILABLE)
{
    string[] err = { "Room Status" };
    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
}
```

**Peserta (SALAH):**
Tidak ada validasi untuk memastikan RoomStat hanya bisa diisi "AV" atau "NA".

**Penjelasan:** Soal menyebutkan "Untuk status ROOM_STAT dapat di isi AV untuk available, NA untuk not available". Peserta tidak mengimplementasikan validasi ini.

---

### **TASK 3: API Guest (0/20)**

**❌ LOGIKA ABSEN - GuestController tidak ditemukan**

Peserta tidak membuat GuestController sama sekali. Tidak ada API untuk Add, Edit, Delete Guest.

**Kunci Jawaban (BENAR):**
```csharp
[ApiController]
public class GuestController : ControllerBase
{
    [Route("[action]")]
    [HttpPost]
    public async Task<JsonResult> AddNewGuest(ReqGuestObj request)
    {
        var newGuest = await this.iGuestTrService.AddNewGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }

    [Route("[action]")]
    [HttpPost]
    public async Task<JsonResult> EditGuest(ReqGuestObj request)
    {
        await this.iGuestTrService.EditGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }

    [Route("[action]")]
    [HttpPost]
    public async Task<JsonResult> DeleteGuest(ReqByIdObj request)
    {
        await iGuestTrService.DeleteGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }
}
```

**Peserta (SALAH):**
File GuestController.cs tidak ditemukan di folder Controllers.

**❌ SALAH - Logika AddEditGuest di Service**

**Kunci Jawaban (BENAR):**
```csharp
public async Task<Guest> AddNewGuest(ReqGuestObj request)
{
    // ✓ Cek duplikat ID NO sebelum add
    Guest guest = await iGuestTrObService.GetGuestByIdNo(new ReqGuestByIdNoObj
    {
        IdNo = request.IdNo
    });

    if (guest != null)
    {
        throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
    }

    Guest newGuest = new Guest { ... };
    await repository.AddAsync(newGuest);
    await repository.SaveChangesAsync();
    return newGuest;
}

public async Task EditGuest(ReqGuestObj request)
{
    Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;

    if (existingGuest == null)
    {
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, ...);
    }
    // Update properties...
    await repository.SaveChangesAsync();
}
```

**Peserta (SALAH):**
```csharp
public async Task AddEditGuest (ReqAddEditGuestObj req)
{
    Guest currentGuest = iGuestTrObService.GetGuestByFullName(reqByNameObj).Result;

    // ❌ Logika ini salah: cek IdNo null padahal baru query by FullName
    if (currentGuest.IdNo == null)
    {
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND);
    }

    // ❌ Cek duplikat dilakukan setelah query, seharusnya sebelum add
    bool isDuplicateIdNo = await context.Guest.AnyAsync(g => g.IdNo == req.IdNo);
    if (isDuplicateIdNo)
    {
        throw new AdInsCustomException(ExceptionConstant.DUPL_DATA);
    }

    // ❌ Logika Add/Edit tidak jelas karena query by FullName bukan by IdNo
    if (currentGuest != null) { ... } // Edit
    else { ... } // Add
}
```

**Penjelasan:** 
1. Peserta menggunakan GetGuestByFullName padahal seharusnya GetGuestByIdNo untuk validasi duplikat
2. Logika validasi "ID NO is not found" salah implementasinya
3. Tidak ada penjagaan yang jelas untuk Edit dan Delete ketika ID NO tidak ditemukan

---

### **TASK 4: API Reservation (0/45)**

**❌ LOGIKA ABSEN - ReservationController tidak ditemukan**

Peserta tidak membuat ReservationController sama sekali.

**❌ LOGIKA ABSEN - ReservationTrService tidak diimplementasikan**

**Kunci Jawaban (BENAR):**
```csharp
public async Task AddNewReservation(ReqReservationObj request)
{
    // ✓ Validasi status room harus AV
    if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
    {
        throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
    }

    // ✓ Generate Reservation No dengan format RSV + yymmdd + 0001
    ReservationNo = await iReservationTrObService.GenerateReservationNo(),

    // ✓ Validasi tanggal Check-in dan Check-out
    if (request.CheckInDt.Date > request.CheckOutDt.Date || 
        request.CheckInDt.Date < DateTime.UtcNow.Date)
    {
        throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, ...);
    }

    // ✓ Kalkulasi Total Price (Room + Services)
    TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
    roomList.Sum(x => x.PricePerNight * reservedDays.Days);

    // ✓ Validasi tanggal service harus di antara Check-in dan Check-out
    foreach (RoomServiceObj service in request.ListRoomServices)
    {
        if (service.ServiceDt.Date > request.CheckOutDt.Date || 
            service.ServiceDt.Date < request.CheckInDt.Date)
        {
            throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, ...);
        }
        sumPrice += service.ServicePrice;
        // Add room service...
    }

    newReservation.TotalPrice = sumPrice;
}
```

**Peserta (SALAH):**
```csharp
public class ReservationTrService : BaseService, IReservationTrService
{
    // ❌ Hanya ada constructor dan comment, tidak ada implementasi
    //  [Decorate(typeof(TransactionHandler))]
    // public async Task<Reservation> AddEditReservationAndListRoomService(...)
    //   ReqByCod
}
```

**Penjelasan:** Peserta sama sekali tidak mengimplementasikan logika Reservation. Semua poin kritis tidak ada:
1. ❌ Validasi status kamar "AV"
2. ❌ Generate Reservation No (RSV + yymmdd + 0001)
3. ❌ Pengisian Check-in & Check-out
4. ❌ Dukungan multiple Room Service
5. ❌ Kalkulasi Total Harga (Kamar + Service)
6. ❌ Validasi tanggal service di antara Check-in dan Check-out

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- ✓ Peserta berhasil membuat semua entity sesuai ERD dengan relasi yang benar
- ✓ Migration sudah dilakukan dengan baik (4 migration files)
- ✓ API Room sudah ada dengan fungsi CRUD
- ✓ Validasi Max Capacity untuk Room sudah diimplementasikan

**Kekurangan Kritis:**
- ❌ **API Guest tidak ada sama sekali** - Ini adalah requirement utama Task 3 yang bernilai 20%
- ❌ **API Reservation tidak ada sama sekali** - Ini adalah requirement utama Task 4 yang bernilai 45%
- ❌ Logika validasi Connected Room tidak tepat (tidak menggunakan relasi ParentRoom/ChildRoom)
- ❌ Tidak ada validasi status room (AV/NA) di API Room
- ❌ Logika AddEditGuest di service salah (query by FullName bukan by IdNo)
