using DemoProject.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;


namespace DemoProject.StepDefinitions
{
    [Binding]
    public class UpdateAccountSteps
    {

        private readonly IWebDriver _driver;
        private MyAccountPage _accountPage;
       

        public UpdateAccountSteps(IWebDriver driver)
        {
            _driver = driver;

            _accountPage = new MyAccountPage(_driver);

            
            // Initialize LoginPage with the driver instance
        }

        [Given(@"I click on My Account Menu")]
        public void GivenIClickOnMyAccountMenu()
        {
            _accountPage.ClickMyAccount();
        }

        [Given(@"I enter Email as ""([^""]*)""")]
        public void GivenIEnterEmailAs(string p0)
        {
            _accountPage.EnterEmail(p0);
        }

        [Given(@"I enter Password as ""([^""]*)""")]
        public void GivenIEnterPasswordAs(string p0)
        {
            _accountPage.EnterPassword(p0);
        }

        [Given(@"I click Register button")]
        public void GivenIClickRegisterButton()
        {
            _accountPage.ClickRegisterButton();
        }

        [Given(@"I should navigate to My account details page")]
        public void GivenIShouldNavigateToMyAccountDetailsPage()
        {
            _accountPage.IsMyAccountLandingPageDisplayed();
        }

        [Given(@"I click Account details from right menu")]
        public void GivenIClickAccountDetailsFromRightMenu()
        {
            _accountPage.ClickAccountDeatils();
        }

        [Given(@"I update Firstname as ""([^""]*)""")]
        public void GivenIUpdateFirstnameAs(string smitha)
        {
            _accountPage.EnterFirstName(smitha);
        }

        [Given(@"I update lastname as ""([^""]*)""")]
        public void GivenIUpdateLastnameAs(string gowda)
        {
            _accountPage.EnterLastName(gowda);
        }

        [When(@"I click Save changes")]
        public void WhenIClickSaveChanges()
        {
            _accountPage.ClickSaveButton();
        }

        [Then(@"I shouls see save notification text")]
        public void ThenIShoulsSeeSaveNotificationText()
        {
           _accountPage.IsSaveNotificationDisplayed();
        }
    }
}
