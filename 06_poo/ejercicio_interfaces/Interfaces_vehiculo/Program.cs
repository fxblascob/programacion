using System;
using System.Linq;
public class InterfacesVehiculos
{
    public static void Main(string[] args)
    {
        Coche[] coches = new Coche[5];
        coches[0] = new Coche("Seat", "Ibiza", 0);
        coches[1] = new Coche("Peugeot", "Partner", 10);
        coches[2] = new Coche("Toyota", "Land Cruiser", 5);
        coches[3] = new Coche("Renault", "Expres", 20);
        coches[4] = new Coche("Mercedes", "Clase A", 0);

        for (int i = 0; i< 5; i++)
        {
            coches[i].Conducir();
            if (coches[i].Gasolina == 0)
            {
                Console.WriteLine("Introduce la cantidad de gasolina a repostar");
                int gasolina = int.Parse(Console.ReadLine());
                coches[i].Repostar(gasolina);
                coches[i].Conducir();
            }
        }
        
    }
}