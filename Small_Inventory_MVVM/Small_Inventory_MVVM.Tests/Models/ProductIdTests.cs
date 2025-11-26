using Small_Inventory_MVVM.Models;

namespace Small_Inventory_MVVM.Tests.Models
{
    public class ProductIdTests
    {
        [Fact]
        public void GetID_WithEmptyProductList_ReturnsOne()
        {
            // Arrange
            List<Product> products = new List<Product>();
            ProductID productID = new ProductID(products);

            // Act
            var id = productID.GetId();

            // Assert
            Assert.Equal(1, id);
        }

        [Fact]
        public void GetID_WithMultipleProducts_ReturnsCorrectId()
        {
            // Arrange
            List<Product> products = new List<Product>
            {
                new Product(new ProductID(new List<Product>()), "Product 1", 5, 10.00m, new ValueOfProduct(5, 10.00m)),
                new Product(new ProductID(new List<Product>()), "Product 2", 3, 15.00m, new ValueOfProduct(3, 15.00m)),
                new Product(new ProductID(new List<Product>()), "Product 3", 7, 20.00m, new ValueOfProduct(7, 20.00m))
            };
            ProductID productID = new ProductID(products);
            // Act
            var id = productID.GetId();
            // Assert
            Assert.Equal(4, id);
            Assert.Equal(1, products[0].Id);

            // Remove the first product and check the ID of the next product 
            products.Remove(products[0]);
            Assert.Equal(2, products[0].Id);
        }

    }
}
