using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject.PageObjects
{
    public class MyAccountPage
    {
        private readonly IWebDriver _driver;

        public MyAccountPage(IWebDriver driver)
        {
            _driver = driver;
            //PageFactory.InitElements(driver, this);
        }


       // IWebElement SignInlink => _driver.FindElement(By.XPath("//a[@href='https://practice.automationtesting.in/my-account/']"));

        private IWebElement MyAccountMenu => _driver.FindElement(By.XPath("//a[text()='My Account']\r\n"));
        private IWebElement EmailnameField => _driver.FindElement(By.Id("reg_email"));
        private IWebElement PasswordField => _driver.FindElement(By.Id("reg_password"));
        private IWebElement RegisterButton => _driver.FindElement(By.XPath("//input[@name=\"register\"]"));

        private IWebElement Accountdeatils => _driver.FindElement(By.XPath("//a[text()='Account Details']"));
        private IWebElement FirstNmaefield => _driver.FindElement(By.Id("account_first_name"));

        private IWebElement LastNamefield => _driver.FindElement(By.Id("account_last_name"));

        private IWebElement SaveButton => _driver.FindElement(By.XPath("//input[@name=\"save_account_details\"]"));


        // Method to click the Flipkart logo

        
        public void ClickMyAccount()

        {
            MyAccountMenu.Click();
        }

        // Actions on the page
        public void EnterEmail(string username)
        {
            EmailnameField.SendKeys(username);
        }

        public void EnterPassword(string password)
        {
            PasswordField.SendKeys(password);
        }

        public void ClickRegisterButton()
        {
            RegisterButton.Click();
        }

        public void ClickAccountDeatils()
        {
            Accountdeatils.Click();
        }

        public void EnterFirstName(string username)
        {
            FirstNmaefield.SendKeys(username);
        }

        public void EnterLastName(string username)
        {
            LastNamefield.SendKeys(username);
        }

        public void ClickSaveButton()
        {
            SaveButton.Click();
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
        public bool IsMyAccountDetailsPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement AccountdeatilspageElement = _driver.FindElement(By.XPath("//nav[@class='woocommerce-MyAccount-navigation']//a[text()='Dashboard']\r\n"));
                return AccountdeatilspageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsSaveNotificationDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement SavetextElement = _driver.FindElement(By.XPath("//div[text()='Account details changed successfully.']"));
                return SavetextElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

    }
}


