using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DemoProject.PageObjects
{
    public class PlaceorderPage
    {
        private readonly IWebDriver _driver;
        public PlaceorderPage(IWebDriver driver)
        {
            _driver = driver;
            //PageFactory.InitElements(driver, this);
        }


        
        private IWebElement CheckoutCTAbutton => _driver.FindElement(By.XPath("//a[@href='https://practice.automationtesting.in/checkout/' and @class='checkout-button button alt wc-forward']\r\n"));
        private IWebElement CODRadiobutton => _driver.FindElement(By.XPath("//input[@name='payment_method' and @value='cod']\r\n"));
        private IWebElement PlaceOrdercta => _driver.FindElement(By.Id("place_order"));
       // private IWebElement RegisterButton => _driver.FindElement(By.XPath("//input[@name=\"register\"]"));

        


        // Method to click the Flipkart logo


        public void ClickCheckoutcta()

        {
            CheckoutCTAbutton.Click();
        }
        public void ClickCOD()

        {
            CODRadiobutton.Click();
        }

        public void ClickPlaceorderCTA()

        {
            PlaceOrdercta.Click();
        }


        public bool IsCheckoutDetailsPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement CheckoutpageElement = _driver.FindElement(By.XPath("//h3[text()='Billing Details']"));
                return CheckoutpageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }

        public bool IsOrderDetailsPageDisplayed()
        {
            try
            {
                // Assuming the product name is displayed on the landing page (or any unique element)
                IWebElement OrderdetailspageElement = _driver.FindElement(By.XPath("//p[@class='woocommerce-thankyou-order-received']\r\n"));
                return OrderdetailspageElement.Displayed;
            }
            catch (NoSuchElementException)
            {
                return false;
            }
        }
    }
}
