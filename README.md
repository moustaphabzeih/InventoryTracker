# Inventory Tracker

A Windows desktop inventory management application built with **C#**, **Windows Forms**, **.NET Framework 4.8**, and **Microsoft SQL Server** for the CSCI370 course.

The application brings products, suppliers, stock levels, and sales into one desktop interface.

## Features

- **Product management:** add, edit, and delete products; assign suppliers; track prices, quantities, and reorder levels.
- **Supplier management:** maintain supplier names, phone numbers, and email addresses.
- **Sales tracking:** record sales, view sales history, and reduce stock after a sale. The current source validates positive sale quantities and checks available stock.
- **Low-stock alerts:** highlight products at or below their reorder level and display stock warnings.
- **Account screens:** sign up, receive an email verification code, verify an account, and log in.

## Technology

| Component | Technology |
| --- | --- |
| Language | C# |
| Desktop interface | Windows Forms |
| Runtime | .NET Framework 4.8 |
| Database | Microsoft SQL Server / SQL Server Express |
| Database access | ADO.NET (`System.Data.SqlClient`) |
| Verification email | Gmail SMTP |

## Run locally

### 1. Install the prerequisites

Use a Windows computer with Visual Studio and its .NET desktop development tools, the .NET Framework 4.8 targeting pack, SQL Server Express, and SQL Server Management Studio (SSMS).

### 2. Create the database

In SSMS, connect to your local SQL Server instance and execute [`Database/InventoryTrackerDB.sql`](Database/InventoryTrackerDB.sql). This creates the four application tables without importing personal records or passwords. The script stops if any application table already exists; use a fresh database for a new setup.

The application uses Windows authentication with this connection string:

```text
Data Source=.\SQLEXPRESS;Initial Catalog=InventoryTrackerDB;Integrated Security=True
```

If your instance has a different name, update the connection strings in the form `.cs` files. `database.cs` also contains a connection helper, but the current forms create their own connections.

### 3. Configure verification email

The sender address and app password are read from the environment. Never put an actual password in source control.

In PowerShell, set these variables and launch Visual Studio from that same PowerShell session so it inherits them:

```powershell
$env:INVENTORY_SMTP_EMAIL = 'your-address@gmail.com'
$env:INVENTORY_SMTP_APP_PASSWORD = 'your-new-app-password'
devenv .\InventoryTrackerCSCI370.sln
```

`devenv` is available in a Visual Studio Developer PowerShell. Alternatively, set the variables in Windows Environment Variables, restart Visual Studio, and open the solution. The current mail setup uses `smtp.gmail.com`, port `587`, and TLS. Registration displays a configuration message if either variable is missing.

### 4. Build and start

Open `InventoryTrackerCSCI370.sln`, build the solution, and press **F5**. Register an account and enter the verification code from your inbox. Add a supplier before adding products, then record a sale from the Sales screen.

This is a Windows desktop application; GitHub hosts its source code. It is not a browser application and cannot run on GitHub Pages.

## Project files

| Path | Purpose |
| --- | --- |
| `InventoryTrackerCSCI370.sln` | Visual Studio solution |
| `InventoryTrackerCSCI370/` | Forms, designer resources, application entry point, and project file |
| `Database/InventoryTrackerDB.sql` | Clean database schema for a fresh local setup |

## Project status

This repository preserves an academic project for learning and portfolio review. It needs further work before production use: parameterized SQL throughout, password hashing, a transaction covering each sale and stock update, and consistent input validation. The login verification check also needs to handle SQL Server `bit` values as booleans.

Source and project-file checks were completed during repository preparation. A Windows build, SQL Server execution, and email delivery have not been verified in the preparation environment.

Earlier revisions contained embedded SMTP credentials and database records. Removing them from the current files does not remove them from Git history; any previously committed credentials must be revoked.
