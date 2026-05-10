using System.Net.Http.Json;
using Siemens.Internship2026.GradeBook.Interfaces;
using Siemens.Internship2026.GradeBook.Models;

namespace Siemens.Internship2026.GradeBook.Repositories;

// Fetches item data from an external HTTP endpoint
public class ItemRepository : IItemRepository
{
    private const string DataUrl =
        "https://gist.githubusercontent.com/ArdeleanTudor/8ea407832cd9794960e0e6bbd1319f6e/raw/145b121103dd1cee3737a681c487f7295ac82e6b/gistfile1.txt";

    private readonly HttpClient _httpClient;

    public ItemRepository(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<Item?> GetByIdAsync(int id)
    {
        var items = await FetchItemsAsync();
        return items.FirstOrDefault(i => i.Id == id);
    }

    public async Task<IEnumerable<Item>> GetAllAsync()
    {
        return await FetchItemsAsync();
    }

    private async Task<List<Item>> FetchItemsAsync()
    {
        var response = await _httpClient.GetFromJsonAsync<ItemsResponse>(DataUrl);
        return response?.Items ?? [];
    }
}
