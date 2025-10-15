//using System;

//namespace Day2
//{
//    class Manager : Department
//    {
//        public string managerName;

//        public Manager(int id, string name,string dname,string mgrname) : base(id, name, dname)
//        {
//            managerName = mgrname;
//        }

//        public override void Display()
//        {
//            base.Display();
//            Console.WriteLine("Manager name: " + managerName);
//        }

//        //public void GetManagerDetails()
//        //{
//        //    Console.WriteLine("Enter Manager Level:");
//        //    managerName = Console.ReadLine();
//        //}

//        //public void DisplayManager()
//        //{
//        //    Console.WriteLine("Manager name: " + managerName);
//        //}

//        static void a()
//        {
//            Console.WriteLine("Enter Employee ID:");
//            int id = int.Parse(Console.ReadLine());

//            Console.WriteLine("Enter Employee Name:");
//            string name = Console.ReadLine();

//            Console.WriteLine("Enter Department Name:");
//            string dname = Console.ReadLine();

//            Console.WriteLine("Enter Manager Level:");
//            string mgrLevel = Console.ReadLine();

//            Manager mgr = new Manager(id, name, dname, mgrLevel);

//            Console.WriteLine("Manager Details");
//            mgr.Display();
           
//        }
//    }
//}