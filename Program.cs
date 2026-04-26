using System.Diagnostics;

Dueños dueño1 = new Dueños();
int opcion, OpcionSecundaria;
do
{
     Console.WriteLine("*************************************");
     Console.WriteLine("Bienvenido al sistema de la  clincica");
     Console.WriteLine("*************************************");
     Console.WriteLine("Escoge la siguientes opciones");
     Console.WriteLine("1 crear cuenta");
     opcion = int.Parse(Console.ReadLine());

    
    switch (opcion)
    {
        case 1:
        dueño1.PedirDatosPersonales();
        dueño1.MostrarDatosPersonales();
            do
            {
                Console.WriteLine("1 ver datos personales,2 salir");
                if(!int.TryParse(Console.ReadLine(), out OpcionSecundaria))
                {
                    Console.WriteLine("que numero escribiste");
                }
                switch(OpcionSecundaria){
                    case 1:
                            dueño1.MostrarDatosPersonales();
                    break;
                    case 2:
                            Console.WriteLine("Salir");
                    break;
                    default:
                    break;
                }
            } while (OpcionSecundaria != 2);
        break;
        case 2:
        break;
        case 3:
        break;
        case 4:
        break;
        case 5:
        break;
    }
    
} while(opcion != 5);