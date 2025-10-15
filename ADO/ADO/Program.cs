using Microsoft.Data.SqlClient;
using System.Data;
internal class Program
{
static SqlConnection conn;
static SqlCommand cmd;
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter the operation to be performed: 1.Create 2.Insert 3.Update 4.Delete");
        int ch = Convert.ToInt32(Console.ReadLine());
        string choice;
        do
        {
            switch (ch)
            {
                case 1:
                    create();
                    break;
                case 2:
                    insert();
                    break;
                case 3:
                    display();
                    break;
                case 4:
                    update();
                    break;
                case 5:
                    delete();
                    break;
                default:
                    Console.WriteLine("Enter the correct choice");
                    break;


            }
            Console.WriteLine("Do you want to continue(yes/no)");
            choice = Console.ReadLine();
        } while (choice.ToLower().Equals("yes"));     
       
      
    }
    static void getConn()
    {
        conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
        conn.Open();
    }
    static void create()
    {
        SqlConnection conn = new SqlConnection("server=LAPTOP-R68LUJKV\\SQLExpress;database=DAY2;integrated security=true;trustservercertificate=true;");
        conn.Open();
        SqlCommand cmd = new SqlCommand("create table Product1(ProId int primary key,ProName varchar(30),Price decimal)", conn);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Table created");
        conn.Close();
    }

    static void insert()
    {
        getConn();
        Console.WriteLine("Enter the product details(id,name,price):");
        int id=int.Parse(Console.ReadLine());
        string name=Console.ReadLine();
        decimal price=decimal.Parse(Console.ReadLine());
        SqlCommand cmd = new SqlCommand("insert into Product values(@pid,@pname,@pprice)", conn);
        cmd.Parameters.AddWithValue("@pid", id);
        cmd.Parameters.AddWithValue("@pname", name);
        cmd.Parameters.AddWithValue("@pprice",price);
        cmd.ExecuteNonQuery();
        Console.WriteLine("values inserted");
        conn.Close();
    }

    static void update()
    {
        getConn();
        Console.WriteLine("Enter the product id to update:");
        int id = int.Parse(Console.ReadLine());
        Console.WriteLine("Enter new name:");
        string name = Console.ReadLine();
        Console.WriteLine("Enter new price:");
        decimal price = decimal.Parse(Console.ReadLine());

        SqlCommand cmd = new SqlCommand("update Product set ProName=@name, Price=@price where ProId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@price", price);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Record updated");
        conn.Close();
    }

    static void delete()
    {
        getConn();
        Console.WriteLine("Enter the product id to delete:");
        int id = int.Parse(Console.ReadLine());

        SqlCommand cmd = new SqlCommand("delete from Product where ProId=@id", conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.ExecuteNonQuery();
        Console.WriteLine("Record deleted");
        conn.Close();
    }

    static void display()
    {
        getConn();
        cmd = new SqlCommand("select * from Product", conn);
        SqlDataReader sdr=cmd.ExecuteReader();
        while (sdr.Read())
        {
            Console.WriteLine(sdr[0].ToString() + sdr[1].ToString() + sdr[2].ToString());
        }
    }
}