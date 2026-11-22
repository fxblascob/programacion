using System;
using System.Collections.Generic;
using System.Text;

class Pato :Animal
{
    public bool Vuela { get; set; }
    public Pato() { }
    public Pato(string nombre, string clase, int peso, bool vuela) : base(nombre, clase, peso)
    {
        Vuela = vuela;
    }

    public override string ToString()
    {
        return base.ToString() + " - " + this.Vuela;
    }
}
