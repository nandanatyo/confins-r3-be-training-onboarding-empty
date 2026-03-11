### **LAPORAN PENILAIAN: KELVIN_LIHANDY**
### **NILAI AKHIR: 84/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 14/15 | 15% | Entity sudah baik, ada perbedaan minor pada tipe data IS_ACTIVE |
| Task 2 (API Room) | 18/20 | 20% | CRUD lengkap, validasi sudah ada, ada minor issue pada logika connected room |
| Task 3 (API Guest) | 20/20 | 20% | Implementasi sempurna, semua validasi terpenuhi |
| Task 4 (Reservation) | 32/45 | 45% | Format No Reservasi tidak sesuai, kalkulasi harga kamar kurang tepat, validasi service date sudah ada |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (14/15)**

✅ **Yang Sudah Benar:**
- Semua tabel ERD sudah diimplementasikan ke entity
- Relasi antar entity sudah benar (Guest-Reservation, Room-Reservation, Reservation-RoomService, Reservation-Payment, Room-RoomType, Room-Room)
- Migration sudah dilakukan (3 migration files ditemukan)
- Foreign key dan inverse property sudah tepat
- Entity MasterSequence menggunakan SEQ_NO sesuai ERD

❌ **Yang Salah/Kurang:**

1. **Entity RoomType - Tipe Data IS_ACTIVE**
   - **Kunci Jawaban (BENAR):**
   ```csharp
   [Column("IS_ACTIVE")]
   [Required, StringLength(1)]
   public char IsActive { get; set; }
   ```
   - **Peserta (SALAH):**
   ```csharp
   [Column("IS_ACTIVE")]
   [Required]
   public bool IsActive { get; set; }
   ```
   - **Penjelasan:** Sesuai ERD, IS_ACTIVE bertipe CHAR(1), bukan BOOLEAN. Peserta menggunakan bool yang tidak sesuai dengan struktur database yang diminta.

**Pengurangan: -1 poin** (untuk tipe data IS_ACTIVE yang tidak sesuai ERD)

---

**TASK 2: API Room (18/20)**

✅ **Yang Sudah Benar:**
- CRUD Room sudah lengkap (Add, Edit, Delete)
- Validasi Max Capacity <= 4 sudah ada
- Validasi Room Status (AV/NA) sudah ada
- Validasi Connected Room sudah diimplementasikan

❌ **Yang Salah/Kurang:**

1. **Logika Validasi Connected Room - Kurang Lengkap**
   - **Kunci Jawaban (BENAR):**
   ```csharp
   Room parentRoom = await context.Room.Where(Q => Q.ConnectedRoomId == request.ConnectedRoomId).AsNoTracking().FirstOrDefaultAsync();
   if (parentRoom != null)
   {
       throw new AdInsCustomException(ExceptionConstant.EXIST_CONN);
   }
   
   newRoom.ParentRoom = roomExist;
   roomExist.ParentRoom = newRoom;
   ```
   - **Peserta (KURANG LENGKAP):**
   ```csharp
   List<Room> connectedRooms = await iRoomTrObService.GetRoomListByConnectedId(reqConnId);
   if (connectedRooms.Count >= 2)
   {
       throw new AdInsCustomException(ExceptionConstant.LIMIT_REACHED, new[] { "Connected rooms maxed" });
   }
   ```
   - **Penjelasan:** Peserta hanya mengecek jumlah room yang terkoneksi, tetapi tidak melakukan update bidirectional relationship (ParentRoom). Kunci jawaban memastikan kedua room saling terkoneksi dengan mengupdate ParentRoom di kedua arah.

**Pengurangan: -2 poin** (logika connected room kurang lengkap)

---

**TASK 3: API Guest (20/20)**

✅ **Yang Sudah Benar:**
- CRUD Guest lengkap (Add, Edit, Delete)
- Validasi ID NO tidak boleh duplikat sudah ada
- Penjagaan "ID NO is not found" saat Edit & Delete sudah ada
- Semua field sudah dihandle dengan benar

**Tidak ada pengurangan poin**

---

**TASK 4: API Reservation (32/45)**

✅ **Yang Sudah Benar:**
- Validasi status kamar harus "AV" sudah ada
- Reservation mengisi tanggal Check-in
- Dukungan untuk lebih dari 1 Room Service sudah ada
- Validasi tanggal service harus di antara Check-in dan Check-out sudah ada
- Edit Reservation sudah diimplementasikan

❌ **Yang Salah/Kurang:**

1. **Format Reservation No - TIDAK SESUAI (Sequence Tidak Di-increment)**
   - **Kunci Jawaban (BENAR):**
   ```csharp
   if (ms == null)
   {
       nextSequenceNo = 1;
       ms = new MasterSequence()
       {
           SequenceName = prefix,
           SequenceNo = nextSequenceNo,
           MasterSeqCode = prefix
       };
       await context.AddAsync(ms);
   }
   else
   {
       nextSequenceNo = ms.SequenceNo + 1; // INCREMENT SEQUENCE
       ms.SequenceNo = nextSequenceNo;
   }
   ```
   - **Peserta (SALAH):**
   ```csharp
   if (ms == null)
   {
       nextSequenceNo = 1;
       ms = new()
       {
           SequenceName = prefix,
           SeqNo = nextSequenceNo,
           MasterSeqCode = prefix
       };
       await context.AddAsync(ms);
   }
   else
   {
       nextSequenceNo = ms.SeqNo; // TIDAK DI-INCREMENT!
   }
   ```
   - **Penjelasan:** Peserta TIDAK melakukan increment pada sequence number. Setiap kali generate reservation number, akan menggunakan sequence yang sama. Ini akan menyebabkan duplikasi reservation number.

2. **Kalkulasi Total Harga - TIDAK LENGKAP**
   - **Kunci Jawaban (BENAR):**
   ```csharp
   TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
   sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);
   
   foreach (RoomServiceObj service in request.ListRoomServices)
   {
       sumPrice += service.ServicePrice;
   }
   newReservation.TotalPrice = sumPrice;
   ```
   - **Peserta (SALAH):**
   ```csharp
   decimal totalPrice = 0;
   totalPrice += targetRoom.PricePerNight; // HANYA 1 MALAM!
   
   foreach(ReqAddRoomServiceObj service in request.RoomServices)
   {
       totalPrice += service.ServicePrice;
   }
   reservation.TotalPrice = totalPrice;
   ```
   - **Penjelasan:** Peserta hanya menghitung harga kamar untuk 1 malam, tidak mengalikan dengan jumlah hari menginap. Kalkulasi total harga tidak akurat.

3. **Tidak Ada Validasi Check-in Date**
   - **Kunci Jawaban (BENAR):**
   ```csharp
   if (request.CheckInDt.Date > request.CheckOutDt.Date || request.CheckInDt.Date < DateTime.UtcNow.Date)
   {
       string[] err = { "Check In" };
       throw new AdInsCustomException(ExceptionConstant.INVALID_VALUE, err);
   }
   ```
   - **Peserta (TIDAK ADA):** Tidak ada validasi untuk memastikan Check-in date tidak boleh di masa lalu.

4. **Tidak Update Status Room Setelah Reservasi**
   - **Kunci Jawaban (BENAR):** Setelah reservasi dibuat, status room diubah menjadi "NA" (Not Available)
   - **Peserta (TIDAK ADA):** Tidak ada logika untuk mengubah status room setelah reservasi dibuat

**Pengurangan: -13 poin** (sequence tidak di-increment -5, kalkulasi harga tidak lengkap -5, tidak ada validasi check-in date -1, tidak update room status -2)

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Struktur kode rapi dan mudah dibaca
- Implementasi CRUD Guest sangat baik dan lengkap
- Validasi-validasi dasar sudah diimplementasikan dengan baik
- Migration sudah dilakukan dengan benar
- Penggunaan exception handling yang konsisten
- Entity MasterSequence sudah menggunakan SEQ_NO sesuai ERD

**Area yang Perlu Diperbaiki:**
- **CRITICAL:** Sequence number pada Reservation tidak di-increment, akan menyebabkan duplikasi reservation number
- **CRITICAL:** Kalkulasi total harga reservation tidak memperhitungkan jumlah hari menginap
- Perlu menambahkan validasi tanggal check-in tidak boleh di masa lalu
- Perlu menambahkan logika update status room setelah reservasi
- Tipe data IS_ACTIVE pada RoomType sebaiknya mengikuti ERD (CHAR(1))
- Logika connected room perlu diperbaiki untuk bidirectional relationship

**Toleransi:**
- Perbedaan penamaan variabel (Zipcode vs ZipCode, dll) tidak mengurangi nilai
- Semua perbedaan terkait CHECK_OUT_DT diabaikan sesuai instruksi
- Perbedaan IDNO pada Guest diabaikan sesuai instruksi
