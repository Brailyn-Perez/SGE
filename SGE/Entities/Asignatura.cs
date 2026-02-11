using SGE.Utils;

namespace SGE.Entities
{
    public class Asignatura
    {
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public int Creditos { get; private set; }
        private List<Grupo> grupos;

        public Asignatura(string codigo, string nombre, int creditos)
        {
            Codigo = codigo;
            Nombre = nombre;
            Creditos = creditos;
            grupos = new List<Grupo>();
        }

        public OperationResult AgregarGrupo(Grupo grupo)
        {
            if (grupos.Any(g => g.CodigoGrupo == grupo.CodigoGrupo))
            {
                return OperationResult.ErrorResult($"Ya existe un grupo con código {grupo.CodigoGrupo}");
            }

            grupos.Add(grupo);
            return OperationResult.SuccessResult($"Grupo {grupo.CodigoGrupo} agregado a la asignatura {Nombre}");
        }

        public List<Grupo> GetGrupos()
        {
            return new List<Grupo>(grupos);
        }

        public Grupo BuscarGrupo(string codigoGrupo)
        {
            return grupos.FirstOrDefault(g => g.CodigoGrupo == codigoGrupo);
        }

        public string ObtenerReporteGeneral()
        {
            var reporte = $"=== REPORTE GENERAL - {Nombre} ({Codigo}) ===\n";
            reporte += $"Créditos: {Creditos}\n";
            reporte += $"Total grupos: {grupos.Count}\n\n";

            foreach (var grupo in grupos)
            {
                reporte += $"Grupo: {grupo.CodigoGrupo}\n";
                reporte += $"Estudiantes: {grupo.TotalEstudiantes()}\n";
                reporte += $"Porcentaje aprobados: {grupo.PorcentajeAprobados():F2}%\n";
                reporte += "---\n";
            }

            return reporte;
        }
    }
}
