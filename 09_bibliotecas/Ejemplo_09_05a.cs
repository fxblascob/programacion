using System;
using System.Diagnostics;
class Ejemplo_09_05a
{
	 static void Main()
	 {
		 Console.WriteLine("Lanzando el bloc de notas...");
		 Process proc = Process.Start("notepad.exe","fichero.txt");
		 Console.WriteLine("Esperando a que se cierre...");
		 proc.WaitForExit(2000);
		 Console.WriteLine("Terminado!");
	 }
}
