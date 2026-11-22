using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Text.Json;
using System.Linq;

class Program
{
    public static List<Animal> animales = new List<Animal>();
    public static string carpeta = @"./datos/";
    public static string fichero = carpeta+@"/animales.json";
    static void Main(string[] args)
    {
        if (File.Exists(fichero))
            animales = Cargar(fichero);
        menu();
        /*
        animales.Add(new Animal("Caracol", 1));
        animales.Add(new Perro("Tintín", 10));
        animales.Add(new Gato("Negrita", 5));
        animales.ForEach(a => Console.WriteLine(a));
        Console.WriteLine();
        Guardar("animales.json", animales);
        animales = Cargar("animales.json");
        animales.ForEach(a => Console.WriteLine(a)); 
        */
    }
    public static void menu()
    {
        string op;
        do
        {
            Console.WriteLine("1 - Poblar: ");
            Console.WriteLine("2 - Guardar: ");
            Console.WriteLine("3 - Cargar");
            Console.WriteLine("4 - Listar");
            Console.WriteLine("5 - Borrar fichero");
            Console.WriteLine("0 - Salir");
            op = Console.ReadLine();
            switch (op)
            {
                case "1":
                    Poblar();
                    break;
                case "2":
                    if (!Directory.Exists(carpeta))
                        Directory.CreateDirectory(carpeta);
                    animales.Sort();
                    Guardar(fichero, animales);
                    break;
                case "3":
                    List<Animal> animales2 = Cargar(fichero);
                    animales2.ForEach(a =>
                    {
                        if (!animales.Contains(a))
                                animales.Add(a);
                    });
                    break;
                case "4":
                    animales.ForEach(a => Console.WriteLine(a));
                    break;
                case "5":
                    if (File.Exists(fichero))
                        File.Delete(fichero);
                    break;
                default:
                    break;
            }
        } while (op != "0");
    }
    public static void Poblar()
    {
        int edad;
        string nombre;
        do
        {
            Console.WriteLine("Nombre: ");
            nombre = Console.ReadLine();
            if (nombre.Length == 0)
                break;
            Console.WriteLine("Edad: ");
            while (!Int32.TryParse(Console.ReadLine(), out edad)) ;
            animales.Add(new Animal(nombre, edad));
        } while (true);
        Listar();
    }
    public static void Guardar(string fichero, List<Animal> objetos)
    {
        string jsonString = JsonSerializer.Serialize(objetos);
        File.WriteAllText(fichero, jsonString);
    }
    public static List<Animal> Cargar(string fichero)
    {
        string jsonString = File.ReadAllText(fichero);
        List<Animal> animales = JsonSerializer.Deserialize<List<Animal>>(jsonString);
        return (animales);
    }
    public static void Listar()
    {
        animales.ForEach(a => Console.WriteLine(a));
    }
}

public class Animal: IComparable<Animal> , IEquatable<Object> 
{
    public string Nombre { set; get; }
    public int Peso { set; get; }
    public Animal()    {
    }
    public Animal(string nombre, int peso)    {
        this.Nombre = nombre;
        this.Peso = peso;
    }
    public override string ToString()    {
        return (this.GetType().Name +" - "+ Nombre+" - "+Peso);
    }
    public int CompareTo(Animal otroAnimal)
    {
        return (this.Nombre.CompareTo(otroAnimal.Nombre));
    }
    public override bool Equals(Object obj)
    {
        return obj is Animal animal &&
               Nombre == animal.Nombre;
    }
    public override int GetHashCode()
    {
        return HashCode.Combine(Nombre);
    }
}
public class Gato : Animal{
    public Gato(string nombre, int peso) : base(nombre, peso)    {
    }
}
public class Perro : Animal{
     public Perro(string nombre, int peso) :base(nombre, peso)    {   
    }
}