# LKS Mart

A desktop Point-of-Sale (POS) and Retail Management application built with **C# Windows Forms (.NET 10)** and **Entity Framework Core** backed by **SQL Server**.

## Overview

**LKS Mart** provides role-based workflows for retail store operations across three user roles (`Admin`, `Gudang`, and `Kasir`), backed by a shared SQL Server database (`LKSMartDB`). Each role is routed after login to its dedicated shell window, which hosts modular `UserControl` views inside a content panel.

---

## Screen Showcase & Layer Breakdown

### 1. Authentication Layer

| Login (`FormLogin`) | Register (`FormRegister`) |
| :---: | :---: |
| ![Login Screen](docs/screenshots/01-login.png) | ![Register Screen](docs/screenshots/02-register.png) |

- **Login (`FormLogin`)**:
  - Validates `Username` and `Password` against `tbl_user` via `LKSMartDBContext`.
  - Includes a **Show Password** toggle (`UseSystemPasswordChar`) and a **Batal** button with confirmation to clear inputs.
  - Routes authenticated users based on `TipeUser` to `MainFormAdmin` (`Admin`), `MainFormGudang` (`Gudang`), or `MainFormKasir` (`Kasir`).
  - Links directly to `FormRegister` for new account creation.
- **Register (`FormRegister`)**:
  - Allows creating a new user account with `Username`, `Role` (`Admin`, `Kasir`, `Gudang`), `Nama`, `Nomor Telepon`, `Alamat`, and `Password`.
  - Checks for empty required fields and duplicate usernames in `tbl_user` before persisting the new `TblUser` record and redirecting back to `FormLogin`.

---

### 2. Admin Layer (`MainFormAdmin`)

`MainFormAdmin` provides a persistent sidebar with active-tab highlighting to switch between three administrative `UserControl` views, plus a **Logout** button that returns to `FormLogin`.

#### Kelola User (`UcKelolaUser`)
![Admin - Kelola User](docs/screenshots/03-admin-kelola-user.png)

- **What it does**: Full CRUD management for system users (`tbl_user`).
- **How it works**:
  - Displays all users in a `DataGridView` (`ID`, `Tipe User`, `Nama`, `Alamat`, `Nomor Telepon`).
  - Clicking a row populates the form fields (`Tipe User`, `Nama`, `Telepon`, `Alamat`, `Username`, `Password`) for editing or deletion.
  - **Tambah (`+`)**: Validates non-empty fields and numeric-only phone numbers (`^[0-9]+$`), then inserts a new `TblUser`.
  - **Edit (pencil)**: Updates the selected `TblUser` record by ID.
  - **Hapus**: Prompts for confirmation before deleting the selected user from `tbl_user`.

#### Log Aktivitas (`UcLogAktivitas`)
![Admin - Log Aktivitas](docs/screenshots/04-admin-log-aktivitas.png)

- **What it does**: Audits user activity history recorded in `tbl_log`.
- **How it works**:
  - Joins `tbl_log` with `tbl_user` to display `Num` (`IdLog`), `Username`, `Waktu` (timestamp), and `Aktivitas` (action description).
  - **Filter**: Filters log entries between `Dari Tanggal` and `Sampai Tanggal` (validating that the start date is not after the end date).

#### Laporan Penjualan (`UcKelolaLaporan`)
![Admin - Laporan Penjualan](docs/screenshots/05-admin-kelola-laporan.png)

- **What it does**: Queries and displays sales transaction reports from `tbl_transaksi`.
- **How it works**:
  - **Filter**: Queries `tbl_transaksi` within the selected `Dari Tanggal` – `Sampai Tanggal` date range and joins `tbl_pelanggan` to show `No. Transaksi`, `Tanggal Transaksi`, `Total Transaksi`, `Nama Kasir`, and `Nama Pelanggan`.
  - Validates that `Dari Tanggal` is not greater than `Sampai Tanggal` before querying.

---

### 3. Gudang / Warehouse Layer (`MainFormGudang`)

#### Kelola Barang (`UcKelolaBarang`)
![Gudang - Kelola Barang](docs/screenshots/06-gudang-kelola-barang.png)

- **What it does**: Full CRUD inventory management for store products (`tbl_barang`).
- **How it works**:
  - Displays all products in a `DataGridView` (`Kode Barang`, `Nama Barang`, `Expired Data`, `Jumlah Barang`, `Satuan`, `Harga Satuan`).
  - Clicking a row loads the item's details into the editor fields.
  - **Tambah / Edit**: Validates non-empty `Kode Barang`, `Nama Barang`, `Satuan`, non-negative `Jumlah Barang` and `Harga Satuan`, and ensures `Expired Date` is not in the past (`< DateTime.Today`).
  - **Delete**: Confirms with the user before removing the selected `TblBarang` record.

---

### 4. Kasir / Cashier Layer (`MainFormKasir`)

#### Kelola Transaksi (`UcKelolaTransaksi`)
![Kasir - Kelola Transaksi](docs/screenshots/07-kasir-kelola-transaksi.png)

- **What it does**: Point-of-Sale (POS) interface for building a customer cart, applying discounts, processing cash payment, and saving transactions with atomic stock deduction.
- **How it works**:
  - **Item Selection & Cart (`Keranjang`)**: Loads products from `tbl_barang` into `Pilih Menu` (`KodeBarang - NamaBarang`), auto-fills `Harga Satuan`, and computes line-item `Total Harga` as `Kuantitas` changes. Clicking **Tambah** checks available stock and adds/merges items into the in-memory `BindingList<Keranjang>` grid.
  - **Discount & Totals**: Automatically calculates subtotal, applies a **10% discount** (`Diskon`) when subtotal is `>= Rp. 100.000`, and displays the final `Total Harga`.
  - **Payment (`Bayar`)**: Validates that `Uang` (cash tendered) covers the grand total and calculates `Kembalian` (change).
  - **Checkout (`Simpan`)**: Runs a database transaction (`BeginTransaction`) that looks up or creates the customer in `tbl_pelanggan` (when `Telepon` is provided), generates a daily sequential transaction number (`TRyyyyMMdd-001`), deducts `JumlahBarang` from `tbl_barang`, and inserts `TblTransaksi` rows into `tbl_transaksi`.
  - **Reset**: Clears the cart, customer inputs, and payment state.

---

## Project Structure

```text
LKSMart/
├── LKSMart.slnx                     # Visual Studio solution file
├── .gitignore                       # Git ignore rules for .NET / Visual Studio
├── docs/
│   └── screenshots/                 # Full-screen captures of all application layers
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
git clone https://github.com/astralicc/LKSMart.git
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
