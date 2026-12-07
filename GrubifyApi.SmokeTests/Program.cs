using GrubifyApi.Controllers;
using GrubifyApi.Models;
using Microsoft.AspNetCore.Mvc;

var userId = $"smoke-{Guid.NewGuid():N}";
var controller = new CartController();
var before = GC.GetAllocatedBytesForCurrentThread();

for (var i = 0; i < 10; i++)
{
    var response = controller.AddItemToCart(userId, new AddCartItemRequest
    {
        FoodItemId = 1,
        Quantity = 1
    });

    if (response.Result is not OkObjectResult { Value: Cart cart } ||
        cart.Items.Count != 1 || cart.Items[0].Quantity != i + 1)
    {
        throw new InvalidOperationException($"Add to Cart failed on request {i + 1}.");
    }
}

var allocated = GC.GetAllocatedBytesForCurrentThread() - before;
if (allocated >= 1024 * 1024)
{
    throw new InvalidOperationException($"Add to Cart allocated {allocated:N0} bytes for 10 requests; expected less than 1 MiB.");
}

Console.WriteLine($"PASS: 10 cart additions succeeded with {allocated:N0} bytes allocated on the test thread.");
