using ExamenProgramacion2KevinIrias.Models;


try
{
    //  datos para alumno
    Alumno alumno = new Alumno("Kevin Irias", "20241234567", "kevin.irias@mail.hn"); Asignatura asignatura = new Asignatura("Programación II", "Roger Ivan Guardian", "6:00 PM - 7:30 PM");
    Matricula matricula = new Matricula(alumno, asignatura);

    // Pedir datos al user
    Console.WriteLine("=== Sistema de Calificaciones ===");
    Console.Write("Ingrese la nota del parcial 1: ");
    double n1 = double.Parse(Console.ReadLine());

    Console.Write("Ingrese la nota del parcial 2: ");
    double n2 = double.Parse(Console.ReadLine());

    Console.Write("Ingrese la nota del parcial 3: ");
    double n3 = double.Parse(Console.ReadLine());

    // Validar notas
    matricula.ValidarNotas(n1, n2, n3);

    // Guardar notas en la lsita
    matricula.NotasParciales.Add(n1);
    matricula.NotasParciales.Add(n2);
    matricula.NotasParciales.Add(n3);

    // Calcular notas
    Console.WriteLine("\n=== Resultados ===");
                
    double notaFinalInterfaz = matricula.CalcularNotaFinal();
    string mensajeInterfaz = matricula.ObtenerMensajeNota(notaFinalInterfaz);
    Console.WriteLine($"Nota final usando interfaz): {notaFinalInterfaz} - {mensajeInterfaz}");
                
    double notaFinalSobrecargado = matricula.CalcularNotaFinal(n1, n2, n3);
    string mensajeSobrecargado = matricula.ObtenerMensajeNota(notaFinalSobrecargado);
    Console.WriteLine($"Nota final usando metodo sobrecargado: {notaFinalSobrecargado} - {mensajeSobrecargado}");
} // Fin de try
catch (FormatException)
{
    Console.WriteLine("Error: EL formato de nota no es valido. Por favor ingrese un numero valido.");
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error de validacion: {ex.Message}");
}
catch (Exception ex)
{
    Console.WriteLine($"Error inesperado: {ex.Message}");
} // Fin de catch