"""
Terence Keating
SIS1402
#3 Fecha
"""

class Fecha:
    def __init__(self, m, d, a):
        if m < 0 or m > 12:
            self.mes = 0
        else:
            self.mes = m

        if d < 0 or d > 31:
            self.dia = 0
        else:
            self.dia = d

        if a < 0 or a > 9999:
            self.año = 0
        else:
            self.año = a

    def mostrarFecha(self):
        print(f"{self.mes}/{self.dia}/{self.año}")

nacimiento = Fecha(9,19,2006)

nacimiento.mostrarFecha()

hoy = Fecha(8,30,2026)

hoy.mostrarFecha()

ne = Fecha(14, 33, 100000)

ne.mostrarFecha()