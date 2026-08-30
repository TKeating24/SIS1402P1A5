/*
Terence Keating
SIS1402
#1 Factura
*/

using System;

namespace FacturaTest
{
    public class Factura
    {
        private string numero_de_pieza;
        private string descripcion;
        private int cantidad;
        private double precio;

        public Factura(string n, string d, int c, double p)
        {
            if(n != null)
            {
                numero_de_pieza = n;
            } else
            {
                numero_de_pieza = "0";
            }


            if(d != null)
            {
                descripcion = d;
            } else
            {
                descripcion = "Un herramiento";
            }
            
            cantidad = c;
            precio = p;
        }

        public double obtenerMontoFactura()
        {
            if(precio < 0){
                precio = 0;
            }

            double monto_factura = cantidad * precio;

            if(monto_factura < 0){
                monto_factura = 0;
            }

            return monto_factura;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Factura f1 = new Factura("0918937", "Martillo", 3, 6.5);

            double total1 = f1.obtenerMontoFactura();

            Console.WriteLine("El Monto Factura es: $" + total1);

            string num;
            string desc;
            int cant;
            double prec;

            Console.WriteLine("Ingrese el Numero de Pieza: ");
            num = Console.ReadLine();
            Console.WriteLine("Ingrese la descripción: ");
            desc = Console.ReadLine();
            Console.WriteLine("Ingrese la Cantidad: ");
            cant = int.Parse(Console.ReadLine());
            Console.WriteLine("Ingrese el Precio: ");
            prec = double.Parse(Console.ReadLine());

            Factura f2 = new Factura(num,desc,cant,prec);

            double total2 = f2.obtenerMontoFactura();

            Console.WriteLine("El Monto Factura es: $" + total2);
        }
    }
}