### **LAPORAN PENILAIAN: NathanAlexius**
### **NILAI AKHIR: 83/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 15/15 | 15% | Entity sudah sesuai ERD, migrasi berhasil, relasi sudah benar |
| Task 2 (API Room) | 15/20 | 20% | CRUD berhasil, validasi Max Capacity ada, validasi Connected Room kurang tepat |
| Task 3 (API Guest) | 20/20 | 20% | CRUD lengkap, validasi ID NO duplikat ada, penjagaan "ID NO tidak ditemukan" ada |
| Task 4 (Reservation) | 33/45 | 45% | Format Reservation No benar, validasi tanggal service ada, kalkulasi total harga ada, namun ada beberapa logika yang kurang optimal |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (15/15)**

✓ Semua entity sudah dibuat sesuai ERD (Guest, Room, RoomType, Reservation, RoomService, Payment, MasterSequence, RefZipcode)
✓ Relasi antar entity sudah benar (Foreign Key)
✓ Migrasi berhasil dilakukan (3 migration files)
✓ Tipe data sudah sesuai dengan ERD
✓ Connected Room nullable sudah benar
✓ Relasi one-to-many dan one-to-one sudah tepat

---

**TASK 2: API Room (15/20)**

✓ CRUD Room sudah lengkap (Add, Edit, Delete)
✓ Validasi Max Capacity <= 4 orang sudah ada
✓ Validasi ROOM_STAT "AV" atau "NA" sudah ada

**❌ LOGIKA KURANG TEPAT - Validasi Connected Room:**

**Kode Peserta (KURANG TEPAT):**
```csharp
var totalConnected = await context.Set<Room>()
    .CountAsync(x =>
        x.ConnectedRoomId == req.ConnectedRoomId ||
        x.RoomId == req.ConnectedRoomId);

if (totalConnected >= 2)
    throw new Exception("Tidak boleh lebih dari 2 kamar yang saling terkoneksi");
```

**Kunci Jawaban (BENAR):**
```csharp
Room parentRoom = await context.Room
    .Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId)
    .AsNoTracking()
    .FirstOrDefaultAsync();

if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}

newRoom.ParentRoom = roomExist;
roomExist.ParentRoom = newRoom;
```

**Penjelasan:**
Logika peserta menghitung total kamar yang terkoneksi, tetapi tidak menggunakan relasi Parent-Child Room yang seharusnya ada di entity Room. Kunci jawaban menggunakan navigasi property ParentRoom dan ChildRoom untuk memastikan hanya 2 kamar yang saling terkoneksi secara bidirectional.

**Pengurangan:** -5 poin

---

**TASK 3: API Guest (20/20)**

✓ CRUD Guest lengkap (Add, Edit, Delete)
✓ Validasi ID NO tidak boleh duplikat pada Add
✓ Validasi ID NO tidak boleh duplikat pada Edit (cek ID lain)
✓ Penjagaan "ID NO tidak ditemukan" pada Edit dan Delete

**Kode Peserta (BENAR):**
```csharp
// Add - Validasi duplikat
var existingGuest = await context.Set<Guest>()
    .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);
if (existingGuest != null)
    throw new Exception("ID NO sudah terdaftar");

// Edit - Validasi duplikat untuk ID lain
var duplicateIdNo = await context.Set<Guest>()
    .FirstOrDefaultAsync(x => x.IdNo == req.IdNo && x.GuestId != req.GuestId);
if (duplicateIdNo != null)
    throw new Exception("ID NO sudah digunakan");

// Delete - Validasi ID NO tidak ditemukan
var guest = await context.Set<Guest>()
    .FirstOrDefaultAsync(x => x.IdNo == req.IdNo);
if (guest == null)
    throw new Exception("ID NO tidak ditemukan");
```

Semua validasi sudah sesuai dengan requirement.

---

**TASK 4: API Reservation (33/45)**

✓ Validasi status kamar "AV" sudah ada
✓ Format Reservation No sudah benar (RSV + yymmdd + 0001)
✓ Menggunakan Master Sequence dengan increment
✓ Mengisi tanggal Check-in & Check-out
✓ Support multiple Room Service (List)
✓ Validasi tanggal service antara Check-in dan Check-out
✓ Kalkulasi Total Harga (Room + Service)

**❌ LOGIKA KURANG OPTIMAL - Kalkulasi Total Harga Room:**

**Kode Peserta:**
```csharp
// HITUNG TOTAL ROOM PRICE
decimal totalRoomPrice = room.PricePerNight * totalDays;
```

**Kunci Jawaban:**
```csharp
TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
roomList.Sum(x => x.PricePerNight * reservedDays.Days);
```

**Penjelasan:**
Peserta tidak mempertimbangkan Connected Room dalam kalkulasi harga. Jika kamar memiliki Connected Room, seharusnya harga kedua kamar dijumlahkan. Kunci jawaban menggunakan roomList yang mencakup connected room.

**Pengurangan:** -7 poin

---

**❌ LOGIKA ABSEN - Tidak ada pengecekan Connected Room pada Reservation:**

**Kunci Jawaban (BENAR):**
```csharp
if (room.ConnectedRoomId != null)
{
    Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
    {
        Id = request.RoomId
    });
    roomList.Add(connectedRoom);
}
```

**Penjelasan:**
Peserta tidak menambahkan logika untuk mengecek apakah kamar yang direservasi memiliki Connected Room. Jika ada, connected room juga harus dimasukkan dalam perhitungan harga dan status availability.

**Pengurangan:** -5 poin

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Struktur kode rapi dan mudah dibaca
- Semua entity sudah sesuai dengan ERD
- Validasi dasar sudah lengkap (Max Capacity, Room Status, ID NO duplikat)
- Format Reservation Number sudah benar dengan Master Sequence
- Validasi tanggal Room Service sudah tepat

**Area yang Perlu Diperbaiki:**
1. **Connected Room Logic**: Implementasi validasi dan relasi Connected Room belum menggunakan navigasi property Parent-Child yang seharusnya ada di entity Room
2. **Kalkulasi Harga Reservation**: Tidak memperhitungkan harga Connected Room jika ada
3. **Reservation Connected Room**: Tidak ada logika untuk menambahkan Connected Room ke dalam list room yang direservasi

**Toleransi:**
- Perbedaan penamaan variabel tidak mengurangi nilai
- Perbedaan CHECK_OUT_DT pada entity Reservation (AllowNull vs Required) tidak dipermasalahkan sesuai instruksi
