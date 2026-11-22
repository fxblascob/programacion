using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

public class DVD : Producto
{
    public DVD(string titulo, double precio, double costo)
        : base(titulo, precio, costo)
    {

    }
    public override string imprimirDatos()
    {
        return "DVD: " + nombreProducto + " Precio: " + precioVenta;
    }

}