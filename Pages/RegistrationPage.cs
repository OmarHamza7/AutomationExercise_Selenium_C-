using AutomationExercise.Utils;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Pages
{
    public class RegistrationPage
    {

        private readonly IWebDriver _driver;
       

        // Locators
        private readonly By titleMr = By.Id("id_gender1");
        private readonly By titleMrs = By.Id("id_gender2");
        private readonly By password = By.Id("password");
        private readonly By day = By.Id("days");
        private readonly By month = By.Id("months");
        private readonly By year = By.Id("years");
        private readonly By newsletter = By.Id("newsletter");
        private readonly By offers = By.Id("optin");
        private readonly By firstName = By.Id("first_name");
        private readonly By lastName = By.Id("last_name");
        private readonly By company = By.Id("company");
        private readonly By address1 = By.Id("address1");
        private readonly By address2 = By.Id("address2");
        private readonly By country = By.Id("country");
        private readonly By state = By.Id("state");
        private readonly By city = By.Id("city");
        private readonly By zipcode = By.Id("zipcode");
        private readonly By mobileNumber = By.Id("mobile_number");
        private readonly By createAccountBtn = By.XPath("//button[text()='Create Account']");

        public RegistrationPage(IWebDriver driver)
        {
            _driver = driver;
        }

        public RegistrationPage SelectTitle(bool isMr = true)
        {
            if (isMr)
                ElementActions.Click(_driver, titleMr);
            else
                ElementActions.Click(_driver, titleMrs);
            return this;
        }

        public RegistrationPage EnterPassword(string pwd)
        {
            ElementActions.Type(_driver,password,pwd);
            return this;
        }

        public RegistrationPage SelectDateOfBirth(string d, string m, string y)
        {
            ElementActions.Type(_driver, day, d);
            ElementActions.Type(_driver, month, m);
            ElementActions.Type(_driver, year, y);
            return this;
        }

        public RegistrationPage EnterAddress(string fName, string lName, string addr1, string st, string cityName, string zip, string phone)
        {
            ElementActions.Type(_driver, firstName, fName);
            ElementActions.Type(_driver, lastName, lName);
            ElementActions.Type(_driver, address1, addr1);
            ElementActions.Type(_driver, state, st);
            ElementActions.Type(_driver, city, cityName);
            ElementActions.Type(_driver, zipcode, zip);
            ElementActions.Type(_driver, mobileNumber, phone);
            return this;
        }

        public RegistrationPage selectCountry(string countryName)
        {
            SelectElement select = new SelectElement(_driver.FindElement(By.Id("country")));
            switch (countryName.ToLower())
            {
                case "india":
                    select.SelectByText("India");
                    break;

                case "usa":
                    select.SelectByText("United States");
                    break;

                case "canada":
                    select.SelectByText("Canada");
                    break;

                case "australia":
                    select.SelectByText("Australia");
                    break;

                default:
                    throw new ArgumentException($"Country '{countryName}' is not supported in dropdown.");
                 
            }
            return this;
        }

        public RegistrationPage ClickCreateAccount()
        {
            ElementActions.Click(_driver,createAccountBtn);
            return this;
        }



        // Validations
        public RegistrationPage assertSuccessCreateAccount()
        {
            var accountCreated = _driver.PageSource.Contains("Account Created!");
            Assert.IsTrue(accountCreated, "Account creation failed!");
            return this;
        }
    }
}
