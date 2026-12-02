using Hospital_Management_System.Models;
using Microsoft.Data.SqlClient;
using System.Data;

namespace Hospital_Management_System.Data;

public class HospitalRepository
{
    private readonly string _cs;
    public HospitalRepository(IConfiguration config) =>
        _cs = config.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string missing.");

    private SqlConnection Conn() => new(_cs);

    public async Task InitializeAsync()
    {
        const string sql = @"
        IF OBJECT_ID('dbo.Patients','U') IS NULL
        CREATE TABLE dbo.Patients(
            Id INT IDENTITY PRIMARY KEY,
            Name NVARCHAR(100) NOT NULL,
            Gender NVARCHAR(10) NULL,
            Age INT NOT NULL,
            Phone NVARCHAR(20) NULL,
            Disease NVARCHAR(150) NULL,
            Doctor NVARCHAR(100) NULL
        );
        IF OBJECT_ID('dbo.Admissions','U') IS NULL
        CREATE TABLE dbo.Admissions(
            Id INT IDENTITY PRIMARY KEY,
            PatientId INT NOT NULL FOREIGN KEY REFERENCES dbo.Patients(Id),
            AdmissionDate DATE NOT NULL,
            Status NVARCHAR(20) NOT NULL CHECK(Status IN ('Admitted','Discharged')),
            CONSTRAINT UQ_Admissions_Patient_Date UNIQUE(PatientId,AdmissionDate)
        );";
        await using var c = Conn();
        await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<Patient>> GetPatientsAsync()
    {
        var list = new List<Patient>();
        const string sql = "SELECT Id,Name,Gender,Age,Phone,Disease,Doctor FROM Patients ORDER BY Name";
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new Patient {
                Id = r.GetInt32(0), Name = r.GetString(1),
                Gender = r.IsDBNull(2) ? "" : r.GetString(2),
                Age = r.GetInt32(3), Phone = r.IsDBNull(4) ? "" : r.GetString(4),
                Disease = r.IsDBNull(5) ? "" : r.GetString(5),
                Doctor = r.IsDBNull(6) ? "" : r.GetString(6)
            });
        return list;
    }

    public async Task AddPatientAsync(Patient p)
    {
        const string sql = "INSERT INTO Patients(Name,Gender,Age,Phone,Disease,Doctor) VALUES(@n,@g,@a,@p,@d,@doc)";
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddWithValue("@n", p.Name);
        cmd.Parameters.AddWithValue("@g", p.Gender);
        cmd.Parameters.AddWithValue("@a", p.Age);
        cmd.Parameters.AddWithValue("@p", p.Phone);
        cmd.Parameters.AddWithValue("@d", p.Disease);
        cmd.Parameters.AddWithValue("@doc", p.Doctor);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<List<AdmissionRecord>> GetAdmissionsAsync(DateTime date)
    {
        var list = new List<AdmissionRecord>();
        const string sql = @"
        SELECT a.Id,p.Id,p.Name,p.Disease,p.Doctor,a.AdmissionDate,a.Status
        FROM Admissions a JOIN Patients p ON p.Id=a.PatientId
        WHERE a.AdmissionDate=@date ORDER BY p.Name";
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;
        await using var r = await cmd.ExecuteReaderAsync();
        while (await r.ReadAsync())
            list.Add(new AdmissionRecord {
                Id = r.GetInt32(0), PatientId = r.GetInt32(1),
                PatientName = r.GetString(2),
                Disease = r.IsDBNull(3) ? "" : r.GetString(3),
                Doctor = r.IsDBNull(4) ? "" : r.GetString(4),
                AdmissionDate = r.GetDateTime(5), Status = r.GetString(6)
            });
        return list;
    }

    public async Task SaveAdmissionAsync(int patientId, DateTime date, string status)
    {
        const string sql = @"
        IF EXISTS(SELECT 1 FROM Admissions WHERE PatientId=@pid AND AdmissionDate=@date)
            UPDATE Admissions SET Status=@status WHERE PatientId=@pid AND AdmissionDate=@date
        ELSE
            INSERT INTO Admissions(PatientId,AdmissionDate,Status) VALUES(@pid,@date,@status)";
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.AddWithValue("@pid", patientId);
        cmd.Parameters.Add("@date", SqlDbType.Date).Value = date.Date;
        cmd.Parameters.AddWithValue("@status", status);
        await cmd.ExecuteNonQueryAsync();
    }

    public async Task<int> PatientCountAsync()
    {
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand("SELECT COUNT(*) FROM Patients", c);
        return (int)await cmd.ExecuteScalarAsync();
    }

    public async Task<(int admitted, int discharged)> CountAdmissionsAsync(DateTime date)
    {
        const string sql = @"
        SELECT SUM(CASE WHEN Status='Admitted' THEN 1 ELSE 0 END),
               SUM(CASE WHEN Status='Discharged' THEN 1 ELSE 0 END)
        FROM Admissions WHERE AdmissionDate=@d";
        await using var c = Conn(); await c.OpenAsync();
        await using var cmd = new SqlCommand(sql, c);
        cmd.Parameters.Add("@d", SqlDbType.Date).Value = date.Date;
        await using var r = await cmd.ExecuteReaderAsync();
        await r.ReadAsync();
        return (r.IsDBNull(0) ? 0 : r.GetInt32(0), r.IsDBNull(1) ? 0 : r.GetInt32(1));
    }
}
