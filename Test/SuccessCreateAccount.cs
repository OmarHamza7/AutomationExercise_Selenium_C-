using Allure.Commons;
using AutomationExercise.Models;
using AutomationExercise.Pages;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace AutomationExercise.Test
{
    [TestFixture]
    [AllureNUnit]
    [Category("Smoke")]
    public class SuccessCreateAccount : BaseTest
    {


        public static IEnumerable<SignInModel> LoginJsonDataSource
        {
            get
            {
                string jsonFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data\\SignInData.json");
                if (!File.Exists(jsonFilePath))
                    throw new FileNotFoundException($"Could not find {jsonFilePath}");

                var jsonString = File.ReadAllText(jsonFilePath);
                var signinModel = JsonSerializer.Deserialize<SignInModel>(jsonString);

                yield return signinModel;


            }
        }

        [Test]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Omar")]
        [AllureSubSuite("HappyE2E")]
        [TestCaseSource(nameof(LoginJsonDataSource))]
        public void verifyCreateAccountSuccessfully(SignInModel signInModel)
        {
            new HomePage(driver).ClickSignupLogin();
            new LogInSignInPage(driver).EnterSignupName(signInModel.Name)
                .EnterSignupEmail(DateTime.Now.Ticks+signInModel.Email)
                .ClickSignupButton()
                .AssertSuccessSignIn();
            new RegistrationPage(driver).SelectTitle()
                .EnterPassword(signInModel.Password)
                .EnterAddress(signInModel.FirstName, signInModel.LastName, signInModel.Addr1, signInModel.State, signInModel.City, signInModel.ZipCode, signInModel.MobileNumber)
                .selectCountry(signInModel.Country)
                .ClickCreateAccount()
               .assertSuccessCreateAccount();


        }
    
    }
}


