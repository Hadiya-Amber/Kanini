using StudentRecords;

internal class Program
{
    private static void Main(string[] args)
    {
        Console.WriteLine("Enter student's name : ");
        string name=Console.ReadLine();
        Console.WriteLine("Enter student's age");
        int age=Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter student's grade : ");
        string grade=Console.ReadLine();

        Student s=new Student(name,age,grade);
        Console.WriteLine("Student name : " + name);
        Console.WriteLine("Student age : " + age);
        Console.WriteLine("Student grade : " + grade);
    }
}