namespace ExamenProgramacion2KevinIrias.Models;

public class Asignatura
{
    // Atributos
    public string NombreAsignatura { get; set; }
    public string NombreDocente { get; set; }
    public string Horario { get; set; }
    
    // Constructor con params
    public Asignatura(string nombreAsignatura, string nombreDocente, string horario)
    {
        NombreAsignatura = nombreAsignatura;
        NombreDocente = nombreDocente;
        Horario = horario;
    } // Fin de constructor 
    
} // Fin de asignatura