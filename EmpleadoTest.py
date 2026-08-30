"""
Terence Keating
SIS1402
#2 Empleado
"""

class Empleado:
    def __init__(self, n, a, s):
        self.nombre = n
        self.apellido = a
        if s < 0:
            s = 0

        self.salario = s

    def salarioAnual(self):
        return self.salario * 12

    def aumento(self):
        aum = self.salario * 0.1
        self.salario = self.salario + aum


e1 = Empleado("Juan", "Gomez", 8000)
e2 = Empleado("Ximena", "Gonzalez", 8200)

sa_e1 = e1.salarioAnual()
sa_e2 = e2.salarioAnual()

print(f"Salario Anual de {e1.nombre} {e1.apellido}: ${sa_e1}")
print(f"Salario Anual de {e2.nombre} {e2.apellido}: ${sa_e2}")

e1.aumento()
e2.aumento()

sa_e1 = e1.salarioAnual()
sa_e2 = e2.salarioAnual()

print(f"Salario Anual de {e1.nombre} {e1.apellido}: ${sa_e1}")
print(f"Salario Anual de {e2.nombre} {e2.apellido}: ${sa_e2}")