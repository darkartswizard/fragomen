using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Fragomen;

public class FragomenNavigationTests : SeleniumTestBase
{
    [Test]
    public void Homepage_LoadsInBrowser()
    {
        Console.WriteLine("Starting test: Homepage_LoadsInBrowser");

        // Navigate to the Fragomen homepage
        Driver.Navigate().GoToUrl("https://www.fragomen.com/");
        AcceptAllCookiesIfPresent();

        // Wait until the page title contains "Fragomen" to ensure the page has loaded
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(20));
        wait.Until(browser => browser.Title.Contains("Fragomen", StringComparison.OrdinalIgnoreCase));

        // Assert that the URL and title are correct
        Assert.That(Driver.Url, Does.StartWith("https://www.fragomen.com/"));
        Assert.That(Driver.Title, Does.Contain("Fragomen"));

        // Click About Us, then click Recognition.
        wait.Until(browser => browser.FindElement(By.TagName("body")).Displayed);

        var visibleLinkTexts = Driver
            .FindElements(By.TagName("a"))
            .Where(element => element.Displayed)
            .Select(element => element.Text?.Trim())
            .Where(text => !string.IsNullOrWhiteSpace(text))
            .Distinct();

        TestContext.Progress.WriteLine($"Visible links: {string.Join(" | ", visibleLinkTexts)}");

        var aboutUsLink = wait.Until(browser =>
            browser
                .FindElements(By.XPath("(//span[normalize-space()='About Us'])[1]"))
                .FirstOrDefault(element => element.Displayed && element.Enabled));

        Assert.That(aboutUsLink, Is.Not.Null, "Could not find About Us link.");
        Highlight(aboutUsLink!);
        var actions = new Actions(Driver);
        actions.MoveToElement(aboutUsLink!).Pause(TimeSpan.FromMilliseconds(300)).Click().Perform();

        var recognitionLink = wait.Until(browser =>
            browser
                .FindElements(By.XPath("(//a[normalize-space()='Recognition'])[1]"))
                .FirstOrDefault(element => element.Displayed && element.Enabled));

        Highlight(recognitionLink!);
        // Click Recognition and verify target page content.

        actions.MoveToElement(recognitionLink).Pause(TimeSpan.FromMilliseconds(300)).Click().Perform();
        
        // WaitHelpers.DynamicWait(Driver);
        
        
        var allText = Driver.FindElement(By.TagName("body")).Text;
        Assert.That(allText, Does.Contain("Casa Cornelia Law Center").IgnoreCase);

        // Find and visually verify the target text in the viewport.
        var targetElement = wait.Until(d =>
            d.FindElements(By.XPath("//*[contains(normalize-space(), 'Casa Cornelia Law Center')]"))
                .Where(element => element.Displayed)
                .OrderBy(element =>
                {
                    var size = element.Size;
                    var width = Math.Max(size.Width, 1);
                    var height = Math.Max(size.Height, 1);
                    return (long)width * height;
                })
                .FirstOrDefault());

        if (targetElement != null)
        {
            var highlighted = Highlight(targetElement);
            var scriptExecutor = (IJavaScriptExecutor)Driver;
            const int maxScrollAttempts = 30;
            var attempt = 0;

            while (!highlighted && attempt < maxScrollAttempts)
            {
                scriptExecutor.ExecuteScript("window.scrollBy(0, 250);");
                Thread.Sleep(250);
                highlighted = Highlight(targetElement);
                attempt++;
            }

            TestContext.Progress.WriteLine(
                $"Element containing 'Casa Cornelia Law Center' in viewport: {highlighted} after {attempt} scroll attempts.");

            // Hold the highlighted state for visual confirmation.
            Thread.Sleep(30000);
        }
        else
        {
            TestContext.Progress.WriteLine("Could not find element containing 'Casa Cornelia Law Center' to highlight.");
        }


    }

}
