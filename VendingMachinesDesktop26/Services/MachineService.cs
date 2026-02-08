using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using VendingMachinesDesktop26.Model;

namespace VendingMachinesDesktop26.Services
{
    public class MachineService
    {
        private HttpClient client = new HttpClient();

        public async Task<List<VendingMachine>> GetMachines()
        {
            using var response = await client.GetAsync("http://localhost:5299/api/machines");
            string responseText = await response.Content.ReadAsStringAsync();
            if(response.StatusCode == System.Net.HttpStatusCode.OK)
            {
                List<VendingMachine> resp = 
                    JsonSerializer.Deserialize<List<VendingMachine>>(responseText)!;
                return resp;
            }
            return null;
        }

    }
}
