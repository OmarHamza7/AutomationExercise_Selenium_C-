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
    internal class BrowserFactory
    {
        public static IWebDriver CreateDriver(string browser = "chrome")
        {
            IWebDriver driver;

            switch (browser.ToLower())
            {
                case "firefox":
                    LogUtils.Info("Initializing FirefoxDriver...");

                    driver = new FirefoxDriver();
                    break;

                case "edge":
                    LogUtils.Info("Initializing EdgeDriver...");

                    driver = new EdgeDriver();
                    break;

                case "chrome":
                default:
                    LogUtils.Info("Initializing ChromeDriver...");

                    driver = new ChromeDriver();
                    break;
            }

            driver.Manage().Window.Maximize();
            return driver;
        }
    }
}
