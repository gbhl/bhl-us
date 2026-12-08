using System.Web.Mvc;

namespace MOBOT.BHL.Web2.Controllers
{
    public class PageNotFoundController : BaseController
    {
        // GET: PageNotFound
        public ActionResult Index()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            return View();
        }
    }
}