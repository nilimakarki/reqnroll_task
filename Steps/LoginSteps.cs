using NUnit.Framework;
using Reqnroll;
using Tests.Pages;
using Tests.Base;

namespace Tests.Steps
{
    [Binding]
    public class LoginSteps
    {
        private readonly LoginPage _loginPage;

        // inject TestBase to get IPage instance
        public LoginSteps(TestBase testBase)
        {
            _loginPage = new LoginPage(testBase.Page);
        }

        [Given("I am on the login page")]
        public async Task GivenIAmOnLoginPage()
        {
            await _loginPage.GoToLoginPageAsync();
        }

        [When(@"I login with username ""(.*)"" and password ""(.*)""")]
        public async Task WhenILoginWithCredentials(string username, string password)
        {
            await _loginPage.LoginAsync(username, password);
        }

        [Then("I should land on the products page")]
        public async Task ThenIShouldLandOnProductsPage()
        {
            Assert.IsTrue(await _loginPage.IsOnProductsPageAsync());
        }

        [Then(@"I should see the error message ""(.*)""")]
        public async Task ThenIShouldSeeTheErrorMessage(string expectedError)
        {
            var actualError = await _loginPage.GetErrorMessageAsync();
            Assert.That(actualError, Is.EqualTo(expectedError));
        }
    }
}
