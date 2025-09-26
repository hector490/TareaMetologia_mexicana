namespace TareaMetologia_mexicana.Models.ViewModels
{
    public class ViewModelsDioses
    {
        public string Civilizacion { get; set; } = null!;
        public string Dios { get; set; } = "";
        public List<string> civilizaciones { get; set; } = new();

        public List<ModelDios> ListaDioses { get; set; } = new();
    }

    public class ModelDios
    {
        public int Id { get; set; }

        public string NombreGeneral { get; set; } = null!;
        public string Civilizacion { get; set; } = null!;

        public string? Genero { get; set; }

        public string? Dominio { get; set; }

        public string? Descripcion { get; set; }

    }
}
