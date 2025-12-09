using NUnit.Framework;
using Reqnroll;
using Tests.Pages;
using Tests.Base;

namespace Tests.Steps
{
    [Binding]
    public class LogoutSteps
    {
        private readonly LoginPage _loginPage;
        private readonly ProductsPage _productsPage;
        private readonly LogoutPage _logoutPage;

        // inject TestBase to get the Playwright Page instance
        public LogoutSteps(TestBase testBase)
        {
            _loginPage = new LoginPage(testBase.Page);
            _productsPage = new ProductsPage(testBase.Page);
            _logoutPage = new LogoutPage(testBase.Page);
        }

        [When("I open the sidebar menu")]
        public async Task WhenIOpenTheSidebarMenu()
        {
            await _logoutPage.OpenSidebarMenuAsync();
        }

        [When("I click the logout button")]
        public async Task WhenIClickTheLogoutButton()
        {
            await _logoutPage.ClickLogoutAsync();
        }

        [Then("I should be redirected to the login page")]
        public async Task ThenIShouldBeRedirectedToTheLoginPage()
        {
            Assert.IsTrue(await _logoutPage.IsOnLoginPageAsync(), "User was not redirected to the login page after logout.");
        }

        [When("I click the browser back button")]
        public async Task WhenIClickTheBrowserBackButton()
        {
            await _logoutPage.ClickBrowserBackButtonAsync();
        }

        [Then("I should remain on the login page")]
        public async Task ThenIShouldRemainOnTheLoginPage()
        {
            Assert.IsTrue(await _logoutPage.IsOnLoginPageAsync(), "Back button restored the previous session, which should not happen.");
        }
    }
}
