### **LAPORAN PENILAIAN: RICHARD CHRYSANDER**
### **NILAI AKHIR: 37/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 12/15 | 15% | Entity sudah dibuat dengan beberapa perbedaan minor, migration berhasil |
| Task 2 (API Room) | 15/20 | 20% | API Room sudah lengkap dengan validasi yang benar |
| Task 3 (API Guest) | 5/20 | 20% | API Guest tidak diimplementasikan dengan benar, hanya template kosong |
| Task 4 (Reservation) | 5/45 | 45% | API Reservation tidak selesai, hanya skeleton code tanpa implementasi lengkap |

---

#### **B. Detail Evaluasi Per Task**

### **TASK 1: Entity & Migration (12/15)**

**✓ Yang Sudah Benar:**
- Semua entity sudah dibuat (Guest, Room, RoomType, Reservation, RoomService, Payment, MasterSequence, RefZipcode)
- Struktur tabel dan kolom sudah sesuai dengan ERD
- Relasi antar entity sudah benar
- Migration sudah dilakukan (migration1)

**✗ Yang Salah/Kurang:**

**1. Entity Room - Missing Self-Referencing Relationship**

**Kunci Jawaban (BENAR):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
[InverseProperty(nameof(ChildRoom))]
public virtual Room ParentRoom { get; set; }

[InverseProperty(nameof(ParentRoom))]
public virtual ICollection<Room> ChildRoom { get; set; }
```

**Peserta (SALAH):**
Tidak ada implementasi relasi self-referencing untuk ConnectedRoomId. Ini penting untuk mengelola koneksi antar kamar.

**2. Entity Reservation - Perbedaan Relasi Payment**

**Kunci Jawaban (BENAR):**
```csharp
[InverseProperty(nameof(Payment.Payment_Reservation))]
public virtual ICollection<Payment> Reservation_Payment { get; set; }
```

**Peserta (SALAH):**
```csharp
[InverseProperty(nameof(Payment.Payment_Reservation))]
public virtual Payment Reservation_Payment { get; set; }
```
Peserta menggunakan single object, padahal seharusnya ICollection karena relasi one-to-many.

---

### **TASK 2: API Room (15/20)**

**✓ Yang Sudah Benar:**
- CRUD API sudah lengkap (AddEditRoom, GetRoomById, GetAllRooms, DeleteRoom, GetRoomByRoomNumber)
- Validasi Max Capacity <= 4 sudah benar
- Validasi Connected Room <= 2 kamar sudah benar dengan method GetTotalConnection
- Validasi ROOM_STAT (AV/NA) sudah benar
- Logika Add dan Edit digabung dalam satu method (diperbolehkan sesuai custom rules)

**✗ Yang Salah/Kurang:**

**1. Tidak ada validasi untuk mencegah self-connection**
Kode peserta tidak mencegah kamar terkoneksi ke dirinya sendiri (ConnectedRoomId == RoomId).

---

### **TASK 3: API Guest (5/20)**

**✗ Logika Absen - API Guest Tidak Diimplementasikan**

**Kunci Jawaban (BENAR):**
```csharp
[ApiVersion("1")]
[Route("v{X-Version:apiVersion}/[controller]")]
[ApiController]
[Authorize]
public class GuestController : ControllerBase
{
    private readonly IGuestTrObService iGuestTrObService;
    private readonly IGuestTrService iGuestTrService;
    
    [Route("[action]")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> GetGuestById(ReqByIdObj request)
    {
        Guest response = iGuestTrObService.GetGuestById(request).Result;
        return new JsonResult(response);
    }
    
    [Route("[action]")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> AddNewGuest(ReqGuestObj request)
    {
        await this.iGuestTrService.AddNewGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }
    
    [Route("[action]")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> EditGuest(ReqGuestObj request)
    {
        await this.iGuestTrService.EditGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }
    
    [Route("[action]")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
    public async Task<JsonResult> DeleteGuest(ReqByIdObj request)
    {
        await iGuestTrService.DeleteGuest(request);
        return new JsonResult(new ResponseSuccessObj());
    }
}
```

**Peserta (SALAH):**
```csharp
public class GuestController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

Controller hanya berisi template MVC kosong, tidak ada implementasi API sama sekali.

**Service Layer - Validasi ID NO Duplikat**

**Kunci Jawaban (BENAR):**
```csharp
public async Task<Guest> AddNewGuest(ReqGuestObj request)
{
    Guest guest = await iGuestTrObService.GetGuestByIdNo(new ReqGuestByIdNoObj
    {
        IdNo = request.IdNo
    });

    if (guest != null)
    {
        throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
    }
    
    Guest newGuest = new Guest
    {
        FullName = request.FullName,
        Email = request.Email,
        IdNo = request.IdNo,
        Phone = request.Phone,
        IsVip = request.IsVip,
        Address = request.Address,
        Zipcode = request.Zipcode,
        Kecamatan = request.Kecamatan,
        Kelurahan = request.Kelurahan,
        City = request.City,
    };

    await repository.AddAsync(newGuest);
    await repository.SaveChangesAsync();
    return newGuest;
}
```

**Peserta:**
Meskipun service layer sudah ada implementasi yang benar untuk Add, Edit, dan Delete dengan validasi ID NO duplikat dan "ID NO is not found", namun karena Controller tidak diimplementasikan, API tidak dapat digunakan.

**✓ Yang Sudah Benar di Service Layer:**
- Validasi ID NO tidak boleh duplikat sudah ada
- Penjagaan "ID NO is not found" saat Edit & Delete sudah ada
- Logika Add, Edit, Delete sudah terpisah (diperbolehkan)

---

### **TASK 4: API Reservation (5/45)**

**✗ Logika Absen - API Reservation Tidak Selesai**

**Kunci Jawaban (BENAR):**
```csharp
[Decorate(typeof(TransactionHandler))]
public async Task AddNewReservation(ReqReservationObj request)
{
    List<Room> roomList = new List<Room>();
    decimal sumPrice = 0;

    Room room = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
    {
        Id = request.RoomId
    });

    if (room == null)
    {
        string[] err = { "Room" + request.RoomId };
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
    }

    if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
    {
        throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
    }

    roomList.Add(room);

    if (room.ConnectedRoomId != null)
    {
        Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
        {
            Id = request.RoomId
        });
        roomList.Add(connectedRoom);
    }

    if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
    {
        string[] err = { "Check In" };
        throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
    }

    TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
    roomList.Sum(x => x.PricePerNight * reservedDays.Days);

    Reservation newReservation = new Reservation
    {
        ReservationNo = await iReservationTrObService.GenerateReservationNo(),
        GuestId = request.GuestId,
        RoomId = request.RoomId,
        CheckInDt = request.CheckInDt,
        CheckOutDt = request.CheckOutDt,
    };

    foreach (RoomServiceObj service in request.ListRoomServices)
    {
        if (service.ServiceDt.Date > request.CheckOutDt.Date || service.ServiceDt.Date < request.CheckInDt.Date)
        {
            string[] err = { "Service Date Time " };
            throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
        }
        sumPrice += service.ServicePrice;

        RoomService newService = new RoomService
        {
            ServiceDescr = service.ServiceDescr,
            ServiceDt = service.ServiceDt,
            ServicePrice = service.ServicePrice,
        };
        newReservation.Reservation_RoomService.Add(newService);
    }

    newReservation.TotalPrice = sumPrice;

    await repository.AddAsync(newReservation);
    await repository.SaveChangesAsync();
}
```

**Peserta (SALAH):**
```csharp
[Decorate(typeof(TransactionHandler))]
public async Task AddEditReservation(ReqAddEditReservationObj req)
{
    ReqByIdObj reqByIdObj = new ReqByIdObj()
    {
        Id = req.RoomId
    };
    Room currentRoom = await iRoomTrObService.GetRoomById(reqByIdObj);

    if (!(currentRoom.RoomStat.Equals(CommonConstant.ROOM_STAT_AV))){
        // throw error
    }

    ReqByIdNoObj reqByIdNoObj = new ReqByIdNoObj()
    {
        IdNo = req.ReservationIdNo
    };
    Reservation currentReservation = await iReservationTrObService.GetReservationByIdNo(reqByIdNoObj);
    if(currentReservation != null)
    {
        // edit
    }
    else
    {
        // add
        Reservation newReservation = new Reservation()
        {
            ReservationIdNo = req.ReservationIdNo,
            GuestId = req.GuestId,
            RoomId = req.RoomId,
            CheckInDt = req.CheckInDt,
            CheckOutDt = req.CheckOutDt
        };

        decimal TotalPrice = 0;
        foreach(ReqRoomServiceObj roomServiceObj in req.RoomServiceList.ListRoomServices)
        {
            ReqByIdObj reqRoomServiceByIdObj = new ReqByIdObj()
            {
                Id = roomServiceObj.ServiceId
            };

            RoomService currentRoomService = await iRoomServiceTrObService
                .GetRoomServiceById(reqRoomServiceByIdObj);
            if(currentRoomService != null )
            {
                // throw error
            }
            TotalPrice += roomServiceObj.ServicePrice;

            RoomService newRoomService = new RoomService()
            {
                ServiceDescr = roomServiceObj.ServiceDescr,
                ServicePrice = roomServiceObj.ServicePrice,
                ServiceDt = roomServiceObj.ServiceDt
            };
        }
    }
}

public async Task<string> GenerateReservationNo()
{
    return "test";
}
```

**Controller juga tidak diimplementasikan:**
```csharp
public class ReservationController : Controller
{
    public IActionResult Index()
    {
        return View();
    }
}
```

**Penjelasan Kesalahan:**
1. **Validasi status kamar tidak lengkap** - hanya ada komentar "// throw error"
2. **Tidak ada implementasi GenerateReservationNo** - hanya return "test", tidak ada logika format RSV + yymmdd + 0001
3. **Tidak ada kalkulasi total harga kamar** - hanya menghitung harga service
4. **Tidak ada validasi tanggal service** - tidak ada pengecekan apakah service date berada di antara check-in dan check-out
5. **RoomService tidak ditambahkan ke reservation** - objek newRoomService dibuat tapi tidak di-add
6. **Tidak ada SaveChanges** - data tidak disimpan ke database
7. **Controller tidak diimplementasikan** - hanya template kosong
8. **Tidak ada implementasi Edit Reservation** - hanya komentar "// edit"

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Entity structure sudah baik dan sesuai ERD
- Migration berhasil dilakukan
- API Room sudah lengkap dengan validasi yang kompleks dan benar
- Logika validasi Connected Room sudah bagus dengan method GetTotalConnection
- Service layer untuk Guest sudah ada implementasi yang benar

**Kekurangan Kritis:**
1. **API Guest tidak diimplementasikan** - Controller hanya template kosong padahal service layer sudah ada
2. **API Reservation tidak selesai** - Banyak bagian yang hanya berisi komentar tanpa implementasi
3. **GenerateReservationNo tidak diimplementasikan** - Fungsi penting untuk format nomor reservasi tidak dibuat
4. **Tidak ada kalkulasi total harga yang lengkap** - Hanya menghitung service, tidak termasuk harga kamar
5. **Banyak validasi yang tidak diimplementasikan** - Hanya berupa komentar "// throw error"

**Kesimpulan:**
Peserta menunjukkan pemahaman yang baik pada Task 1 dan Task 2, namun tidak menyelesaikan Task 3 dan Task 4 dengan baik. Banyak bagian yang hanya berupa skeleton code tanpa implementasi lengkap. Nilai rendah pada Task 4 (45% bobot) sangat mempengaruhi nilai akhir.
