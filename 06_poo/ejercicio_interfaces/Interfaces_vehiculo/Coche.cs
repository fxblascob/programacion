using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class Coche : IVehiculo
{
    public string Marca { get; set; }
    public string Modelo { get; set; }
    public int Gasolina { get; set; }

    public Coche(string marca, string modelo, int fuel)
    {
        this.Marca = marca;
        this.Modelo = modelo;
        this.Gasolina = fuel;
    }
    public void Conducir()
    {
        if (Gasolina > 0)
        {
            Console.WriteLine("Conduciendo -> "+this.ToString());
        }
        else
        {
            Console.WriteLine("No hay gasolina -> "+this.ToString());
        }
    }
    public void Repostar(int cantidad)
    {
        Gasolina += cantidad;
    }
    public override string ToString()
    {
        return this.Marca + " - " + this.Modelo + " Deposito de gasolina: " + this.Gasolina;
    }

}

