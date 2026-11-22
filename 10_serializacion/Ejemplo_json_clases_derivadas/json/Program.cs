using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace json
{
    class Program
    {
        static void Main(string[] args)
        {
            List<Persona> personas = new List<Persona>();
            personas.Add(new Persona("Pedro", "Domeq"));
            personas.Add(new Profesor("Juan", "Pérez", "Matemáticas"));
            personas.Add(new Alumno("Pedro", "Domeq", "1º DAM"));
            Guardar("../../../personas.json", personas);
            personas = Cargar("../../../personas.json");
            if (personas != null) personas.ForEach(x => Console.WriteLine(x));
        }
        public static void Guardar(string fichero, List<Persona> objetos)
        {
            try
            {
                JsonSerializerOptions options = new JsonSerializerOptions
                {
                    WriteIndented = true
                };
                string jsonString = JsonSerializer.Serialize<List<Persona>>(objetos,options);
                File.WriteAllText(fichero, jsonString);
            }
            catch (Exception e) { Console.WriteLine(" Error al Guardar() " + e.Message); Console.WriteLine(e.InnerException); }
        }
        public static List<Persona> Cargar(string fichero)
        {
            try
            {
                string jsonString = File.ReadAllText(fichero);
                List<Persona> personas = JsonSerializer.Deserialize<List<Persona>>(jsonString);
                return (personas);
            }
            catch (Exception e) { Console.WriteLine(" Error al Cargar() " + e.Message); Console.WriteLine(e.InnerException); return (null); }
        }
    }

    [JsonDerivedType(typeof(Persona), typeDiscriminator: nameof(Persona))]
    [JsonDerivedType(typeof(Alumno), typeDiscriminator: nameof(Alumno))]
    [JsonDerivedType(typeof(Profesor), typeDiscriminator: nameof(Profesor))]

    public  class Persona
    {
        public string Nombre { get; set; }
        public string Apellidos { get; set; }
        //public Persona()        {        }
        public Persona(string nombre, string apellidos)     {
            Nombre = nombre;
            Apellidos = apellidos;
        }
        public override string ToString()   {
            return (this.GetType().Name + ";" + this.Nombre + ";" + this.Apellidos);
        }
    }
    public class Alumno : Persona
    {
        public string Curso { get; set; }

        public Alumno(string nombre, string apellidos, string curso) : base(nombre, apellidos)     {
            this.Curso = curso;
        }
        public override string ToString()    {
            return (base.ToString() + ";" + this.Curso);
        }
    }
    public class Profesor : Persona  {
        public string Departamento { get; set; }

        public Profesor(string nombre, string apellidos, string departamento) : base(nombre, apellidos)   {
            this.Departamento = departamento;
        }
        public override string ToString()    {
            return (base.ToString() + ";" + this.Departamento);
        }
    }
}
