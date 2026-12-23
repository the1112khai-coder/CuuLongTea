using System.Web.Mvc;
using CuuLongTea.Models;

namespace CuuLongTea.Controllers
{
    public abstract class ShopController : Controller
    {
        protected readonly Store Db = new Store();
        protected Cart Basket
        {
            get
            {
                var cart = Session["Basket"] as Cart;
                if (cart == null) Session["Basket"] = cart = new Cart();
                return cart;
            }
        }
        protected int CustomerId => int.Parse(User.Identity.Name);

        protected ActionResult Unavailable()
        {
            Response.StatusCode = 404;
            Response.TrySkipIisCustomErrors = true;
            return View("Unavailable");
        }

        protected override void OnResultExecuting(ResultExecutingContext context)
        {
            if (context.Result is ViewResultBase)
            {
                ViewBag.Bag = Basket;
                Response.Cache.SetNoStore();
            }
            base.OnResultExecuting(context);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) Db.Dispose();
            base.Dispose(disposing);
        }
    }
}
