using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using FluentAssertions;
using tdd.Application.Interfaces;
using tdd.Application.Services;
using tdd.Domain;

namespace tdd.Tests.MSTest;

/// <summary>
/// Test class for CustomerService using MSTest framework.
/// 
/// TDD (Test-Driven Development) principles:
/// - Write tests first (Red phase)
/// - Implement minimal code to pass (Green phase)
/// - Refactor (Refactor phase)
/// 
/// This test class demonstrates:
/// 1. Dependency Injection in tests - using Moq to create mock dependencies
/// 2. Moq framework - for creating mock objects of interfaces
/// 3. FluentAssertions - for readable, fluent assertion syntax
/// 4. Async testing - testing async service methods
/// 5. Clean Architecture testing - testing application layer services in isolation
/// </summary>
[TestClass]
public class CustomerServiceTests
{
    // Moq mock objects for dependencies.
    // In Clean Architecture, we test services in isolation by mocking their dependencies (repositories).
    // This allows us to:
    // - Test business logic without database dependencies
    // - Control what dependencies return
    // - Verify that services call dependencies correctly
    // - Run tests fast (no database I/O)
    private Mock<ICustomerRepository> _mockCustomerRepository = null!;
    private ICustomerService _customerService = null!;

    /// <summary>
    /// Setup method that runs before each test.
    /// This is where we initialize mocks and the service under test.
    /// 
    /// Dependency Injection in tests:
    /// Instead of using a real database or repository, we create a mock (fake implementation).
    /// Moq automatically creates a mock object that implements the interface.
    /// We can then configure what this mock returns when methods are called.
    /// </summary>
    [TestInitialize]
    public void Setup()
    {
        // Create a mock of ICustomerRepository using Moq.
        // Mock<T> creates a mock object that implements the T interface.
        // This mock can be configured to return specific values when methods are called.
        _mockCustomerRepository = new Mock<ICustomerRepository>();

        // Create the service under test with the mock repository injected.
        // This is constructor injection - we manually inject the dependency.
        // In the real application, ASP.NET Core's DI container does this automatically.
        // In tests, we do it manually for control and to use mocks.
        _customerService = new CustomerService(_mockCustomerRepository.Object);
    }

    /// <summary>
    /// Test for GetAllCustomersAsync method.
    /// Tests that the service correctly retrieves all customers from the repository.
    /// 
    /// Async testing: We use async/await in tests just like in production code.
    /// </summary>
    [TestMethod]
    public async Task GetAllCustomersAsync_ShouldReturnAllCustomers()
    {
        // Arrange: Set up test data and configure mock behavior.
        // In TDD, this is where you define what you expect to happen.

        // Create sample customers for testing.
        var expectedCustomers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com" },
            new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com" }
        };

        // Configure the mock repository to return our test data when GetAllAsync is called.
        // Setup() configures the mock's behavior.
        // ReturnsAsync() is used for async methods - it returns a completed Task.
        _mockCustomerRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(expectedCustomers);

        // Act: Execute the method under test.
        // This is what we're actually testing.
        var result = await _customerService.GetAllCustomersAsync();

        // Assert: Verify the results using FluentAssertions.
        // FluentAssertions provides readable, fluent syntax for assertions.
        // It makes test failures easier to understand.

        // Verify that the result is not null.
        result.Should().NotBeNull();

        // Verify that the result contains the expected customers.
        result.Should().BeEquivalentTo(expectedCustomers);

        // Verify that the service called the repository's GetAllAsync method exactly once.
        // This ensures the service is using the repository correctly.
        _mockCustomerRepository.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    /// <summary>
    /// Test for GetCustomerByIdAsync method.
    /// Tests that the service correctly retrieves a customer by ID.
    /// </summary>
    [TestMethod]
    public async Task GetCustomerByIdAsync_WhenCustomerExists_ShouldReturnCustomer()
    {
        // Arrange
        var customerId = 1;
        var expectedCustomer = new Customer
        {
            Id = customerId,
            FirstName = "John",
            LastName = "Doe",
            Email = "john@example.com",
            Address = "123 Main St"
        };

        // Configure mock to return the customer when GetByIdAsync is called with the ID.
        _mockCustomerRepository
            .Setup(repo => repo.GetByIdAsync(customerId))
            .ReturnsAsync(expectedCustomer);

        // Act
        var result = await _customerService.GetCustomerByIdAsync(customerId);

        // Assert using FluentAssertions
        // FluentAssertions provides intuitive assertions like:
        // - Should().NotBeNull() - checks for null
        // - Should().BeEquivalentTo() - deep equality check
        // - Should().Be() - reference equality
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedCustomer);
        result!.Id.Should().Be(customerId);

        // Verify that the repository method was called with the correct parameter.
        _mockCustomerRepository.Verify(repo => repo.GetByIdAsync(customerId), Times.Once);
    }

    /// <summary>
    /// Test for GetCustomerByIdAsync when customer doesn't exist.
    /// Tests that the service returns null when customer is not found.
    /// </summary>
    [TestMethod]
    public async Task GetCustomerByIdAsync_WhenCustomerDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var customerId = 999;

        // Configure mock to return null when customer doesn't exist.
        _mockCustomerRepository
            .Setup(repo => repo.GetByIdAsync(customerId))
            .ReturnsAsync((Customer?)null);

        // Act
        var result = await _customerService.GetCustomerByIdAsync(customerId);

        // Assert
        result.Should().BeNull();
        _mockCustomerRepository.Verify(repo => repo.GetByIdAsync(customerId), Times.Once);
    }

    /// <summary>
    /// Test for CreateCustomerAsync method.
    /// Tests that the service correctly creates a customer with validation.
    /// 
    /// This test demonstrates testing business logic (validation) in the service.
    /// </summary>
    [TestMethod]
    public async Task CreateCustomerAsync_WithValidCustomer_ShouldCreateCustomer()
    {
        // Arrange
        var newCustomer = new Customer
        {
            FirstName = "Bob",
            LastName = "Johnson",
            Email = "bob@example.com",
            Address = "456 Oak Ave"
        };

        var createdCustomer = new Customer
        {
            Id = 3,
            FirstName = newCustomer.FirstName,
            LastName = newCustomer.LastName,
            Email = newCustomer.Email,
            Address = newCustomer.Address
        };

        // Configure mock to return the created customer when AddAsync is called.
        _mockCustomerRepository
            .Setup(repo => repo.AddAsync(It.IsAny<Customer>()))
            .ReturnsAsync(createdCustomer);

        // Act
        var result = await _customerService.CreateCustomerAsync(newCustomer);

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().Be(createdCustomer.Id);
        result.FirstName.Should().Be(newCustomer.FirstName);
        result.Email.Should().Be(newCustomer.Email);

        // Verify that AddAsync was called exactly once.
        // It.IsAny<Customer>() means "any Customer object" - we don't care about the exact instance.
        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Once);
    }

    /// <summary>
    /// Test for CreateCustomerAsync with invalid data (missing first name).
    /// Tests that the service validates input and throws an exception.
    /// 
    /// This demonstrates testing error handling and validation logic.
    /// </summary>
    [TestMethod]
    public async Task CreateCustomerAsync_WithMissingFirstName_ShouldThrowException()
    {
        // Arrange
        var invalidCustomer = new Customer
        {
            FirstName = string.Empty, // Invalid: first name is empty
            LastName = "Smith",
            Email = "test@example.com"
        };

        // Act & Assert
        // FluentAssertions provides fluent syntax for testing exceptions.
        // The async version uses async/await pattern.
        var act = async () => await _customerService.CreateCustomerAsync(invalidCustomer);

        // Assert that an ArgumentException is thrown.
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*First name is required*");

        // Verify that AddAsync was never called (validation should prevent creation).
        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for UpdateCustomerAsync method.
    /// Tests that the service correctly updates an existing customer.
    /// </summary>
    [TestMethod]
    public async Task UpdateCustomerAsync_WhenCustomerExists_ShouldUpdateCustomer()
    {
        // Arrange
        var existingCustomerId = 1;
        var updatedCustomer = new Customer
        {
            Id = existingCustomerId,
            FirstName = "John",
            LastName = "Doe Updated",
            Email = "john.updated@example.com",
            Address = "789 New St"
        };

        // Configure mock to return true when checking if customer exists.
        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(existingCustomerId))
            .ReturnsAsync(true);

        // Configure mock for UpdateAsync - it returns Task.CompletedTask for void methods.
        _mockCustomerRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Customer>()))
            .Returns(Task.CompletedTask);

        // Act
        await _customerService.UpdateCustomerAsync(updatedCustomer);

        // Assert
        // Verify that both methods were called in the correct order.
        _mockCustomerRepository.Verify(repo => repo.ExistsAsync(existingCustomerId), Times.Once);
        _mockCustomerRepository.Verify(repo => repo.UpdateAsync(updatedCustomer), Times.Once);
    }

    /// <summary>
    /// Test for UpdateCustomerAsync when customer doesn't exist.
    /// Tests that the service throws an exception when trying to update a non-existent customer.
    /// </summary>
    [TestMethod]
    public async Task UpdateCustomerAsync_WhenCustomerDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var nonExistentCustomerId = 999;
        var customer = new Customer { Id = nonExistentCustomerId, FirstName = "Test", LastName = "User", Email = "test@example.com" };

        // Configure mock to return false (customer doesn't exist).
        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(nonExistentCustomerId))
            .ReturnsAsync(false);

        // Act & Assert
        var act = async () => await _customerService.UpdateCustomerAsync(customer);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Customer with ID {nonExistentCustomerId} does not exist*");

        // Verify that UpdateAsync was never called.
        _mockCustomerRepository.Verify(repo => repo.UpdateAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for DeleteCustomerAsync method.
    /// Tests that the service correctly deletes an existing customer.
    /// </summary>
    [TestMethod]
    public async Task DeleteCustomerAsync_WhenCustomerExists_ShouldDeleteCustomer()
    {
        // Arrange
        var customerId = 1;

        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(customerId))
            .ReturnsAsync(true);

        _mockCustomerRepository
            .Setup(repo => repo.DeleteAsync(customerId))
            .Returns(Task.CompletedTask);

        // Act
        await _customerService.DeleteCustomerAsync(customerId);

        // Assert
        _mockCustomerRepository.Verify(repo => repo.ExistsAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(repo => repo.DeleteAsync(customerId), Times.Once);
    }

    /// <summary>
    /// Test for DeleteCustomerAsync when customer doesn't exist.
    /// Tests that the service throws an exception when trying to delete a non-existent customer.
    /// </summary>
    [TestMethod]
    public async Task DeleteCustomerAsync_WhenCustomerDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var nonExistentCustomerId = 999;

        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(nonExistentCustomerId))
            .ReturnsAsync(false);

        // Act & Assert
        var act = async () => await _customerService.DeleteCustomerAsync(nonExistentCustomerId);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Customer with ID {nonExistentCustomerId} does not exist*");

        // Verify that DeleteAsync was never called.
        _mockCustomerRepository.Verify(repo => repo.DeleteAsync(It.IsAny<int>()), Times.Never);
    }
}

