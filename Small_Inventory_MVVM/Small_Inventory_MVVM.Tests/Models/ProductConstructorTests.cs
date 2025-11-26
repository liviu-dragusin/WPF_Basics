using Small_Inventory_MVVM.Models;

namespace Small_Inventory_MVVM.Tests.Models;

public class ProductConstructorTests
{
    [Fact]
    public void Constructor_WithValidParameters_CreatesProductSuccessfully()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Test Product";
        var quantity = 10;
        var price = 25.50m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(productID, product.ProductID);
        Assert.Equal(name, product.Name);
        Assert.Equal(quantity, product.Quantity);
        Assert.Equal(price, product.Price);
        Assert.Equal(value, product.Value);
    }

    [Fact]
    public void Constructor_WithEmptyName_CreatesProductWithEmptyName()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = string.Empty;
        var quantity = 5;
        var price = 10.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(string.Empty, product.Name);
    }

    [Fact]
    public void Constructor_WithZeroQuantity_CreatesProductWithZeroQuantity()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Out of Stock Product";
        var quantity = 0;
        var price = 15.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(0, product.Quantity);
    }

    [Fact]
    public void Constructor_WithZeroPrice_CreatesProductWithZeroPrice()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Free Product";
        var quantity = 10;
        var price = 0m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(0m, product.Price);
    }

    [Fact]
    public void Constructor_WithNegativeQuantity_CreatesProductWithNegativeQuantity()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Test Product";
        var quantity = -5;
        var price = 20.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(-5, product.Quantity);
    }

    [Fact]
    public void Constructor_WithNegativePrice_CreatesProductWithNegativePrice()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Test Product";
        var quantity = 10;
        var price = -15.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(-15.00m, product.Price);
    }

    [Theory]
    [InlineData("Product A", 1, 10.00)]
    [InlineData("Product B", 100, 0.50)]
    [InlineData("Product C", 50, 999.99)]
    [InlineData("", 0, 0.00)]
    public void Constructor_WithVariousParameters_CreatesProductCorrectly(
        string name, int quantity, decimal price)
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(productID, product.ProductID);
        Assert.Equal(name, product.Name);
        Assert.Equal(quantity, product.Quantity);
        Assert.Equal(price, product.Price);
        Assert.Equal(value, product.Value);
    }

    [Fact]
    public void Constructor_InitializesIdPropertyCorrectly()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var value = new ValueOfProduct(10, 5.00m);

        // Act
        var product = new Product(productID, "Test", 10, 5.00m, value);

        // Assert
        Assert.True(product.Id > 0);
    }

    [Fact]
    public void Constructor_InitializesTotalValuePropertyCorrectly()
    {
        // Arrange
        var quantity = 10;
        var price = 5.00m;
        var expectedTotal = 50.00m;
        var products = new List<Product>();
        var productID = new ProductID(products);
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, "Test", quantity, price, value);

        // Assert
        Assert.Equal(expectedTotal, product.TotalValue);
    }

    [Fact]
    public void Constructor_WithLargeQuantityAndPrice_CreatesProductSuccessfully()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Expensive Product";
        var quantity = int.MaxValue;
        var price = decimal.MaxValue;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(int.MaxValue, product.Quantity);
        Assert.Equal(decimal.MaxValue, product.Price);
    }

    [Fact]
    public void Constructor_WithWhitespaceName_CreatesProductWithWhitespaceName()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "   ";
        var quantity = 5;
        var price = 10.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("   ", product.Name);
    }

    [Fact]
    public void Constructor_WithSpecialCharactersInName_CreatesProductSuccessfully()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = "Product @#$% 123!";
        var quantity = 5;
        var price = 10.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal("Product @#$% 123!", product.Name);
    }

    [Fact]
    public void Constructor_WithVeryLongName_CreatesProductSuccessfully()
    {
        // Arrange
        var products = new List<Product>();
        var productID = new ProductID(products);
        var name = new string('A', 1000);
        var quantity = 5;
        var price = 10.00m;
        var value = new ValueOfProduct(quantity, price);

        // Act
        var product = new Product(productID, name, quantity, price, value);

        // Assert
        Assert.NotNull(product);
        Assert.Equal(1000, product.Name.Length);
    }
}
