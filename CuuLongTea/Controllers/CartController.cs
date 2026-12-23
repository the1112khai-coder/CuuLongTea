using System.Data.Entity;
using System.Linq;
using System.Web.Mvc;
using CuuLongTea.Models;

namespace CuuLongTea.Controllers
{
    public class CartController : ShopController
    {
        public ActionResult Index() => View(Basket);
        public ActionResult Panel() => PartialView("_Bag", Basket);

        private ActionResult Updated(string warning = null)
        {
            if (warning != null) TempData["Warning"] = warning;
            if (Request.IsAjaxRequest()) return PartialView("_Bag", Basket);
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Add(int id, int quantity, string size = "M", string sugar = "100", string ice = "Vừa đá", string topping = "", string guest = "")
        {
            if (!ModelState.IsValid) return Updated("Vui lòng kiểm tra lựa chọn.");
            var drink = Db.Drinks.SingleOrDefault(d => d.Id == id);
            var cup = string.Join("|", size, sugar, ice, topping, (guest ?? "").Trim());
            var item = CartItem.From(drink, quantity, cup);
            if (item == null) return Updated("Món hoặc lựa chọn này hiện không có. Bạn chọn lại nhé.");
            var existing = Basket.Items.FirstOrDefault(i => i.DrinkId == id && i.Cup == cup);
            if (existing == null && Basket.Items.Count >= 60) return Updated("Giỏ đã đủ 60 lựa chọn.");
            if (existing != null)
            {
                if (existing.Quantity + quantity > 99) return Updated("Mỗi lựa chọn tối đa 99 ly.");
                item.Quantity += existing.Quantity;
                Basket.Items.Remove(existing);
            }
            Basket.Items.Add(item);
            Basket.Changed();
            return Updated();
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Change(System.Guid id, int quantity)
        {
            var item = Basket.Items.FirstOrDefault(i => i.RowId == id);
            if (!ModelState.IsValid || item == null || quantity < 0 || quantity > 99)
                return Updated("Hãy kiểm tra lại số ly trong giỏ.");
            if (quantity == 0) Basket.Items.Remove(item);
            else item.Quantity = quantity;
            Basket.Changed();
            return Updated();
        }
    }
}
