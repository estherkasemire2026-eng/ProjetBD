using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using WebApplication7.Models;

namespace WebApplication7.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            List<Dossier> Dossiers = new List<Dossier>();

            Dossier fiche = new()
            {
                Id = 1,
                Name = "Esther",
                IsImportant = true,
                Numero = 1
            };
            Dossiers.Add(fiche);
            
            fiche = new()
            {
                Id = 2,
                Name = "LaGrace",
                IsImportant = false,
                Numero = 2
            };

            Dossiers.Add(fiche);
           
            fiche = new()
            {
                Id = 3,
                Name = "Grace",
                IsImportant = true,
                Numero = 7
            };

            Dossiers.Add(fiche);

            //Dossier Fiche2 = new Dossier();

            //Fiche1.Id = 2;
            //Fiche1.Name = "Grace";
            //Fiche1.IsImportant = false;
            //Fiche1.Numero = 01;


            //Dossiers.Add(Fiche2);

            //Dossier Fiche3 = new Dossier();

            //Fiche1.Id = 3;
            //Fiche1.Name = "Ariel";
            //Fiche1.IsImportant = false;
            //Fiche1.Numero = 02;


            //Dossiers.Add(Fiche3);

            return View("Details", Dossiers);


        }


        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
