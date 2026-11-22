using System;
using System.IO;

namespace ComandanteNorton
{
    /* Programa que simula un gestor de archivos tipo Comandante Norton, en modo consola */
    class Program
    {
        // Actualiza el elemento seleccionado del listado de directorios y ficheros, incrementando o decrementando la posición del elemento actualmente seleccionado
        public static void ActualizarPosicion(DirectoryInfo[] directorios, FileInfo[] ficheros, ref int posicion, int offset, int incremento)
        {
            int total = directorios.Length + ficheros.Length;
 
            // Ponemos en blanco el anterior fichero/directorio
            Console.ForegroundColor = ConsoleColor.White;
            Console.SetCursorPosition(0, posicion);
            if (posicion == 0 && offset == 0)
                Console.Write("<..>");
            else if (posicion + offset <= directorios.Length)
                Console.Write("<" + directorios[posicion + offset - 1].Name + ">");
            else
                Console.Write(ficheros[posicion + offset - 1 - directorios.Length].Name);

            // Ponemos en rojo el nuevo
            Console.ForegroundColor = ConsoleColor.Red;
            posicion += incremento;
            Console.SetCursorPosition(0, posicion);
            if (posicion == 0 && offset == 0)
                Console.Write("<..>");
            else if (posicion + offset <= directorios.Length)
                Console.Write("<" + directorios[posicion + offset - 1].Name + ">");
            else
                Console.Write(ficheros[posicion + offset - 1 - directorios.Length].Name);
        }

        // Cambia el directorio actual a otro seleccionado (si se ha seleccionado un directorio)
        public static void CambiarDirectorio(ref DirectoryInfo[] directorios, ref FileInfo[] ficheros, ref int posicion, ref int offset, ref DirectoryInfo dirActual)
        {
            // Cambiamos al directorio indicado, o salimos si no hemos pulsado Intro sobre un directorio
            if (posicion == 0 && offset == 0)
                dirActual = dirActual.Parent;
            else if (posicion + offset <= directorios.Length)
                dirActual = directorios[posicion + offset - 1];
            else
                return;
            // Una vez sabemos que es un directorio, tomamos sus carpetas y archivos, nos ponemos al principio y mostramos las X primeras
            directorios = dirActual.GetDirectories();
            ficheros = dirActual.GetFiles();
            offset = 0;
            posicion = 0;
            Mostrar(directorios, ficheros, offset);
            ActualizarPosicion(directorios, ficheros, ref posicion, offset, 0);
        }

        // Muestra los directorios y ficheros de la carpeta actual
        public static void Mostrar_copia(DirectoryInfo[] directorios, FileInfo[] ficheros, int offset)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            int filas = 0;
            int contador = offset;
            if (offset == 0)
            {
                Console.WriteLine("<..>");
                contador++;
                filas++;
            }
            for (; contador <= directorios.Length && filas < 24; contador++)
            {
                Console.WriteLine("<" + directorios[contador - 1].Name + ">");
                filas++;
            }
            for (; contador <= directorios.Length + ficheros.Length && filas < 24; contador++)
            {
                Console.WriteLine(ficheros[contador - directorios.Length - 1].Name);
                filas++;
            }
        }
        public static void Mostrar(DirectoryInfo[] directorios, FileInfo[] ficheros, int offset, int posx = 0)
        {
            //Console.Clear();
            Console.ForegroundColor = ConsoleColor.White;
            int filas = 0;
            int contador = offset;
            if (offset == 0)
            {
                Console.SetCursorPosition(posx, filas);
                Console.WriteLine("<..>");
                contador++;
                filas++;
            }
            for (; contador <= directorios.Length && filas < 24; contador++)
            {
                Console.SetCursorPosition(posx, filas);
                Console.WriteLine("<" + directorios[contador - 1].Name + ">");
                filas++;
            }
            for (; contador <= directorios.Length + ficheros.Length && filas < 24; contador++)
            {
                Console.SetCursorPosition(posx, filas);
                Console.WriteLine(ficheros[contador - directorios.Length - 1].Name);
                filas++;
            }

        }
            // Programa principal
        static void Main(string[] args)
        {
            // Directorio actual, y listado de ficheros y directorios del mismo
            DirectoryInfo dirActual = new DirectoryInfo(".");
            FileInfo[] ficheros = dirActual.GetFiles();
            DirectoryInfo[] directorios = dirActual.GetDirectories();
            // Posicion del fichero seleccionado en pantalla (de 0 a 23), y desplazamiento (paginación, de 24 en 24)
            int pos = 0, offset = 0;
            // Flag para ver si hemos terminado (pulsando Escape)
            bool terminado = false;
            Console.Clear();
            // Mostramos el directorio actual en un panel y y nos posicionamos en el primero
            Mostrar(directorios, ficheros, offset,0);
            Mostrar(directorios, ficheros, offset,40);
            ActualizarPosicion(directorios, ficheros, ref pos, offset, 0);

            do
            {
                if (Console.KeyAvailable)
                {
                    // Capturamos la tecla pulsada sin que se vea en pantalla (true)
                    ConsoleKeyInfo tecla = Console.ReadKey(true);
                    // Seleccionamos el elemento superior, o pasamos a la página anterior si llegamos arriba del todo
                    if (tecla.Key == ConsoleKey.UpArrow)
                    {
                        if (pos > 0)
                            ActualizarPosicion(directorios, ficheros, ref pos, offset, -1);
                        else if (offset > 0)
                        {
                            offset -= 24;
                            pos = 23;
                            Mostrar(directorios, ficheros, offset);
                            ActualizarPosicion(directorios, ficheros, ref pos, offset, 0);
                        }

                    }
                    // Seleccionamos el elemento inferior, o pasamos a la página siguiente si llegamos al final de la consola
                    else if (tecla.Key == ConsoleKey.DownArrow)
                    {
                        if (pos < 23 && offset + pos < ficheros.Length + directorios.Length)
                            ActualizarPosicion(directorios, ficheros, ref pos, offset,  1);
                        else if (offset + pos < ficheros.Length + directorios.Length)
                        {
                            offset += 24;
                            pos = 0;
                            Mostrar(directorios, ficheros, offset);
                            ActualizarPosicion(directorios, ficheros, ref pos, offset, 0);
                        }
                    }
                    // Cambiamos al directorio seleccionado
                    else if (tecla.Key == ConsoleKey.Enter)
                        CambiarDirectorio(ref directorios, ref ficheros, ref pos, ref offset, ref dirActual);
                    else if (tecla.Key == ConsoleKey.Escape)
                        terminado = true;
                }
            } while (!terminado);
        }
    }
}
