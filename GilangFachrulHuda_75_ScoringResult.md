### **LAPORAN PENILAIAN: GILANG FACHRUL HUDA**
### **NILAI AKHIR: 75/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 14/15 | 15% | Entity sudah sesuai ERD, migrasi berhasil, relasi sudah benar |
| Task 2 (API Room) | 18/20 | 20% | CRUD lengkap, validasi kapasitas dan status ada, kurang validasi room number duplikat |
| Task 3 (API Guest) | 20/20 | 20% | CRUD lengkap, semua validasi sudah sesuai requirement |
| Task 4 (Reservation) | 23/45 | 45% | Format reservation no benar, validasi ada, namun kalkulasi harga kamar tidak termasuk dalam total price dan tidak menangani connected room |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (14/15)**

✓ **Yang Sudah Benar:**
- Semua tabel dari ERD sudah diimplementasikan dengan benar
- Field dan tipe data sudah sesuai dengan ERD
- Relasi Foreign Key sudah benar (Guest-Reservation, Room-Reservation, Reservation-RoomService, Reservation-Payment)
- Migrasi database berhasil dilakukan
- Relasi Room Type ke Room sudah benar
- Relasi Connected Room sudah ada

❌ **Yang Kurang:**

**1. Entity Room - Relasi Connected Room Kurang Lengkap**

**Kunci Jawaban (BENAR):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
[InverseProperty(nameof(ChildRoom))]
public virtual Room ParentRoom { get; set; }

[InverseProperty(nameof(ParentRoom))]
public virtual ICollection<Room> ChildRoom { get; set; }
```

**Peserta (SEDERHANA):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
public virtual Room ConnectedRoom { get; set; }
```

**Penjelasan:** Kunci jawaban menggunakan pola Parent-Child yang lebih eksplisit untuk relasi bidirectional, memudahkan query untuk mendapatkan semua kamar yang terkoneksi. Implementasi peserta lebih sederhana namun tetap fungsional, hanya kurang optimal untuk query bidirectional.

---

**TASK 2: API Room (18/20)**

✓ **Yang Sudah Benar:**
- CRUD (Add, Edit, Delete) sudah lengkap
- Validasi Max Capacity <= 4 orang sudah ada
- Validasi Room Status (AV/NA) sudah ada
- Validasi Room Type exists sudah ada
- Validasi Connected Room exists sudah ada
- Validasi tidak bisa delete room yang memiliki reservasi sudah ada

❌ **Yang Salah/Kurang:**

**1. Tidak Ada Validasi Room Number Duplikat**

**Kunci Jawaban (BENAR):**
```csharp
Room roomNoExist = await context.Room
    .Where(Q => Q.RoomNumber == request.RoomNumber)
    .AsNoTracking()
    .FirstOrDefaultAsync();

if (roomNoExist != null)
{
    throw new AdInsCustomException(ExceptionConstant.DUPL_NO);
}
```

**Peserta (TIDAK ADA):**
Tidak ada validasi untuk Room Number duplikat saat Add Room.

**Penjelasan:** Room Number seharusnya unique, sehingga perlu validasi untuk mencegah duplikasi.

**2. Logika Validasi Connected Room Kurang Optimal**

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
```

**Peserta (KURANG OPTIMAL):**
```csharp
ReqByIdObj reqByIdObj = new ReqByIdObj() { Id = request.ConnectedRoomId.Value };
int connectedCount = await roomTrObService.CountConnectedRooms(reqByIdObj);
if (connectedCount >= CommonConstant.MAX_CONNECTED_ROOMS)
{
    throw new Exception($"Connected room cannot have more than {CommonConstant.MAX_CONNECTED_ROOMS} connections");
}
```

**Penjelasan:** Kunci jawaban memastikan bahwa connected room belum memiliki koneksi ke kamar lain (hanya 2 kamar yang saling terkoneksi). Logika peserta menggunakan counting yang kurang tepat karena bisa menghitung koneksi yang berbeda.

---

**TASK 3: API Guest (20/20)**

✓ **Yang Sudah Benar:**
- CRUD (Add, Edit, Delete) sudah lengkap
- Validasi ID NO tidak boleh duplikat sudah ada di Add
- Validasi ID NO tidak boleh duplikat sudah ada di Edit (dengan pengecualian guest yang sedang diedit)
- Validasi "Guest not found" sudah ada di Edit dan Delete
- Semua logika sudah sesuai dengan requirement

---

**TASK 4: API Reservation (23/45)**

✓ **Yang Sudah Benar:**
- Format Reservation No (RSV + yymmdd + 0001) sudah benar
- Validasi Room Status harus "AV" sudah ada
- Validasi Guest exists sudah ada
- Validasi Room exists sudah ada
- Validasi tanggal service harus di antara Check-in dan Check-out sudah ada
- Support multiple Room Service sudah ada
- Validasi Check-in date tidak boleh >= Check-out date sudah ada
- Validasi Check-in date tidak boleh di masa lalu sudah ada

❌ **Yang Salah/Kurang:**

**1. Kalkulasi Total Price Tidak Termasuk Harga Connected Room**

**Kunci Jawaban (BENAR):**
```csharp
List<Room> roomList = new List<Room>();
roomList.Add(room);

if (room.ConnectedRoomId != null)
{
    Room connectedRoom = await iRoomTrObService.GetRoomByRoomId(new ReqByIdObj
    {
        Id = room.ConnectedRoomId.Value
    });
    roomList.Add(connectedRoom);
}

TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

foreach (RoomServiceObj service in request.ListRoomServices)
{
    sumPrice += service.ServicePrice;
}

newReservation.TotalPrice = sumPrice;
```

**Peserta (KURANG):**
```csharp
decimal roomPrice = reservationTrObService.CalculateRoomPrice(room, request.CheckInDt, request.CheckOutDt);
decimal servicesPrice = reservationTrObService.CalculateServicesPrice(request.RoomServices);
decimal totalPrice = roomPrice + servicesPrice;
```

**Penjelasan:** Peserta hanya menghitung harga 1 kamar saja (parameter `room`), tidak menghitung connected room. Jika kamar memiliki connected room, seharusnya harga kedua kamar dihitung dalam total price.

**2. Tidak Ada Update Status Room Setelah Reservasi**

**Kunci Jawaban (IMPLISIT):**
Meskipun tidak eksplisit di kunci jawaban untuk Add Reservation, namun secara logika bisnis seharusnya status room berubah menjadi "NA" setelah di-booking.

**Peserta (TIDAK ADA):**
Peserta tidak mengubah status room setelah reservasi dibuat.

**Penjelasan:** Berdasarkan requirement "Pastikan kamar yang di pesan status room nya AV", ini adalah validasi sebelum booking. Namun secara logika bisnis yang lengkap, seharusnya status berubah menjadi "NA" setelah di-booking agar kamar tidak bisa di-booking lagi oleh guest lain.

**3. Edit Reservation - Validasi Room Status Kurang Lengkap**

**Kunci Jawaban (BENAR):**
```csharp
if (room.RoomStat != CommonConstant.ROOM_AVAILABLE && room.RoomId != existingReservation.RoomId)
    throw new AdInsCustomException(ExceptionConstant.NOT_AVAILABLE);
```

**Peserta (KURANG):**
```csharp
if (room.RoomStat != CommonConstant.ROOM_STATUS_AVAILABLE)
{
    throw new Exception("Room status must be available");
}
```

**Penjelasan:** Kunci jawaban memiliki validasi tambahan: jika room yang dipilih adalah room yang sama dengan reservasi sebelumnya, maka tidak perlu cek status available (karena room tersebut sedang di-booking oleh reservasi ini). Peserta tidak memiliki logika ini.

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Struktur kode rapi dan terorganisir dengan baik
- Pemisahan concern antara TransactionService dan TransactionObjectService sudah tepat
- Implementasi CRUD Guest sudah sempurna dengan semua validasi yang diperlukan
- Validasi-validasi dasar sudah lengkap (ID NO duplikat, Room Status, Max Capacity, Service Date)
- Format Reservation No sudah sesuai requirement dengan penggunaan Master Sequence
- Penggunaan async/await sudah konsisten
- Error handling sudah ada di setiap method
- Method helper untuk kalkulasi harga sudah dibuat dengan baik (CalculateRoomPrice, CalculateServicesPrice)

**Area yang Perlu Diperbaiki:**
- Tidak ada validasi Room Number duplikat di Add Room
- Logika validasi Connected Room kurang optimal (perlu memastikan hanya 2 kamar yang saling terkoneksi)
- Kalkulasi total price reservation tidak menghitung harga connected room (hanya menghitung 1 kamar)
- Tidak ada logika untuk mengubah status room menjadi "NA" setelah reservasi dibuat
- Validasi edit reservation kurang lengkap (tidak mengecek apakah room yang dipilih adalah room yang sama)

**Toleransi:**
- Perbedaan penamaan variabel tidak dipermasalahkan
- Pendekatan relasi Connected Room yang lebih sederhana masih fungsional meskipun kurang optimal untuk query bidirectional
- Penggunaan Exception biasa vs AdInsCustomException tidak dipermasalahkan
