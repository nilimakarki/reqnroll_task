using Microsoft.Playwright;

namespace Tests.Pages
{
    public class CheckoutPage
    {
        private readonly IPage _page;

        public CheckoutPage(IPage page)
        {
            _page = page;
        }

        // locators
        private ILocator CartButton => _page.Locator(".shopping_cart_link");
        private ILocator CheckoutButton => _page.Locator("#checkout");
        private ILocator FirstNameInput => _page.Locator("#first-name");
        private ILocator LastNameInput => _page.Locator("#last-name");
        private ILocator PostalCodeInput => _page.Locator("#postal-code");
        private ILocator ContinueButton => _page.Locator("#continue");
        private ILocator FinishButton => _page.Locator("#finish");
        private ILocator CheckoutCompleteTitle => _page.Locator(".complete-header");
        private ILocator ErrorMessage => _page.Locator("[data-test='error']");

        // methods
        public async Task GoToCartAsync()
        {
            await CartButton.ClickAsync();
        }

        public async Task ClickCheckoutAsync()
        {
            await CheckoutButton.ClickAsync();
        }

        public async Task FillCheckoutInformationAsync(string firstName, string lastName, string postalCode)
        {
            await FirstNameInput.FillAsync(firstName);
            await LastNameInput.FillAsync(lastName);
            await PostalCodeInput.FillAsync(postalCode);
        }

        public async Task ClickContinueAsync()
        {
            await ContinueButton.ClickAsync();
        }

        public async Task ClickFinishAsync()
        {
            await FinishButton.ClickAsync();
        }

        public async Task<string> GetCheckoutCompleteTitleAsync()
        {
            return await CheckoutCompleteTitle.InnerTextAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.InnerTextAsync();
        }
    }
}
