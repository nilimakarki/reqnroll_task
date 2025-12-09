using Microsoft.Playwright;

namespace Tests.Pages
{
    public class LogoutPage
    {
        private readonly IPage _page;

        public LogoutPage(IPage page)
        {
            _page = page;
        }

        //locators
        private ILocator SidebarMenuButton => _page.Locator("#react-burger-menu-btn");
        private ILocator LogoutLink => _page.Locator("#logout_sidebar_link");

        // login page url check after logout
        public string LoginPageUrl => "https://www.saucedemo.com/";

        // methods
        public async Task OpenSidebarMenuAsync()
        {
            await SidebarMenuButton.ClickAsync();
        }

        public async Task ClickLogoutAsync()
        {
            await LogoutLink.ClickAsync();
        }

        public async Task<bool> IsOnLoginPageAsync()
        {
            return _page.Url.Contains("https://www.saucedemo.com/");
        }

        public async Task ClickBrowserBackButtonAsync()
        {
            await _page.GoBackAsync();
        }
    }
}
