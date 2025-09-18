using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Utils
{
    internal class ElementActions
    {

        public static void Click(IWebDriver driver, By locator)
        {
            var element = Waits.WaitForElementClickable(driver, locator);
            element.Click();
            LogUtils.Info($"Clicked element: {locator}");
        }

        public static void Type(IWebDriver driver, By locator, string text)
        {
            var element = Waits.WaitForElementVisible(driver, locator);
            element.Clear();
            element.SendKeys(text);
            LogUtils.Info($"Typed '{text}' into element: {locator}");
        }

        public static string GetText(IWebDriver driver, By locator)
        {
            var element = Waits.WaitForElementVisible(driver, locator);
            string text = element.Text;
            LogUtils.Info($"Retrieved text '{text}' from element: {locator}");
            return text;
        }
    }
}
