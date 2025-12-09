using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Tests.Pages
{
    public class LoginPage
    {
        private readonly IPage _page;

        public LoginPage(IPage page)
        {
            _page = page;
        }

        // locators
        private ILocator Username => _page.Locator("#user-name");
        private ILocator Password => _page.Locator("#password");
        private ILocator LoginButton => _page.Locator("#login-button");
        private ILocator ProductsTitle => _page.Locator(".title");
        private ILocator ErrorMessage => _page.Locator("h3[data-test='error']");

        //methods
        public async Task GoToLoginPageAsync()
        {
            await _page.GotoAsync("https://www.saucedemo.com/");
        }

        public async Task LoginAsync(string username, string password)
        {
            await Username.FillAsync(username);
            await Password.FillAsync(password);
            await LoginButton.ClickAsync();
        }

        public async Task<bool> IsOnProductsPageAsync()
        {
            return await ProductsTitle.IsVisibleAsync();
        }

        public async Task<string> GetErrorMessageAsync()
        {
            return await ErrorMessage.InnerTextAsync();
        }

        public async Task<bool> IsOnLoginPageAsync()
        {
            return await LoginButton.IsVisibleAsync();
        }
    }
}
