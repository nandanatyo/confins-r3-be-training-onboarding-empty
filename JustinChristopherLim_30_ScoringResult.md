# LAPORAN PENILAIAN: JustinChristopherLim
# NILAI AKHIR: 30/100

---

## A. Skor Per Task
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 14/15 | 15% | Entity sudah sesuai ERD dengan beberapa perbedaan minor, migrasi berhasil |
| Task 2 (API Room) | 16/20 | 20% | API Room sudah ada dengan validasi dasar, namun ada beberapa logika yang kurang tepat |
| Task 3 (API Guest) | 0/20 | 20% | API Guest tidak ditemukan sama sekali |
| Task 4 (Reservation) | 0/45 | 45% | API Reservation tidak ditemukan sama sekali |

---

## B. Detail Evaluasi Per Task

### **Task 1: Entity & Migration (14/15)**

**✓ Yang Sudah Benar:**
- Semua entity sudah dibuat (Room, RoomType, Guest, Reservation, RoomService, Payment, MasterSequence, RefZipcode)
- Relasi antar entity sudah diimplementasikan dengan benar
- Foreign key sudah diterapkan dengan tepat
- Migrasi sudah dilakukan (terdapat 7 file migrasi)
- TemplateContext sudah dikonfigurasi dengan benar
- Entity RoomType field ROOM_TYPE_CODE sudah sesuai ERD (VARCHAR(13))
- Entity RoomType field IS_ACTIVE sudah ada (meskipun tipe data berbeda)
- Entity Guest field IS_VIP sudah Boolean sesuai ERD
- Entity MasterSequence field MASTER_SEQ_CODE sudah VARCHAR(12) sesuai ERD
- Entity MasterSequence field SEQ_NO sudah INT sesuai ERD
- Entity Reservation tidak memiliki CHECK_OUT_DT di ERD (sesuai instruksi tidak dipermasalahkan)

**✗ Yang Salah/Kurang:**

1. **Entity RoomType - Tipe Data IS_ACTIVE**

**ERD (BENAR):**
```sql
IS_ACTIVE CHAR(1) NOT NULL
```

**Peserta (SALAH):**
```csharp
[Column("IS_ACTIVE")]
[Required]
public Boolean IsActive { get; set; }
```
**Penjelasan:** Sesuai ERD, IS_ACTIVE seharusnya CHAR(1), bukan Boolean. Meskipun secara fungsional Boolean bisa digunakan, namun tidak sesuai dengan struktur ERD yang diminta.

**Pengurangan Poin:** -1 poin (tipe data IS_ACTIVE tidak sesuai ERD)

---

### **Task 2: API Room (16/20)**

**✓ Yang Sudah Benar:**
- Controller RoomController sudah dibuat
- Method AddEditRoom menggabungkan logika Add dan Edit (diperbolehkan sesuai custom rules)
- Method DeleteRoom sudah ada
- Validasi Max Capacity <= 4 sudah ada
- Validasi Room Status "AV" atau "NA" sudah ada

**✗ Yang Salah/Kurang:**

1. **Validasi Connected Room Tidak Tepat**

**Logika yang Benar:**
Validasi harus memastikan tidak ada lebih dari 2 kamar yang saling terkoneksi. Artinya, jika Room A connect ke Room B, maka tidak boleh ada Room C yang juga connect ke Room B.

**Peserta (SALAH):**
```csharp
int connectedRoomCount = context.Room
    .Where(x => x.ConnectedRoomId == request.ConnectedRoom && x.RoomNumber != request.RoomNumber)
    .Count();

if (connectedRoomCount >= 2)
    throw new Exception("A room cannot be connected to more than 2 rooms");
```
**Penjelasan:** Logika ini menghitung berapa kamar yang connect ke ConnectedRoom yang sama. Namun validasinya kurang tepat karena:
- Seharusnya check apakah sudah ada kamar lain yang connect ke room tersebut (maksimal 1 kamar lain)
- Tidak memvalidasi apakah ConnectedRoom exist
- Tidak membuat relasi dua arah

2. **Validasi Duplicate Room Number Tidak Ada pada Add**

Tidak ada validasi untuk memastikan RoomNumber tidak duplikat saat Add. Ini penting untuk mencegah data duplikat.

3. **Logika Connected Room Tidak Lengkap**

**Peserta (SALAH):**
```csharp
ConnectedRoomId = request.ConnectedRoom
```
**Penjelasan:** Peserta hanya mengisi ConnectedRoomId tanpa:
- Validasi apakah room yang akan diconnect exist
- Validasi apakah room tersebut sudah connected ke room lain
- Membuat relasi dua arah (jika Room A connect ke Room B, maka Room B juga harus connect ke Room A)

**Pengurangan Poin:** -4 poin (validasi connected room tidak tepat, tidak ada validasi duplicate room number, logika connected room tidak lengkap)

---

### **Task 3: API Guest (0/20)**

**✗ Logika Absen:**

Tidak ditemukan file berikut di folder peserta:
- `GuestController.cs`
- `GuestTrService.cs`
- `IGuestTrService.cs`
- `GuestTrObService.cs`
- `IGuestTrObService.cs`
- DTO Request/Response untuk Guest

**Yang Seharusnya Diimplementasikan:**

1. **API Add Guest dengan validasi ID NO tidak duplikat**
- Validasi ID_NO tidak boleh duplikat di database
- Throw exception jika ID_NO sudah ada

2. **API Edit Guest dengan validasi ID NO not found**
- Validasi ID_NO harus exist di database sebelum edit
- Throw exception "ID NO is not found" jika tidak ditemukan

3. **API Delete Guest dengan validasi ID NO not found**
- Validasi ID_NO harus exist di database sebelum delete
- Throw exception "ID NO is not found" jika tidak ditemukan

**Pengurangan Poin:** -20 poin (seluruh Task 3 tidak dikerjakan)

---

### **Task 4: API Reservation (0/45)**

**✗ Logika Absen:**

Tidak ditemukan file berikut di folder peserta:
- `ReservationController.cs`
- `ReservationTrService.cs`
- `IReservationTrService.cs`
- `ReservationTrObService.cs`
- `IReservationTrObService.cs`
- DTO Request/Response untuk Reservation

**Yang Seharusnya Diimplementasikan:**

1. **Validasi Status Room AV**
- Pastikan kamar yang dipesan memiliki status "AV" (Available)
- Throw exception jika room tidak available

2. **Generate Reservation No dengan Master Sequence**
- Format: RSV + yymmdd + 0001
- Menggunakan tabel MASTER_SEQUENCE untuk generate nomor urut
- Contoh: RSV2501030001 (untuk tanggal 3 Januari 2025, nomor urut 1)

3. **Pengisian Tanggal Check-in & Check-out dengan validasi**
- Check-in date tidak boleh lebih besar dari Check-out date
- Check-in date tidak boleh kurang dari hari ini
- Validasi format tanggal

4. **Support Multiple Room Service**
- Reservation bisa memiliki lebih dari 1 room service
- Setiap service memiliki deskripsi, harga, dan tanggal

5. **Kalkulasi Total Harga (Kamar + Service)**
- Total harga = (Harga kamar per malam × jumlah hari menginap) + Total harga semua room service
- Jumlah hari = Check-out date - Check-in date

6. **Validasi Tanggal Service antara Check-in dan Check-out**
- Tanggal service harus berada di antara Check-in date dan Check-out date
- Throw exception jika tanggal service di luar range

7. **API Edit Reservation**
- Edit data reservation yang sudah ada
- Validasi sama seperti Add

**Pengurangan Poin:** -45 poin (seluruh Task 4 tidak dikerjakan)

---

## C. Catatan Pemeriksa

**Kelebihan:**
- Entity dan relasi database sudah diimplementasikan dengan baik dan hampir sepenuhnya sesuai dengan ERD
- Migrasi database berhasil dilakukan dengan 7 file migrasi
- Struktur project sudah mengikuti pattern yang benar (Controller, Service, Interface, DTO)
- API Room sudah ada dengan beberapa validasi dasar
- Field ROOM_TYPE_CODE sudah ada di entity RoomType sesuai ERD

**Kekurangan Utama:**
- Hanya mengerjakan Task 1 dan Task 2 (sebagian), total hanya 35% dari keseluruhan soal
- Task 3 (API Guest) dan Task 4 (API Reservation) tidak dikerjakan sama sekali, padahal ini adalah bagian terbesar dari bobot penilaian (65%)
- Validasi pada API Room masih kurang lengkap, terutama untuk connected room logic
- Tidak ada implementasi untuk Master Sequence yang seharusnya digunakan untuk generate Reservation No
- Tipe data IS_ACTIVE di RoomType menggunakan Boolean, seharusnya CHAR(1) sesuai ERD

**Rekomendasi:**
Peserta perlu melengkapi Task 3 dan Task 4 yang merupakan bagian terbesar dari soal (65% dari total nilai). Fokus pada:
1. Implementasi CRUD lengkap untuk Guest dengan validasi ID_NO
2. Implementasi Add/Edit Reservation dengan semua validasi yang diminta
3. Implementasi Master Sequence untuk generate Reservation No
4. Perbaiki logika connected room di API Room

---

**Tanggal Penilaian:** 2025
**Penilai:** AI Scoring System
