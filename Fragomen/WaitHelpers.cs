using System.Diagnostics;
using OpenQA.Selenium;

namespace Fragomen;

public static class WaitHelpers
{
    public static void DynamicWait(IWebDriver driver)
    {
        const int pollDelayMs = 300;
        const int stableCountRequired = 3;
        const int timeoutSeconds = 30;

        var timer = Stopwatch.StartNew();
        var previousCount = -1;
        var stableMatches = 0;

        while (timer.Elapsed < TimeSpan.FromSeconds(timeoutSeconds))
        {
            var currentCount = CountButtonsAndTextElements(driver);

            if (currentCount == previousCount)
            {
                stableMatches++;
                if (stableMatches >= stableCountRequired)
                {
                    return;
                }
            }
            else
            {
                previousCount = currentCount;
                stableMatches = 0;
            }

            Thread.Sleep(pollDelayMs);
        }
    }

    private static int CountButtonsAndTextElements(IWebDriver driver)
    {
        var buttons = driver.FindElements(By.TagName("button")).Count;
        var textElements = driver.FindElements(By.XPath("//*[normalize-space(text()) != '']")).Count;
        return buttons + textElements;
    }
}