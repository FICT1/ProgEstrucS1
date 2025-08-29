/* Leer un número hasta que sea negativo, mostrar la suma de todos los números positivos */

int num;
int suma = 0;

Console.Write("Dime un #: ");
num = Convert.ToInt32(Console.ReadLine());

while (num >= 0)
{
    suma += num;
    Console.Write("Dime un numero: ");
    num = Convert.ToInt32(Console.ReadLine());
}

Console.WriteLine("La suma es: " + suma);
