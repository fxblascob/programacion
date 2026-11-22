using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;


class Program
{
	static List<Persona> personas = new List<Persona>();
	static string fichero = "../../../personas.json";

    static void Main(string[] args)
	{
		Poblar();
		Guardar(fichero, personas);
		personas = Cargar(fichero);
		personas.ForEach(p => Console.WriteLine(p));
	}
	private static void Poblar()
	{
        personas.Add(new Persona("Juan", "Pérez"));
        personas.Add(new Persona("Pedro", "Domeq"));
    }
	public static void Guardar(string fichero, List<Persona> objetos)
	{
		string jsonString =  JsonSerializer.Serialize(objetos);
		File.WriteAllText(fichero, jsonString);
	}
	public static List<Persona> Cargar(string fichero)
	{
		string jsonString = File.ReadAllText(fichero);
		List<Persona> personas = JsonSerializer.Deserialize<List<Persona>>(jsonString);
		return (personas);
	}
}
public class Persona
{
	public string Nombre { get; set; }
	public string Apellidos { get; set; }

	public Persona()	{}
	public Persona(string nombre, string apellidos)
	{
		Nombre = nombre;
		Apellidos = apellidos;
	}
	public override string ToString()
	{
		return (this.Nombre + ", " + this.Apellidos);
	}
}