/*
Terence Keating
SIS 1402
#1 Factura
*/

import java.io.Console;
import java.util.Scanner;

public class Factura {
    private String numero_de_pieza;
    private String descripción;
    private int cantidad;        
    private double precio;

    public Factura(String n, String d, int c, double p){
        this.numero_de_pieza = n;
        this.descripción = d;
        this.cantidad = c;
        this.precio = p;
    }

    public double obtenerMontoFactura(){
        if(this.precio < 0){
            this.precio = 0;
        }

        double monto_factura = this.cantidad * this.precio;
        
        if(monto_factura < 0){
            monto_factura = 0;
        }
    
        return monto_factura;
    }

    public static void main(String[] args){
        Scanner scanner = new Scanner(System.in);

        Factura f1 = new Factura("0918937", "Martillo", 3, 6.5);

        double total1 = f1.obtenerMontoFactura();

        System.out.println("El Monto Factura es: $" + total1);

        String num;
        String desc;
        int cant;
        double prec;

        System.out.println("Ingrese el Numero de Pieza: ");
        num = scanner.nextLine();
        System.out.println("Ingrese la descripción: ");
        desc = scanner.nextLine();
        System.out.println("Ingrese la Cantidad: ");
        cant = scanner.nextInt();
        System.out.println("Ingrese el Precio: ");
        prec = scanner.nextDouble();

        Factura f2 = new Factura(num,desc,cant,prec);

        double total2 = f2.obtenerMontoFactura();

        System.out.println("El Monto Factura es: $" + total2);

    }
}