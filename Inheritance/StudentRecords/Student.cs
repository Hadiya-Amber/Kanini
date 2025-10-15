using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentRecords
{
    internal class Student
    {
        public string Name;
        public int Age;
        public string Grade;

        public Student(string Name,int age,string Grade) {
            this.Name = Name;
            this.Age = age;
            this.Grade = Grade;
        }


    }
}
