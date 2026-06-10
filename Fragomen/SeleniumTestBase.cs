using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace Fragomen;

public abstract class SeleniumTestBase
{
    protected IWebDriver Driver = null!;

    protected void AcceptAllCookiesIfPresent()
    {
        try
        {
            var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
            var acceptButton = wait.Until(browser =>
            {
                var candidates = browser.FindElements(By.XPath(
                    "//button[normalize-space()='Accept All Cookies' or normalize-space()='Accept all cookies']"));

                return candidates.FirstOrDefault(element => element.Displayed && element.Enabled);
            });

            if (acceptButton is null)
            {
                return;
            }

            Highlight(acceptButton);
            ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", acceptButton);
        }
        catch (WebDriverTimeoutException)
        {
            // Cookie banner was not displayed in this run.
        }
    }

    protected bool Highlight(IWebElement element)
    {
        var scriptExecutor = (IJavaScriptExecutor)Driver;
        var isInViewport = Convert.ToBoolean(scriptExecutor.ExecuteScript(
            "const rect = arguments[0].getBoundingClientRect();" +
            "const viewportTop = 0;" +
            "const viewportBottom = window.innerHeight || document.documentElement.clientHeight;" +
            "return rect.top >= viewportTop && (rect.top + rect.height) <= viewportBottom;",
            element));

        if (!isInViewport)
        {
            return false;
        }

        scriptExecutor.ExecuteScript(
            "arguments[0].style.outline='4px solid #00b050'; arguments[0].style.backgroundColor='rgba(0, 176, 80, 0.18)';",
            element);

        return true;
    }

    [SetUp]
    public void SetUpDriver()
    {
        var options = new ChromeOptions();
        options.AddArgument("--window-size=1440,900");

        if (!ShouldRunHeaded())
        {
            options.AddArgument("--headless=new");
        }

        var service = ChromeDriverService.CreateDefaultService(AppContext.BaseDirectory);
        Driver = new ChromeDriver(service, options);
    }

    [TearDown]
    public void TearDownDriver()
    {
        if (Driver is null)
        {
            return;
        }

        if (ShouldKeepBrowserOpen())
        {
            TestContext.Progress.WriteLine("KEEP_BROWSER_OPEN=true, skipping Driver.Quit() for visual inspection.");
            return;
        }

        Driver.Quit();
        Driver.Dispose();
    }

    private static bool ShouldRunHeaded()
    {
        return string.Equals(
            Environment.GetEnvironmentVariable("SELENIUM_HEADED"),
            "true",
            StringComparison.OrdinalIgnoreCase);
    }

    private static bool ShouldKeepBrowserOpen()
    {
        return string.Equals(
            Environment.GetEnvironmentVariable("KEEP_BROWSER_OPEN"),
            "true",
            StringComparison.OrdinalIgnoreCase);
    }
}