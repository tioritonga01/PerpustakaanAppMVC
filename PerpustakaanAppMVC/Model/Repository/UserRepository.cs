using PerpustakaanAppMVC.Model.Entity;
using RestSharp;
using System;

namespace PerpustakaanAppMVC.Model.Repository
{
    internal class UserRepository
    {
        private string baseUrl = "http://latihancoding4ever.net:5555/";
        private string endpoint = "api/user/login";

     
        public User Login(string username, string password)
        {
            var client = new RestClient(baseUrl);

            var request = new RestRequest(endpoint, Method.Post);

            var loginData = new
            {
                Username = username,
                Password = password
            };

            request.AddJsonBody(loginData);

            var response = client.Execute<User>(request);

            return response.Data;
        }
    }
}
