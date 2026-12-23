using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace CuuLongTea.Models
{
    public static class Display
    {
        public static string Money(int amount) => amount.ToString("N0", CultureInfo.GetCultureInfo("vi-VN")) + " đ";

        public static string SearchText(string value)
        {
            var text = (value ?? "").Trim().ToLowerInvariant().Replace('đ','d').Normalize(NormalizationForm.FormD);
            return new string(text.Where(c => CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark).ToArray());
        }
    }

    public class MenuPage
    {
        public List<Taste> Tastes { get; set; }
        public List<Drink> Drinks { get; set; }
        public int? TasteId { get; set; }
        public string Query { get; set; }
    }

    public class CartItem
    {
        public int DrinkId { get; set; }
        public string Name { get; set; }
        public string Photo { get; set; }
        
        public int UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int Amount => UnitPrice * Quantity;

        public Guid RowId { get; } = Guid.NewGuid();
        public string Cup { get; set; }
        public string Guest => Cup.Split('|')[4];

        public static CartItem From(Drink drink, int quantity, string cup)
        {
            if (drink == null || !drink.Active || quantity < 1 || quantity > 99) return null;
            var parts = cup.Split('|');
            if (parts.Length != 5 || parts[4].Length > 32 ||
                !new[] { "M", "L" }.Contains(parts[0]) ||
                !new[] { "0", "30", "50", "70", "100" }.Contains(parts[1]) ||
                !new[] { "Vừa đá", "Ít đá", "Không đá" }.Contains(parts[2]) ||
                !new[] { "", "Trân châu", "Pudding", "Thạch dừa" }.Contains(parts[3]))
                return null;
            var label = parts[0] + " · " + parts[1] + "% đường · " + parts[2];
            if (parts[3] != "") label += " · " + parts[3];
            if (parts[4] != "") label = parts[4] + " — " + label;
            return new CartItem
            {
                DrinkId = drink.Id, Quantity = quantity,
                Cup = cup, Name = drink.Name + " · " + label, Photo = drink.Photo, 
                UnitPrice = drink.Price + (parts[0] == "L" ? 6000 : 0) + (parts[3] == "" ? 0 : 5000)
            };
        }
    }

    public class Cart
    {
        public List<CartItem> Items { get; } = new List<CartItem>();
        public Guid RequestId { get; private set; } = Guid.NewGuid();
        public int Total => Items.Sum(i => i.Amount);
        public int Count => Items.Sum(i => i.Quantity);

        

        public void Changed() { RequestId = Guid.NewGuid(); }

        // Kiểm tra từng dòng với giá hiện tại trước khi lưu đơn.
        public bool Matches(List<Drink> drinks)
        {
            foreach (var line in Items)
            {
                var drink = drinks.SingleOrDefault(d => d.Id == line.DrinkId);
                var fresh = CartItem.From(drink, line.Quantity, line.Cup);
                if (fresh == null || fresh.UnitPrice != line.UnitPrice ||
                    fresh.Name != line.Name) return false;
            }
            return true;
        }
    }
}
