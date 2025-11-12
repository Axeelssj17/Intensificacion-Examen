using ConsoleApp1;

Empresa empresa = new Empresa();
Console.WriteLine("Ingrese el nombre de la empresa:");
empresa.NombreEmpresa = Console.ReadLine();

while (true)
{
    switch(MostrarMenu())
    {
        case 1:
            AgregarEmpleadoAdmin(empresa);
            break;
        case 2:
            AgregarEmpleadoProd(empresa);
            break;
        case 3:
            ListarEmpleados(empresa);
            break;
        case 4: Environment.Exit(0);
            return;
        default:
            Console.WriteLine("Opción inválida. Intente de nuevo.");
            break;
    }


}

int MostrarMenu()
{
    Console.WriteLine("\nMenú:");
    Console.WriteLine("1. Agregar Empleado Administrativo");
    Console.WriteLine("2. Agregar Empleado de Producción");
    Console.WriteLine("3. Lista de Empleados");
    Console.WriteLine("4. Salir");
    Console.Write("Seleccione una opción: ");
    return int.Parse(Console.ReadLine());
}

//1
void AgregarEmpleadoAdmin(Empresa empresa)
{
    Empleadoadmin ea = new Empleadoadmin();
    Console.Write("Ingrese el nombre del empleado: ");
    ea.Nombre = Console.ReadLine();
    Console.Write("Ingrese el apellido del empleado: ");
    ea.Apellido = Console.ReadLine();
    Console.Write("Ingrese el DNI del empleado: ");
    ea.DNI = Console.ReadLine();
    Console.Write("Ingrese el sueldo base del empleado: $");
    ea.Sueldo = Console.ReadLine();
    Console.WriteLine("Ingrese el sueldo por horas extras trabajadas: $");
    ea.SueldoHorasExtras = Console.ReadLine();
    Console.Write("Ingrese las horas extras trabajadas: ");
    ea.HorasExtrasTrabajadas = Console.ReadLine();

    // Calcular el sueldo total
    decimal sueldoBase = decimal.TryParse(ea.Sueldo, out var sb) ? sb : 0;
    decimal sueldoHorasExtras = decimal.TryParse(ea.SueldoHorasExtras, out var she) ? she : 0;
    int horasExtras = int.TryParse(ea.HorasExtrasTrabajadas, out var he) ? he : 0;
    decimal totalCobrar = sueldoBase + (sueldoHorasExtras * horasExtras);
    ea.TotalCobrar = totalCobrar.ToString("0.00");

    empresa.EmpleadosAdmin.Add(ea);
    Console.WriteLine("Empleado administrativo agregado exitosamente.");
}

//2
void AgregarEmpleadoProd(Empresa empresa)
{
    EmpleadoProd ep = new EmpleadoProd();
    Console.Write("Ingrese el nombre del empleado: ");
    ep.Nombre = Console.ReadLine();
    Console.Write("Ingrese el apellido del empleado: ");
    ep.Apellido = Console.ReadLine();
    Console.Write("Ingrese el DNI del empleado: ");
    ep.DNI = Console.ReadLine();
    Console.Write("Ingrese el sueldo base del empleado: $");
    ep.Sueldo = Console.ReadLine();
    Console.WriteLine("Ingrese el sueldo por horas extras trabajadas: $");
    ep.SueldoHorasExtras = Console.ReadLine();
    Console.Write("Ingrese las horas extras trabajadas: ");
    ep.HorasExtrasTrabajadas = Console.ReadLine();

    // Calcular el sueldo total
    decimal sueldoBase = decimal.TryParse(ep.Sueldo, out var sb) ? sb : 0;
    decimal sueldoHorasExtras = decimal.TryParse(ep.SueldoHorasExtras, out var she) ? she : 0;
    int horasExtras = int.TryParse(ep.HorasExtrasTrabajadas, out var he) ? he : 0;
    decimal totalCobrar = sueldoBase + (sueldoHorasExtras * horasExtras);
    ep.TotalCobrar = totalCobrar.ToString("0.00");

    empresa.EmpleadosProd.Add(ep);
    Console.WriteLine("Empleado de producción agregado exitosamente.");
}



//3
void ListarEmpleados(Empresa empresa)
{
    Console.WriteLine($"\nEmpleados de la empresa {empresa.NombreEmpresa}:");
    Console.WriteLine("\nEmpleados Administrativos:");
    foreach (var emp in empresa.EmpleadosAdmin)
    {
        Console.WriteLine($"Nombre: {emp.Nombre}, Apellido: {emp.Apellido}, DNI: {emp.DNI}, Sueldo base: ${emp.Sueldo}, Sueldo por horas extras: ${emp.SueldoHorasExtras}, Horas extras: {emp.HorasExtrasTrabajadas}, Total a cobrar: ${emp.TotalCobrar}");
    }
    Console.WriteLine("\nEmpleados de Producción:");
    foreach (var emp in empresa.EmpleadosProd)
    {
        Console.WriteLine($"Nombre: {emp.Nombre}, Apellido: {emp.Apellido}, DNI: {emp.DNI}, Sueldo base: ${emp.Sueldo}, Sueldo por horas extras: ${emp.SueldoHorasExtras}, Horas extras: {emp.HorasExtrasTrabajadas}, Total a cobrar: ${emp.TotalCobrar}");
    }
}
