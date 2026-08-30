/*
Terence Keating
SIS1402
#2 Empleado
*/

#include <iostream>
#include <string>
using namespace std;

class Empleado {
    private:

    public: 
        string nombre;
        string apellido;
        double salario;

        Empleado(string n, string a, double s){
            nombre = n;
            apellido = a;

            if(s < 0){
                s = 0;
            }

            salario = s;
        }

        double salarioAnual(){
            return salario * 12;
        }

        void aumento(){
            double aum = salario * 0.1;
            salario += aum;
        }
};

int main(){
    Empleado e1("Juan", "Gomez", 8000);
    Empleado e2("Ximena", "Gonzalez", 8200);

    double sa_e1 = e1.salarioAnual();
    double sa_e2 = e2.salarioAnual();

    cout << "Salario Anual de "<< e1.nombre << e1.apellido << ": $" << sa_e1 << endl;
    cout << "Salario Anual de "<< e2.nombre << e2.apellido << ": $" << sa_e2 << endl;

    e1.aumento();
    e2.aumento();

    sa_e1 = e1.salarioAnual();
    sa_e2 = e2.salarioAnual();

    cout << "Salario Anual de "<< e1.nombre << e1.apellido << ": $" << sa_e1 << endl;
    cout << "Salario Anual de "<< e2.nombre << e2.apellido << ": $" << sa_e2 << endl;
}