namespace SFA.DAS.Registration.UITests.Project;

[Binding]
public class RegistrationConfigurationSetup(ScenarioContext context)
{
    private readonly ConfigSection _configSection = context.Get<ConfigSection>();

    [BeforeScenario(Order = 2)]
    public void SetUpRegistrationConfigConfiguration()
    {
        if (new TestDataSetUpConfigurationHelper(context).NoNeedToSetUpConfiguration()) return;

        context.SetEasLoginUser(
        [
            _configSection.GetConfigSection<AuthTestUser>(),
            _configSection.GetConfigSection<LevyUser>(),
            _configSection.GetConfigSection<NonLevyUser>(),
            _configSection.GetConfigSection<TransactorUser>(),
            _configSection.GetConfigSection<ViewOnlyUser>(),
        ]);

        SetMongoDbConfig();
    }

    [BeforeScenario(Order = 2), Scope(Tag = "@addmultiplelevyfunds")]
    public void SetUpRegistrationConfigConfigurationForAddMultipleLevyFunds()
    {
        context.SetEasLoginUser([_configSection.GetConfigSection<AddMultiplePayeLevyUser>()]);

        SetMongoDbConfig();
    }

    public void SetMongoDbConfig()
    {
        context.SetMongoDbConfig(_configSection.GetConfigSection<MongoDbConfig>());
        context.SetHmrcMockConfig(_configSection.GetConfigSection<HmrcMockConfig>());
    }
}