using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;

namespace SFA.DAS.MongoDb.DataGenerator
{
    public class HmrcMockTestDataClient(HmrcMockConfig config)
    {
        private static readonly HttpClient Http = new();

        public void SeedEmpRef(string gatewayId, string password, string empRef, string name) =>
            Post("api/test-data/emprefs", new { GatewayId = gatewayId, Password = password, EmpRef = empRef, Name = name });

        public void SeedDeclarations(string empRef, IEnumerable<object> declarations, object fraction) =>
            Post("api/test-data/declarations", new { EmpRef = empRef, Declarations = declarations, Fraction = fraction });

        public void DeleteSeededEmpRef(string empRef)
        {
            var url = $"{config.BaseUrl.TrimEnd('/')}/api/test-data/emprefs?empRef={Uri.EscapeDataString(empRef)}";
            using var response = Http.DeleteAsync(url).GetAwaiter().GetResult();
            response.EnsureSuccessStatusCode();
        }

        private void Post(string path, object body)
        {
            var url = $"{config.BaseUrl.TrimEnd('/')}/{path}";
            using var response = Http.PostAsJsonAsync(url, body).GetAwaiter().GetResult();
            response.EnsureSuccessStatusCode();
        }
    }
}
