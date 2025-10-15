using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Day2
{
    internal class Heirarchy
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Enter manager id");
            int mId=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter manager name");
            string mName=Console.ReadLine();
            Console.WriteLine("Enter developer id");
            int dId=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter developer name");
            string dName=Console.ReadLine();
            Console.WriteLine("Enter intern name");
            string name=Console.ReadLine();

            Console.WriteLine("Developer details");
            Developer dev = new Developer(mId,mName,dId,dName);
            dev.display();

            Console.WriteLine("Intern details");
            Intern intern = new Intern(mId,mName,name);
            intern.display();

        }
    }
    class Manager
    {
        public int managerId;
        public string managerName;
        public Manager(int mId, string mName)
        {
            managerId = mId;
            managerName = mName;
        }
        public virtual void display()
        {
            Console.WriteLine("Enter the manager id" + managerId);
            Console.WriteLine("Enter the manager name" + managerName);
        }

    }

    class Developer : Manager
    {
        public int developerId;
        public string developerName;

        public Developer(int mId, string mName, int dId, string dName) : base(mId, mName)
        {
            developerId = dId;
            developerName = dName;
        }

        public override void display()
        {
            base.display();
            Console.WriteLine("Enter developer id" + developerId);
            Console.WriteLine("Enter developer name"+developerName);
        }
    }

    class Intern : Manager
    {
        public string internName;


        public Intern(int mId, string mName, string name) : base(mId, mName)
        {
            internName = name;
        }

        public override void display()
        {
            base.display();
            Console.WriteLine("Enter the intern name" + internName);
        }
        
    }       
        
}

