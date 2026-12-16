using SFA.DAS.UI.FrameworkHelpers;
using TechTalk.SpecFlow;

namespace SFA.DAS.MongoDb.DataGenerator
{
    public static class ScenarioContextExtension
    {
        #region Constants
        private const string MongoDbConfigKey = "mongodbconfigkey";
        private const string HmrcMockConfigKey = "hmrcmockconfigkey";
        #endregion

        public static void SetMongoDbConfig(this ScenarioContext context, MongoDbConfig value) => context.Set(value, MongoDbConfigKey);

        public static MongoDbConfig GetMongoDbConfig(this ScenarioContext context) => context.Get<MongoDbConfig>(MongoDbConfigKey);

        public static void SetHmrcMockConfig(this ScenarioContext context, HmrcMockConfig value) => context.Set(value, HmrcMockConfigKey);

        public static HmrcMockConfig GetHmrcMockConfig(this ScenarioContext context) => context.Get<HmrcMockConfig>(HmrcMockConfigKey);
    }
}
