using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Services;

// Handles business logic for items
public class ItemService : IItemService
{
    private readonly IItemRepository _repository;

    public ItemService(IItemRepository repository)
    {
        _repository = repository;
    }

    public Task<Item?> GetByIdAsync(int id)
    {
        return _repository.GetByIdAsync(id);
    }

    public Task<IEnumerable<Item>> GetAllAsync()
    {
        return _repository.GetAllAsync();
    }

    // Returns the first N items that are active and have a passing value (>= 5)
    public async Task<IEnumerable<Item>> GetTopPassingActiveAsync(int n)
    {
        var items = await _repository.GetAllAsync();
        return items
            .Where(i => i.IsActive && i.Value >= 5)
            .Take(n);
    }
}
