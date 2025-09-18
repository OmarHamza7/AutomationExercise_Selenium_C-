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
    [Category("Regression")]
    public class SignInUnitTest : BaseTest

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
        [AllureSubSuite("in-Valid SignIn")]
        [TestCaseSource(nameof(LoginJsonDataSource))]
        public void verifyInvalidSignInEmptyName(SignInModel signInModel)
        {
            new HomePage(driver).ClickSignupLogin();
            new LogInSignInPage(driver).EnterSignupName("")
                .EnterSignupEmail(DateTime.Now.Ticks + signInModel.Email)
                .ClickSignupButton()
                .AssertInvalidSignInEmptyName();

        }

        [Test]
        [AllureSeverity(SeverityLevel.critical)]
        [AllureOwner("Omar")]
        [AllureSubSuite("in-Valid SignIn")]
        [TestCaseSource(nameof(LoginJsonDataSource))]
        public void verifyInvalidSignInEmptyEmail(SignInModel signInModel)
        {
            new HomePage(driver).ClickSignupLogin();
            new LogInSignInPage(driver)
                .EnterSignupName(signInModel.Name)
                .EnterSignupEmail("")
                .ClickSignupButton()
                .AssertInvalidSignInEmptyMail();

        }


    }
}
