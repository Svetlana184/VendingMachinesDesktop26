using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VendingMachinesDesktop26.Model;

namespace VendingMachinesDesktop26.Services
{
    public class LoginService
    {
        private HttpClient client = new HttpClient();

        public async Task<Response> SignIn(User user)
        {
            JsonContent content = JsonContent.Create(user);
            using var response =
                await client.PostAsync("http://localhost:5299/login/api/v1/SignIn", content);
            string responseText = await response.Content.ReadAsStringAsync();
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                Response resp = JsonSerializer.Deserialize<Response>(responseText)!;
                return resp;
            }
            return null;
        }
    }
}
