using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace contactos
{
    internal class Contacto
    {
        string Name { get; set; }
        int Age { get; set; }
        string PhoneNumber { get; set; }
        public Contacto(string name, int age, string phoneNumber)
        {
            this.Name = name;
            this.Age = age;
            this.PhoneNumber = phoneNumber;
        }
        public override string ToString()
        {
            return Name+" ("+Age+"): "+PhoneNumber;
        }
        public  string Guardar()
        {
            return Name + ";" + Age + ";" + PhoneNumber;
        }
    }
}
