using GrubifyApi.Controllers;
using Xunit;

namespace GrubifyApi.Tests;

public class CartControllerMemoryTests
{
    [Fact]
    public void AddItemToCart_DoesNotRetainRequestBuffers()
    {
        var controller = new CartController();
        controller.AddItemToCart("warmup-user", new AddCartItemRequest { FoodItemId = 1, Quantity = 1, SpecialInstructions = "warmup" });

        GC.Collect();
        GC.WaitForPendingFinalizers();
        GC.Collect();
        long before = GC.GetTotalMemory(true);

        for (int i = 0; i < 20; i++)
        {
            controller.AddItemToCart($"user-{i}", new AddCartItemRequest { FoodItemId = (i % 15) + 1, Quantity = 1 });
        }

        long after = GC.GetTotalMemory(true);
        long retained = after - before;
        Assert.True(retained < 100L * 1024 * 1024,
            $"AddItemToCart retained {retained / (1024 * 1024)} MB after 20 requests; expected less than 100 MB.");
    }
}
