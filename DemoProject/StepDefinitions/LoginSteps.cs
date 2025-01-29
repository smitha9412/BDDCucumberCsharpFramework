
using DemoProject.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Configuration;
using TechTalk.SpecFlow;


namespace DemoProject.StepDefinitions
{
    [Binding]
    public class LoginSteps
    {
        private readonly IWebDriver _driver;
        private LoginPage _loginPage;
       
        public LoginSteps(IWebDriver driver)
        {
            _driver = driver;
          
            _loginPage = new LoginPage(_driver); // Initialize LoginPage with the driver instance
        }


        [Given(@"I Open the URL")]
        public void GivenIOpenTheURL()
        {
            _driver.Url = "https://practice.automationtesting.in/";
            Thread.Sleep(3000);
        }
        

        [Given(@"I click on Signin link")]
        public void GivenIClickOnSigninLink()
        {
            _loginPage.ClickSignINlink();
        }

        [Given(@"I should naviagte to loginPage")]
        public void GivenIShouldNaviagteToLoginPage()
        {
            _loginPage.IsloginLandingPageDisplayed();
        }

        [Given(@"I Enter Username and Password")]
        public void GivenIEnterUsernameAndPassword()
        {
            _loginPage.EnterUsername("gowdasmitha717@gmail.com");
            _loginPage.EnterPassword("Diya@2025");
        }

        [When(@"I click on signin button")]
        public void WhenIClickOnSigninButton()
        {
            _loginPage.ClickSignInButton();
        }

        [Then(@"I should landing to My AccountPage")]
        public void ThenIShouldLandingToMyAccountPage()
        {
            _loginPage.IsMyAccountLandingPageDisplayed();
        }

        [Then(@"I click Logoutbutton")]
        public void ThenIClickLogoutbutton()
        {
            _loginPage.ClickLogout();
        }

    }
}
