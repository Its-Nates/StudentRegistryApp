# Student Registry System (ITELEC2 Weeks 3–5)

A C# Windows Forms desktop application integrated with SQL Server Express LocalDB for managing student records with full CRUD functionality, parameterized queries, and layered architecture.

## Prerequisites
- **OS:** Windows 10 / 11
- **.NET SDK:** .NET Windows Desktop Runtime / SDK (`net11.0-windows`)
- **Database:** SQL Server Express LocalDB (`(localdb)\MSSQLLocalDB`)
- **NuGet Package:** `Microsoft.Data.SqlClient` (v8.0.0)

## Database Setup
1. Start the LocalDB instance:
   ```powershell
   & "C:\Program Files\Microsoft SQL Server\170\Tools\Binn\SqlLocalDB.exe" start MSSQLLocalDB