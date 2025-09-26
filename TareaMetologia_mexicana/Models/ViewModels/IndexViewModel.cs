namespace TareaMetologia_mexicana.Models.ViewModels
{
    public class IndexViewModels
    {
        public List<CivilizacionModel> ListaCivilizaciones = new List<CivilizacionModel>();
    }
    public class CivilizacionModel
    {
        public string Nombre { get; set; } = null!;

        public string? Descripcion { get; set; }

    }
}
