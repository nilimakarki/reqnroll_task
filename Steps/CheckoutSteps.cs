using NUnit.Framework;
using Reqnroll;
using Tests.Pages;
using Tests.Base;

namespace Tests.Steps
{
    [Binding]
    public class CheckoutSteps
    {
        private readonly CheckoutPage _checkoutPage;
        private readonly ProductsPage _productsPage;

        // inject TestBase to get IPage instance
        public CheckoutSteps(TestBase testBase)
        {
            _checkoutPage = new CheckoutPage(testBase.Page);
            _productsPage = new ProductsPage(testBase.Page);
        }

        [When("I go to the cart")]
        public async Task WhenIGoToTheCart()
        {
            await _checkoutPage.GoToCartAsync();
        }

        [When("I click checkout")]
        public async Task WhenIClickCheckout()
        {
            await _checkoutPage.ClickCheckoutAsync();
        }

        [When(@"I fill checkout information with first name ""(.*)"", last name ""(.*)"", postal code ""(.*)""")]
        public async Task WhenIFillCheckoutInformation(string firstName, string lastName, string postalCode)
        {
            await _checkoutPage.FillCheckoutInformationAsync(firstName, lastName, postalCode);
        }

        [When("I click continue")]
        public async Task WhenIClickContinue()
        {
            await _checkoutPage.ClickContinueAsync();
        }

        [When("I click finish")]
        public async Task WhenIClickFinish()
        {
            await _checkoutPage.ClickFinishAsync();
        }

        [Then(@"I should see checkout complete message ""(.*)""")]
        public async Task ThenIShouldSeeCheckoutCompleteMessage(string expectedMessage)
        {
            var actualMessage = await _checkoutPage.GetCheckoutCompleteTitleAsync();
            Assert.That(actualMessage, Is.EqualTo(expectedMessage));
        }

        [Then(@"I should see error message ""(.*)""")]
        public async Task ThenIShouldSeeErrorMessage(string expectedError)
        {
            var actualError = await _checkoutPage.GetErrorMessageAsync();
            Assert.That(actualError, Is.EqualTo(expectedError));
        }
    }
}
