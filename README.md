# LKS Mart

A desktop Point-of-Sale (POS) and Retail Management application built with **C# Windows Forms (.NET 10)** and **Entity Framework Core** backed by **SQL Server**.

## Overview

**LKS Mart** provides role-based workflows for retail store operations across three user roles:

- **Admin (`MainFormAdmin`)**:
  - **User Management (`UcKelolaUser`)**: Create, update, and delete user accounts across `Admin`, `Gudang`, and `Kasir` roles.
  - **Sales Reports (`UcKelolaLaporan`)**: Filter and review transaction history by date range, including transaction number, date, total payment, cashier name, and customer name.
  - **Activity Logs (`UcLogAktivitas`)**: Monitor user activity timestamps and filter logs by date range.
- **Gudang / Warehouse (`MainFormGudang`)**:
  - **Inventory Management (`UcKelolaBarang`)**: Add, edit, and delete product records (`Kode Barang`, `Nama Barang`, `Jumlah Barang`, `Satuan`, `Expired Date`, and `Harga Satuan`).
- **Kasir / Cashier (`MainFormKasir`)**:
  - **Transaction & POS (`UcKelolaTransaksi`)**: Select products, enter customer details, manage an in-memory shopping cart (`Keranjang`), calculate totals, discounts, and change in Indonesian Rupiah (`Rp.`), and record transactions.
- **Authentication (`FormLogin`, `FormRegister`)**:
  - Role-based login routing to the appropriate dashboard, plus self-service user registration with role selection and password visibility toggle.

---

## Screen Showcase

### Authentication

| Login (`FormLogin`) | Register (`FormRegister`) |
| :---: | :---: |
| ![Login Screen](docs/screenshots/01-login.png) | ![Register Screen](docs/screenshots/02-register.png) |

### Admin Dashboard (`MainFormAdmin`)

#### Kelola User (`UcKelolaUser`)
![Admin - Kelola User](docs/screenshots/03-admin-kelola-user.png)

#### Log Aktivitas (`UcLogAktivitas`)
![Admin - Log Aktivitas](docs/screenshots/04-admin-log-aktivitas.png)

#### Laporan Penjualan (`UcKelolaLaporan`)
![Admin - Laporan Penjualan](docs/screenshots/05-admin-kelola-laporan.png)

### Gudang Dashboard (`MainFormGudang`)

#### Kelola Barang (`UcKelolaBarang`)
![Gudang - Kelola Barang](docs/screenshots/06-gudang-kelola-barang.png)

### Kasir Dashboard (`MainFormKasir`)

#### Kelola Transaksi (`UcKelolaTransaksi`)
![Kasir - Kelola Transaksi](docs/screenshots/07-kasir-kelola-transaksi.png)

---

## Project Structure

```text
LKSMart/
├── LKSMart.slnx                     # Visual Studio solution file
├── .gitignore                       # Git ignore rules for .NET / Visual Studio
├── docs/
│   └── screenshots/                 # Application screen captures
└── LKSMart/
    ├── LKSMart.csproj               # .NET 10 WinForms project & NuGet packages
    ├── Program.cs                   # Application entry point (launches FormLogin)
    ├── Data/
    │   └── LKSMartDBContext.cs      # EF Core DbContext & SQL Server mappings
    ├── Models/
    │   ├── Keranjang.cs             # In-memory POS cart item model
    │   ├── TblBarang.cs             # Product entity (tbl_barang)
    │   ├── TblLog.cs                # Activity log entity (tbl_log)
    │   ├── TblPelanggan.cs          # Customer entity (tbl_pelanggan)
    │   ├── TblTransaksi.cs          # Transaction entity (tbl_transaksi)
    │   └── TblUser.cs               # User entity (tbl_user)
    ├── FormLogin.cs                 # Login form & role-based routing
    ├── FormRegister.cs              # User registration form
    ├── MainFormAdmin.cs             # Admin shell with sidebar navigation
    ├── MainFormGudang.cs            # Warehouse shell
    ├── MainFormKasir.cs             # Cashier shell
    ├── UcKelolaUser.cs              # Admin user CRUD view
    ├── UcLogAktivitas.cs            # Admin activity log viewer
    ├── UcKelolaLaporan.cs           # Admin sales report view
    ├── UcKelolaBarang.cs            # Warehouse inventory CRUD view
    └── UcKelolaTransaksi.cs         # Cashier POS & checkout view
```

### Tech Stack

- **Framework**: .NET 10 (`net10.0-windows`), Windows Forms
- **ORM**: `Microsoft.EntityFrameworkCore.SqlServer` (`10.0.0`), `Microsoft.EntityFrameworkCore.Tools` (`10.0.0`)
- **Charts**: `LiveCharts.WinForms` (`0.9.7.1`), `LiveCharts.Wpf` (`0.9.7`)
- **Database**: Microsoft SQL Server (`LKSMartDB`)

---

## Local Setup

### Prerequisites

- **Windows** (required for `net10.0-windows` WinForms)
- **.NET 10 SDK** (or Visual Studio with the *.NET desktop development* workload)
- **Microsoft SQL Server** running locally (`localhost`) with Windows Authentication enabled

### 1. Clone the Repository

```bash
git clone <your-repository-url>
cd LKSMart
```

### 2. Configure the Database

The application connects to a local SQL Server database named `LKSMartDB` using Windows Authentication (configured in `LKSMart/Data/LKSMartDBContext.cs`):

```text
Server=localhost;Database=LKSMartDB;Trusted_Connection=True;TrustServerCertificate=True;
```

Ensure the `LKSMartDB` database exists on your local SQL Server instance with the following tables matching the EF Core schema:
- `tbl_user` (`id_user`, `tipe_user`, `nama`, `alamat`, `username`, `telepon`, `password`)
- `tbl_barang` (`id_barang`, `kode_barang`, `nama_barang`, `expired_date`, `jumlah_barang`, `satuan`, `harga_satuan`)
- `tbl_pelanggan` (`id_pelanggan`, `nama`, `telepon`)
- `tbl_transaksi` (`id_transaksi`, `no_transaksi`, `tgl_transaksi`, `Nama_kasir`, `total_bayar`, `id_user`, `Id_pelanggan`, `id_barang`)
- `tbl_log` (`id_log`, `waktu`, `aktivitas`, `id_user`)

> **Note:** If your SQL Server instance uses a named instance (e.g., `.\SQLEXPRESS`), update the connection string in `LKSMart/Data/LKSMartDBContext.cs`.

### 3. Build & Run

Using the .NET CLI:

```bash
dotnet restore LKSMart.slnx
dotnet build LKSMart/LKSMart.csproj
dotnet run --project LKSMart/LKSMart.csproj
```

Or open `LKSMart.slnx` in **Visual Studio** and press **F5** to build and run.
