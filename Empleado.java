/*
Terence Keating
SIS 1402
#2 Empleado
*/

import java.io.Console;
import java.util.Scanner;

public class Empleado {
    public String nombre;
    public String apellido;
    public double salario;

    public Empleado(String n, String a, double s){
        this.nombre = n;
        this.apellido = a;

        if(s < 0){
            s = 0;
        }

        this.salario = s;
    }

    public double salarioAnual(){
        return salario * 12;
    }

    public void aumento(){
        double aum = this.salario * 0.1;
        this.salario += aum;
    }

    public static void main(String[] args){
        Empleado e1 = new Empleado("Juan", "Gomez", 8000);
        Empleado e2 = new Empleado("Ximena", "Gonzalez", 8200);

        double sa_e1 = e1.salarioAnual();
        double sa_e2 = e2.salarioAnual();

        System.out.println("Salario Anual de " + e1.nombre + e1.apellido + ": $" + sa_e1);
        System.out.println("Salario Anual de " + e2.nombre + e2.apellido + ": $" + sa_e2);

        e1.aumento();
        e2.aumento();

        sa_e1 = e1.salarioAnual();
        sa_e2 = e2.salarioAnual();

        System.out.println("Salario Anual de " + e1.nombre + e1.apellido + ": $" + sa_e1);
        System.out.println("Salario Anual de " + e2.nombre + e2.apellido + ": $" + sa_e2);
    }
}