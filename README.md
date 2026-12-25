# NEXORA MALL — Mall Management System

**NEXORA MALL** is a web-based mall management platform designed to centralize the day-to-day operations of a shopping mall. It provides separate workspaces for mall administrators and store managers/tenants, connecting mall units, leasing, finance, maintenance, retail operations, notifications, and management reporting through a shared SQL Server database.

Built with **C#**, **ASP.NET Core Razor Pages**, **ADO.NET**, and **Microsoft SQL Server**.

## Dashboard Preview

<p align="center">
  <img src="assets/admin-dashboard.jpg" alt="NEXORA MALL Administrator Dashboard" width="900">
</p>

<p align="center"><strong>Administrator Dashboard</strong></p>

<p align="center">
  <img src="assets/tenant-dashboard.jpg" alt="NEXORA MALL Tenant Dashboard" width="900">
</p>

<p align="center"><strong>Tenant Dashboard</strong></p>

## Overview

The system supports two application roles:

- **Mall Administrator** — manages mall structure, users, technicians, leases, invoices, payments, maintenance operations, and management insights.
- **Store Manager / Tenant** — accesses store-specific lease and billing information, submits maintenance requests, manages store products and promotions, and updates their profile.

The application uses a relational database with **14 tables** and **18 one-to-many relationships** to represent the mall's core business entities and operational records.

## Main Features

### Administrator Portal

- **Dashboard & Analytics:** overview of mall activity and key operational metrics.
- **Floors & Commercial Units:** create, edit, view, and delete floors and commercial units.
- **Users & Technicians:** add and update user accounts and technician records, and manage account/status information.
- **Leasing:** create and update lease contracts, review contract details, and terminate leases.
- **Finance Center:**
  - Generate rent invoices.
  - Record invoice payments.
  - Add utility meter readings.
  - Review invoices, payments, and utility records.
- **Operations Center:**
  - Create maintenance tickets.
  - Assign technicians to tickets.
  - Update ticket status and record progress notes.
  - Review maintenance workload and utility readings.
- **Retail & Promotions:** review store products, sales records, and promotional campaigns.
- **Reports & Insights:** view unit occupancy, leasing, invoice, payment, maintenance, and retail summaries.
- **Notifications:** view system notifications and summary information.

### Tenant Portal

- **Tenant Dashboard:** store, lease, invoice, and product overview.
- **My Lease:** view lease details, contract dates, unit information, and rent.
- **My Invoices:** view invoices and payment history associated with the tenant.
- **Maintenance:** submit maintenance requests and follow their status and recorded updates.
- **My Store:** add, edit, and delete products associated with the tenant's leased unit.
- **Promotions:** create, edit, and delete store promotions.
- **My Profile:** update personal contact information.
- **Notifications:** view tenant-specific notifications.

### User Experience

- Separate administrator and tenant navigation.
- Cookie-based sign-in and role-based access control.
- Password hash verification.
- Dark and light interface themes.
- English and Arabic language toggle with right-to-left layout support.
- Responsive page layouts.
- Print-friendly views for selected directories and reports.
- Dashboard analytics refresh support.

## Technology Stack

| Layer | Technology |
|---|---|
| Backend | C# |
| Web Framework | ASP.NET Core Razor Pages |
| Data Access | ADO.NET |
| Database | Microsoft SQL Server |
| SQL Client | Microsoft.Data.SqlClient |
| Frontend | Razor, HTML, CSS, JavaScript |
| Authentication | ASP.NET Core Cookie Authentication |
| Authorization | Role-based authorization policies |
| Target Framework | .NET 10 |

**Architecture note:** Database operations are implemented using ADO.NET and parameterized SQL commands. The project does not use Entity Framework Core or a database migration framework.

## Database Design

The database contains the following 14 tables:

| Table | Purpose |
|---|---|
| `USER` | Administrator and tenant user accounts |
| `MALL_FLOOR` | Mall floors and zones |
| `COMMERCIAL_UNIT` | Shops and commercial spaces |
| `LEASE_CONTRACT` | Tenant-to-unit lease agreements |
| `RENT_INVOICE` | Rent and utility invoices |
| `PAYMENT` | Payments recorded against invoices |
| `UTILITY_READING` | Utility meter readings and consumption |
| `TECHNICIAN` | Maintenance technician records |
| `MAINTENANCE_TICKET` | Maintenance requests and assignments |
| `MAINTENANCE_UPDATE` | Maintenance status and progress history |
| `STORE_PRODUCT` | Tenant store inventory |
| `SALES_TRANSACTION` | Store sales transaction headers |
| `SALES_TRANSACTION_DETAIL` | Product-level sale details |
| `PROMOTION` | Store promotions and discounts |

The relational design includes primary keys, foreign keys, and unique constraints to maintain consistency between related records. The database design documentation and ERD are available in `Docs/02_Database_Design/`.

## Project Structure

```text
NEXORA-Mall-Management-System/
│
├── Data/                       # ADO.NET database access classes
├── Models/                     # Application and view models
├── Pages/
│   ├── Admin/                  # Administrator portal pages
│   ├── Tenant/                 # Tenant portal pages
│   └── Shared/                 # Shared layouts and UI
│
├── wwwroot/
│   ├── css/                    # Application stylesheets
│   ├── js/                     # Dashboard, language, and notification scripts
│   ├── images/                 # Application images and branding
│   └── lib/                    # Frontend libraries
│
├── data base/
│   ├── backup/                 # SQL Server database backup
│   └── sql/                    # Database creation, schema, data, and query scripts
│
├── Docs/
│   ├── 01_Phase_1_Project/     # Project proposal and phase documents
│   ├── 02_Database_Design/     # ERD and database design reports
│   ├── 03_Application_Reference_Dark_Mode/
│   │                             # Application screenshots and visual report
│   └── 04_Presentation/        # Interactive project presentation
│
├── Documentation/              # Setup notes and functionality reports
├── Program.cs                  # Application configuration and startup
├── appsettings.json            # Application settings and DB connection
├── Mall_Mangement_System.csproj
└── Mall_Mangement_System.slnx
```

## Requirements

Before running the application, install:

- .NET 10 SDK.
- Microsoft SQL Server.
- SQL Server Management Studio (SSMS), recommended for database restoration and query execution.
- Visual Studio with the **ASP.NET and web development** workload, or another editor that supports .NET projects.

## Database Setup

The application expects a SQL Server database named:

```text
MallManagementDB
```

### Option 1 — Restore the Supplied Database Backup

The project includes an updated SQL Server backup at:

```text
data base/backup/MallManagementDB.bak
```

1. Start SQL Server.
2. Open SQL Server Management Studio.
3. Restore `MallManagementDB.bak` and use `MallManagementDB` as the database name.
4. Open `appsettings.json`.
5. Update the `Server` value in the `MallManagementDB` connection string to match your SQL Server instance.
6. Run `data base/sql/validation.sql` to verify the restored table row counts.

The supplied backup is documented as containing **391 records across 14 tables**.

**Important:** After restoring the supplied backup, run `validation.sql` only. Do not run the database creation, table creation, or sample-data insertion scripts against the restored database. In particular, do not run `insert_data.sql` or `expand_major_tables_to_30.sql` on top of the backup.

### Option 2 — Create a New Database Using SQL Scripts

For a fresh database, execute the scripts in this order:

1. `data base/sql/create db.sql`
2. `data base/sql/create_tables.sql`
3. `data base/sql/insert_data.sql`
4. `data base/sql/expand_major_tables_to_30.sql`

The supplied documentation states that these scripts create **389 sample records**. The supplied backup contains 391 records, including two additional records. Use the backup as the authoritative dataset when you need the complete supplied sample database.

## Configure the Database Connection

The connection string is stored in `appsettings.json` under `ConnectionStrings:MallManagementDB`.

Example using Windows Authentication:

```json
{
  "ConnectionStrings": {
    "MallManagementDB": "Server=YOUR_SQL_SERVER_INSTANCE;Database=MallManagementDB;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

Replace `YOUR_SQL_SERVER_INSTANCE` with the name of your SQL Server instance.

The supplied configuration uses Windows Authentication. Make sure the Windows account running the application has permission to access `MallManagementDB`.

Do not commit production credentials or private connection details to a public repository.

## Run the Application

### Using Visual Studio

1. Open `Mall_Mangement_System.slnx`.
2. Set `Mall_Mangement_System` as the startup project.
3. Confirm that the database is restored and the connection string is configured.
4. Select the `NEXORA MALL` launch profile.
5. Run the application using **F5** or **Ctrl + F5**.

The supplied launch profile uses:

```text
https://localhost:7019
```

### Using the .NET CLI

Run the following commands from the directory containing `Mall_Mangement_System.csproj`:

```bash
dotnet restore
dotnet build
dotnet run
```

Open the local URL displayed in the terminal.

## Application Screenshots

The repository includes application screenshots for the administrator and tenant portals in:

```text
Docs/03_Application_Reference_Dark_Mode/Presentation_Ready_Dark/
```

A consolidated screenshot reference is also available:

```text
Docs/03_Application_Reference_Dark_Mode/NEXORA_MALL_Dark_Mode_Contact_Sheet.jpg
```

The interactive presentation is available at:

```text
Docs/04_Presentation/NEXORA MALL Presentation.html
```

## Validation and Project Notes

- The database design documentation describes 14 relational tables and 18 one-to-many relationships.
- `validation.sql` provides read-only row-count checks for the database tables.
- The supplied backup is the authoritative 391-record sample database.
- The SQL reconstruction scripts produce 389 records, as documented in the project files.
- The application uses parameterized ADO.NET commands for database operations.

## Repository Preparation

Before publishing the repository:

- Remove Visual Studio temporary files such as `.vs/`.
- Remove generated build folders such as `bin/` and `obj/`.
- Remove user-specific files such as `*.csproj.user`.
- Review the sample database for personal or sensitive information.
- Keep production connection strings and credentials out of source control.
- Consider Git LFS or an external hosting link for the large screen-recording video.

## License

No open-source license is currently included. Unless a license is added, the source code should not be assumed to be available for reuse or redistribution.
