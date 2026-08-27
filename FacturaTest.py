class Factura:
    def __init__(self, n, d, c, p):
        self.numero_de_pieza = n
        self.descripcion = d
        self.cantidad = c
        self.precio = p

    def obtenerMontoFactura(self):
        if self.precio < 0:
            precio = 0

        montofactura = self.precio * self.cantidad

        if montofactura < 0:
            montofactura = 0

        return montofactura

f1 = Factura("0918937", "Martillo", 3, 6.5)

total1 = f1.obtenerMontoFactura()

print(f"El Monto Factura es: ${total1}")

num = input("Ingrese el numero de pieza: ")
desc = input("Ingrese el descripción: ")
cant = int(input("Ingrese el cantidad: "))
prec = float(input("Ingrese el precio: "))

f2 = Factura(num,desc,cant,prec)

total2 = f2.obtenerMontoFactura()

print(f"El Monto Factura es: ${total2}")