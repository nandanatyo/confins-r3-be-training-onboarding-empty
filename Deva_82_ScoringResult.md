### **LAPORAN PENILAIAN: DEVA**
### **NILAI AKHIR: 82/100**

---

#### **A. Skor Per Task**
| Task | Skor | Bobot | Keterangan |
| :--- | :--- | :--- | :--- |
| Task 1 (Entity & Migration) | 13/15 | 15% | Entity sudah baik, ada kesalahan minor pada Payment entity |
| Task 2 (API Room) | 20/20 | 20% | Semua validasi dan logika CRUD sudah benar |
| Task 3 (API Guest) | 20/20 | 20% | Semua validasi dan logika CRUD sudah benar |
| Task 4 (Reservation) | 29/45 | 45% | Logika dasar sudah ada, namun ada beberapa kekurangan penting |

---

#### **B. Detail Evaluasi Per Task**

**TASK 1: Entity & Migration (13/15)**

✓ Struktur entity sudah sesuai ERD
✓ Relasi antar entity sudah benar
✓ Migrasi database sudah dilakukan (4 migration files)
✓ Field dan tipe data sudah sesuai

**Kesalahan pada Payment Entity:**

**Kunci Jawaban (BENAR):**
```csharp
[Key]
[Column("PAYMENT_ID")]
public long PaymentId { get; set; }

[Column("PAYMENT_METHOD")]
[Required, StringLength(10)]
public string PaymentMethod { get; set; }
```

**Peserta (SALAH):**
```csharp
[Key]
[Column("PAYMENT_ID")]
public long ServiceId { get; set; }  // ❌ Nama property salah, seharusnya PaymentId

[Column("SERVICE_DESCR")]  // ❌ Field ini tidak ada di ERD Payment
[Required]
[StringLength(200)]
public string ServiceDescr { get; set; }
```

**Penjelasan:** Property key Payment seharusnya bernama PaymentId bukan ServiceId. Field SERVICE_DESCR tidak ada dalam tabel PAYMENT sesuai ERD. Yang seharusnya ada adalah PAYMENT_METHOD.

**Pengurangan:** -2 poin

---

**TASK 2: API Room (20/20)**

✓ CRUD Room sudah lengkap (Add, Update, Delete)
✓ Validasi Max Capacity <= 4 sudah ada
✓ Validasi Connected Room <= 2 kamar sudah ada
✓ Validasi Room Status (AV/NA) sudah ada
✓ Logika connected room bidirectional sudah benar

Semua poin kritis sudah diimplementasikan dengan baik.

---

**TASK 3: API Guest (20/20)**

✓ CRUD Guest sudah lengkap (Add, Update, Delete)
✓ Validasi duplikasi ID NO sudah ada
✓ Validasi "ID NO not found" saat Edit & Delete sudah ada

Semua poin kritis sudah diimplementasikan dengan baik.

---

**TASK 4: API Reservation (29/45)**

✓ Validasi status kamar AV sudah ada
✓ Format Reservation No (RSV + yymmdd + sequence) sudah benar
✓ Pengisian Check-in & Check-out sudah ada
✓ Support multiple Room Service sudah ada
✓ Validasi tanggal service antara Check-in dan Check-out sudah ada
✓ Kalkulasi Total Price sudah ada

**Kekurangan Logika:**

**1. Kalkulasi Total Price Tidak Lengkap (-8 poin)**

**Kunci Jawaban (BENAR):**
```csharp
TimeSpan reservedDays = request.CheckOutDt - request.CheckInDt;
sumPrice = roomList.Sum(x => x.PricePerNight * reservedDays.Days);

foreach (RoomServiceObj service in request.ListRoomServices)
{
    sumPrice += service.ServicePrice;
    // ...
}
newReservation.TotalPrice = sumPrice;
```

**Peserta (KURANG LENGKAP):**
```csharp
int totalNights = (request.CheckOutDt.Date - request.CheckInDt.Date).Days;
decimal totalServicePrice = 0;

foreach (var roomService in request.AddRoomServices)
{
    totalServicePrice += roomService.ServicePrice;
    // ...
}

decimal totalPrice = totalServicePrice + (currentRoom.PricePerNight * totalNights);
```

**Penjelasan:** Peserta hanya menghitung harga 1 kamar saja. Tidak memperhitungkan jika ada connected room yang juga harus dihitung harganya. Seharusnya total harga = (harga semua kamar yang terkoneksi × jumlah malam) + total harga service.

**2. Tidak Ada Validasi Booking Overlap pada Edit Reservation (-8 poin)**

**Peserta:** Pada method UpdReservation tidak ada validasi untuk mengecek apakah kamar yang baru dipilih sudah dibooking di tanggal yang sama oleh reservasi lain.

**Kunci Jawaban:** Memiliki validasi untuk memastikan kamar tidak bentrok dengan reservasi lain (kecuali reservasi yang sedang diedit).

---

#### **C. Catatan Pemeriksa**

**Kelebihan:**
- Struktur kode rapi dan mudah dibaca
- Implementasi connected room bidirectional sudah sangat baik
- Validasi-validasi dasar sudah lengkap
- Error handling sudah ada dengan try-catch
- Logika CRUD Room dan Guest sudah sempurna

**Area yang Perlu Diperbaiki:**
- Payment entity memiliki kesalahan struktur field yang tidak sesuai ERD
- Kalkulasi total price reservation belum memperhitungkan connected room
- Validasi booking overlap pada edit reservation belum ada

**Toleransi:**
- Perbedaan penamaan variabel tidak mengurangi nilai
- Penggabungan method Add/Edit dalam satu service diperbolehkan
