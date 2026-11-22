using System;
using System.Xml.Serialization;
using System.IO;
using System.Collections.Generic;

namespace xml_serializar_clases_derivadas {

    class Program
    {
        static List<Persona> personas = new List<Persona>();
        static string fichero = "../../../personas.xml";

        static void Main(string[] args)
        {
            Poblar();
            Guardar(fichero, personas);
            Cargar(fichero).ForEach(x => Console.WriteLine(x));
        }
        public static void Poblar()
        {
            personas.Add(new Profesor("Juan", "Pérez", "Matemáticas"));
            personas.Add(new Alumno("Pedro", "Domeq", "1º DAM"));
            personas.Add(new PersonalAdministrativo("Manuela", "Vargas", new DateTime(1967, 10, 31)));
        }
        public static void Guardar(string fichero, List<Persona> objetos)
        {
            StreamWriter stream = new StreamWriter(fichero);

            //añadimos un array al constructor con las clases derivadas
            XmlSerializer Serializer = new XmlSerializer(typeof(List<Persona>),
                new Type[] { typeof(Alumno), typeof(Profesor), typeof(PersonalAdministrativo) });
            Serializer.Serialize(stream, objetos);
            stream.Close();
        }
        public static List<Persona> Cargar(string fichero)
        {
            //añadimos un array al constructor con las clases derivadas
            XmlSerializer serializer = new XmlSerializer(typeof(List<Persona>),
            new Type[] { typeof(Alumno), typeof(Profesor), typeof(PersonalAdministrativo) });
            Stream stream = new FileStream(fichero, FileMode.Open);
            List<Persona> personas = (List<Persona>)serializer.Deserialize(stream);
            stream.Close();
            return (personas);
        }
    }
    public abstract class Persona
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
            return (this.GetType().Name+";"+this.Nombre + ";" + this.Apellidos);
        }
    }
    public class Alumno : Persona
    {
        public string Curso { get; set; }

        public Alumno(){ }
        public Alumno(string nombre, string apellidos, string curso) : base(nombre, apellidos)
        {
            this.Curso = curso;
        }
        public override string ToString()
        {
            return (base.ToString()+";"+ this.Curso);
        }
    }
    public class Profesor : Persona
    {
        public string Departamento { get; set; }

        public Profesor()   { }
        public Profesor(string nombre, string apellidos,string departamento) :base(nombre, apellidos)
        {
            this.Departamento = departamento;
        }
        public override string ToString()
        {
            return (base.ToString() + ";" + this.Departamento);
        }
    }
    public class PersonalAdministrativo : Persona
    {
        public DateTime FechaNacimiento { get; set; }

        public PersonalAdministrativo() { }
        public PersonalAdministrativo(string nombre, string apellidos, DateTime fechaNacimiento) : base(nombre, apellidos)
        {
            this.FechaNacimiento = fechaNacimiento;
        }
        public override string ToString()
        {
            return (base.ToString() + ";" + this.FechaNacimiento);
        }
    }
}