namespace TareaMetologia_mexicana.Models.ViewModels
{
    public class ViewModelCivilizaciones
    {
        public List<ModeloCivilizaciones> ListaCivilizaciones { get; set; } = null!;

    }
    public class ModeloCivilizaciones
    {
        public string Nombre { get; set; } = null!;

        public string? PeriodoInicio { get; set; }

        public string? PeriodoFin { get; set; }
        public string? PeriodoGeneral { get; set; }

        public string? Region { get; set; }

        public string? Capital { get; set; }

        public string? Lengua { get; set; }

        public string? Descripcion { get; set; }
    }
}
