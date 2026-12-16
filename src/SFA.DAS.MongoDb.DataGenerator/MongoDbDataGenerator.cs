using SFA.DAS.FrameworkHelpers;
using SFA.DAS.MongoDb.DataGenerator.Helpers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using TechTalk.SpecFlow;
using TechTalk.SpecFlow.Assist;

namespace SFA.DAS.MongoDb.DataGenerator
{
    public class MongoDbDataGenerator
    {
        public string EmpRef { get; set; }

        private readonly ScenarioContext _context;

        private readonly ObjectContext _objectContext;

        private readonly HmrcMockTestDataClient _testDataClient;

        private readonly MongoDbDataHelper _mongoDbDataHelper;

        private readonly string _gatewayId;

        public MongoDbDataGenerator(ScenarioContext context, string empref)
        {
            _context = context;
            _objectContext = _context.Get<ObjectContext>();
            _testDataClient = new HmrcMockTestDataClient(context.GetHmrcMockConfig());
            var dataHelper = _objectContext.GetDataHelper();
            _mongoDbDataHelper = new MongoDbDataHelper(dataHelper, empref);
            _gatewayId = _mongoDbDataHelper.GatewayId;
            EmpRef = _mongoDbDataHelper.EmpRef;
        }

        public GatewayCreds AddGatewayUsers(int index)
        {
            _objectContext.SetMongoDbDataHelper(_mongoDbDataHelper, EmpRef);

            _objectContext.SetGatewayCreds(_mongoDbDataHelper.GatewayId, _mongoDbDataHelper.GatewayPassword, _mongoDbDataHelper.EmpRef, index);

            _testDataClient.SeedEmpRef(_gatewayId, _mongoDbDataHelper.GatewayPassword, EmpRef, _mongoDbDataHelper.Name);
            SetDebugInformation($"Gateway User and EmpRef Links seeded through the HMRC mock API, EmpRef: {EmpRef}");

            return _objectContext.GetGatewayCreds(index);
        }

        public void AddLevyDeclarations(decimal fraction, DateTime calculatedAt, Table table)
        {
            var declarations = table.CreateDynamicSet().Select(ToSeedDeclaration).ToList();
            var englishFraction = new
            {
                CalculatedAt = calculatedAt,
                Value = fraction.ToString(CultureInfo.InvariantCulture)
            };

            _testDataClient.SeedDeclarations(EmpRef, declarations, englishFraction);
            SetDebugInformation($"Declarations and English fraction seeded through the HMRC mock API, EmpRef: {EmpRef}");
        }

        public static void DeleteSeededEmpRefs(ScenarioContext context, IEnumerable<string> empRefs)
        {
            var client = new HmrcMockTestDataClient(context.GetHmrcMockConfig());

            foreach (var empRef in empRefs)
            {
                client.DeleteSeededEmpRef(empRef);
            }
        }

        private static object ToSeedDeclaration(dynamic row) => new
        {
            PayrollYear = Convert.ToString(row.Year, CultureInfo.InvariantCulture),
            PayrollMonth = int.Parse(Convert.ToString(row.Month, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            LevyDueYtd = long.Parse(Convert.ToString(row.LevyDueYTD, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            LevyAllowanceForFullYear = long.Parse(Convert.ToString(row.LevyAllowanceForFullYear, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture),
            SubmissionDate = DateTime.Parse(Convert.ToString(row.SubmissionDate, CultureInfo.InvariantCulture), CultureInfo.InvariantCulture)
        };

        private void SetDebugInformation(string x) => _objectContext.SetDebugInformation(x);
    }
}
