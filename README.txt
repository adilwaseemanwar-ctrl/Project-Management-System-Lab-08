HOSPITAL MANAGEMENT SYSTEM - SMT LAB 8
ASP.NET Core Razor Pages / C# / SQL Server LocalDB

Features:
- Dashboard with total patient and daily admitted/discharged counts
- Register patient records (name, gender, age, phone, disease, assigned doctor)
- Browse patient list
- Record admitted/discharged status by date
- Save or update daily admission status
- View saved admission records for a selected date

Requirements:
- Visual Studio with ASP.NET and web development workload
- .NET 10 SDK
- SQL Server LocalDB

Run:
1. Open Hospital_Management_System.csproj in Visual Studio.
2. Ensure LocalDB is installed and running.
3. Run the project (F5). The app creates HospitalManagementDB tables automatically.
4. Register patients, then use Admissions page to record their status.

Database connection is configured in appsettings.json. Adjust it for your SQL Server instance if required.
