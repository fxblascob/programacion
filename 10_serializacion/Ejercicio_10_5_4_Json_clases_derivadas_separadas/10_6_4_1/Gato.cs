using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;


class Gato : Animal
{
    public string Color { get; set; }

    public Gato() { }

    public Gato(string nombre, string especie, int peso, string color) : base(nombre, especie, peso)
    {
        Color = color;
    }

    public override string ToString()
    {
        return base.ToString() + " - " + this.Color;
    }
}

