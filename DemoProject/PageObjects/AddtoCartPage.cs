using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DemoProject.PageObjects
{
    public class AddtoCartPage
    {
        private readonly IWebDriver _driver;

        public AddtoCartPage(IWebDriver driver)
        {
            _driver = driver;
            //PageFactory.InitElements(driver, this);
        }

        // Elements on the Login page


        IWebElement ShopMenulink => _driver.FindElement(By.XPath("//a[@href=\"https://practice.automationtesting.in/shop/\"]"));
        private IWebElement ProductSelect => _driver.FindElement(By.XPath("//img[@title='Functional Programming in JS']\r\n"));
        private IWebElement AddtoBasketbutton => _driver.FindElement(By.XPath("//Button[@type=\"submit\"]"));
        private IWebElement ViewBasketButton => _driver.FindElement(By.XPath("//a[text()='View Basket']\r\n"));


        // Method to click the Flipkart logo

        public void ClickShopMenu()

        {
            ShopMenulink.Click();
        }

        // Actions on the page
        public void ClickProduct()
        {
           ProductSelect.Click();
        }

        public void ClickAddtoBasket()
        {
            AddtoBasketbutton.Click();
        }

        public void ClickViewBasket()
        {
            ViewBasketButton.Click();
        }


        // Method to verify if the product landing page has loaded
        public bool IsShopLandingPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement AddCartpageElement = _driver.FindElement(By.XPath("//ul[@class='products']/li"));
                return AddCartpageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
        public bool IsProductdetailsPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement PDPElement = _driver.FindElement(By.XPath("//img[@alt='Functional Programming in JS']\r\n"));
                return PDPElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsAddedProductDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement CartpageElement = _driver.FindElement(By.XPath("//a[text()='Functional Programming in JS']"));
                return CartpageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

    }
}
    

