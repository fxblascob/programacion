using System;
using System.IO;

class Ejemplo_09_06a
{
	 public static void Main()
	 {

        String[] drives = Environment.GetLogicalDrives();
        Console.WriteLine("Unidades lógicas: " + String.Join(", ", drives));
        DriveInfo[] infoDrives = DriveInfo.GetDrives();
			
		
		foreach (DriveInfo d in infoDrives) {
            Console.WriteLine("Drive {0}", d.Name);
            Console.WriteLine("  Drive type: {0}", d.DriveType);
            if (d.IsReady == true)
            {
                Console.WriteLine("  Volume label: {0}", d.VolumeLabel);
                Console.WriteLine("  File system: {0}", d.DriveFormat);
                Console.WriteLine(
                    "  Available space to current user:{0, 15} bytes",
                    d.AvailableFreeSpace);

                Console.WriteLine(
                    "  Total available space:          {0, 15} bytes",
                    d.TotalFreeSpace);

                Console.WriteLine(
                    "  Total size of drive:            {0, 15} bytes ",
                    d.TotalSize);
            }
        }
	}
}
