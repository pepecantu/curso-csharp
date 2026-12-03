using Microsoft.Extensions.Primitives;
using System;
using System.Diagnostics.SymbolStore;
using System.Security.AccessControl;

namespace Herencia
{
    class Program
    {
        static void Main(string[] args)
        {
            Doctor doctor1 = new Doctor("Juan", 40, "cardiologo");
            Console.WriteLine(doctor1.GetInfo());
            Console.WriteLine(doctor1.GetData());

            Dev dev1 = new Dev("José", 70, "c#");
            Console.WriteLine(dev1.GetInfo());
            Console.WriteLine(dev1.GetData());

            Student student1 = new Student("santiago", 13, "Ingenieria");
            Console.WriteLine(student1.GetInfo());
            Console.WriteLine(student1.GetData());
            
        }
    }

    class People
    {
        private string _name;
        private int _age;

        public People(string name, int age)
        {
            _name = name;
            _age = age;
        }

        public string GetInfo()
        {
            return _name + " " + _age;
        }
    }

    class Doctor : People
    {
        private string _speciality;
        public Doctor (string name, int age, string speciality) : base(name, age)
        {
            _speciality = speciality;
        }

        public string GetData()
        {
            return GetInfo() + " " + _speciality;
        }
    }
    
    class Dev : People
    {
        private string _language;

        public Dev(string name, int age, string language ) : base (name, age)
        {
            _language = language;
        }

        public string GetData()
        {
            return GetInfo() + " " + _language;
        }
    }

    class Student : People
    {
        private string _carrera;

        public Student(string name, int age, string carrera) : base (name, age)
        {
            _carrera = carrera;
        }

        public string GetData()
        {
            return GetInfo() + " " + _carrera;
        }
    }
}