# 📦 Sistem Manajemen Toko (REST API)

## 📌 a) Deskripsi Project

Project ini merupakan REST API sederhana dengan tema **Sistem Manajemen Toko**.
API ini digunakan untuk mengelola data:

* Kategori
* Produk
* Transaksi

Tujuan dari project ini adalah untuk memahami konsep REST API, relasi database, dan penggunaan Entity Framework Core.

---

## 🛠️ b) Teknologi yang Digunakan

* Bahasa Pemrograman: C#
* Framework: ASP.NET Core Web API
* ORM: Entity Framework Core
* Database: PostgreSQL
* Tools Testing: Swagger

---

## ⚙️ c) Instalasi & Menjalankan Project

### 1. Clone Repository

```
git clone https://github.com/username/nama-repo.git
```

### 2. Buka di Visual Studio 2022

* Open project
* Pastikan sudah install:

  * .NET SDK
  * PostgreSQL

### 3. Konfigurasi Database

Edit file `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=localhost;Database=nama_db;Username=postgres;Password=your_password"
}
```

### 4. Install NuGet Package

Pastikan sudah install:

* Npgsql.EntityFrameworkCore.PostgreSQL
* Microsoft.EntityFrameworkCore.Tools

---

## 🗄️ d) Cara Import Database

1. Buka **PgAdmin 4**
2. Buat database baru di PostgreSQL
3. Klik kanan pada database → **Query Tool**
4. Buka file `tokodb.sql`
5. Copy seluruh isi script ke Query Tool
6. Tekan **Execute (F5)**

Database dan tabel akan otomatis terbentuk beserta data contoh.

---

## 🌐 e) Daftar Endpoint

| Method | URL              | Keterangan                                    |
| ------ | ---------------- | --------------------------------------------- |
| GET    | /api/produk      | Mengambil semua data produk                   |
| GET    | /api/produk/{id} | Mengambil produk berdasarkan ID               |
| POST   | /api/produk      | Menambahkan data produk                       |
| PUT    | /api/produk/{id} | Mengupdate data produk                        |
| DELETE | /api/produk/{id} | Menghapus data produk                         |
| GET    | /api/kategori    | Mengambil semua data kategori                 |
| POST   | /api/kategori    | Menambahkan data kategori                     |
| GET    | /api/transaksi   | Mengambil semua data transaksi beserta relasi |
| POST   | /api/transaksi   | Menambahkan data transaksi                    |

---

## 🎥 f) Link Video Presentasi

Link video presentasi:
https://youtu.be/RnGoOFivODk
