using Microsoft.Data.SqlClient;

internal class Program
{
    static SqlConnection conn;
    static SqlCommand cmd;
    private static void Main(string[] args)
    {
        string choice;
        do
        {
            Console.WriteLine("\nChoose Operation:");
            Console.WriteLine("1. Create Table");
            Console.WriteLine("2. Insert Student");
            Console.WriteLine("3. Display All Students");
            Console.WriteLine("4. Update Student");
            Console.WriteLine("5. Delete Student");
            Console.WriteLine("6. Search by ID");
            Console.WriteLine("7. Filter by Course");
            Console.Write("Enter your choice: ");
            int ch = Convert.ToInt32(Console.ReadLine());

            switch (ch)
            {
                case 1:
                    CreateTable();
                    break;
                case 2:
                    InsertStudent();
                    break;
                case 3:
                    DisplayStudents();
                    break;
                case 4:
                    UpdateStudent();
                    break;
                case 5:
                    DeleteStudent();
                    break;
                case 6:
                    SearchById();
                    break;
                case 7:
                    FilterByCourse();
                    break;
                default:
                    Console.WriteLine("Invalid choice.");
                    break;
            }

            Console.Write("\nDo you want to continue? (yes/no): ");
            choice = Console.ReadLine();

        } while (choice.ToLower() == "yes");
    }
static void GetConnection()
    {
        conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=ASS1;integrated security=true;trustservercertificate=true;");
        conn.Open();
    }
    static void CreateTable()
    {
        GetConnection();             
        SqlCommand cmd = new SqlCommand("create table Students(StudId int primary key,StudName varchar(30),Course varchar(30),Fees decimal)", conn);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Student table created successfully");
        conn.Close();
    }
    static void InsertStudent()
    {
        GetConnection();
        Console.Write("Enter Student ID: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter Course: ");
        string course = Console.ReadLine();

        Console.Write("Enter Fees: ");
        decimal fees = decimal.Parse(Console.ReadLine());

        cmd = new SqlCommand("Insert into Students values(@id, @name, @course, @fees)", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@course", course);
        cmd.Parameters.AddWithValue("@fees", fees);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Student inserted successfully.");
        conn.Close();
    }

    static void DisplayStudents()
    {
        GetConnection();
        cmd = new SqlCommand("Select * from Students", conn);
        SqlDataReader reader = cmd.ExecuteReader();

        Console.WriteLine("\nStudent Records:");
        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader["StudId"]}, Name: {reader["StudName"]}, Course: {reader["Course"]}, Fees: {reader["Fees"]}");
        }
        conn.Close();
    }

    static void UpdateStudent()
    {
        GetConnection();
        Console.Write("Enter Student ID to update: ");
        int id = int.Parse(Console.ReadLine());

        Console.Write("Enter new Name: ");
        string name = Console.ReadLine();

        Console.Write("Enter new Course: ");
        string course = Console.ReadLine();

        Console.Write("Enter new Fees: ");
        decimal fees = decimal.Parse(Console.ReadLine());

        cmd = new SqlCommand("Update Students set StudName=@name, Course=@course, Fees=@fees WHERE StudId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@course", course);
        cmd.Parameters.AddWithValue("@fees", fees);

        cmd.ExecuteNonQuery();
        Console.WriteLine("Student updated successfully.");
        conn.Close();
    }

    static void DeleteStudent()
    {
        GetConnection();
        Console.Write("Enter Student ID to delete: ");
        int id = int.Parse(Console.ReadLine());

        cmd = new SqlCommand("delete from Students where StudId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Student deleted successfully.");
        conn.Close();
    }

    static void SearchById()
    {
        GetConnection();
        Console.Write("Enter Student ID to search: ");
        int id = int.Parse(Console.ReadLine());

        cmd = new SqlCommand("Select * FROM Students where StudId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        SqlDataReader reader = cmd.ExecuteReader();

        if (reader.Read())
        {
            Console.WriteLine($"ID: {reader["StudId"]}, Name: {reader["StudName"]}, Course: {reader["Course"]}, Fees: {reader["Fees"]}");
        }
        else
        {
            Console.WriteLine("Student not found.");
        }
        conn.Close();
    }

    static void FilterByCourse()
    {
        GetConnection();
        Console.Write("Enter Course to filter by (e.g., Java, Python): ");
        string course = Console.ReadLine();

        cmd = new SqlCommand("Select * from Students where Course=@course", conn);
        cmd.Parameters.AddWithValue("@course", course);
        SqlDataReader reader = cmd.ExecuteReader();

        Console.WriteLine($"\nStudents enrolled in {course}:");
        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader["StudId"]}, Name: {reader["StudName"]}, Fees: {reader["Fees"]}");
        }
        conn.Close();
    }
}

