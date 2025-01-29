using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DemoProject.PageObjects
{
     class LoginPage
    {
        private readonly IWebDriver _driver;

        public LoginPage(IWebDriver driver)
        {
            _driver = driver;
       //PageFactory.InitElements(driver, this);
        }

        // Elements on the Login page


        IWebElement SignInlink => _driver.FindElement(By.XPath("//a[@href='https://practice.automationtesting.in/my-account/']"));
        private IWebElement UsernameField => _driver.FindElement(By.Id("username"));
        private IWebElement PasswordField => _driver.FindElement(By.Id("password"));
        private IWebElement SignINButton => _driver.FindElement(By.XPath("//input[@value='Login']"));

        private IWebElement LogoutButton => _driver.FindElement(By.XPath("//a[text()='Logout']"));

        


        // Method to click the Flipkart logo

        public void ClickSignINlink()

        {
            SignInlink.Click();
        }

        // Actions on the page
        public void EnterUsername(string username)
        {
            UsernameField.SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            PasswordField.SendKeys(password);
        }

        public void ClickSignInButton()
        {
            SignINButton.Click();
        }

        public void ClickLogout()

        {
            LogoutButton.Click();
        }


        // Method to verify if the product landing page has loaded
        public bool IsloginLandingPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement loginpageElement = _driver.FindElement(By.XPath("//div[@id='customer_login']//div[@class='u-column1 col-1']//input[@id='username']\r\n"));
                return loginpageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsMyAccountLandingPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement AccountpageElement = _driver.FindElement(By.XPath("//nav[@class='woocommerce-MyAccount-navigation']//a[text()='Dashboard']\r\n"));
                return AccountpageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

    }
}

    

