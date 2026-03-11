### **LAPORAN PENILAIAN: HardianRaffaell**
### **NILAI AKHIR: 55/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 12/15 | 15% | Entity sudah dibuat dengan beberapa kesalahan minor |
| Task 2 (API Room) | 18/20 | 20% | CRUD Room sudah lengkap dengan validasi yang baik |
| Task 3 (API Guest) | 15/20 | 20% | CRUD Guest ada dengan validasi, namun ada bug pada EditGuest |
| Task 4 (Reservation) | 10/45 | 45% | API Reservation tidak diimplementasikan sama sekali |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (12/15)**

✓ Sudah membuat semua entity sesuai ERD (Guest, Room, RoomType, Reservation, RoomService, Payment, MasterSequence, RefZipcode)
✓ Relasi antar entity sudah benar (Foreign Key dan Navigation Properties)
✓ Migrasi sudah dilakukan (terdapat 2 file migrasi)

**KESALAHAN:**

1. **Entity RoomService - Nama Kolom Salah**

**Kode Peserta (SALAH):**
```csharp
[Column("SERVICE PRICE", TypeName = "decimal (17, 2)")]
[Required]
public decimal ServicePrice { get; set; }
```

**Kunci Jawaban (BENAR):**
```csharp
[Column("SERVICE_PRICE")]
[Required]
public decimal ServicePrice { get; set; }
```
Nama kolom menggunakan spasi "SERVICE PRICE" seharusnya "SERVICE_PRICE" dengan underscore sesuai ERD.

2. **Entity Guest - Nama Kolom Zipcode Salah**

**Kode Peserta (SALAH):**
```csharp
[Column("ZIP_CODE")]
[Required]
[StringLength(10)]
public string Zipcode { get; set; }
```

**Kunci Jawaban (BENAR):**
```csharp
[Column("ZIPCODE")]
[Required, StringLength(10)]
public string Zipcode { get; set; }
```
Nama kolom seharusnya "ZIPCODE" bukan "ZIP_CODE" sesuai ERD.

---

**TASK 2: API Room (18/20)**

✓ API AddRoom sudah ada dengan validasi Max Capacity <= 4
✓ API EditRoom sudah ada
✓ API DeleteRoom sudah ada
✓ Validasi Connected Room <= 2 kamar sudah diimplementasikan
✓ Validasi Room Status (AV/NA) sudah ada
✓ Logika connected room sudah benar (bidirectional connection)

**KESALAHAN MINOR:**

1. **Logika validasi connected room saat Add bisa lebih optimal**

**Kode Peserta:**
```csharp
var connectedCountTarget = await context.Room
    .Where(x => x.ConnectedRoomId == req.ConnectedRoomId)
    .CountAsync();

if (connectedCountTarget >= 2)
    throw new Exception("Connected room cannot be more than 2 connections");
```

Validasi ini menghitung berapa kamar yang terkoneksi ke target room. Seharusnya >= 1 karena maksimal 2 kamar saling terkoneksi (1 parent + 1 child).

**Kunci Jawaban (BENAR):**
```csharp
Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}
```

---

**TASK 3: API Guest (15/20)**

✓ API AddGuest sudah ada dengan validasi ID NO tidak boleh duplikat
✓ API EditGuest sudah ada dengan validasi ID NO is not found
✓ API DeleteGuest sudah ada dengan validasi ID NO is not found

**KESALAHAN KRITIS:**

1. **EditGuest - Bug pada SaveChanges dipanggil 3 kali**

**Kode Peserta (SALAH):**
```csharp
//try
//{
    await repository.SaveChangesAsync();
    await repository.SaveChangesAsync();
    await repository.SaveChangesAsync();
//}
//catch (Exception ex)
//{
//    throw new Exception(ex.InnerException.ToString());
//}
```

Terdapat 3 kali pemanggilan SaveChangesAsync yang tidak perlu dan kode try-catch di-comment. Ini adalah bug yang serius.

**Kunci Jawaban (BENAR):**
```csharp
await repository.SaveChangesAsync();
```

2. **EditGuest - Logika Update Tidak Benar**

**Kode Peserta (SALAH):**
```csharp
ResGuestObj currGuest = iGuestTrObService.GetGuestById(reqByIdObj).Result;
// ... validasi ...
currGuest.FullName = req.FullName;
currGuest.Email = req.Email;
// dst...
```

Peserta mengupdate object ResGuestObj (DTO) bukan entity Guest. Ini tidak akan mengupdate database.

**Kunci Jawaban (BENAR):**
```csharp
Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;
// ... validasi ...
existingGuest.FullName = request.FullName;
existingGuest.Email = request.Email;
// dst...
```

3. **DeleteGuest - Logika Delete Tidak Benar**

**Kode Peserta (SALAH):**
```csharp
ResGuestObj currGuest = iGuestTrObService.GetGuestById(reqByIdObj).Result;
// ... validasi ...
repository.Remove(currGuest);
```

Peserta mencoba menghapus object ResGuestObj (DTO) bukan entity Guest.

**Kunci Jawaban (BENAR):**
```csharp
Guest isExist = await iGuestTrObService.GetGuestById(request);
// ... validasi ...
repository.Remove(isExist);
```

---

**TASK 4: API Reservation (10/45)**

**LOGIKA ABSEN - TIDAK ADA IMPLEMENTASI:**

1. **ReservationTrService tidak dibuat sama sekali**
   - File ReservationTrService.cs tidak ditemukan di folder TransactionService
   - Hanya ada interface IReservationTrService tanpa implementasi

2. **ReservationController kosong**

**Kode Peserta (SALAH):**
```csharp
public class ReservationController : ControllerBase
{
    private readonly IReservationTrObService iReservationTrObService;

    public ReservationController(IReservationTrObService reservationTrObService)
    {
        this.iReservationTrObService = reservationTrObService;
    }
    
    // TIDAK ADA METHOD APAPUN
}
```

**Kunci Jawaban (BENAR):**
```csharp
public class ReservationController : ControllerBase
{
    private readonly IReservationTrObService iReservationTrObService;
    private readonly IReservationTrService iReservationTrService;

    public ReservationController(IReservationTrService iReservationTrService, IReservationTrObService iReservationTrObService)
    {
        this.iReservationTrService = iReservationTrService;
        this.iReservationTrObService = iReservationTrObService;
    }

    [Route("[action]")]
    [HttpPost]
    public async Task<JsonResult> AddNewReservation(ReqReservationObj request)
    {
        await this.iReservationTrService.AddNewReservation(request);
        return new JsonResult(new ResponseSuccessObj());
    }

    [Route("[action]")]
    [HttpPost]
    public async Task<JsonResult> EditReservation(ReqReservationObj request)
    {
        await this.iReservationTrService.EditReservation(request);
        return new JsonResult(new ResponseSuccessObj());
    }
}
```

3. **Semua logika Reservation tidak ada:**
   - ❌ Validasi status kamar wajib "AV"
   - ❌ Format No Reservasi (RSV + yymmdd + 0001) menggunakan master sequence
   - ❌ Pengisian tanggal Check-in & Check-out
   - ❌ Dukungan >1 Room Service
   - ❌ Kalkulasi Total Harga (Kamar + Service)
   - ❌ Validasi tanggal service di antara Check-in dan Check-out

**Contoh implementasi yang seharusnya ada (dari Kunci Jawaban):**
```csharp
[Decorate(typeof(TransactionHandler))]
public async Task AddNewReservation(ReqReservationObj request)
{
    // Validasi Room Status
    if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
    {
        throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
    }

    // Generate Reservation No
    ReservationNo = await iReservationTrObService.GenerateReservationNo(),

    // Validasi Service Date
    foreach (RoomServiceObj service in request.ListRoomServices)
    {
        if (service.ServiceDt.Date > request.CheckOutDt.Date || service.ServiceDt.Date < request.CheckInDt.Date)
        {
            throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE);
        }
        sumPrice += service.ServicePrice;
        // Add service to reservation
    }

    // Calculate Total Price
    newReservation.TotalPrice = sumPrice;
}
```

**Poin yang hilang:**
- AddReservation: 0/20 (tidak ada implementasi)
- EditReservation: 0/15 (tidak ada implementasi)
- Validasi Room Status: 0/3
- Generate Reservation No: 0/3
- Room Service handling: 0/2
- Total Price calculation: 0/2

Hanya mendapat 10 poin dari entity Reservation yang sudah dibuat dengan benar.

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Entity dan relasi database sudah dibuat dengan cukup baik
- API Room sudah lengkap dengan validasi yang kompleks untuk connected room
- Logika connected room bidirectional sudah dipahami dengan baik
- Migrasi database sudah dilakukan

**Kelemahan Kritis:**
- Task 4 (Reservation) yang memiliki bobot terbesar (45%) tidak dikerjakan sama sekali
- Bug serius pada EditGuest dan DeleteGuest yang mengupdate/delete DTO bukan entity
- Kesalahan penamaan kolom pada entity yang tidak sesuai ERD
- Code quality issue: SaveChangesAsync dipanggil 3 kali dan try-catch di-comment

**Rekomendasi:**
- Prioritaskan pengerjaan task dengan bobot terbesar terlebih dahulu
- Pahami perbedaan antara Entity dan DTO
- Perhatikan detail penamaan kolom sesuai ERD
- Lakukan testing untuk memastikan fungsi CRUD benar-benar berfungsi
