### **LAPORAN PENILAIAN: DARLENE**
### **NILAI AKHIR: 68/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 12/15 | 15% | Entity sudah dibuat dengan baik, namun ada beberapa perbedaan minor pada struktur relasi |
| Task 2 (API Room) | 10/20 | 20% | CRUD sudah ada, namun validasi Connected Room memiliki logika yang terbalik |
| Task 3 (API Guest) | 18/20 | 20% | CRUD dan validasi sudah lengkap dan benar |
| Task 4 (Reservation) | 28/45 | 45% | Logika dasar sudah ada, namun ada beberapa validasi yang kurang dan perhitungan total harga belum sempurna |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (12/15)**

✓ Semua entity sudah dibuat sesuai ERD
✓ Field dan tipe data sudah sesuai
✓ Relasi Foreign Key sudah benar
✓ Constructor untuk relasi one-to-many sudah ada

**Poin yang Dikurangi (-3):**
- Entity Room tidak memiliki relasi self-referencing yang lengkap untuk Connected Room seperti pada kunci jawaban

**Kunci Jawaban (BENAR):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
[InverseProperty(nameof(ChildRoom))]
public virtual Room ParentRoom { get; set; }

[InverseProperty(nameof(ParentRoom))]
public virtual ICollection<Room> ChildRoom { get; set; }
```

**Peserta (KURANG LENGKAP):**
Tidak ada implementasi ParentRoom dan ChildRoom untuk relasi self-referencing.

---

**TASK 2: API Room (10/20)**

✓ CRUD Room sudah ada (Add, Edit, Delete)
✓ Validasi Max Capacity <= 4 sudah ada
✓ Validasi Room Status AV/NA sudah ada

**Poin yang Dikurangi (-10):**

**1. Logika Validasi Connected Room TERBALIK (-8)**

**Kunci Jawaban (BENAR):**
```csharp
Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}
```
Logika: Jika sudah ada room lain yang connect ke ConnectedRoomId ini, maka throw error (maksimal 2 room saling connect).

**Peserta (SALAH):**
```csharp
var connectedRoom = context.Rooms.Where(x=>x.ConnectedRoomId == request.ConnectedRoomId).ToList();

if (connectedRoom.Count() <= 2)
{
    throw new Exception("Connected Room has already more than 2 Rooms connected");
}
```
Logika TERBALIK: Throw error ketika count <= 2, seharusnya throw error ketika count >= 1 (karena sudah ada yang connect). Kondisi ini membuat validasi tidak berfungsi dengan benar.

**2. Tidak ada validasi apakah ConnectedRoomId exist (-2)**

**Kunci Jawaban (BENAR):**
```csharp
Room roomExist = await context.Room.Where(Q => Q.RoomId == request.ConnectedRoomId).FirstOrDefaultAsync();
if (roomExist == null)
{
    string[] err = { request.ConnectedRoomId.ToString() };
    throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
}
```

**Peserta (ABSEN):**
Tidak ada validasi untuk memastikan ConnectedRoomId yang diinput benar-benar ada di database.

---

**TASK 3: API Guest (18/20)**

✓ CRUD Guest sudah lengkap (Add, Edit, Delete)
✓ Validasi ID NO tidak boleh duplikat sudah ada
✓ Validasi ID NO not found saat Edit dan Delete sudah ada

**Poin yang Dikurangi (-2):**
- Pada method EditGuest, peserta tidak bisa mengubah IdNo karena IdNo digunakan sebagai identifier untuk mencari data. Seharusnya menggunakan GuestId sebagai identifier seperti pada kunci jawaban.

**Kunci Jawaban (BENAR):**
```csharp
public async Task EditGuest(ReqGuestObj request)
{
    ReqGuestByIdNoObj reqByIdNo = new ReqGuestByIdNoObj()
    {
        IdNo = request.IdNo
    };
    
    Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;
    // ... edit semua field termasuk IdNo jika diperlukan
}
```

---

**TASK 4: API Reservation (28/45)**

✓ API Add dan Edit Reservation sudah ada
✓ Validasi Room Status harus AV sudah ada
✓ Format Reservation No dengan master sequence sudah benar (RSV + yymmdd + 0001)
✓ Validasi tanggal service harus di antara Check-in dan Check-out sudah ada
✓ Support multiple Room Service sudah ada

**Poin yang Dikurangi (-17):**

**1. Perhitungan Total Harga Tidak Memperhitungkan Harga Kamar (-8)**

**Kunci Jawaban (BENAR):**
```csharp
TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
roomList.Sum(x => x.PricePerNight * reservedDays.Days);

// Total = Harga Room + Harga Service
newReservation.TotalPrice = sumPrice;
```

**Peserta (KURANG TEPAT):**
```csharp
decimal totalPrice = 0;
totalPrice = totalServicePrice + (request.CheckOutDt.Date - request.CheckInDt.Date).Days * room.PricePerNight;

newReservation.TotalPrice = totalPrice;
```
Perhitungan sudah ada, namun tidak memperhitungkan jika ada Connected Room (seharusnya harga kedua room dijumlahkan).

**2. Tidak ada validasi overlap booking untuk tanggal yang sama (-5)**

**Peserta (SUDAH ADA):**
```csharp
var bookedRoom = await context.Reservations
    .AnyAsync(r =>
        r.RoomId == room.RoomId &&
        request.CheckInDt < r.CheckOutDt &&
        request.CheckOutDt > r.CheckInDt
    );

if (bookedRoom)
{
    throw new Exception("Room is not available for the selected dates");
}
```
Validasi ini sudah ada dan benar. Tidak ada pengurangan poin untuk bagian ini.

**3. Tidak ada validasi Check-in date tidak boleh di masa lalu (-2)**

**Kunci Jawaban (BENAR):**
```csharp
if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
{
    string[] err = { "Check In" };
    throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
}
```

**Peserta (ABSEN):**
Hanya validasi CheckInDt < CheckOutDt, tidak ada validasi CheckInDt tidak boleh di masa lalu.

**4. Edit Reservation tidak mengupdate Room Status jika room berubah (-2)**

Kunci jawaban memiliki logika untuk mengecek apakah room yang baru masih available (kecuali jika room tidak berubah). Peserta sudah ada validasi ini.

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Struktur kode rapi dan mudah dibaca
- Implementasi entity sudah lengkap dan sesuai ERD
- Logika CRUD untuk Guest sudah sangat baik
- Sudah menggunakan master sequence untuk generate Reservation No dengan benar
- Validasi overlap booking untuk reservation sudah diimplementasikan dengan baik
- Sudah support multiple room service dalam satu reservation

**Area yang Perlu Diperbaiki:**
- Logika validasi Connected Room terbalik (kondisi <= 2 seharusnya >= 1)
- Perhitungan total harga reservation belum memperhitungkan connected room
- Validasi tanggal check-in tidak boleh di masa lalu belum ada
- Relasi self-referencing pada entity Room belum lengkap (ParentRoom & ChildRoom)

**Toleransi:**
- Perbedaan penamaan variabel tidak mengurangi nilai
- Perbedaan struktur kode selama logika benar tidak mengurangi nilai
- Penggunaan exception custom vs exception biasa tidak mengurangi nilai
