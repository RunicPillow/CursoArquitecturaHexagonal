int limit = 3;
var beers = new string[limit];
int iBeers = 0;
int op = 0;

do
{
    Console.Clear();
    ShowMenu();
    op = int.Parse(Console.ReadLine());

    switch (op)
    {
        case 1:
            if (iBeers < limit)
            {
                Console.Clear();
                Console.WriteLine("Ingrese el nombre de la cerveza:");
                var beer = Console.ReadLine();
                beers[iBeers] = beer;
                iBeers++;
            }
            else
            {
                Console.WriteLine("Ya no caben cervezas");
            }
                break;

        case 2:
            ShowBeers(beers, iBeers);
            break;

        case 3:
            Console.WriteLine("Adios");
            break;
        default: 
            Console.WriteLine("Opcion no valida");
            break;
    }

} while (op != 3);

void ShowMenu()
{
    Console.WriteLine("1. Agregar nombre");
    Console.WriteLine("2. Mostrar nombres");
    Console.WriteLine("3. Salir");
}

void ShowBeers(string[] beers, int iBeers)
{
    Console.Clear();
    Console.WriteLine("---- Cervezas ----");
    for (int i = 0; i <= iBeers; i++)
    {
        Console.WriteLine(beers[i]);
    }

    Console.WriteLine("Presione una tecla para continuar...");
    Console.ReadLine();

}