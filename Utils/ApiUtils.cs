using AutomationExercise.Models;
using Newtonsoft.Json;
using RestSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutomationExercise.Utils
{
    public class ApiUtils
    {

        private readonly RestClient client;

        public ApiUtils(string baseUrl)
        {
            client = new RestClient(baseUrl);
        }

        public RestResponse Post(string endpoint, CreateAccountRequest body)
        {
            var request = new RestRequest(endpoint, Method.Post);
            request.AddHeader("Content-Type", "application/x-www-form-urlencoded");
            //request.AddStringBody(JsonConvert.SerializeObject(body), DataFormat.Json);

            request.AddParameter("name", body.name);
            request.AddParameter("email", body.email);
            request.AddParameter("password", body.password);
            request.AddParameter("title", body.title);
            request.AddParameter("birth_date", body.birth_date);
            request.AddParameter("birth_month", body.birth_month);
            request.AddParameter("birth_year", body.birth_year);
            request.AddParameter("firstname", body.firstname);
            request.AddParameter("lastname", body.lastname);
            request.AddParameter("company", body.company);
            request.AddParameter("address1", body.address1);
            request.AddParameter("address2", body.address2);
            request.AddParameter("country", body.country);
            request.AddParameter("zipcode", body.zipcode);
            request.AddParameter("state", body.state);
            request.AddParameter("city", body.city);
            request.AddParameter("mobile_number", body.mobile_number);

            return client.Execute(request);
        }
    }
}
