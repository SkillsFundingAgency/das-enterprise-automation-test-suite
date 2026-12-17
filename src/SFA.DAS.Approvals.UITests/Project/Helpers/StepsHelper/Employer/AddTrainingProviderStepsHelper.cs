using SFA.DAS.Approvals.UITests.Project.Tests.Pages.Employer;
using System;

namespace SFA.DAS.Approvals.UITests.Project.Helpers.StepsHelper.Employer
{
    public class AddTrainingProviderStepsHelper
    {

        public AddTrainingProviderStepsHelper() { }

        public static Func<HowToAddLearnersPage, ChooseYourMainTrainingProviderPage> AddTrainingProviderDetailsUsingDirectTransfersFunc() => (x) => x.StartNowToSelectFunding().SelectFundingType(FundingType.DirectTransferFundsFromConnection);
        public static Func<HowToAddLearnersPage, ChooseYourMainTrainingProviderPage> AddTrainingProviderDetailsViaCurrentLevyFundsFunc() => (x) => x.StartNowToSelectFunding().SelectFundingType(FundingType.CurrentLevyFunds);
        internal static Func<HowToAddLearnersPage, ChooseYourMainTrainingProviderPage> AddTrainingProviderDetailsFunc() => (x) => x.StartNowToAddTrainingProvider();
        internal static Func<HowToAddLearnersPage, ChooseYourMainTrainingProviderPage> AddTrainingProviderDetailsViaReserveNewFundsFunc() => (x) => x.StartNowToSelectFunding().SelectFundingType(FundingType.ReservedFunds);
    }
}