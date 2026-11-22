using System.Text.Json;

internal class Program
{
    static List<Animal> animales = new List<Animal>();
    static string fichero = "../../../datos/animales.json";

    static void Main(string[] args)
    {
        string op;

        // Asegurar que el directorio existe
        string directorio = Path.GetDirectoryName(fichero);
        if (!Directory.Exists(directorio))
        {
            Directory.CreateDirectory(directorio);
        }

        if (File.Exists(fichero))
        {
            animales = Cargar(fichero);
            Console.WriteLine($"Datos cargados: {animales.Count} animales");
        }
        else
            Poblar();

        do
        {
            Console.WriteLine("\n--- MENÚ PRINCIPAL ---");
            Console.WriteLine("0. Salir");
            Console.WriteLine("1. Listar");
            Console.WriteLine("2. Guardar");
            Console.WriteLine("3. Borrar archivo");
            Console.WriteLine("4. Añadir");
            Console.WriteLine("5. Buscar");

            op = PedirString("Opción: ");

            switch (op)
            {
                case "1":
                    if (animales.Count == 0)
                        Console.WriteLine("No hay animales para listar");
                    else
                        animales.ForEach(a => Console.WriteLine(a));
                    break;
                case "2":
                    Guardar(fichero, animales);
                    break;
                case "3":
                    Borrar(fichero);
                    break;
                case "4":
                    Anyadir(animales);
                    break;
                case "5":
                    Buscar(animales);
                    break;
                case "0":
                    Console.WriteLine("¡Hasta luego!");
                    break;
                default:
                    Console.WriteLine("Opción no válida");
                    break;
            }
        } while (op != "0");
    }

    public static void Anyadir(List<Animal> animales)
    {
        string nombre, especie, op;
        int peso;

        do
        {
            op = PedirString("Tipo de animal:\n1 Perro\n2 Gato\n3 Pato");
        } while (op != "1" && op != "2" && op != "3");

        nombre = PedirString("Nombre: ");
        especie = PedirString("Clase/especie: ");

        // CORRECCIÓN: Bucle while para peso válido
        while (!int.TryParse(PedirString("Peso (kg): "), out peso) || peso <= 0)
        {
            Console.WriteLine("Por favor, ingrese un peso válido (>0)");
        }

        if (op == "1")
        {
            string raza = PedirString("Raza: ");
            animales.Add(new Perro(nombre, especie, peso, raza));
            Console.WriteLine("Perro añadido correctamente");
        }
        else if (op == "2")
        {
            string color = PedirString("Color: ");
            animales.Add(new Gato(nombre, especie, peso, color));
            Console.WriteLine("Gato añadido correctamente");
        }
        else if (op == "3")
        {
            // CORRECCIÓN: Manejo de boolean
            string vuelaStr = PedirString("¿Vuela? (si/no): ").ToLower();
            bool vuela = vuelaStr == "si" || vuelaStr == "s" || vuelaStr == "true";
            animales.Add(new Pato(nombre, especie, peso, vuela));
            Console.WriteLine("Pato añadido correctamente");
        }
    }

    public static void Buscar(List<Animal> animales)
    {
        if (animales.Count == 0)
        {
            Console.WriteLine("No hay animales para buscar");
            return;
        }

        string op = PedirString("Buscar por:\n1 Nombre\n2 Peso\n3 Color (solo gatos)\n4 Raza (solo perros)");

        switch (op)
        {
            case "1":
                string nombre = PedirString("Ingrese el nombre: ");
                var porNombre = animales.Where(a => a.Nombre.Equals(nombre, StringComparison.OrdinalIgnoreCase)).ToList();
                MostrarResultados(porNombre, "nombre");
                break;

            case "2":
                if (int.TryParse(PedirString("Ingrese el peso: "), out int peso))
                {
                    var porPeso = animales.Where(a => a.Peso == peso).ToList();
                    MostrarResultados(porPeso, "peso");
                }
                else
                    Console.WriteLine("Peso no válido");
                break;

            case "3":
                string color = PedirString("Ingrese el color: ");
                var porColor = animales.OfType<Gato>()
                    .Where(g => g.Color.Equals(color, StringComparison.OrdinalIgnoreCase))
                    .Cast<Animal>().ToList();
                MostrarResultados(porColor, "color");
                break;

            case "4":
                string raza = PedirString("Ingrese la raza: ");
                var porRaza = animales.OfType<Perro>()
                    .Where(p => p.Raza.Equals(raza, StringComparison.OrdinalIgnoreCase))
                    .Cast<Animal>().ToList();
                MostrarResultados(porRaza, "raza");
                break;

            default:
                Console.WriteLine("Opción no válida");
                break;
        }
    }

    private static void MostrarResultados(List<Animal> resultados, string criterio)
    {
        if (resultados.Count == 0)
            Console.WriteLine($"No se encontraron animales con ese {criterio}");
        else
        {
            Console.WriteLine($"\nAnimales encontrados por {criterio}:");
            resultados.ForEach(a => Console.WriteLine($"- {a}"));
        }
    }

    private static void Poblar()
    {
        animales.Add(new Perro("Toki", "Mamífero", 10, "Labrador Retriever"));
        animales.Add(new Perro("Luna", "Mamífero", 15, "Pastor Alemán"));
        animales.Add(new Gato("Bigotes", "Mamífero", 5, "Marrón"));
        animales.Add(new Gato("Garfield", "Mamífero", 8, "Naranja"));
        animales.Add(new Pato("Lucas", "Ave", 2, true));

        Console.WriteLine($"Datos de ejemplo creados: {animales.Count} animales");
    }

    public static void Guardar(string fichero, List<Animal> objetos)
    {
        try
        {
            JsonSerializerOptions options = new JsonSerializerOptions
            {
                WriteIndented = true,
            };

            animales.Sort();
            string jsonString = JsonSerializer.Serialize(objetos, options);
            File.WriteAllText(fichero, jsonString);
            Console.WriteLine($"Guardados {objetos.Count} animales en {fichero}");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al guardar: " + ex.Message);
        }
    }

    public static List<Animal> Cargar(string fichero)
    {
        try
        {
            string jsonString = File.ReadAllText(fichero);
            List<Animal> animalesCargados = JsonSerializer.Deserialize<List<Animal>>(jsonString);

            if (animalesCargados == null)
                return new List<Animal>();

            // Eliminar duplicados
            List<Animal> animalesUnicos = new List<Animal>();
            animalesCargados.ForEach(animal =>
            {
                if (!animalesUnicos.Any(a => a.Nombre == animal.Nombre && a.Clase == animal.Clase && a.Peso == animal.Peso))
                    animalesUnicos.Add(animal);
            });

            return animalesUnicos;
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al cargar: " + ex.Message);
            return new List<Animal>();
        }
    }

    public static void Borrar(string fichero)
    {
        try
        {
            if (File.Exists(fichero))
            {
                File.Delete(fichero);
                Console.WriteLine("Archivo borrado correctamente");
                animales.Clear(); // Limpiar la lista en memoria
            }
            else
                Console.WriteLine("El archivo no existe");
        }
        catch (Exception ex)
        {
            Console.WriteLine("Error al borrar: " + ex.Message);
        }
    }

    public static string PedirString(string msg)
    {
        Console.Write(msg + " ");
        return Console.ReadLine();
    }
}