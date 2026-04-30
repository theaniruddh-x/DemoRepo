using GroceryTrackerAPI.Models;

namespace GroceryTrackerAPI.Services
{
    public interface IGroceryService
    {
        List<GroceryItem> GetAllItems();
        GroceryItem AddItem(GroceryItem item);

        // 🔥 ADD THESE
        GroceryItem UpdateItem(int id, GroceryItem item);
        GroceryItem DeleteItem(int id);
    }
}