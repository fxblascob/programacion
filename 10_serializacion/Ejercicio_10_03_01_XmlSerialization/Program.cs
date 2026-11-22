using System;
using System.Xml.Serialization;
using System.IO;
using System.Collections.Generic;


    class Program
    {
        private static List<Persona> personas = new List<Persona>();
		private static string fichero = "../../../personas.xml";

        static void Main(string[] args)
        {
			
            poblar();
			Guardar(fichero, personas);
			Cargar(fichero).ForEach(p => Console.WriteLine(p));
		}
		private static void poblar()
		{
            personas.Add(new Persona("Juan", "Pérez"));
            personas.Add(new Persona("Pedro", "Domeq"));
        }
		public static void Guardar(string fichero, List<Persona> objetos)
		{
			try
			{
                using (StreamWriter stream = new StreamWriter(fichero))
                {
                    XmlSerializer Serializer = new XmlSerializer(typeof(List<Persona>));
                    Serializer.Serialize(stream, objetos);
                }
            }catch(Exception e) { Console.WriteLine(e.Message); }
			
				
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
	

