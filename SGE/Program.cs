using SGE.Service;

namespace SGE
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Sistema de Gestión de Estudiantes Universitarios";
            Console.ForegroundColor = ConsoleColor.Cyan;

            var sistema = new SistemaGestionEstudiantes();
            sistema.Ejecutar();
        }
    }
}
