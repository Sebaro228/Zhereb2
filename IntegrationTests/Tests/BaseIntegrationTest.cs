using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace IntegrationTests.Tests
{
    public class BaseIntegrationTest : IClassFixture<CustomWebApplicationFactory>
    {
        protected readonly HttpClient Client;

        public BaseIntegrationTest(CustomWebApplicationFactory factory)
        {
            Client = factory.CreateClient();
        }
    }
}
