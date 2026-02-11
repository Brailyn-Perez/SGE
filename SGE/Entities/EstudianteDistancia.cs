namespace SGE.Entities
{
    public class EstudianteDistancia : Estudiante
    {
        public string Plataforma { get; private set; }
        public int ParticipacionesForo { get; private set; }

        public EstudianteDistancia(string codigo, string nombre, string apellido, string email, string plataforma)
            : base(codigo, nombre, apellido, email, "A Distancia")
        {
            Plataforma = plataforma;
            ParticipacionesForo = 0;
        }

        public void RegistrarParticipacionForo()
        {
            ParticipacionesForo++;
        }

        public override string MostrarInformacion()
        {
            return $"DISTANCIA - {Codigo}: {Nombre} {Apellido} | Email: {Email} | Plataforma: {Plataforma} | Participaciones: {ParticipacionesForo}";
        }
    }
}
