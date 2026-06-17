Console.Write("Digite um numero: ");
int numero = int.Parse(Console.ReadLine());

int elefante = 1;

while (elefante <= numero)
{
    if (elefante % 2 != 0) 
    {
        Console.WriteLine($"{elefante} elefante{(elefante > 1 ? "s" : "")} incomoda muita gente");
    }
    else 
    {
        Console.Write($"{elefante} elefantes ");

        int contador = 1;

        while (contador < elefante)
        {
            Console.Write("incomodam, ");
            contador++;
        }

        Console.WriteLine("incomodam muito mais");
    }

    elefante++;
}