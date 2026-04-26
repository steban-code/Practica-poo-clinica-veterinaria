class Dueños : ClinicaVeterinaria
{
    
    public string CorreoElectronico {get; set;}
    public string NumeroContacto {get; set;}

    public override void PedirDatosPersonales()
    {
        base.PedirDatosPersonales();
        Console.WriteLine("Escribe tu correo electronico");
        CorreoElectronico = Console.ReadLine();
        Console.WriteLine("Escribe tu numero de contacto");
        NumeroContacto = Console.ReadLine();
    }
    public override void MostrarDatosPersonales()
    {
        base.MostrarDatosPersonales();
        Console.WriteLine("Datos del amo del paciento son: ");
        Console.WriteLine(CorreoElectronico + " " + NumeroContacto);
    }
}