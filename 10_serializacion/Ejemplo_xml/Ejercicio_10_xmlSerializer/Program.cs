using System;
using System.Xml.Serialization;
using System.IO;
using System.Collections.Generic;

namespace Ejercicio_10_xmlSerializer
{
    class Program
    {
        static void Main(string[] args)
        {
			List<Persona> personas = new List<Persona>();
			personas.Add(new Persona("Juan","Pérez"));
			personas.Add(new Persona("Pedro", "Domeq"));

			Guardar("personas.xml", personas);
			personas = Cargar("personas.xml");
			foreach (Persona p in personas)
				Console.WriteLine(p);
		}
		public static void Guardar(string fichero, List<Persona> objetos)
		{
			StreamWriter stream = new StreamWriter("personas.xml");
			XmlSerializer Serializer = new XmlSerializer(typeof(List<Persona>));
			Serializer.Serialize(stream, objetos);
			stream.Close();
		}
		public static List<Persona> Cargar(string fichero)
		{
			XmlSerializer serializer = new XmlSerializer(typeof(List<Persona>));
			Stream stream = new FileStream(fichero,FileMode.Open);
			List<Persona> personas = (List<Persona>)serializer.Deserialize(stream);
			stream.Close();
			return (personas);

		}
	}
	//[Serializable]
	public class Persona
	{
		public string Nombre { get; set; }
		public string Apellidos { get; set; }

        public Persona()
        {
        }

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
}
