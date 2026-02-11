using SGE.Utils;

namespace SGE.Entities
{
    public class Grupo
    {
        public string CodigoGrupo { get; private set; }
        public string Horario { get; private set; }
        public string Aula { get; private set; }
        private List<Estudiante> estudiantes;

        public Grupo(string codigoGrupo, string horario, string aula)
        {
            CodigoGrupo = codigoGrupo;
            Horario = horario;
            Aula = aula;
            estudiantes = new List<Estudiante>();
        }

        public OperationResult AgregarEstudiante(Estudiante estudiante)
        {
            if (estudiantes.Any(e => e.Codigo == estudiante.Codigo))
            {
                return OperationResult.ErrorResult($"El estudiante con código {estudiante.Codigo} ya está en el grupo");
            }

            estudiantes.Add(estudiante);
            return OperationResult.SuccessResult($"Estudiante {estudiante.Nombre} agregado al grupo {CodigoGrupo}");
        }

        public OperationResult EliminarEstudiante(string codigoEstudiante)
        {
            var estudiante = estudiantes.FirstOrDefault(e => e.Codigo == codigoEstudiante);
            if (estudiante == null)
            {
                return OperationResult.ErrorResult($"No se encontró el estudiante con código {codigoEstudiante}");
            }

            estudiantes.Remove(estudiante);
            return OperationResult.SuccessResult($"Estudiante {estudiante.Nombre} eliminado del grupo");
        }

        public List<Estudiante> GetEstudiantes()
        {
            return new List<Estudiante>(estudiantes);
        }

        public Estudiante BuscarEstudiante(string codigo)
        {
            return estudiantes.FirstOrDefault(e => e.Codigo == codigo);
        }

        public int TotalEstudiantes()
        {
            return estudiantes.Count;
        }

        public int EstudiantesAprobados()
        {
            return estudiantes.Count(e => e.EstaAprobado());
        }

        public double PorcentajeAprobados()
        {
            if (estudiantes.Count == 0) return 0;
            return (EstudiantesAprobados() * 100.0) / estudiantes.Count;
        }

        public string ObtenerReporteCalificaciones()
        {
            var reporte = $"=== REPORTE DE CALIFICACIONES - GRUPO {CodigoGrupo} ===\n";
            reporte += $"Horario: {Horario} | Aula: {Aula}\n";
            reporte += $"Total estudiantes: {TotalEstudiantes()}\n\n";

            foreach (var estudiante in estudiantes)
            {
                reporte += $"{estudiante.MostrarInformacion()}\n";
                reporte += $"Promedio: {estudiante.CalcularPromedio():F2} - ";
                reporte += $"Estado: {(estudiante.EstaAprobado() ? "APROBADO" : "REPROBADO")}\n";

                var calificaciones = estudiante.GetCalificaciones();
                if (calificaciones.Count > 0)
                {
                    reporte += "Calificaciones:\n";
                    foreach (var cal in calificaciones)
                    {
                        reporte += $"  - {cal}\n";
                    }
                }
                reporte += "---\n";
            }

            reporte += $"\nRESUMEN:\n";
            reporte += $"Estudiantes aprobados: {EstudiantesAprobados()}/{TotalEstudiantes()}\n";
            reporte += $"Porcentaje de aprobados: {PorcentajeAprobados():F2}%\n";

            return reporte;
        }
    }
}
