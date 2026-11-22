using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace contactos
{
    internal class Fichero
    {
        public static void Guardar(string nombre, List<Contacto> contactos)
        {
            StreamWriter fichero = new StreamWriter(nombre);
            foreach (Contacto contacto in contactos) {
                fichero.WriteLine(contacto.Guardar());
            }
            fichero.Close();
        }
        public static List<Contacto> Cargar(string nombre)
        {
            List<Contacto> contactos = new List<Contacto>();
            StreamReader fichero;
            string linea;
            if (File.Exists(nombre))
            {
                fichero = File.OpenText(nombre);
                do
                {
                    linea = fichero.ReadLine();
                    if (linea != null)
                    {
                        string[] elem = linea.Split(';');
                        contactos.Add(new(elem[0], Int32.Parse(elem[1]), elem[1]));
                    }

                }
                while (linea != null);
                fichero.Close();
            }
            return contactos;
        }
    }
}
