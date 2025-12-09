using Microsoft.Playwright;

namespace Tests.Pages
{
    public class ProductsPage
    {
        private readonly IPage _page;

        public ProductsPage(IPage page)
        {
            _page = page;
        }

        // locators
        private ILocator ProductsTitle => _page.Locator(".title");
        private ILocator ProductItems => _page.Locator(".inventory_item");
        private ILocator SortDropdown => _page.Locator(".product_sort_container");
        private ILocator ProductNames => _page.Locator(".inventory_item_name");
        private ILocator ProductPrices => _page.Locator(".inventory_item_price");
        private ILocator CartBadge => _page.Locator(".shopping_cart_badge");

        public async Task GoToProductsPageAsync()
        {
            await _page.GotoAsync("https://www.saucedemo.com/inventory.html");
        }

        // add to cart button
        public ILocator AddToCartButton(string productName) =>
            _page.Locator($".inventory_item:has-text('{productName}') button");

        //remove from cart button
        public ILocator RemoveFromCartButton(string productName) =>
            _page.Locator($".inventory_item:has-text('{productName}') button:has-text('Remove')");

        // methods
        public async Task<bool> IsProductsPageVisibleAsync()
        {
            return await ProductsTitle.IsVisibleAsync();
        }

        public async Task<int> GetProductsCountAsync()
        {
            return await ProductItems.CountAsync();
        }

        public async Task SelectSortOptionAsync(string option)
        {
            await SortDropdown.SelectOptionAsync(new SelectOptionValue { Label = option });
        }

        public async Task<string[]> GetProductNamesAsync()
        {
            var names = await ProductNames.AllInnerTextsAsync();
            return names.ToArray();
        }

        public async Task<decimal[]> GetProductPricesAsync()
        {
            var pricesText = await ProductPrices.AllInnerTextsAsync();
            return pricesText.Select(p => decimal.Parse(p.Replace("$", ""))).ToArray();
        }

        public async Task AddProductToCartAsync(string productName)
        {
            await AddToCartButton(productName).ClickAsync();
        }

        public async Task RemoveProductFromCartAsync(string productName)
        {
            await RemoveFromCartButton(productName).ClickAsync();
        }

        public async Task<int> GetCartItemCountAsync()
        {
            if (await CartBadge.IsVisibleAsync())
            {
                return int.Parse(await CartBadge.InnerTextAsync());
            }
            return 0;
        }
    }
}
