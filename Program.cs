Console.Write("INGRESE EL NUMERO QUE DESEA MOSTRAR SU TABLA DE MULTIPLICAR: ");
int num = int.Parse(Console.ReadLine()); 
 for (int i = 0; i <= 12; i++)
{
    int resultado = num * i;
    Console.WriteLine($"{num} * {i} = {resultado}");
}

