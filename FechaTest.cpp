/*
Terence Keating
SIS1402
#3 Fecha
*/

#include <iostream>
#include <string>
using namespace std;

class Fecha {
    private:

    public:

        int mes;
        int dia;
        int año;

        Fecha(int m, int d, int a){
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

        void mostrarFecha(){
            cout << mes << "/" << dia << "/" << año << endl;
        }
};

int main(){
    Fecha nacimiento(9,19,2006);

    nacimiento.mostrarFecha();

    Fecha hoy(8,30,2026);

    hoy.mostrarFecha();

    Fecha ne(14, 33, 100000);

    ne.mostrarFecha();
}
