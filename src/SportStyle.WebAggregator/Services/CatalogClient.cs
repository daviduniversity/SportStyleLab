using SportStyle.WebAggregator.Models;

public class CatalogClient(HttpClient httpClient)
{
    public async Task<CatalogProductDto?> GetProductAsync(Guid id)
    {
        return await httpClient.GetFromJsonAsync<CatalogProductDto>($"/api/products/{id}");
    }
}