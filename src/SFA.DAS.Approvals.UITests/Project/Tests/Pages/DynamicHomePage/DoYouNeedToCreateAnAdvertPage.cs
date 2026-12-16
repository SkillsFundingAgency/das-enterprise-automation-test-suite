
using SFA.DAS.Approvals.UITests.Project.Tests.Pages.Employer;
using SFA.DAS.Registration.UITests.Project.Tests.Pages;
using TechTalk.SpecFlow;

namespace SFA.DAS.Approvals.UITests.Project.Tests.Pages.DynamicHomePage
{
    public class DoYouNeedToCreateAnAdvertPage(ScenarioContext context) : DoYouNeedToCreateAnAdvertBasePage(context)
    {
        public HowToAddLearnersPage ClickNoRadioButtonTakesToAddAnApprentices()
        {
            formCompletionHelper.ClickElement(NoRadioButtonOption);
            Continue();
            return new HowToAddLearnersPage(context);
        }
    }
}
