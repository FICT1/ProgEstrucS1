Console.WriteLine("Programa utilizando switch");
Console.Write("Dime un numero del 1 al 3: ");
string opcion = Console.ReadLine();

switch (opcion)
{
    case "1":
        Console.WriteLine("Tu carrera es: Medicina");
        break;
    case "2":
        Console.WriteLine("Tu carrera es: Sistemas");
        break;
    case "3":
        Console.WriteLine("Tu carrera es: Otra");
        break;
    default:
        Console.WriteLine("Ingresa un valor en el rango 1 al 3");
        break;
}
