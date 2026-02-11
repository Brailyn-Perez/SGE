using SGE.Utils;

namespace SGE.Entities
{
    // Clase base abstracta para Estudiantes
    public abstract class Estudiante
    {
        public string Codigo { get; protected set; }
        public string Nombre { get; protected set; }
        public string Apellido { get; protected set; }
        public string Email { get; protected set; }
        public string Tipo { get; protected set; }

        protected List<Calificacion> calificaciones;

        public Estudiante(string codigo, string nombre, string apellido, string email, string tipo)
        {
            Codigo = codigo;
            Nombre = nombre;
            Apellido = apellido;
            Email = email;
            Tipo = tipo;
            calificaciones = new List<Calificacion>();
        }

        // Método abstracto para mostrar información específica del estudiante
        public abstract string MostrarInformacion();

        // Método virtual para registrar calificación
        public virtual OperationResult RegistrarCalificacion(Calificacion calificacion)
        {
            calificaciones.Add(calificacion);
            return OperationResult.SuccessResult($"Calificación registrada para {Nombre} {Apellido}");
        }

        // Calcular promedio de calificaciones
        public virtual double CalcularPromedio()
        {
            if (calificaciones.Count == 0) return 0;
            return calificaciones.Average(c => c.Valor);
        }

        // Verificar si está aprobado
        public virtual bool EstaAprobado()
        {
            return CalcularPromedio() >= 70;
        }

        // Obtener todas las calificaciones
        public List<Calificacion> GetCalificaciones()
        {
            return new List<Calificacion>(calificaciones);
        }
    }
}
