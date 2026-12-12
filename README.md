# BelanjaYuk - E-Commerce Web Apps
## Arsitektur

```
BelanjaYuk/                  # Backend .NET 10 Web API
├── Controllers/             # RESTful API endpoints (/api/v1)
├── Services/                # Business logic layer
├── DTOs/                    # Data Transfer Objects
├── Entities/                # Domain models / Database entities
├── Data/                    # DbContext & Database Seeder
├── Helpers/                 # JWT & ID generator utilities
├── Migrations/              # EF Core database migrations
├── Program.cs               # Application entry point
├── Dockerfile               # Backend container image
└── docker-compose.yml       # Orchestration (db + api + web)

BelanjaYuk.Web/              # Frontend React + Vite
├── src/
│   ├── api/                 # API clients (fetch-based)
│   ├── pages/               # Route pages (Login, Register, Home, Cart, Orders, Profile)
│   ├── components/          # Reusable UI components
│   ├── context/             # Auth context & provider
│   └── index.css            # Global styles
├── Dockerfile               # Frontend container image (Node build + Nginx)
├── nginx.conf               # Nginx reverse proxy config
└── package.json             # Dependencies & scripts
```

### Layer Architecture

#### Backend
- **Presentation Layer**: ASP.NET Core Controllers (`/api/v1/...`)
- **Service Layer**: Business logic & orchestration (`Services/`)
- **Data Access Layer**: Entity Framework Core (`Data/`, `Entities/`)
- **DTO Layer**: Request/Response contracts (`DTOs/`)

#### Frontend
- **Pages**: Route-level components (Login, Register, Home, Cart, Orders, Profile)
- **Components**: Reusable UI (Navbar, ProductCard, Loading)
- **API Layer**: `src/api/` - Centralized fetch wrappers per domain
- **Context**: `AuthContext` - Global authentication state & token management
- **Routing**: React Router v7 with protected routes

## Konfigurasi Environment
### Backend
Edit file `BelanjaYuk/appsettings.json` untuk mengatur koneksi database dan JWT:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=BelanjaYukDB;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "BelanjaYuk-Development-Secret-Key-Minimum-32-Characters",
    "Issuer": "BelanjaYuk"
  }
}
```

### Frontend

File konfigurasi frontend berada di `BelanjaYuk.Web/`:

- **Base URL API**: Didefinisikan di `src/api/apiClient.js`
  - Development: `https://localhost:7125/api/v1`
  - Production (Docker): `/api/v1` (via Nginx reverse proxy)
- **Environment Variables**: Tidak ada variabel environment khusus untuk frontend. API URL di-hardcode dengan conditional `import.meta.env.PROD`.

### Environment Variables

| Variabel | Deskripsi | Default |
|----------|-----------|---------|
| `ASPNETCORE_ENVIRONMENT` | Environment (Development/Production) | Development |
| `ConnectionStrings__DefaultConnection` | Connection string database | - |
| `Jwt__Key` | Secret key untuk JWT | - |
| `Jwt__Issuer` | JWT Issuer | BelanjaYuk |

## Menjalankan Aplikasi
#### Backend
1. Pastikan SQL Server sudah berjalan
2. Update connection string di `BelanjaYuk/appsettings.json`
3. Jalankan migrasi database:
   ```bash
   cd BelanjaYuk
   dotnet ef database update
   ```
4. Jalankan aplikasi:
   ```bash
   dotnet run
   ```
5. API akan berjalan di `https://localhost:7001` (HTTPS) dan `http://localhost:5001` (HTTP)

#### Frontend
1. Install dependencies:
   ```bash
   cd BelanjaYuk.Web
   npm install
   ```
2. Jalankan development server:
   ```bash
   npm run dev
   ```
3. Frontend akan berjalan di `http://localhost:5173`

### Opsi 3: Build Frontend untuk Production
```bash
cd BelanjaYuk.Web
npm run build
npm run preview
```

## API Endpoints
Base URL: `/api/v1`

### Authentication

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| POST | `/auth/register` | Registrasi user baru | No |
| POST | `/auth/login` | Login user (email/HP + password) | No |

### Products

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| GET | `/products` | Daftar produk dengan filter & pagination | No |
| GET | `/products/{id}` | Detail produk | No |
| POST | `/products` | Buat produk baru | Yes |

### Categories

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| GET | `/categories` | Daftar kategori produk | No |

### Cart

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| GET | `/cart` | Lihat keranjang belanja | Yes |
| POST | `/cart` | Tambah produk ke keranjang | Yes |
| PUT | `/cart/{id}` | Update quantity keranjang | Yes |
| DELETE | `/cart/{id}` | Hapus item dari keranjang | Yes |

### Payments

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| GET | `/payments` | Daftar metode pembayaran | Yes |

### Transactions

| Method | Endpoint | Deskripsi | Auth |
|--------|----------|-----------|------|
| POST | `/transactions/checkout` | Proses checkout/transaksi | Yes |
| GET | `/transactions` | Riwayat transaksi user | Yes |

## Credential Dummy / Testing

Setelah menjalankan database migration atau Docker Compose, data seed otomatis dibuat:

| Role | Username | Email | Password |
|------|----------|-------|----------|
| Buyer | buyer01 | buyer01@belanjayuk.com | Password123! |
| Seller | seller01 | seller01@belanjayuk.com | Password123! |

### Test via Swagger

1. Buka `http://localhost:5000/swagger`
2. Gunakan endpoint `/api/v1/auth/login` dengan credential di atas
3. Copy token dari response
4. Klik tombol **Authorize** di Swagger UI
5. Masukkan: `Bearer {token}`
6. Test endpoint yang memerlukan autentikasi

### Test via Frontend

1. Buka `http://localhost:5173` (local)
2. Login menggunakan credential di atas
3. Jelajahi fitur: Beranda, Cart, Pesanan, Profil

## Fitur Utama

### Authentication
- **Login**: Email atau Nomor HP + Password
- **Register**: Nama lengkap, Username, Email, No HP, Password, Konfirmasi Password, Jenis Kelamin, Alamat (opsional)
- **Remember Me**: Token disimpan selama 30 hari, session normal 1 hari
- **Password Toggle**: Tampilkan/samarkan sandi

### Beranda (Home)
- Search produk dengan validasi input
- Filter produk berdasarkan kategori
- Kartu profil user dengan akses ke Profil & Pesanan
- Tambah produk ke keranjang

### Cart (Buyer)
- Daftar item keranjang (harga asli, diskon, harga setelah diskon)
- Atur quantity (min 1, max 99)
- Pilih metode pembayaran (Transfer Bank / COD)
- Ringkasan total (subtotal, diskon, ongkir, total)
- Checkout / Beli Barang

### Orders
- Riwayat transaksi pembelian
- Detail items per transaksi

### Profile
- Tampilkan data user dari session/login token

## Database Migration
Migrations di-generate otomatis saat pertama kali menjalankan aplikasi (melalui `DbSeeder.SeedAsync`).

Untuk generate migration baru:
```bash
cd BelanjaYuk
dotnet ef migrations add NamaMigration
dotnet ef database update
```

## SQL Script
SQL script untuk schema dan seed data tersedia di folder `BelanjaYuk/Data/`:
- Entity Framework Migrations: `Migrations/`
- Seed data: `Data/DbSeeder.cs`

## Security
- Autentikasi menggunakan JWT Bearer Token
- Password di-hash menggunakan `PasswordHasher<T>` dari ASP.NET Core Identity
- Token default berlaku 1 hari, 30 hari jika "Remember Me" dicentang
- Setiap entity memiliki kolom audit (`DateIn`, `UserIn`, `DateUp`, `UserUp`, `IsActive`)
- Frontend menyimpan token di `localStorage` dengan auto-logout saat expired (401)

## CORS
API dikonfigurasi untuk menerima request dari:
- `http://localhost:5173` (React dev server)
- `http://localhost:3000` (Docker Nginx)

Ubah di `Program.cs` jika diperlukan.