using AutomationExercise.Utils;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Pages
{
    public class LogInSignInPage
    {

        private readonly IWebDriver _driver;

        //Locators
        private readonly By signupNameInput = By.XPath("//input[@data-qa='signup-name']");
        private readonly By signupEmailInput = By.XPath("//input[@data-qa='signup-email']");
        private readonly By signInBtn = By.XPath("//button[@data-qa='signup-button']");

    
        private readonly By loginEmailInput = By.XPath("//input[@data-qa='login-email']");
        private readonly By loginPasswordInput = By.XPath("//input[@data-qa='login-password']");
        private readonly By loginButton = By.XPath("//button[@data-qa='login-button']");

        //Constructor
        public LogInSignInPage(IWebDriver driver)
        {
            _driver = driver;
        }

        //Methods

        public LogInSignInPage navigateToHomePage()
        {
            BrowserActions.NavigateToUrl(_driver, "https://automationexercise.com/login");
            return this;
        }

        public LogInSignInPage EnterSignupName(string name)
        {
            LogUtils.Info($"Entering signup name: {name}");
            ElementActions.Type(_driver, signupNameInput, name);
            return this;
        }

        public LogInSignInPage EnterSignupEmail(string email)
        {
            LogUtils.Info($"Entering signup name: {email}");
            ElementActions.Type(_driver, signupEmailInput, email);
            return this;
        }

        public LogInSignInPage ClickSignupButton()
        {
            LogUtils.Info("Clicking Signup button...");
            ElementActions.Click(_driver, signInBtn);
            return this;
        }

        private string GetValidationMessage(By locator)
        {
            var element = _driver.FindElement(locator);
            var jsExecutor = (IJavaScriptExecutor)_driver;
            return (string)jsExecutor.ExecuteScript("return arguments[0].validationMessage;", element);
        }

        //Validations
        public LogInSignInPage AssertSuccessSignIn()
        {

            string actualUrl = BrowserActions.GetCurrentUrl(_driver);
            Assert.That(actualUrl, Is.EqualTo("https://automationexercise.com/signup"));

            return this;
        }

        public LogInSignInPage AssertInvalidSignInEmptyName()
        {
            Assert.That(GetValidationMessage(signupNameInput),
                Is.EqualTo("Please fill in this field."),
                "Expected browser validation for missing name.");
            return this;
        }

        public LogInSignInPage AssertInvalidSignInEmptyMail()
        {
            Assert.That(GetValidationMessage(signupEmailInput),
                Is.EqualTo("Please fill in this field."),
                "Expected browser validation for missing name.");
            return this;
        }


    }
}
