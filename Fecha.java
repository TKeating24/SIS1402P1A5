/*
Terence Keating
SIS 1402
#2 Empleado
*/

import java.io.Console;
import java.util.Scanner;

public class Fecha {
    public int mes;
    public int dia;
    public int año;

    public Fecha(int m, int d, int a){
        if(m < 0 || m > 12){
            this.mes = 0;
        }else{
            this.mes = m;
        }
        if(d < 0 || d > 31){
            this.dia = 0;
        }else{
            this.dia = d;
        }
        if(a < 0 || a > 9999){
            this.año = 0;
        }else{
            this.año = a;
        }
    }

    public void mostrarFecha(){
        System.out.println(mes + "/" + dia + "/" + año);
    }

    public static void main(String[] args){
        Fecha nacimiento = new Fecha(9,19,2006);

        nacimiento.mostrarFecha();

        Fecha hoy = new Fecha(8,30,2026);

        hoy.mostrarFecha();

        Fecha ne = new Fecha(14, 33, 100000);

        ne.mostrarFecha();
    }
}