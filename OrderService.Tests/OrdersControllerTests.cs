using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Controllers;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;

namespace OrderService.Tests;

public class OrdersControllerTests
{
    [Fact]
    public async Task CreateOrder_Should_Save_Order_And_Publish_Message()
    {
        // Arrange
        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        using var context = new AppDbContext(options);

        var publisherMock = new Mock<IMessagePublisher>();

        var controller = new OrdersController(
            context,
            publisherMock.Object);

        var order = new Order
        {
            CustomerName = "Sudhir",
            Amount = 1000
        };

        // Act
        var result = await controller.CreateOrder(order);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(result);

        Assert.Equal(1, await context.Orders.CountAsync());

        Assert.True(order.Id > 0);

        publisherMock.Verify(
            x => x.PublishAsync(
                It.Is<OrderCreatedEvent>(e =>
                    e.OrderId == order.Id &&
                    e.CustomerName == "Sudhir" &&
                    e.Amount == 1000)),
            Times.Once);
    }
}
