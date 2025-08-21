namespace ExamenProgramacion2KevinIrias.Models;

public class Matricula : Interfaces.ICalculoNota
{
    // Atributos
    public Alumno Alumno { get; set; }
    public Asignatura Asignatura { get; set; }
    public List<double> NotasParciales { get; set; }
    
    // Listado de notas
    public Matricula()
    {
        NotasParciales = new List<double>();
    }
    
    // Constructor con params
    public Matricula(Alumno alumno, Asignatura asignatura)
    {
        Alumno = alumno;
        Asignatura = asignatura;
        NotasParciales = new List<double>();
    }
    
    // Metodo de interface para la nota
    public double CalcularNotaFinal()
    {
        double suma = 0;
        foreach (var nota in NotasParciales)
        {
            suma += nota;
        }
        return suma;
    } // Fin de CalcularNotaFinal
    
   // Metodo sobrecargado
    public double CalcularNotaFinal(double n1, double n2, double n3)
    {
        return n1 + n2 + n3;
    } // Fin de metodo sobrecargado
    
    // Tirar mensaje para notas
    public string ObtenerMensajeNota(double notaFinal)
    {
        if (notaFinal <= 59)
        {
            return "Reprobado";
        }
        else if (notaFinal <= 79)
        {
            return "Bueno";
        }
        else if (notaFinal <= 89)
        {
            return "Muy Bueno";
        }
        else
        {
            return "Sobresaliente";
        }
    } // Fin de ObtenerMensajeNota
    
    // Validacion de notas
    public void ValidarNotas(double n1, double n2, double n3)
    {
        if ((n1 + n2) > 30)
        {
            throw new ArgumentException("La suma de n1 y n2 es mayor a 30.");
        }
        if (n3 > 40)
        {
            throw new ArgumentException("n3 es mayor a 40.");
        }
    } // Fin de ValidarNotas
    
} // Fin de class