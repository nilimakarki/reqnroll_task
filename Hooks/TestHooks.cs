using System;
using System.Threading.Tasks;
using Reqnroll;
using Tests.Base;
using Tests.Pages;

namespace Tests.Hooks
{
    [Binding]
    public class TestHooks
    {
        private readonly TestBase _testBase;
        private LoginPage _loginPage;

        public TestHooks(TestBase testBase)
        {
            _testBase = testBase;
        }

        // Runs before every scenario
        [BeforeScenario]
        public async Task BeforeScenario()
        {
            // Initialize Playwright and open browser
            await _testBase.StartAsync();

            // Initialize page objects after Page is ready
            _loginPage = new LoginPage(_testBase.Page);
        }

        // AUTO LOGIN HOOK — Only for scenarios tagged with @NeedsLogin
        [BeforeScenario("@RequiresLogin")]
        public async Task AutoLogin()
        {
            await _loginPage.GoToLoginPageAsync();
            await _loginPage.LoginAsync("standard_user", "secret_sauce");

            // Verify login success
            if (!await _loginPage.IsOnProductsPageAsync())
                throw new Exception("Login failed in hook.");
        }

        // Runs after every scenario
        [AfterScenario]
        public async Task AfterScenario()
        {
            await _testBase.StopAsync();
        }

        // Optional helper to expose LoginPage to steps
        public LoginPage GetLoginPage() => _loginPage;
    }
}
