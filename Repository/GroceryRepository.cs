using GroceryTrackerAPI.Data;
using GroceryTrackerAPI.Models;

namespace GroceryTrackerAPI.Repository
{
    public class GroceryRepository
    {
        private readonly AppDbContext _context;

        public GroceryRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<GroceryItem> GetAllItems()
        {
            return _context.GroceryItems.ToList();
        }

        public GroceryItem AddItem(GroceryItem item)
        {
            _context.GroceryItems.Add(item);
            _context.SaveChanges();
            return item;
        }

        // 🔥 UPDATE
        public GroceryItem UpdateItem(int id, GroceryItem item)
        {
            var existing = _context.GroceryItems.FirstOrDefault(x => x.ItemId == id);

            if (existing == null)
                return null;

            existing.ItemName = item.ItemName;
            existing.Quantity = item.Quantity;
            existing.Unit = item.Unit;
            existing.Date = item.Date;

            _context.SaveChanges();

            return existing;
        }

        // 🔥 DELETE
        public GroceryItem DeleteItem(int id)
        {
            var item = _context.GroceryItems.FirstOrDefault(x => x.ItemId == id);

            if (item == null)
                return null;

            _context.GroceryItems.Remove(item);
            _context.SaveChanges();

            return item;
        }
    }
}