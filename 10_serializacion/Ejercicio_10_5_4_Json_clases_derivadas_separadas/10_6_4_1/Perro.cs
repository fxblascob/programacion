using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

class Perro : Animal
{
    public string Raza { get; set; }
    public Perro() { }
    public Perro(string nombre, string especie, int peso, string raza) : base(nombre, especie, peso)
    {
        Raza = raza;
    }

    public override string ToString()
    {
        return base.ToString() + " - " + this.Raza;
    }
}

