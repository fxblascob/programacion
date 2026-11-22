using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class Libro : Producto
{
    public Libro(string titulo, double precio, double costo)
        : base(titulo, precio, costo)
    {

    }

    public override string imprimirDatos()
    {
        return "Libro: " + nombreProducto + ", Precio: " + precioVenta;
    }
}
