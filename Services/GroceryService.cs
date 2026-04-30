using GroceryTrackerAPI.Models;
using GroceryTrackerAPI.Repository;

namespace GroceryTrackerAPI.Services
{
    public class GroceryService : IGroceryService
    {
        private readonly GroceryRepository _repo;

        public GroceryService(GroceryRepository repo)
        {
            _repo = repo;
        }

        public List<GroceryItem> GetAllItems()
        {
            return _repo.GetAllItems();
        }

        public GroceryItem AddItem(GroceryItem item)
        {
            return _repo.AddItem(item);
        }

        // 🔥 UPDATE
        public GroceryItem UpdateItem(int id, GroceryItem item)
        {
            return _repo.UpdateItem(id, item);
        }

        // 🔥 DELETE
        public GroceryItem DeleteItem(int id)
        {
            return _repo.DeleteItem(id);
        }
    }
}