using KaniniTrainingTracker.Models;
using Microsoft.Data.SqlClient;

namespace KaniniTrainingTracker.Repository

{
    public class TrainingRepository : ITrainingRepository
    {
        private readonly string _connectionString;

        public TrainingRepository(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public List<TrainingSession> GetAllSessions()
        {
            List<TrainingSession> sessions = new();
            using SqlConnection conn = new(_connectionString);
            string query = "SELECT * FROM TrainingSessions";
            SqlCommand cmd = new(query, conn);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                sessions.Add(new TrainingSession
                {
                    SessionID = (int)reader["SessionID"],
                    Title = reader["Title"].ToString(),
                    Category = reader["Category"].ToString(),
                    Date = (DateTime)reader["Date"]
                });
            }
            return sessions;
        }

        public List<Employee> GetEmployeesBySession(string title)
        {
            List<Employee> list = new();
            using SqlConnection conn = new(_connectionString);
            string query = @"SELECT e.EmployeeID, e.Name, e.Department
                         FROM Employees e
                         JOIN EmployeeTrainings et ON e.EmployeeID = et.EmployeeID
                         JOIN TrainingSessions ts ON ts.SessionID = et.SessionID
                         WHERE ts.Title = @Title";
            SqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@Title", title);
            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                list.Add(new Employee
                {
                    EmployeeID = (int)reader["EmployeeID"],
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString()
                });
            }
            return list;
        }
        public List<(Employee Employee, int Score, string SessionTitle)> GetTopScorers()
        {
            var list = new List<(Employee, int, string)>();
            using SqlConnection conn = new(_connectionString);
            string query = @"
        SELECT TOP 3 e.EmployeeID, e.Name, e.Department, et.Score, ts.Title
        FROM Employees e
        JOIN EmployeeTrainings et ON e.EmployeeID = et.EmployeeID
        JOIN TrainingSessions ts ON ts.SessionID = et.SessionID
        ORDER BY et.Score DESC";

            using SqlCommand cmd = new(query, conn);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var emp = new Employee
                {
                    EmployeeID = (int)reader["EmployeeID"],
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString()
                };
                int score = (int)reader["Score"];
                string title = reader["Title"].ToString();
                list.Add((emp, score, title));
            }
            return list;
        }
        public TrainingSession? GetSessionById(int id)
        {
            using SqlConnection conn = new(_connectionString);
            string query = "SELECT * FROM TrainingSessions WHERE SessionID = @id";
            using SqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@id", id);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new TrainingSession
                {
                    SessionID = (int)reader["SessionID"],
                    Title = reader["Title"].ToString(),
                    Category = reader["Category"].ToString(),
                    Date = (DateTime)reader["Date"]
                };
            }
            return null;
        }

        public List<(Employee Employee, int Score)> GetAttendeesWithScores(int sessionId)
        {
            var list = new List<(Employee, int)>();
            using SqlConnection conn = new(_connectionString);
            string query = @"
        SELECT e.EmployeeID, e.Name, e.Department, et.Score
        FROM Employees e
        JOIN EmployeeTrainings et ON e.EmployeeID = et.EmployeeID
        WHERE et.SessionID = @id";

            using SqlCommand cmd = new(query, conn);
            cmd.Parameters.AddWithValue("@id", sessionId);
            conn.Open();
            using SqlDataReader reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                var emp = new Employee
                {
                    EmployeeID = (int)reader["EmployeeID"],
                    Name = reader["Name"].ToString(),
                    Department = reader["Department"].ToString()
                };
                int score = (int)reader["Score"];
                list.Add((emp, score));
            }
            return list;
        }

    }
}