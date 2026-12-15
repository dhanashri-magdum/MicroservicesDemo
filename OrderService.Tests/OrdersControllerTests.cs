using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OrderService.Controllers;
using OrderService.Data;
using OrderService.Models;
using OrderService.Services;
using Microsoft.Extensions.Configuration;

namespace OrderService.Tests;

public class OrdersControllerTests
{
    [Fact]
    public async Task CreateOrder_Should_Save_Order_And_Publish_Message()
    {
        // Arrange

        var options =
            new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(
                    Guid.NewGuid().ToString())
                .Options;

        var context =
            new AppDbContext(options);

        var publisherMock =
            new Mock<IMessagePublisher>();

        var configMock =
   new Mock<IConfiguration>();

        var controller =
      new OrdersController(
          context,
          configMock.Object,
          publisherMock.Object);



        var order = new Order
        {
            CustomerName = "Sudhir",
            Amount = 1000
        };

        // Act

        var result =
            await controller.CreateOrder(order);

        // Assert

        Assert.IsType<OkObjectResult>(result);
        Assert.Equal(
                1,
             context.Orders.Count());
        

        publisherMock.Verify(
            x => x.PublishAsync(
                It.IsAny<OrderCreatedEvent>()),
            Times.Once);
    }
}