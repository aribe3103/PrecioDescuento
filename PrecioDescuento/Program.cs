Console.ForegroundColor = ConsoleColor.Cyan;

// PROGRAMA QUE PIDE UN PRECIO AL USUARIO
// Y CALCULA EL DESCUENTO

Console.Write(("Escribe le precio> $"));
double precio = double.Parse(Console.ReadLine());

double descuento;

// Si el precio es menor a 100

if (precio < 100) 
{
    //Hacemos descuento de 2%
    descuento = precio * 0.02;
} else
{
    //Hacemos un descuento del 10%
    descuento = precio * 0.1;
}

Console.WriteLine("El precio es: $ " + precio);
Console.WriteLine("El descuento es: $ " + descuento);
Console.WriteLine("Total: $ " + (precio - descuento));