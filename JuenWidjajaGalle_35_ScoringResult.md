### **LAPORAN PENILAIAN: JuenWidjajaGalle**
### **NILAI AKHIR: 35/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 10/15 | 15% | Entity dibuat namun ada kesalahan struktur dan penamaan |
| Task 2 (API Room) | 15/20 | 20% | CRUD Room sudah ada, validasi sudah ada namun tidak lengkap |
| Task 3 (API Guest) | 0/20 | 20% | API Guest tidak ditemukan sama sekali |
| Task 4 (Reservation) | 0/45 | 45% | API Reservation tidak ditemukan sama sekali |

---

#### **B. Detail Evaluasi Per Task**

## **TASK 1: Entity & Migration (10/15)**

### ❌ **Kesalahan pada Entity Room**
**Kunci Jawaban (BENAR):**
```csharp
[Key]
[Column("ROOM_ID")]
public long RoomId { get; set; }

[Column("ROOM_NUMBER")]
[Required, StringLength(3)]
public string RoomNumber { get; set; }
```

**Peserta (SALAH):**
```csharp
[Key]
[Column("ROOM_ID")]
public long RoomId { get; set; }
public long RoomID { get; set; }  // ❌ DUPLIKAT PROPERTY

[Column("ROOM_NUMBER")]
[Required]
[StringLength(100)]  // ❌ Seharusnya StringLength(3)
public string RoomNumber { get; set; }
```
**Penjelasan:** Peserta membuat duplikat property RoomId dan RoomID, serta RoomTypeId dan RoomTypeID. Ini akan menyebabkan error saat migrasi.

---

### ❌ **Kesalahan pada Entity MasterSequence**
**Kunci Jawaban (BENAR):**
```csharp
[Key]
[Column("MASTER_SEQUENCE_ID")]
public long MasterSequenceId { get; set; }

[Column("SEQUENCE_NO")]
[Required]
public int SequenceNo { get; set; }
```

**Peserta (SALAH):**
```csharp
[Key]
[Column("MASTER_SEQUNCE_ID")]  // ❌ Typo: SEQUNCE bukan SEQUENCE
public long MasterSequenceId { get; set; }

[Column("SEQ_NO")]
[Required]
[StringLength(50)]  // ❌ Seharusnya int, bukan string
public int Seq_No { get; set; }
```
**Penjelasan:** Nama kolom salah (typo), dan tipe data SEQ_NO seharusnya int tanpa StringLength attribute.

---

### ❌ **Kesalahan pada Entity RoomService**
**Kunci Jawaban (BENAR):**
```csharp
[Table("ROOM_SERVICE")]
public partial class RoomService : BaseEntity
```

**Peserta (SALAH):**
```csharp
[Table("ROOMSERVICE")]  // ❌ Seharusnya "ROOM_SERVICE" dengan underscore
public partial class RoomService : BaseEntity
```
**Penjelasan:** Nama tabel tidak sesuai dengan ERD yang menggunakan underscore.

---

### ❌ **Kesalahan pada Entity Reservation - Missing Column CHECK_OUT_DT**
**Kunci Jawaban (BENAR):**
```csharp
[Column("CHECK_IN_DT")]
[Required]
public DateTime CheckInDt { get; set; }

[Column("CHECK_OUT_DT")]
[Required]
public DateTime CheckOutDt { get; set; }
```

**Peserta (SALAH):**
```csharp
[Column("CHECK_IN_DT")]
[Required]
public DateTime CheckInDT { get; set; }

// ❌ TIDAK ADA CHECK_OUT_DT
```
**Penjelasan:** Sesuai instruksi, perbedaan CHECK_OUT_DT tidak dipermasalahkan, namun tetap dicatat bahwa kolom ini tidak ada di entity peserta.

---

### ✅ **Yang Sudah Benar:**
- ✅ Semua entity sudah dibuat (Guest, Room, RoomType, Reservation, RoomService, Payment, MasterSequence, RefZipCode)
- ✅ Relasi Foreign Key sudah dibuat
- ✅ Migrasi sudah dilakukan (ada folder Migrations)

---

## **TASK 2: API Room (15/20)**

### ✅ **Yang Sudah Benar:**
- ✅ Controller RoomController sudah dibuat
- ✅ Method AddEditRoom sudah ada (menggabungkan Add dan Edit dalam satu method - diperbolehkan)
- ✅ Method DeleteRoom sudah ada
- ✅ Validasi MaxCapacity <= 4 sudah ada
- ✅ Validasi RoomStat (AV/NA) sudah ada
- ✅ Validasi Connected Room <= 2 koneksi sudah ada

### ❌ **Kesalahan Logika pada AddEditRoom**
**Kunci Jawaban (BENAR):**
```csharp
public async Task AddNewRoom(ReqAddRoomObj request)
{
    if (request.MaxCapacity > CommonConstant.ROOM_MAX_CAPACITY || request.MaxCapacity == 0)
    {
        string[] err = { "Max Capacity", CommonConstant.ROOM_MAX_CAPACITY.ToString() };
        throw new AdInsCustomException(ExceptionConstant.NOT_IN_RANGE);
    }
    
    Room roomNoExist = await context.Room
        .Where(Q => Q.RoomNumber == request.RoomNumber)
        .AsNoTracking()
        .FirstOrDefaultAsync();
        
    if (roomNoExist != null)
    {
        throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
    }
}
```

**Peserta (SALAH):**
```csharp
public async Task AddEditRoom(ReqAddRoomObj req)
{
    // ❌ Tidak ada validasi MaxCapacity == 0
    if (req.MaxCapacity > 4)
    {
        string[] err = { "MaxCapacity tidak boleh lebih dari 4" };
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
    }
    
    // ❌ Tidak ada validasi duplikasi RoomNumber saat Add
}
```
**Penjelasan:** Peserta tidak memvalidasi duplikasi RoomNumber saat menambah room baru, dan tidak memvalidasi MaxCapacity == 0.

---

## **TASK 3: API Guest (0/20)**

### ❌ **API Guest TIDAK DITEMUKAN**
Peserta tidak membuat GuestController sama sekali. Seharusnya ada:

**Kunci Jawaban (BENAR):**
```csharp
[ApiVersion("1")]
[Route("v{X-Version:apiVersion}/[controller]")]
[ApiController]
public class GuestController : ControllerBase
{
    [Route("[action]")]
    [HttpPost]
    [ValidateDTO]
    [MapToApiVersion("1")]
    [AllowAnonymous]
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

**Penjelasan:** Tidak ada implementasi CRUD Guest, tidak ada validasi ID NO duplikat, tidak ada validasi "ID NO is not found" saat edit & delete.

---

## **TASK 4: API Reservation (0/45)**

### ❌ **API Reservation TIDAK DITEMUKAN**
Peserta tidak membuat ReservationController sama sekali. Seharusnya ada:

**Kunci Jawaban (BENAR):**
```csharp
[ApiVersion("1")]
[Route("v{X-Version:apiVersion}/[controller]")]
[ApiController]
public class ReservationController : ControllerBase
{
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

Dan di ReservationTrService seharusnya ada:
- ✅ Validasi status room harus "AV"
- ✅ Generate Reservation No dengan format RSV + yymmdd + 0001 menggunakan Master Sequence
- ✅ Input Check-in & Check-out date
- ✅ Support multiple Room Service
- ✅ Kalkulasi Total Price (Room + Services)
- ✅ Validasi tanggal service harus di antara Check-in dan Check-out

**Peserta (SALAH):**
File ReservationController.cs tidak ditemukan di folder Controllers.

**Penjelasan:** Tidak ada implementasi sama sekali untuk fitur Reservation yang merupakan task dengan bobot terbesar (45%).

---

#### **C. Catatan Pemeriksa**

**Kekurangan Kritis:**
1. **Task 3 dan Task 4 tidak dikerjakan sama sekali** - Ini adalah kekurangan fatal karena kedua task ini memiliki bobot 65% dari total nilai.
2. **Entity memiliki kesalahan struktural** - Duplikat property di Room entity akan menyebabkan error saat runtime.
3. **Tidak ada implementasi Master Sequence** untuk generate Reservation Number.
4. **Tidak ada validasi duplikasi** pada Room Number saat Add.

**Kelebihan:**
1. Peserta sudah memahami konsep Entity Framework dan relasi antar tabel.
2. Validasi pada Room API sudah cukup baik (MaxCapacity, RoomStat, Connected Room).
3. Sudah melakukan migrasi database.

**Rekomendasi:**
Peserta perlu melengkapi Task 3 (API Guest) dan Task 4 (API Reservation) yang merupakan requirement utama dari soal. Perbaiki juga struktur entity yang memiliki duplikat property.
