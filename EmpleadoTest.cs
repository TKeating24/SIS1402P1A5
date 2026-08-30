/*
Terence Keating
SIS1402
#1 Factura
*/

using System;

namespace EmpleadoTest
{
    public class Empleado
    {
        public string nombre;
        public string apellido;
        public double salario;

        public Empleado(string n, string a, double s)
        {
            nombre = n;
            apellido = a;

            if(s < 0){
                s = 0;
            }

            salario = s;
        }

        public double salarioAnual(){
            return salario * 12;
        }

        public void aumento(){
            double aum = salario * 0.1;
            salario += aum;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Empleado e1 = new Empleado("Juan", "Gomez", 8000);
            Empleado e2 = new Empleado("Ximena", "Gonzalez", 8200);

            double sa_e1 = e1.salarioAnual();
            double sa_e2 = e2.salarioAnual();

            Console.WriteLine("Salario Anual de " + e1.nombre + e1.apellido + ": $" + sa_e1);
            Console.WriteLine("Salario Anual de " + e2.nombre + e2.apellido + ": $" + sa_e2);

            e1.aumento();
            e2.aumento();

            sa_e1 = e1.salarioAnual();
            sa_e2 = e2.salarioAnual();

            Console.WriteLine("Salario Anual de " + e1.nombre + e1.apellido + ": $" + sa_e1);
            Console.WriteLine("Salario Anual de " + e2.nombre + e2.apellido + ": $" + sa_e2);
        }
    }
}