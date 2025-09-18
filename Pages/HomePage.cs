using AutomationExercise.Utils;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Pages
{
    internal class HomePage
    {
        //Variables
        private readonly IWebDriver _driver;

        //Locators

        private readonly By signupLoginLink = By.LinkText("Signup / Login");


        //Constructor
        public HomePage(IWebDriver driver)
        {
            _driver = driver;
        }

        //Methods

        public HomePage navigateToHomePage()
        {
            BrowserActions.NavigateToUrl(_driver, "https://automationexercise.com/");
            return this;
        }
        public HomePage ClickSignupLogin()
        {
            LogUtils.Info("Clicking on Signup / Login link...");
            ElementActions.Click(_driver, signupLoginLink);
            return this;
        }


    }
}
