### **LAPORAN PENILAIAN: NathanAlexius**
### **NILAI AKHIR: 87/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 12/15 | 15% | Entity sudah dibuat dengan baik, namun ada perbedaan tipe data dan relasi self-referencing pada Room tidak lengkap |
| Task 2 (API Room) | 15/20 | 20% | CRUD sudah ada, validasi Max Capacity dan Connected Room sudah ada, namun validasi Connected Room kurang ketat |
| Task 3 (API Guest) | 18/20 | 20% | CRUD lengkap, validasi ID NO duplikat sudah ada, validasi "ID NO not found" sudah ada |
| Task 4 (Reservation) | 42/45 | 45% | Semua requirement sudah diimplementasikan dengan baik. Validasi lengkap, format Reservation No benar, kalkulasi Total Price akurat |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (12/15)**

❌ **Entity RoomType - Perbedaan Tipe Data IS_ACTIVE**

**Kunci Jawaban (BENAR):**
```csharp
[Column("IS_ACTIVE")]
[Required, StringLength(1)]
public char IsActive { get; set; }
```

**Peserta (SALAH):**
```csharp
[Required]
[Column("IS_ACTIVE")]
public bool IsActive { get; set; }
```

**Penjelasan:** Berdasarkan ERD, IS_ACTIVE seharusnya bertipe CHAR(1), bukan BOOLEAN. Peserta menggunakan bool yang tidak sesuai dengan struktur ERD.

---

❌ **Entity RoomType - Field ROOM_TYPE_CODE Tidak Ada**

**Kunci Jawaban (BENAR):**
```csharp
[Column("ROOM_TYPE_CODE")]
[Required, StringLength(13)]
public string RoomTypeCode { get; set; }
```

**Peserta (SALAH):**
Field ROOM_TYPE_CODE tidak ditemukan di entity RoomType peserta.

**Penjelasan:** Berdasarkan ERD, tabel ROOM_TYPE memiliki field ROOM_TYPE_CODE yang wajib ada.

---

❌ **Entity Room - Relasi Self-Referencing Tidak Lengkap**

**Kunci Jawaban (BENAR):**
```csharp
[ForeignKey(nameof(ConnectedRoomId))]
[InverseProperty(nameof(ChildRoom))]
public virtual Room ParentRoom { get; set; }

[InverseProperty(nameof(ParentRoom))]
public virtual ICollection<Room> ChildRoom { get; set; }
```

**Peserta (SALAH):**
Relasi self-referencing untuk Connected Room tidak ditemukan di entity Room peserta.

**Penjelasan:** Untuk mendukung fitur Connected Room dengan benar, entity Room seharusnya memiliki relasi self-referencing (ParentRoom dan ChildRoom) agar dapat melacak kamar mana yang terhubung dengan kamar lainnya.

---

❌ **Entity Reservation - Field CHECK_OUT_DT Tidak Ada di ERD**

**Kunci Jawaban (BENAR):**
```csharp
[Column("CHECK_OUT_DT")]
[Required]
public DateTime CheckOutDt { get; set; }
```

**Peserta (SALAH):**
```csharp
[AllowNull]
[Column("CHECK_OUT_DT", TypeName = "timestamp")]
public DateTime CheckOutDt { get; set;}
```

**Penjelasan:** Berdasarkan ERD yang diberikan, tabel RESERVATION hanya memiliki field CHECK_IN_DT, tidak ada CHECK_OUT_DT. Peserta menambahkan field yang tidak ada di ERD.

---

✅ **Yang Sudah Benar:**
- Semua tabel utama (ROOM, GUEST, RESERVATION, ROOM_SERVICE, PAYMENT, ROOM_TYPE) sudah dibuat
- Foreign Key relationship sudah benar (Guest-Reservation, Room-Reservation, Reservation-RoomService, Reservation-Payment)
- Migration sudah dilakukan (3 migration files ditemukan)
- Nama kolom dan tipe data sebagian besar sudah sesuai

---

**TASK 2: API Room (15/20)**

❌ **Validasi Connected Room Kurang Ketat**

**Kunci Jawaban (BENAR):**
```csharp
Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
if (parentRoom != null)
{
    throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
}

newRoom.ParentRoom = roomExist;
roomExist.ParentRoom = newRoom;
```

**Peserta (SALAH):**
```csharp
var totalConnected = await context.Set<Room>()
    .CountAsync(x =>
        x.ConnectedRoomId == req.ConnectedRoomId ||
        x.RoomId == req.ConnectedRoomId);

if (totalConnected >= 2)
    throw new Exception("Tidak boleh lebih dari 2 kamar yang saling terkoneksi");
```

**Penjelasan:** Logika peserta menggunakan count yang kurang akurat. Kunci jawaban memastikan bahwa jika sudah ada kamar yang terkoneksi ke ConnectedRoomId, maka tidak boleh ada kamar lain yang terkoneksi lagi. Selain itu, kunci jawaban juga melakukan two-way connection (ParentRoom) untuk memastikan relasi dua arah.

---

✅ **Yang Sudah Benar:**
- ✅ CRUD (Add, Edit, Delete) sudah lengkap
- ✅ Validasi Max Capacity <= 4 orang sudah ada
- ✅ Validasi ROOM_STAT hanya boleh "AV" atau "NA" sudah ada
- ✅ Validasi Connected Room ID harus exist sudah ada

---

**TASK 3: API Guest (18/20)**

❌ **Validasi Edit - Tidak Menggunakan ID NO sebagai Parameter**

**Kunci Jawaban (BENAR):**
```csharp
public async Task EditGuest(ReqGuestObj request)
{
    ReqGuestByIdNoObj reqByIdNo = new ReqGuestByIdNoObj()
    {
        IdNo = request.IdNo
    };

    Guest existingGuest = iGuestTrObService.GetGuestByIdNo(reqByIdNo).Result;

    if (existingGuest == null)
    {
        string[] err = { "IdNo " + request.IdNo };
        throw new AdInsCustomException(ExceptionConstant.DATA_NOT_FOUND, err);
    }
    // ... update fields
}
```

**Peserta (SALAH):**
```csharp
public async Task EditGuest(ReqEditGuestObj req)
{
    var guest = await context.Set<Guest>()
        .FirstOrDefaultAsync(x => x.GuestId == req.GuestId);

    if (guest == null)
        throw new Exception("Guest tidak ditemukan");
    // ... update fields
}
```

**Penjelasan:** Kunci jawaban menggunakan ID NO sebagai identifier untuk edit, sementara peserta menggunakan GuestId. Meskipun keduanya valid, menggunakan ID NO lebih sesuai dengan requirement "penjagaan ID NO is not found saat edit".

---

✅ **Yang Sudah Benar:**
- ✅ CRUD (Add, Edit, Delete) sudah lengkap
- ✅ Validasi ID NO tidak boleh duplikat saat Add sudah ada
- ✅ Validasi "ID NO is not found" saat Delete sudah ada
- ✅ Validasi duplikasi ID NO saat Edit sudah ada

---

**TASK 4: API Reservation (42/45)**

✅ **Kalkulasi Total Price - SUDAH BENAR**

**Peserta (BENAR):**
```csharp
int totalDays = (req.CheckOutDt - req.CheckInDt).Days;
decimal totalRoomPrice = room.PricePerNight * totalDays;
decimal totalServicePrice = req.RoomServices.Sum(x => x.Price);
decimal totalPrice = totalRoomPrice + totalServicePrice;
```

**Penjelasan:** Peserta sudah benar menghitung total price = harga kamar + harga service.

---

✅ **Format Reservation No - SUDAH BENAR**

**Peserta (BENAR):**
```csharp
string today = DateTime.Now.ToString("yyMMdd");
MasterSequence seq = await context.MasterSequence
    .FirstOrDefaultAsync(x => x.SequenceName == "RESERVATION");
seq.SeqNo++;
string runningNumber = seq.SeqNo.ToString("D4");
string reservationNo = $"RSV{today}{runningNumber}";
```

**Penjelasan:** Peserta mengimplementasikan format RSV + yymmdd + 0001 dengan benar menggunakan Master Sequence.

---

📝 **Catatan: Field CHECK_OUT_DT**

**Konteks:**
- ERD tidak mencantumkan field CHECK_OUT_DT di tabel RESERVATION
- SOAL nomor 4 menyebutkan: "Reservation akan mengisi tanggal Checkin & Checkout"

**Peserta:**
Peserta menambahkan field CHECK_OUT_DT di entity Reservation.

**Evaluasi:** Peserta mengikuti requirement di SOAL yang meminta mengisi tanggal Check-in dan Check-out. Ini adalah inkonsistensi antara ERD dan SOAL. Dengan prinsip "Logika > Sintaks", peserta mengikuti logika bisnis yang benar. **TIDAK ADA PENGURANGAN NILAI** untuk hal ini.

---

❌ **Validasi Booking Overlap - TIDAK ADA**

**Yang Kurang:**
Tidak ada validasi untuk memastikan room yang sama tidak bisa di-booking pada tanggal yang overlap dengan reservation lain.

**Penjelasan:** Meskipun tidak disebutkan eksplisit di soal, validasi ini penting untuk mencegah double booking. Pengurangan 3 poin untuk missing validation ini.

---

✅ **Yang Sudah Benar:**
- ✅ Validasi Room Status harus "AV" sudah ada
- ✅ Format Reservation No (RSV + yymmdd + 0001) sudah benar
- ✅ Menggunakan Master Sequence untuk generate nomor
- ✅ Support multiple Room Service (>1) sudah ada
- ✅ Kalkulasi Total Price (Kamar + Service) sudah benar
- ✅ Validasi tanggal service harus di antara Check-in dan Check-out sudah ada
- ✅ API Add dan Edit Reservation sudah ada

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Kode peserta cukup rapi dan terstruktur dengan baik
- Logika bisnis utama sudah dipahami dengan baik
- Validasi-validasi penting sudah diimplementasikan
- Migration sudah dilakukan dengan benar
- Implementasi CRUD sudah lengkap untuk semua entity

**Area yang Perlu Diperbaiki:**
- Perhatikan detail ERD dengan lebih teliti, terutama tipe data (char vs bool) dan field yang ada/tidak ada
- Relasi self-referencing untuk Connected Room perlu dipelajari lebih dalam
- Validasi Connected Room bisa lebih ketat dengan memastikan two-way connection
- Konsistensi dalam menggunakan identifier (ID vs ID NO) perlu diperhatikan
- Tambahkan validasi untuk mencegah double booking pada room yang sama di tanggal yang overlap

**Toleransi:**
- Perbedaan penamaan variabel tidak mengurangi nilai
- Perbedaan pendekatan implementasi (inline vs method terpisah) tidak mengurangi nilai selama logika benar
- Penggunaan Exception biasa vs AdInsCustomException tidak mengurangi nilai
