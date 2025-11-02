using Moq;
using FluentAssertions;
using tdd.Application.Interfaces;
using tdd.Application.Services;
using tdd.Domain;
using Xunit;

namespace tdd.Tests.xUnit;

/// <summary>
/// Test class for CustomerService using xUnit framework.
/// 
/// xUnit vs MSTest differences:
/// - xUnit uses [Fact] for tests instead of [TestMethod]
/// - xUnit uses constructor for setup instead of [TestInitialize]
/// - xUnit uses IDisposable for cleanup instead of [TestCleanup]
/// - xUnit uses [Theory] for parameterized tests
/// 
/// This test class demonstrates:
/// 1. Dependency Injection in tests using Moq
/// 2. xUnit framework features
/// 3. FluentAssertions for readable assertions
/// 4. Async testing
/// 5. Testing in isolation with mocks
/// </summary>
public class CustomerServiceTests : IDisposable
{
    // Moq mock objects for dependencies.
    // In Clean Architecture tests, we mock dependencies to test services in isolation.
    // This is Dependency Injection in tests - we inject mock dependencies.
    private readonly Mock<ICustomerRepository> _mockCustomerRepository;
    private readonly ICustomerService _customerService;

    /// <summary>
    /// Constructor is used for setup in xUnit.
    /// This runs before each test method.
    /// 
    /// Dependency Injection in tests:
    /// We create mock dependencies and manually inject them into the service.
    /// This gives us full control over what dependencies return.
    /// </summary>
    public CustomerServiceTests()
    {
        // Create a mock of ICustomerRepository using Moq.
        // Mock<T> creates a fake implementation of the interface.
        // We can configure it to return specific values when methods are called.
        _mockCustomerRepository = new Mock<ICustomerRepository>();

        // Create the service under test with the mock repository injected.
        // This is manual dependency injection for testing.
        // In production, ASP.NET Core DI container does this automatically.
        // In tests, we do it manually so we can use mocks and control behavior.
        _customerService = new CustomerService(_mockCustomerRepository.Object);
    }

    /// <summary>
    /// Test for GetAllCustomersAsync method using xUnit [Fact] attribute.
    /// 
    /// xUnit test naming: MethodName_Scenario_ExpectedBehavior
    /// This makes it clear what is being tested and what the expected result is.
    /// </summary>
    [Fact]
    public async Task GetAllCustomersAsync_ShouldReturnAllCustomers()
    {
        // Arrange: Set up test data and mock behavior.
        // This is the "Given" part of Given-When-Then pattern.

        var expectedCustomers = new List<Customer>
        {
            new Customer { Id = 1, FirstName = "John", LastName = "Doe", Email = "john@example.com" },
            new Customer { Id = 2, FirstName = "Jane", LastName = "Smith", Email = "jane@example.com" }
        };

        // Configure mock to return test data when GetAllAsync is called.
        // Setup() configures the mock's behavior.
        // ReturnsAsync() is used for async methods.
        _mockCustomerRepository
            .Setup(repo => repo.GetAllAsync())
            .ReturnsAsync(expectedCustomers);

        // Act: Execute the method under test.
        // This is the "When" part - what action are we testing?
        var result = await _customerService.GetAllCustomersAsync();

        // Assert: Verify the results using FluentAssertions.
        // This is the "Then" part - what should the result be?

        // FluentAssertions provides readable assertions:
        // - Should().NotBeNull() - checks for null
        // - Should().BeEquivalentTo() - deep equality (compares properties)
        // - Should().HaveCount() - checks collection count
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedCustomers);
        result.Should().HaveCount(2);

        // Verify that the repository method was called exactly once.
        // This ensures the service is using the repository correctly.
        // Verification is important in tests to ensure correct interaction with dependencies.
        _mockCustomerRepository.Verify(repo => repo.GetAllAsync(), Times.Once);
    }

    /// <summary>
    /// Test for GetCustomerByIdAsync when customer exists.
    /// </summary>
    [Fact]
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

        _mockCustomerRepository
            .Setup(repo => repo.GetByIdAsync(customerId))
            .ReturnsAsync(expectedCustomer);

        // Act
        var result = await _customerService.GetCustomerByIdAsync(customerId);

        // Assert using FluentAssertions
        // FluentAssertions provides intuitive, readable assertions.
        result.Should().NotBeNull();
        result.Should().BeEquivalentTo(expectedCustomer);
        result!.Id.Should().Be(customerId);
        result.FirstName.Should().Be("John");

        _mockCustomerRepository.Verify(repo => repo.GetByIdAsync(customerId), Times.Once);
    }

    /// <summary>
    /// Test for GetCustomerByIdAsync when customer doesn't exist.
    /// </summary>
    [Fact]
    public async Task GetCustomerByIdAsync_WhenCustomerDoesNotExist_ShouldReturnNull()
    {
        // Arrange
        var customerId = 999;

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
    /// Test for CreateCustomerAsync with valid customer.
    /// Tests business logic (validation) in the service.
    /// </summary>
    [Fact]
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

        // It.IsAny<Customer>() means "any Customer object" - we're not checking the exact instance.
        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Once);
    }

    /// <summary>
    /// Test for CreateCustomerAsync with invalid data.
    /// Tests validation logic in the service.
    /// 
    /// This demonstrates testing error handling and business rules.
    /// </summary>
    [Fact]
    public async Task CreateCustomerAsync_WithMissingFirstName_ShouldThrowException()
    {
        // Arrange
        var invalidCustomer = new Customer
        {
            FirstName = string.Empty, // Invalid: empty first name
            LastName = "Smith",
            Email = "test@example.com"
        };

        // Act & Assert
        // FluentAssertions provides fluent syntax for testing exceptions.
        // The async version uses async/await pattern.
        var act = async () => await _customerService.CreateCustomerAsync(invalidCustomer);

        // Assert that an ArgumentException is thrown with a message containing "First name is required".
        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*First name is required*");

        // Verify that AddAsync was never called (validation prevents creation).
        // Times.Never means the method should not be called at all.
        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for CreateCustomerAsync with missing last name.
    /// Tests another validation rule.
    /// </summary>
    [Fact]
    public async Task CreateCustomerAsync_WithMissingLastName_ShouldThrowException()
    {
        // Arrange
        var invalidCustomer = new Customer
        {
            FirstName = "John",
            LastName = string.Empty, // Invalid: empty last name
            Email = "test@example.com"
        };

        // Act & Assert
        var act = async () => await _customerService.CreateCustomerAsync(invalidCustomer);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Last name is required*");

        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for CreateCustomerAsync with missing email.
    /// Tests email validation rule.
    /// </summary>
    [Fact]
    public async Task CreateCustomerAsync_WithMissingEmail_ShouldThrowException()
    {
        // Arrange
        var invalidCustomer = new Customer
        {
            FirstName = "John",
            LastName = "Doe",
            Email = string.Empty // Invalid: empty email
        };

        // Act & Assert
        var act = async () => await _customerService.CreateCustomerAsync(invalidCustomer);

        await act.Should().ThrowAsync<ArgumentException>()
            .WithMessage("*Email is required*");

        _mockCustomerRepository.Verify(repo => repo.AddAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for UpdateCustomerAsync when customer exists.
    /// Tests the update operation.
    /// </summary>
    [Fact]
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

        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(existingCustomerId))
            .ReturnsAsync(true);

        _mockCustomerRepository
            .Setup(repo => repo.UpdateAsync(It.IsAny<Customer>()))
            .Returns(Task.CompletedTask);

        // Act
        await _customerService.UpdateCustomerAsync(updatedCustomer);

        // Assert
        // Verify that both methods were called in the correct order.
        // This ensures the service follows the correct flow:
        // 1. Check if customer exists
        // 2. If exists, update the customer
        _mockCustomerRepository.Verify(repo => repo.ExistsAsync(existingCustomerId), Times.Once);
        _mockCustomerRepository.Verify(repo => repo.UpdateAsync(updatedCustomer), Times.Once);
    }

    /// <summary>
    /// Test for UpdateCustomerAsync when customer doesn't exist.
    /// Tests error handling when trying to update a non-existent customer.
    /// </summary>
    [Fact]
    public async Task UpdateCustomerAsync_WhenCustomerDoesNotExist_ShouldThrowException()
    {
        // Arrange
        var nonExistentCustomerId = 999;
        var customer = new Customer 
        { 
            Id = nonExistentCustomerId, 
            FirstName = "Test", 
            LastName = "User", 
            Email = "test@example.com" 
        };

        _mockCustomerRepository
            .Setup(repo => repo.ExistsAsync(nonExistentCustomerId))
            .ReturnsAsync(false);

        // Act & Assert
        var act = async () => await _customerService.UpdateCustomerAsync(customer);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Customer with ID {nonExistentCustomerId} does not exist*");

        // Verify that UpdateAsync was never called (validation prevents update).
        _mockCustomerRepository.Verify(repo => repo.UpdateAsync(It.IsAny<Customer>()), Times.Never);
    }

    /// <summary>
    /// Test for DeleteCustomerAsync when customer exists.
    /// </summary>
    [Fact]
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
        // Verify that both methods were called in the correct order.
        _mockCustomerRepository.Verify(repo => repo.ExistsAsync(customerId), Times.Once);
        _mockCustomerRepository.Verify(repo => repo.DeleteAsync(customerId), Times.Once);
    }

    /// <summary>
    /// Test for DeleteCustomerAsync when customer doesn't exist.
    /// </summary>
    [Fact]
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

    /// <summary>
    /// Cleanup method for xUnit (implements IDisposable).
    /// This is where you would clean up resources if needed.
    /// In our case, the mocks don't need cleanup, but this shows the pattern.
    /// </summary>
    public void Dispose()
    {
        // In xUnit, cleanup is done in Dispose() if the class implements IDisposable.
        // The test framework automatically calls Dispose() after each test.
        // This is different from MSTest which uses [TestCleanup].
        
        // In our case, we don't have resources to clean up.
        // The mocks are automatically garbage collected.
        // But this shows the pattern for when you do need cleanup.
    }
}

