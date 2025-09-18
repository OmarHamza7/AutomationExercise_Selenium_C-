using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Utils
{
    internal class BrowserActions
    {
        public static void Maximize(IWebDriver driver)
        {
            LogUtils.Info("Maximizing browser window...");
            driver.Manage().Window.Maximize();
        }

        public static void Refresh(IWebDriver driver)
        {
            LogUtils.Info("Refreshing the page...");
            driver.Navigate().Refresh();
        }

        public static void NavigateToUrl(IWebDriver driver, string url)
        {
            LogUtils.Info($"Navigating to URL: {url}");
            driver.Navigate().GoToUrl(url);
        }

        public static void GoBack(IWebDriver driver)
        {
            LogUtils.Info("Navigating back...");
            driver.Navigate().Back();
        }

        public static void GoForward(IWebDriver driver)
        {
            LogUtils.Info("Navigating forward...");
            driver.Navigate().Forward();
        }

        public static string GetPageTitle(IWebDriver driver)
        {
            string title = driver.Title;
            LogUtils.Info($"Retrieved page title: {title}");
            return title;
        }

        public static string GetCurrentUrl(IWebDriver driver)
        {
            string url = driver.Url;
            LogUtils.Info($"Retrieved current URL: {url}");
            return url;
        }
    }
}
