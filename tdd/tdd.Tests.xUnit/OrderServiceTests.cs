using Moq;
using FluentAssertions;
using tdd.Application.Interfaces;
using tdd.Application.Services;
using tdd.Domain;
using Xunit;

namespace tdd.Tests.xUnit;

/// <summary>
/// Test class for OrderService using xUnit framework.
/// 
/// This demonstrates testing a service that depends on multiple repositories.
/// OrderService depends on both IOrderRepository and ICustomerRepository.
/// 
/// Dependency Injection in tests with multiple dependencies:
/// - We create mocks for all dependencies
/// - We configure each mock independently
/// - We verify that each dependency is called correctly
/// </summary>
public class OrderServiceTests : IDisposable
{
    // Mock dependencies for OrderService.
    // OrderService requires both order and customer repositories.
    private readonly Mock<IOrderRepository> _mockOrderRepository;
    private readonly Mock<ICustomerRepository> _mockCustomerRepository;
    private readonly IOrderService _orderService;

    /// <summary>
    /// Constructor for setup in xUnit.
    /// Creates all mocks and the service under test.
    /// </summary>
    public OrderServiceTests()
    {
        // Create mocks for all dependencies.
        _mockOrderRepository = new Mock<IOrderRepository>();
        _mockCustomerRepository = new Mock<ICustomerRepository>();

        // Create the service with all mocked dependencies injected.
        // This demonstrates dependency injection with multiple dependencies.
        _orderService = new OrderService(
            _mockOrderRepository.Object,
            _mockCustomerRepository.Object);
    }

    /// <summary>
    /// Test for GetAllOrdersAsync method.
    /// </summary>
    [Fact]
    public async Task GetAllOrdersAsync_ShouldReturnAllOrders()
    {
        // Arrange
        var expectedOrders = new List<Order>
        {
            new Order { Id = 1, CustomerId = 1, Status = "Pending", TotalAmount = 99.99m },
            new Order { Id = 2, CustomerId = 2, Status = "Shipped", TotalAmount = 149.50m }
        };

        _mockOrderRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(expectedOrders);

        // Act
        var result = await _orderService.GetAllOrdersAsync();

        // Assert
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedOrders);
        result.Should().HaveCount(2);

        _mockOrderRepository.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    /// <summary>
    /// Test for CreateOrderAsync with valid order.
    /// Tests that the service validates customer exists before creating order.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_WithValidOrder_ShouldCreateOrder()
    {
        // Arrange
        var newOrder = new Order
        {
            CustomerId = 1,
            Status = "Pending",
            TotalAmount = 99.99m,
            OrderDate = DateTime.UtcNow
        };

        var createdOrder = new Order
        {
            Id = 1,
            CustomerId = newOrder.CustomerId,
            Status = newOrder.Status,
            TotalAmount = newOrder.TotalAmount,
            OrderDate = newOrder.OrderDate
        };

        // Configure mocks:
        // 1. Customer must exist (business rule)
        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(newOrder.CustomerId))
            .ReturnsAsync(true);

        // 2. Order repository will create the order
        _mockOrderRepository
            .Setup(repo => repo.AddAsync(It.IsAny<Order>()))
            .ReturnsAsync(createdOrder);

        // Act
        var result = await _orderService.CreateOrderAsync(newOrder);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(createdOrder.Id);
        result.CustomerId.Should().Be(newOrder.CustomerId);
        result.TotalAmount.Should().Be(newOrder.TotalAmount);

        // Verify both dependencies were called:
        // 1. Customer existence check (business rule)
        _mockCustomerRepository.Verify(repo => repo.ExistsAsync(newOrder.CustomerId), Times.Once);
        
        // 2. Order creation
        _mockOrderRepository.Verify(repo => repo.AddAsync(It.IsAny<Order>()), Times.Once);
    }

    /// <summary>
    /// Test for CreateOrderAsync when customer doesn't exist.
    /// Tests business rule validation.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_WhenCustomerDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var newOrder = new Order
        {
            CustomerId = 999, // Non-existent customer
            Status = "Pending",
            TotalAmount = 99.99m
        };

        // Configure mock to return false (customer doesn't exist).
        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(newOrder.CustomerId))
            .ReturnsAsync(false);

        // Act & Assert
        var act = async () => await _orderService.CreateOrderAsync(newOrder);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Customer with ID {newOrder.CustomerId} does not exist*");

        // Verify that order creation was never attempted.
        _mockOrderRepository.Verify(repo => repo.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    /// <summary>
    /// Test for CreateOrderAsync with invalid total amount (zero or negative).
    /// Tests business rule validation for order amount.
    /// </summary>
    [Fact]
    public async Task CreateOrderAsync_WithInvalidTotalAmount_ShouldThrowException()
    {
        // Arrange
        var invalidOrder = new Order
        {
            CustomerId = 1,
            Status = "Pending",
            TotalAmount = 0 // Invalid: must be greater than zero
        };

        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(invalidOrder.CustomerId))
            .ReturnsAsync(true);

        // Act & Assert
        var act = async () => await _orderService.CreateOrderAsync(invalidOrder);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Order total amount must be greater than zero*");

        // Verify that order creation was never attempted.
        _mockOrderRepository.Verify(repo => repo.AddAsync(It.IsAny<Order>()), Times.Never);
    }

    /// <summary>
    /// Test for UpdateOrderAsync when order exists.
    /// </summary>
    [Fact]
    public async Task UpdateOrderAsync_WhenOrderExists_ShouldUpdateOrder()
    {
        // Arrange
        var orderId = 1;
        var updatedOrder = new Order
        {
            Id = orderId,
            CustomerId = 1,
            Status = "Shipped",
            TotalAmount = 99.99m
        };

        _mockOrderRepository
            .Setup(repo => repo.ExistsAsync(orderId))
            .ReturnsAsync(true);

        _mockOrderRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Order>()))
            .Returns(Task.CompletedTask);

        // Act
        await _orderService.UpdateOrderAsync(updatedOrder);

        // Assert
        _mockOrderRepository.Verify(repo => repo.ExistsAsync(orderId), Times.Once);
        _mockOrderRepository.Verify(repo => repo.UpdateAsync(updatedOrder), Times.Once);
    }

    /// <summary>
    /// Test for DeleteOrderAsync when order exists.
    /// </summary>
    [Fact]
    public async Task DeleteOrderAsync_WhenOrderExists_ShouldDeleteOrder()
    {
        // Arrange
        var orderId = 1;

        _mockOrderRepository
            .Setup(repo => repo.ExistsAsync(orderId))
            .ReturnsAsync(true);

        _mockOrderRepository
            .Setup(repo => repo.DeleteAsync(orderId))
            .Returns(Task.CompletedTask);

        // Act
        await _orderService.DeleteOrderAsync(orderId);

        // Assert
        _mockOrderRepository.Verify(repo => repo.ExistsAsync(orderId), Times.Once);
        _mockOrderRepository.Verify(repo => repo.DeleteAsync(orderId), Times.Once);
    }

    /// <summary>
    /// Cleanup method for xUnit.
    /// </summary>
    public void Dispose()
    {
        // Cleanup if needed (mocks are automatically disposed).
    }
}

