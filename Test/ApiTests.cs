using AutomationExercise.Models;
using AutomationExercise.Utils;
using Newtonsoft.Json;
using NUnit.Allure.Attributes;
using NUnit.Allure.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Test
{
    [TestFixture]
    [AllureNUnit]
    [Category("API")]
    public class ApiTests
    {

        private ApiUtils api;

        [SetUp]
        public void Setup()
        {
            api = new ApiUtils("https://automationexercise.com/api");
        }
        [Test]
        [AllureSuite("Account")]
        [AllureFeature("Create Account")]
        public void Test_CreateAccount_ShouldReturnSuccess()
        {
            // Load request body from JSON file
            var body = ApiJsonUtil.LoadJson<CreateAccountRequest>("Data\\CreateAccountDataRequest.json");

            // Ensure email is unique each run
            body.email = "omar" + DateTime.Now.Ticks + "@test.com";

            var response = api.Post("/createAccount", body);
            var newAccount = ApiJsonUtil.LoadJson<CreateAccountRequest>("Data\\CreateAccountDataRequest.json");
            Console.WriteLine(JsonConvert.SerializeObject(newAccount, Formatting.Indented));
            Assert.That(response.StatusCode, Is.EqualTo(HttpStatusCode.OK), "Status code is not 200!");
            Assert.That(response.Content, Does.Contain("User created!"), "Account creation message missing.");
        }
    }
}
