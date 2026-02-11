namespace SGE.Entities
{
    // Clase para estudiante presencial
    public class EstudiantePresencial : Estudiante
    {
        public int Asistencias { get; private set; }

        public EstudiantePresencial(string codigo, string nombre, string apellido, string email)
            : base(codigo, nombre, apellido, email, "Presencial")
        {
            Asistencias = 0;
        }

        public void RegistrarAsistencia()
        {
            Asistencias++;
        }

        public override string MostrarInformacion()
        {
            return $"PRESENCIAL - {Codigo}: {Nombre} {Apellido} | Email: {Email} | Asistencias: {Asistencias}";
        }
    }
}
