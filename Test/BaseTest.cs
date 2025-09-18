using AutomationExercise.Driver;
using AutomationExercise.Utils;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Test
{
    public class BaseTest
    {
        protected IWebDriver driver;

        [OneTimeSetUp]
        public void Setup()
        {
            LogUtils.Info("========== Test Setup ==========");

            driver = DriverManager.GetDriver("chrome");
            driver.Manage().Window.Maximize();
            driver.Navigate().GoToUrl("https://automationexercise.com/");
            LogUtils.Info("Browser launched and navigated to AutomationExercise");
        }
        [OneTimeTearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                LogUtils.Info("Browser closed successfully");
                driver.Dispose();
            }

            LogUtils.Info("========== Test End ==========");
        }
    }
}
