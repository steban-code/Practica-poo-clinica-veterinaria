abstract class ClinicaVeterinaria
{
    
    public string Nombre {get; protected set;}
    public string Direccion {get; protected set;}
    public int Edad {get; protected set;}

    public virtual void PedirDatosPersonales(){
      Console.WriteLine("Ingrese su nombre completo ");
      Nombre = Console.ReadLine();
      Console.WriteLine("Ingrese su edad");
      Edad = int.Parse(Console.ReadLine());
      Console.WriteLine("Ingrese su dirreccion de vivienda");
      Direccion = Console.ReadLine();
    }

     public virtual void MostrarDatosPersonales()
    {
        Console.WriteLine("Tus datos son: ");
        Console.WriteLine(Nombre + " " + Edad + " " + Direccion);
    }

    
}