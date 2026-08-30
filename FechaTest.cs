/*
Terence Keating
SIS1402
#3 Fecha
*/

using System;

namespace FechaTest
{
    class Fecha{
        public int mes;
        public int dia;
        public int año;

        public Fecha(int m, int d, int a)
        {
            if(m < 0 || m > 12){
                mes = 0;
            }else{
                mes = m;
            }
            if(d < 0 || d > 31){
                dia = 0;
            }else{
                dia = d;
            }
            if(a < 0 || a > 9999){
                año = 0;
            }else{
                año = a;
            }
        }

        public void mostrarFecha(){
            Console.WriteLine(mes + "/" + dia + "/" + año);
        }
        }

    class Program
    {
        static void Main(string[] args)
        {
            Fecha nacimiento = new Fecha(9,19,2006);

            nacimiento.mostrarFecha();

            Fecha hoy = new Fecha(8,30,2026);

            hoy.mostrarFecha();

            Fecha ne = new Fecha(14, 33, 100000);

            ne.mostrarFecha();
        }
    }
}
