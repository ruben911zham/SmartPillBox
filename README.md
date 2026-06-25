# 💊 SmartPillBox

**Aplikasi pendamping kotak obat pintar (smart pill dispenser) berbasis .NET MAUI** yang membantu memantau kepatuhan minum obat pasien, dilengkapi verifikasi wajah, logika fuzzy, neural network, dan asisten AI (Gemini).

> Proyek ini adalah aplikasi mobile/desktop yang menjadi "otak" dan dashboard dari perangkat IoT SmartPillBox. Perangkat keras (ESP32 + load cell + reed switch) masih dalam pengembangan, sehingga data sensor saat ini disimulasikan (mock) secara deterministik.

---

## ✨ Fitur Utama

- **Dua peran pengguna** — Administrator (pengasuh/tenaga medis) dan Pasien, dengan dashboard berbeda untuk masing-masing.
- **Autentikasi + Verifikasi Wajah** — login dengan nama/password, ditambah pencocokan wajah berbasis kamera live.
- **Manajemen Jadwal & Obat** — pendaftaran obat dengan klasifikasi kepentingan VEN (Vital / Esensial / Non-Esensial) ala WHO, beserta konteks risiko klinis per obat.
- **Fuzzy Logic (Mamdani)** — menghitung tingkat urgensi alarm (0–100) berdasarkan keterlambatan, frekuensi telat 7 hari, dan kepentingan obat.
- **Neural Network** — feed-forward + backpropagation untuk memprediksi skor risiko pasien melewatkan dosis.
- **Asisten AI (Google Gemini)** — menghasilkan insight kepatuhan untuk pasien dan peringatan kontekstual untuk admin.
- **Riwayat & Visualisasi** — log dosis, kalender, dan grafik kepatuhan.
- **Penyimpanan lokal SQLite** — pengguna, obat, log dosis, dan katalog obat tersimpan offline di perangkat.

---

## 🏗️ Arsitektur & Teknologi

| Komponen | Teknologi |
|---|---|
| Framework UI | .NET MAUI (net8.0-android, net8.0-windows) |
| Bahasa | C# |
| Database lokal | SQLite (`sqlite-net-pcl`, `SQLitePCLRaw.bundle_green`) |
| Kamera live | `CommunityToolkit.Maui` + `CommunityToolkit.Maui.Camera` |
| Pengolahan citra | `SkiaSharp` (grayscale + korelasi Pearson) |
| AI eksternal | Google Gemini API (`gemini-2.0-flash`) |
| Kecerdasan lokal | Fuzzy Logic (Mamdani) & Neural Network (buatan sendiri) |

### Alur Navigasi

```
LoginPage  ──►  (pilih peran: Administrator / Pasien)
   │
   ├─►  RegisterPage        (daftar akun baru + foto wajah)
   ├─►  VerificationPage    (verifikasi wajah via kamera)
   │
   ├─►  AdminDashboardPage   (kelola pasien, obat, jadwal, alert)
   └─►  PatientDashboardPage (jadwal hari ini, riwayat, insight AI)
```

---

## 📂 Struktur Proyek

```
SmartPillBox/
├─ Models/                 # Model data
│  ├─ User.cs              # Akun pengguna (nama, password, peran, foto wajah)
│  ├─ Medication.cs        # Obat + klasifikasi VEN + DoseLog
│  ├─ DoseSchedule.cs      # Jadwal minum obat harian
│  └─ DoseLog.cs           # Status dosis (TepatWaktu, Terlambat, Terlewat, Anomali)
├─ Services/               # Logika bisnis & kecerdasan
│  ├─ DatabaseService.cs   # Akses SQLite (Users, Medications, Logs, DrugCatalog)
│  ├─ UserService.cs       # Registrasi & login
│  ├─ MedicationService.cs # CRUD obat & log dosis
│  ├─ PillBoxService.cs    # Status perangkat (mock ESP32) + jadwal
│  ├─ MockDataService.cs   # Simulasi riwayat 7 hari sebelum hardware siap
│  ├─ DrugCatalog.cs       # Katalog obat + risiko klinis (VEN)
│  ├─ FuzzyAlarmService.cs # Fuzzy Mamdani → skor urgensi alarm
│  ├─ NeuralNetworkService.cs # NN feed-forward → skor risiko pasien
│  ├─ FaceMatcher.cs       # Pencocokan wajah grayscale (korelasi Pearson)
│  └─ GeminiService.cs     # Integrasi Google Gemini (insight & alert)
├─ Pages/                  # Halaman aplikasi
│  ├─ LoginPage / RegisterPage / VerificationPage
│  ├─ AdminDashboardPage / PatientDashboardPage / DashboardPage
├─ Controls/               # Komponen UI (dashboard, kalender, charts)
├─ Platforms/              # Kode spesifik Android, iOS, Windows, dll.
├─ Resources/              # Ikon, font, gambar, style
└─ MauiProgram.cs          # Bootstrap aplikasi & registrasi service
```

---

## 🧠 Detail Kecerdasan

### 1. Fuzzy Logic — `FuzzyAlarmService`
Menghitung **urgensi alarm (0–100)** dengan inferensi Mamdani:
- **Input:** keterlambatan (menit), jumlah telat dalam 7 hari, kepentingan obat (VEN).
- **Proses:** fuzzifikasi → 12 aturan IF–THEN (AND = min) → agregasi (max) → defuzzifikasi (centroid).
- **Output:** skor + band (Rendah / Sedang / Tinggi / Sangat Tinggi).

### 2. Neural Network — `NeuralNetworkService`
Memprediksi **skor risiko pasien melewatkan dosis**:
- **Arsitektur:** 3 input → 5 hidden (sigmoid) → 1 output (sigmoid).
- **Input:** compliance rate, rata-rata keterlambatan ternormalisasi, importance score.
- **Training:** 23 sampel sintetik, 10.000 epoch, learning rate 0.15 (dilatih sekali saat startup).

> Fuzzy menilai **urgensi real-time**, NN menilai **risiko pola historis** — keduanya saling melengkapi di dashboard.

### 3. Pencocokan Wajah — `FaceMatcher`
Analisis citra klasik (bukan deep learning): grayscale → ambil bagian tengah → korelasi Pearson (tahan perubahan cahaya). Ambang kemiripan `MatchThreshold = 0.55` (dapat dikalibrasi).

### 4. Asisten AI — `GeminiService`
Memanggil Google Gemini untuk insight kepatuhan pasien dan peringatan admin, dengan konteks klinis obat.

---

## 🚀 Cara Menjalankan

### Prasyarat
- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Workload MAUI: `dotnet workload install maui`
- Visual Studio 2022 (17.8+) dengan workload **.NET Multi-platform App UI**, atau VS Code + ekstensi .NET MAUI
- Emulator/perangkat Android (API 21+) atau Windows 10 (10.0.17763.0+)

### Langkah
```bash
# 1. Clone / ekstrak proyek
cd SmartPillBox

# 2. Restore dependency
dotnet restore

# 3a. Jalankan di Android
dotnet build -t:Run -f net8.0-android

# 3b. Atau jalankan di Windows
dotnet build -t:Run -f net8.0-windows10.0.19041.0
```
Atau buka `SmartPillBox.sln` di Visual Studio, pilih target (Android/Windows), lalu tekan **F5**.

---

## ⚙️ Konfigurasi

### Google Gemini API Key
Fitur insight AI memerlukan API key. Buka `Services/GeminiService.cs` dan ganti nilai `ApiKey`:
```csharp
private const string ApiKey = "GANTI_DENGAN_API_KEY_ANDA";
```
Dapatkan key gratis di [Google AI Studio](https://aistudio.google.com) → **Get API Key**.

> ⚠️ **Keamanan:** jangan commit API key asli ke repository publik. Pindahkan ke konfigurasi/secret saat produksi, dan rotasi key yang sudah pernah terekspos.

### Kalibrasi Verifikasi Wajah
Di `Services/FaceMatcher.cs`, sesuaikan:
- `MatchThreshold` (default `0.55`) — lebih tinggi = lebih ketat.
- `CenterCrop` (default `0.70`) — porsi tengah gambar yang dianalisis.

### Migrasi Database
Jika menambah kolom baru (mis. `RisikoKlinis`) pada instalasi lama, hapus file `.db3` agar `SeedDrugCatalogIfEmpty` membuat ulang skema, atau tambahkan migrasi manual.

---

## 🔌 Status Hardware (IoT)

Perangkat fisik (ESP32 + load cell + reed switch + RTC DS3231) **belum dibangun**. Saat ini:
- `PillBoxService` menyediakan status perangkat **mock** (online, baterai, kotak terbuka, sisa berat).
- `MockDataService` membuat riwayat 7 hari simulasi yang deterministik per pasien.
- Jendela toleransi "tepat waktu" = **30 menit** (`DoseLog.OnTimeWindowMinutes`), disamakan dengan rencana firmware ESP32.

Untuk integrasi hardware nyata, ganti sumber data mock pada `PillBoxService` dengan data dari perangkat.

---

## 📝 Catatan

- Aplikasi menyimpan data **secara lokal & offline** (SQLite); hanya fitur Gemini yang memerlukan internet.
- Komentar kode ditulis dalam Bahasa Indonesia untuk keperluan akademik/dokumentasi.
- Proyek dikembangkan sebagai tugas/riset (konteks instrumentasi & AI).
