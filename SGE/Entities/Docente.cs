using SGE.Utils;

namespace SGE.Entities
{
    public class Docente
    {
        public string Codigo { get; private set; }
        public string Nombre { get; private set; }
        public string Email { get; private set; }
        private List<Asignatura> asignaturas;

        public Docente(string codigo, string nombre, string email)
        {
            Codigo = codigo;
            Nombre = nombre;
            Email = email;
            asignaturas = new List<Asignatura>();
        }

        public OperationResult AgregarAsignatura(Asignatura asignatura)
        {
            if (asignaturas.Any(a => a.Codigo == asignatura.Codigo))
            {
                return OperationResult.ErrorResult($"Ya existe la asignatura con código {asignatura.Codigo}");
            }

            asignaturas.Add(asignatura);
            return OperationResult.SuccessResult($"Asignatura {asignatura.Nombre} agregada al docente {Nombre}");
        }

        public List<Asignatura> GetAsignaturas()
        {
            return new List<Asignatura>(asignaturas);
        }

        public Asignatura BuscarAsignatura(string codigoAsignatura)
        {
            return asignaturas.FirstOrDefault(a => a.Codigo == codigoAsignatura);
        }

        public string ObtenerInformacion()
        {
            return $"Docente: {Nombre} ({Codigo})\nEmail: {Email}\nAsignaturas asignadas: {asignaturas.Count}";
        }
    }
}
