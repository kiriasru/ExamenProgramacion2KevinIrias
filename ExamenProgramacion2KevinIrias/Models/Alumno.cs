namespace ExamenProgramacion2KevinIrias.Models;

public class Alumno
{
   // Atributos
    public string Nombre { get; set; }
    public string NumeroCuenta { get; set; }
    public string Email { get; set; }
    
    // Constructor con params
    public Alumno(string nombre, string numeroCuenta, string email)
    {
        Nombre = nombre;
        NumeroCuenta = numeroCuenta;
        Email = email;
    } // Fin de constructor para Alumno
    
} // Fin de class