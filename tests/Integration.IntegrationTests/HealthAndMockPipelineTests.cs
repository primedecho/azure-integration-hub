using System.Net;
using System.Net.Http.Json;
using Integration.Application.Jobs;
using Integration.Application.Products;

namespace Integration.IntegrationTests;

public sealed class HealthAndMockPipelineTests : IClassFixture<IntegrationApiFactory>
{
    private readonly HttpClient _client;

    public HealthAndMockPipelineTests(IntegrationApiFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");
        var body = await response.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Contains("Healthy", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task ProductSync_ImportsMockProducts()
    {
        var enqueue = await _client.PostAsJsonAsync("/api/jobs/product-sync", new CreateProductSyncRequest("mock-products"));
        Assert.Equal(HttpStatusCode.Accepted, enqueue.StatusCode);

        var job = await enqueue.Content.ReadFromJsonAsync<IntegrationJobDto>();
        Assert.NotNull(job);

        IntegrationJobDto? completed = null;
        for (var attempt = 0; attempt < 20; attempt++)
        {
            completed = await _client.GetFromJsonAsync<IntegrationJobDto>($"/api/jobs/{job.Id}");
            if (completed?.Status is "Succeeded" or "Failed")
            {
                break;
            }

            await Task.Delay(250);
        }

        Assert.NotNull(completed);
        Assert.Equal("Succeeded", completed.Status);

        IReadOnlyList<ProductDto>? products = null;
        for (var attempt = 0; attempt < 20; attempt++)
        {
            products = await _client.GetFromJsonAsync<List<ProductDto>>("/api/products");
            if (products?.Count >= 3)
            {
                break;
            }

            await Task.Delay(250);
        }

        Assert.NotNull(products);
        Assert.Equal(3, products.Count);
        Assert.Contains(products, product => product.Sku == "AUR-100" && product.Name == "Aurora desk lamp");
    }
}
