### **LAPORAN PENILAIAN: JocelynAmeliaWinatha**
### **NILAI AKHIR: 42/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 11/15 | 15% | Entity sudah dibuat dengan beberapa kesalahan minor, migration berhasil |
| Task 2 (API Room) | 10/20 | 20% | API CRUD ada, validasi Max Capacity ada, validasi Connected Room SALAH, validasi RoomStat ada |
| Task 3 (API Guest) | 2/20 | 20% | API CRUD ada, validasi ID NO duplikat SALAH (logika terbalik), validasi "ID NO not found" TIDAK ADA |
| Task 4 (Reservation) | 19/45 | 45% | API Reservation TIDAK LENGKAP, format No Reservasi ada tapi SALAH, validasi tanggal service TIDAK ADA, kalkulasi total harga TIDAK LENGKAP |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (11/15)**

✅ **Yang Sudah Benar:**
- Semua entity utama sudah dibuat (Room, Guest, Reservation, RoomService, Payment, RoomType)
- Relasi antar entity sudah diimplementasikan
- Migration sudah dilakukan (ada 2 migration files)
- Self-referencing relationship untuk Connected Room sudah ada
- StringLength ID_NO menggunakan 15 sesuai ERD (diperbolehkan)

❌ **Yang SALAH/KURANG:**

1. **Entity RoomType - Tipe Data IS_ACTIVE Salah**

**Kunci Jawaban (BENAR):**
```csharp
[Column("IS_ACTIVE")]
[Required, StringLength(1)]
public char IsActive { get; set; }
```

**Peserta (SALAH):**
```csharp
[Column("IS_ACTIVE")]
[Required]
public bool IsActive { get; set; }
```
**Penjelasan:** Sesuai ERD, IS_ACTIVE bertipe CHAR(1), bukan BOOLEAN. Peserta menggunakan bool yang tidak sesuai dengan struktur database yang diminta.

2. **Entity Room - Missing Index untuk ConnectedRoomId**

**Kunci Jawaban (BENAR):**
```csharp
[Table("ROOM")]
[Index(nameof(ConnectedRoomId), Name = "IX_Room_Parent")]
public partial class Room : BaseEntity
```

**Peserta (SALAH):**
```csharp
[Table("ROOM")]
public partial class Room : BaseEntity
```
**Penjelasan:** Tidak ada index untuk optimasi query pada ConnectedRoomId.

---

**TASK 2: API Room (10/20)**

✅ **Yang Sudah Benar:**
- API Add dan Edit Room sudah ada (digabung dalam satu method AddAndEditRoom)
- API Delete Room sudah ada
- Validasi Max Capacity <= 4 sudah ada
- Validasi RoomStat "AV" atau "NA" sudah ada

❌ **Yang SALAH/KURANG:**

1. **Validasi Connected Room SALAH - Mengizinkan 3 Kamar Terkoneksi**

**Kunci Jawaban (BENAR):**
```csharp
Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}
```

**Peserta (SALAH):**
```csharp
var connectedRooms = context.Set<Room>()
    .Where(r => r.RoomId == rootId || r.ConnectedRoomId == rootId)
    .ToList();

if (connectedRooms.Count >= 3)
{
    throw new Exception("Maximum 3 connected rooms allowed");
}
```
**Penjelasan:** Soal menyatakan "tidak ada lebih dari 2 kamar yang terkoneksi satu sama lain", artinya maksimal 2 kamar saling terhubung (bukan 3). Logika peserta mengizinkan 3 kamar yang SALAH. Seharusnya hanya 1 pasang koneksi (Room A <-> Room B).

2. **Missing Validasi Max Capacity di Entity**

**Kunci Jawaban (BENAR):**
```csharp
if (request.MaxCapacity > CommonConstant.ROOM_MAX_CAPACITY || request.MaxCapacity == 0)
{
    string[] err = { "Max Capacity", CommonConstant.ROOM_MAX_CAPACITY.ToString() };
    throw new AdInsCustomException(ExceptionConstant.NOT_IN_RANGE);
}
```

**Peserta (SALAH):**
```csharp
if (req.MaxCapacity > 4)
{
    throw new Exception("Max Capacity cant be more than 4");
}
```
**Penjelasan:** Peserta tidak validasi jika MaxCapacity = 0 atau negatif.

---

**TASK 3: API Guest (2/20)**

✅ **Yang Sudah Benar:**
- API Add dan Edit Guest sudah ada (digabung dalam AddAndEditGuest)
- API Delete Guest sudah ada

❌ **Yang SALAH/KURANG:**

1. **Validasi ID NO Duplikat SALAH - Logika Terbalik**

**Kunci Jawaban (BENAR):**
```csharp
Guest guest = await iGuestTrObService.GetGuestByIdNo(new ReqGuestByIdNoObj
{
    IdNo = request.IdNo
});

if (guest != null)
{
    throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
}
```

**Peserta (SALAH):**
```csharp
var existingIdNo = await context.Set<Guest>().FirstOrDefaultAsync(x => x.IdNo == req.IdNo);

if (existingIdNo != null)
{
    throw new Exception("Id No already exists");
}

Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(reqByIdNoObj);

if (currentGuest != null)
{
    //edit
    currentGuest.FullName = req.FullName;
    // ...
}
else
{
    // add new guest
}
```
**Penjelasan:** Logika FATAL ERROR! Peserta melakukan pengecekan duplikat di awal dan throw exception jika ID NO sudah ada. Namun, di bawahnya ada logika untuk EDIT jika guest sudah ada. Ini kontradiktif! Jika ID NO sudah ada, seharusnya masuk ke mode EDIT, bukan throw error. Akibatnya, fungsi EDIT tidak akan pernah bisa dijalankan karena selalu throw exception duluan.

2. **Validasi "ID NO is not found" TIDAK ADA saat Edit & Delete**

**Kunci Jawaban (BENAR) - Edit:**
```csharp
Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;

if (existingGuest == null)
{
    string[] err = { "IdNo " + request.IdNo };
    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
}
```

**Peserta (SALAH) - Edit:**
```csharp
// Tidak ada validasi sama sekali untuk memastikan guest exists sebelum edit
// Langsung masuk ke logika edit tanpa pengecekan
```

**Kunci Jawaban (BENAR) - Delete:**
```csharp
Guest isExist = await iGuestTrObService.GetGuestById(request);

if (isExist == null)
{
    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, new string[] { "Id " + request.Id });
}
```

**Peserta (SALAH) - Delete:**
```csharp
Guest currentGuest = await iGuestTrObService.GetGuestByIdNo(req);

if (currentGuest == null)
{
    string[] err = { "Id No " + req.IdNo };
    throw new Exception("Data Not Found");
}
```
**Penjelasan:** Untuk Delete, peserta sudah ada validasi (ini benar). Namun untuk Edit, TIDAK ADA validasi sama sekali karena logika terbalik di awal.

---

**TASK 4: API Reservation (19/45)**

❌ **Yang SALAH/KURANG:**

1. **API Reservation TIDAK LENGKAP - Controller Tidak Ada**

**Kunci Jawaban (BENAR):**
```csharp
// File: ReservationController.cs ada dengan endpoints:
// - AddNewReservation
// - EditReservation
// - CancelReservation
// - GetReservationListByGuestId
// - GetRoomServiceByReservationNo
```

**Peserta (SALAH):**
```
// File ReservationController.cs TIDAK DITEMUKAN
// Hanya ada RoomController.cs dan GuestController.cs
```
**Penjelasan:** Peserta TIDAK membuat ReservationController sama sekali. Ini adalah logika absen yang sangat kritis karena Task 4 adalah task dengan bobot terbesar (45%).

2. **Format Reservation No SALAH - Format Tanggal Salah**

**Kunci Jawaban (BENAR):**
```csharp
public async Task<string> GenerateReservationNo()
{
    string todayDate = DateTime.Now.ToString("yyMMdd");
    string prefix = "RSV";
    // ... logic untuk sequence
    string reservationNo = $"{prefix}{todayDate}{nextSeq:D4}";
    return reservationNo;
}
```

**Peserta (SALAH):**
```csharp
public async Task<string> GenerateReservationIdNo()
{
    string todayDate = DateTime.Now.ToString("yymmdd"); // SALAH: mm = menit, bukan bulan
    string orderPrefix = "RSV";
    // ...
    string OrderNo = $"{orderPrefix}{todayDate}{nextSequenceNo:D3}"; // SALAH: D3 bukan D4
    return OrderNo;
}
```
**Penjelasan:** 
- Format tanggal menggunakan "yymmdd" yang SALAH. Seharusnya "yyMMdd" (MM = bulan, mm = menit)
- Format sequence menggunakan D3 (3 digit) bukan D4 (4 digit) seperti contoh "0001" di soal

3. **Validasi Status Kamar "AV" TIDAK ADA**

**Kunci Jawaban (BENAR):**
```csharp
if (room.RoomStat != CommonConstant.ROOM_AVAILABLE)
{
    throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
}
```

**Peserta (SALAH):**
```csharp
// Tidak ada validasi status kamar sama sekali di ReservationTrService
```

4. **Validasi Tanggal Service TIDAK ADA**

**Kunci Jawaban (BENAR):**
```csharp
foreach (RoomServiceObj service in request.ListRoomServices)
{
    if (service.ServiceDt.Date > request.CheckOutDt.Date || service.ServiceDt.Date < request.CheckInDt.Date)
    {
        string[] err = { "Service Date Time " };
        throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
    }
    // ...
}
```

**Peserta (SALAH):**
```csharp
// Tidak ada validasi tanggal service sama sekali
```
**Penjelasan:** Soal menyatakan "Pastikan tanggal room service harus diantara Checkin Date dan Checkout Date". Peserta tidak mengimplementasikan validasi ini.

5. **Kalkulasi Total Harga TIDAK LENGKAP**

**Kunci Jawaban (BENAR):**
```csharp
TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
decimal sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

foreach (RoomServiceObj service in request.ListRoomServices)
{
    sumPrice += service.ServicePrice;
    // ...
}

newReservation.TotalPrice = sumPrice;
```

**Peserta (SALAH):**
```csharp
decimal totalAmount = 0;
foreach (ReqAddRoomService roomServiceObj in req.ListAddRoomServiceObj)
{
    RoomService newRoomService = new RoomService()
    {
        ServiceDescr = "Desc",
        ServicePrice = 0, // HARDCODED 0!
        ServiceDt = DateTime.Now
    };
    await repository.AddAsync(newRoomService);
}
// Tidak ada kalkulasi harga kamar + service
```
**Penjelasan:** Peserta tidak menghitung total harga kamar berdasarkan jumlah malam, dan ServicePrice di-hardcode 0. Tidak ada kalkulasi total harga sama sekali.

6. **Implementasi Reservation Tidak Selesai**

Peserta hanya membuat skeleton code untuk AddReservationAndRS yang tidak lengkap:
- Banyak validasi yang di-comment dengan `//throw`
- Logic tidak selesai
- Tidak ada implementasi untuk Edit Reservation
- Tidak ada API endpoint yang terhubung

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Peserta memahami konsep dasar Entity Framework dan relasi antar entity
- Migration berhasil dilakukan
- Struktur project sudah mengikuti pattern yang benar (Controller -> Service -> Repository)
- Implementasi Connected Room (self-referencing) sudah ada meskipun validasinya salah

**Kelemahan Kritis:**
1. **Task 4 (Reservation) hampir tidak dikerjakan** - Ini adalah task dengan bobot terbesar (45%) namun implementasinya sangat tidak lengkap. Controller tidak ada, service tidak selesai, validasi-validasi penting tidak ada.

2. **Logika Guest FATAL ERROR** - Validasi duplikat ID NO yang terbalik membuat fungsi Edit tidak bisa digunakan sama sekali. Ini adalah kesalahan logika yang sangat mendasar.

3. **Validasi Connected Room Salah Konsep** - Peserta mengizinkan 3 kamar terkoneksi padahal soal jelas menyatakan maksimal 2 kamar.

4. **Format Reservation No Salah** - Kesalahan pada format tanggal (mm vs MM) dan jumlah digit sequence.

**Toleransi:**
- Perbedaan penamaan variabel (Reservations vs Room_Reservation) tidak mengurangi nilai
- Penggabungan Add dan Edit dalam satu method diperbolehkan
- StringLength ID_NO menggunakan 15 sesuai ERD diperbolehkan

**Rekomendasi:**
Peserta perlu fokus pada:
1. Menyelesaikan implementasi Task 4 (Reservation) secara lengkap
2. Memperbaiki logika validasi Guest yang terbalik
3. Memahami requirement dengan lebih teliti (contoh: 2 kamar vs 3 kamar terkoneksi)
4. Testing setiap fungsi untuk memastikan logika berjalan dengan benar
