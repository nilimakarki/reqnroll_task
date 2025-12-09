using NUnit.Framework;
using Reqnroll;
using Tests.Pages;
using Tests.Base;

namespace Tests.Steps
{
    [Binding]
    public class ProductsSteps
    {
        private readonly ProductsPage _productsPage;
        private readonly LoginPage _loginPage;

        // inject TestBase to get Playwright Page instance
        public ProductsSteps(TestBase testBase)
        {
            _productsPage = new ProductsPage(testBase.Page);
            _loginPage = new LoginPage(testBase.Page);
        }

        [Given("I am on the products page without logging in")]
        public async Task GivenIAmOnProductsPageWithoutLogin()
        {
            await _productsPage.GoToProductsPageAsync(); // redirect directly to product page
        }

        [Then("I should see the products page")]
        public async Task ThenIShouldSeeProductsPage()
        {
            Assert.IsTrue(await _productsPage.IsProductsPageVisibleAsync(), "Products page is not visible.");
        }

        [Then("I should not see the products page")]
        public async Task ThenIShouldNotSeeProductsPage()
        {
            Assert.IsFalse(await _productsPage.IsProductsPageVisibleAsync(), "Products page should not be visible without login.");
        }

        [Then("I should see the login page")]
        public async Task ThenIShouldSeeLoginPage()
        {
            Assert.IsTrue(await _loginPage.IsOnLoginPageAsync(), "Expected to be on login page.");
        }

        [Then("I should see more than 0 products")]
        public async Task ThenIShouldSeeMoreThanZeroProducts()
        {
            int count = await _productsPage.GetProductsCountAsync();
            Assert.Greater(count, 0, "Expected more than 0 products.");
        }

        [When(@"I sort products by ""(.*)""")]
        public async Task WhenISortProductsBy(string option)
        {
            await _productsPage.SelectSortOptionAsync(option);
        }

        [Then("the product names should be sorted ascending")]
        public async Task ThenProductNamesSortedAscending()
        {
            var names = await _productsPage.GetProductNamesAsync();
            var sorted = names.OrderBy(n => n).ToArray();
            Assert.That(names, Is.EqualTo(sorted));
        }

        [Then("the product names should be sorted descending")]
        public async Task ThenProductNamesSortedDescending()
        {
            var names = await _productsPage.GetProductNamesAsync();
            var sorted = names.OrderByDescending(n => n).ToArray();
            Assert.That(names, Is.EqualTo(sorted));
        }

        [Then("the product prices should be sorted ascending")]
        public async Task ThenProductPricesSortedAscending()
        {
            var prices = await _productsPage.GetProductPricesAsync();
            var sorted = prices.OrderBy(p => p).ToArray();
            Assert.That(prices, Is.EqualTo(sorted));
        }

        [Then("the product prices should be sorted descending")]
        public async Task ThenProductPricesSortedDescending()
        {
            var prices = await _productsPage.GetProductPricesAsync();
            var sorted = prices.OrderByDescending(p => p).ToArray();
            Assert.That(prices, Is.EqualTo(sorted));
        }

        [When(@"I add ""(.*)"" to the cart")]
        public async Task WhenIAddProductToCart(string productName)
        {
            await _productsPage.AddProductToCartAsync(productName);
        }

        [When(@"I remove ""(.*)"" from the cart")]
        public async Task WhenIRemoveProductFromCart(string productName)
        {
            await _productsPage.RemoveProductFromCartAsync(productName);
        }

        [Then(@"the cart count should be (.*)")]
        public async Task ThenCartCountShouldBe(int expectedCount)
        {
            int actualCount = await _productsPage.GetCartItemCountAsync();
            Assert.That(actualCount, Is.EqualTo(expectedCount)); ;
        }
    }
}
