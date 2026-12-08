using MOBOT.BHL.Web2.Models;
using System;
using System.Web.Mvc;

namespace MOBOT.BHL.Web2.Controllers
{
    public class HomeController : BaseController
    {
        // GET: Home
        [HttpGet]
        public ActionResult Index()
        {
            Random rand = new Random();
            ViewBag.BodyID = "body-home";
            ViewBag.HideNonHomeContent = true;
            ViewBag.homeHeroImage = rand.Next(1, 9);
            ViewBag.homeHeroText = getAltText(ViewBag.homeHeroImage);

            return View(new HomeModel());
        }

        private string getAltText(int index)
        {
            string[] altTextList =
            {
                "Dictionnaire universel d'histoire naturelle :.Paris :Chez les editeurs MM. Renard, Martinet et cie, rue et Hotel Mignon, 2 (quartier de l'École-de-Médecine) ; et chez Langlois et Leclercq, rue de la Harpe, 81 ; Victor Masson, Place de l'Ecole-de-Médecin1847-1849.",
                "Trattatello popolare sui funghi /. Pavia :premiata tipografia fratelli Fusi,1887.",
                "The quadrupeds of North America,. New York,V.G. Audubon,1851-54..",
                "Illustrations of Himalayan plants :. London :L. Reeve,1855..",
                "Dictionnaire universel d'histoire naturelle :. Paris :Chez les editeurs MM. Renard, Martinet et cie, rue et Hotel Mignon, 2 (quartier de l'École-de-Médecine) ; et chez Langlois et Leclercq, rue de la Harpe, 81 ; Victor Masson, Place de l'Ecole-de-Médecin1847-1849.",
                "Blue-backed Manakin, Chiroxiphia pareola from 'A selection of the birds of Brazil and Mexico : the drawings' London :H.G. Bohn,1841.",
                "A monograph of the Trochilidæ, or family of humming-birds /. London :Printed by Taylor and Francis ;1861 [i.e. 1849-1861].",
                "Description des reptiles nouveaux ou imparfaitement connus de la collection du Muséum d'histoire naturelle et remarques sur la classification et les caractères des reptiles..[Paris :Muséum d'histoire naturelle]1852-."
            };

            if (index < altTextList.Length + 1)
            {
                return altTextList[index - 1];
            }

            return "";
        }
    }
}