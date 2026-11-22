using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

// Los atributos van en la clase BASE, indicando las clases derivadas

[JsonDerivedType(typeof(Perro), typeDiscriminator: nameof(Perro))]
[JsonDerivedType(typeof(Gato), typeDiscriminator: nameof(Gato))]
[JsonDerivedType(typeof(Pato), typeDiscriminator: nameof(Pato))]

abstract class  Animal : IComparable<Animal>
{
    public string Nombre { get; set; }
    public string Clase { get; set; }
    public int Peso { get; set; }
    public Animal() { }
    public Animal(string nombre, string clase, int peso)
    {
        Nombre = nombre;
        Clase = clase;
        Peso = peso;
    }
    public override string ToString()
    {
        return (this.GetType().Name + " - " + this.Nombre + " - " + this.Clase + " - " + this.Peso);
    }

    public int CompareTo(Animal? obj)
    {
        return this.Clase.CompareTo(obj.Clase) == 0 ? this.Nombre.CompareTo(obj.Nombre) : this.Clase.CompareTo(obj.Clase);
    }
}
