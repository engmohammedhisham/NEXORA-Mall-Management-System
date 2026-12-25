MALL MANAGEMENT SYSTEM
IMPLEMENTATION PHASE 1

PROJECT
ASP.NET Core Razor Pages
C# and ADO.NET
Microsoft SQL Server
.NET 10

OPEN THE PROJECT
1. Install the .NET 10 SDK and Visual Studio with the ASP.NET and web development workload.
2. Make sure SQL Server is running.
3. Restore the supplied MallManagementDB.bak file.
4. Check the connection string in appsettings.json.
5. Open Mall_Mangement_System.slnx.
6. Set Mall_Mangement_System as the startup project.
7. Run with the HTTPS profile.

DATABASE CONNECTION
The project uses Windows Authentication and the connection string is stored in appsettings.json.
The current server value is localhost\MSSQLSERVER04. If your SQL Server instance has another name, change only the Server value.

SUPPLIED DATABASE BACKUP
The supplied MallManagementDB.bak is the updated, expanded database. It was checked with validation.sql and contains 391 records across 14 tables.
After restoring this backup, run validation.sql only to verify the row counts.
Do not run create db.sql, create_tables.sql, insert_data.sql or expand_major_tables_to_30.sql against the restored database.

DATABASE FILES
create db.sql: creates the database for a new installation.
create_tables.sql: creates the 14 tables and their relationships.
insert_data.sql: inserts the original 175 base sample rows into a newly created database.
expand_major_tables_to_30.sql: adds 214 sample rows to the main tables.
queries.sql: application SELECT queries for the project screens and reports.
application_insert_templates.sql: parameterized INSERT examples for the limited connected forms.
validation.sql: read-only table row-count checks.

IMPORTANT DATA RECONSTRUCTION NOTE
Running create db.sql, create_tables.sql, insert_data.sql and expand_major_tables_to_30.sql in order creates 389 rows from the supplied SQL scripts. The supplied updated backup contains 391 rows: one additional USER record and one additional TECHNICIAN record are present in the backup beyond those scripts. Use the supplied backup as the authoritative 391-record database. Do not run the expansion script on that backup.

DATABASE-BACKED SCREENS
The dashboard, floors and units, users and technicians, leasing, finance, operations, retail, reports and tenant pages read data from SQL Server.
The Users and Technicians page includes limited insert forms. The tenant Maintenance page can save a maintenance request.

TENANT DEMO
The tenant portal uses the sample tenant with USER.user_id = 4. This user has an existing lease contract in the supplied sample data.
The portal selector is a demonstration selector and does not perform real authentication.

PHASE 1 SCOPE
The project includes the GUI pages, sample database, SQL queries and screen-functionality report required for Phase 1.
Full authentication, authorization, complete CRUD operations for every module, and full business workflows belong to Phase 2.

BACKEND STYLE
The backend uses simple Razor Page handlers and ADO.NET SQL commands with parameters.
There is no Entity Framework Core and no database migration system.
