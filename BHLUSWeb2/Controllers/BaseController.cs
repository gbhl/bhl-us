using System.Web.Mvc;
using System.Web.Routing;

namespace MOBOT.BHL.Web2.Controllers
{
    public class BaseController : Controller
    {
        protected override void HandleUnknownAction(string actionName)
        {
            var routeData = new RouteData();
            routeData.Values["controller"] = "PageNotFound";
            routeData.Values["action"] = "Index";

            IController controller = new PageNotFoundController();
            controller.Execute(new RequestContext(HttpContext, routeData));
        }
    }
}
