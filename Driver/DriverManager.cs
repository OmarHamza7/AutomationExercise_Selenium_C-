using AutomationExercise.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Driver
{
    public class DriverManager
    {
        private static IWebDriver _driver;

        public static IWebDriver GetDriver(string browser)
        {
            if (_driver == null)
            {
                LogUtils.Info("No WebDriver instance found. Creating a new one...");
                _driver = BrowserFactory.CreateDriver(browser);
            }
            else
            {
                LogUtils.Warn("WebDriver instance already exists. Reusing existing driver.");
            }

            return _driver;
        }

        public static void QuitDriver()
        {
            if (_driver != null)
            {
                LogUtils.Info("Closing and quitting WebDriver...");
                _driver.Quit();
                _driver = null;
                LogUtils.Info("WebDriver closed successfully.");
            }
            else
            {
                LogUtils.Warn("QuitDriver() called but WebDriver was already null.");
            }
        }

    }
}
