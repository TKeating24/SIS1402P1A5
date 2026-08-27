/*
Terence Keating
SIS1402
#1 Factura
*/

#include <iostream>
#include <string>
using namespace std;

class Factura {
    private:
        string num_de_pieza;
        string descripción;
        int cantidad;
        double precio;

    public: 
        Factura(string n, string d, int c, double p){
            num_de_pieza = n;
            descripción = d;
            cantidad = c;
            precio = p;
        }

        double obtenerMontoFactura(){
            if(precio < 0){
                precio = 0;
            }

            double monto_factura = cantidad * precio;

            if(monto_factura < 0){
                monto_factura = 0;
            }

            return monto_factura;
        }
};

int main(){
    Factura f1("0918937", "Martillo", 3, 6.5);

    double total1 = f1.obtenerMontoFactura();

    cout << "El Monto Factura es: $" << total1 << endl;

    string num;
    string desc;
    int cant;
    double prec;

    cout << "Ingrese el Numero de Pieza: " << endl;
    cin >> num;
    cout << "Ingrese la descripción: " << endl;
    cin >> desc;
    cout << "Ingrese la Cantidad: " << endl;
    cin >> cant;
    cout << "Ingrese el Precio: " << endl;
    cin >> prec;

    Factura f2(num,desc,cant,prec);

    double total2 = f2.obtenerMontoFactura();

    cout << "El Monto Factura es: $" << total2 << endl;
}