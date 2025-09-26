using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TareaMetologia_mexicana.Models.Entities;
using TareaMetologia_mexicana.Models.ViewModels;

namespace TareaMetologia_mexicana.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            MitologiaMexicanaContext context = new MitologiaMexicanaContext();
            var vm = new IndexViewModels();
            vm.ListaCivilizaciones = context.Civilizaciones.OrderBy(x => EF.Functions.Random()).Take(3).Select(x => new CivilizacionModel
            {
                Nombre = x.Nombre,
                Descripcion = x.Descripcion,
            }).ToList();
            return View(vm);
        }
        public IActionResult Civilizaciones(string id)
        {
            MitologiaMexicanaContext context = new MitologiaMexicanaContext();

            ViewModelCivilizaciones vm = new()
            {
                ListaCivilizaciones = context.Civilizaciones.Select(c => new ModeloCivilizaciones
                {
                    Nombre = c.Nombre,
                    PeriodoGeneral = $"{Math.Abs((double)c.PeriodoInicio)}{(c.PeriodoInicio < 0 ? "a.C" : "d.C")} - " +
                    $"{Math.Abs((double)c.PeriodoFin)}{(c.PeriodoFin < 0 ? "a.C" : "d.C")} ",
                    Region = c.Region,
                    Capital = c.Capital,
                    Lengua = c.Lengua,
                    Descripcion = c.Descripcion
                }).ToList()
            };

            return View(vm);
        }
        public IActionResult Dioses(string? id)

        {
            MitologiaMexicanaContext Context = new MitologiaMexicanaContext();
            ViewModelsDioses vm = new();
            var todasCivilizaciones = Context.Civilizaciones
                .Select(c => c.Nombre)
                .ToList();


            if (!string.IsNullOrEmpty(id))
            {
                var civilizacion = Context.Civilizaciones
                    .Include(c => c.CivilizacionDios)
                    .ThenInclude(ld => ld.IdDiosNavigation)
                    .FirstOrDefault(c => c.Nombre == id);

                if (civilizacion != null)
                {
                    vm.Civilizacion = civilizacion.Nombre;
                    vm.civilizaciones = todasCivilizaciones;

                    vm.ListaDioses = civilizacion.CivilizacionDios
                        .Select(ld => new ModelDios
                        {
                            Id = ld.IdDiosNavigation.Id,
                            NombreGeneral = ld.NombreLocal,
                            Civilizacion = ld.IdCivilizacionNavigation.Nombre,
                            Descripcion = ld.IdDiosNavigation.Descripcion,
                            Dominio = ld.IdDiosNavigation.Dominio,
                            Genero = ld.IdDiosNavigation.Genero
                        })
                        .ToList();
                }
            }
            else
            {

                var primeraCivilizacion = Context.Civilizaciones
                    .Include(c => c.CivilizacionDios)
                    .ThenInclude(cd => cd.IdDiosNavigation)
                    .FirstOrDefault();

                if (primeraCivilizacion != null)
                {
                    vm.Civilizacion = primeraCivilizacion.Nombre;
                    vm.civilizaciones = todasCivilizaciones;

                    vm.ListaDioses = primeraCivilizacion.CivilizacionDios
                        .Select(ld => new ModelDios
                        {
                            Id = ld.IdDiosNavigation.Id,
                            NombreGeneral = ld.NombreLocal,
                            Civilizacion = ld.IdCivilizacionNavigation.Nombre,
                            Descripcion = ld.IdDiosNavigation.Descripcion,
                            Dominio = ld.IdDiosNavigation.Dominio,
                            Genero = ld.IdDiosNavigation.Genero
                        })
                        .ToList();
                }
            }



            return View(vm);
        }

    }
}
