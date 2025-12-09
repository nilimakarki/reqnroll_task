using Microsoft.Playwright;
using System.Threading.Tasks;

namespace Tests.Base
{
    public class TestBase
    {
        public IBrowser Browser { get; private set; }
        public IPage Page { get; private set; }
        private IPlaywright _playwright;

        public async Task StartAsync()
        {
            _playwright = await Playwright.CreateAsync();
            Browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions { Headless = false });
            Page = await Browser.NewPageAsync();
        }

        public async Task StopAsync()
        {
            if (Browser != null)
                await Browser.CloseAsync();
            _playwright?.Dispose();
        }
    }
}
