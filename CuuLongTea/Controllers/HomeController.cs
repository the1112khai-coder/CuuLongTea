using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CuuLongTea.Models;

namespace CuuLongTea.Controllers
{
    public class HomeController : ShopController
    {
        public ActionResult Index() => View();
        public ActionResult About() => View();
        public ActionResult Faq() => View();

        public ActionResult Menu(int? taste, string q, string sort)
        {
            var query = Db.Drinks.AsNoTracking().Include(d => d.Taste).Where(d => d.Active);
            if (taste.HasValue) query = query.Where(d => d.TasteId == taste);
            if (sort == "up") query = query.OrderBy(d => d.Price).ThenBy(d => d.Id);
            else if (sort == "down") query = query.OrderByDescending(d => d.Price).ThenBy(d => d.Id);
            else query = query.OrderBy(d => d.Id);
            var key = Display.SearchText(q);
            var model = new MenuPage
            {
                Tastes = Db.Tastes.OrderBy(t => t.Id).ToList(),
                TasteId = taste, Query = q,
                Drinks = query.ToList()
                    .Where(d => Display.SearchText(d.Name).Contains(key)).ToList()
            };
            return View(model);
        }

        public ActionResult Details(int id = 0)
        {
            var drink = Db.Drinks.Include(d => d.Taste)
                .SingleOrDefault(d => d.Id == id && d.Active);
            if (drink == null) return Unavailable();
            return View(drink);
        }
    }
}
