namespace SGE.Entities
{

    public class Calificacion
    {
        public string Tipo { get; private set; }
        public string Descripcion { get; private set; }
        public double Valor { get; private set; }
        public DateTime Fecha { get; private set; }

        public Calificacion(string tipo, string descripcion, double valor)
        {
            Tipo = tipo;
            Descripcion = descripcion;
            Valor = Math.Max(0, Math.Min(100, valor));
            Fecha = DateTime.Now;
        }

        public override string ToString()
        {
            return $"{Tipo}: {Descripcion} - {Valor:F2} ({Fecha:dd/MM/yyyy})";
        }
    }
}
