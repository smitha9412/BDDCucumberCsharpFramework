using DemoProject.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;


namespace DemoProject.StepDefinitions
{
    [Binding]
    
    public class PlaceOrderSteps
    {
        private readonly IWebDriver _driver;
        private  MyAccountPage _accountPage;
        private  LoginPage _loginPage;
        private AddtoCartPage _addtocartPage;
        private PlaceorderPage _placeorderPage;
        public PlaceOrderSteps(IWebDriver driver)
        {
            _driver = driver;

            _accountPage = new MyAccountPage(_driver);
            _loginPage = new LoginPage(_driver); 
            _addtocartPage=new AddtoCartPage(_driver);
            _placeorderPage=new PlaceorderPage(_driver);
            
            
            // Initialize LoginPage with the driver instance
        }


        [Given(@"I click myaccount main Menu")]
        public void GivenIClickMyaccountMainMenu()
        {
            _accountPage.ClickMyAccount();
        }

        [Given(@"I Enter username and Pwd")]
        public void GivenIEnterUsernameAndPwd()
        {
            _loginPage.EnterUsername("gowdasmitha717@gmail.com");
            _loginPage.EnterPassword("Diya@2025"); 
        }

        [Given(@"I click sigin button")]
        public void GivenIClickSiginButton()
        {
            _loginPage.ClickSignInButton();
        }

        [Given(@"I click on shop Menu")]
        public void GivenIClickOnShopMenu()
        {
           _addtocartPage.ClickShopMenu();
        }

        [Given(@"I should Landing to shop product list page")]
        public void GivenIShouldLandingToShopProductListPage()
        {
            _addtocartPage.IsShopLandingPageDisplayed();
        }

        [Given(@"I click product")]
        public void GivenIClickProduct()
        {
            _addtocartPage.ClickProduct();
        }

        [Given(@"I should redirect to Product deatils page")]
        public void GivenIShouldRedirectToProductDeatilsPage()
        {
           _addtocartPage.IsProductdetailsPageDisplayed();
        }

        [Given(@"I add product to the cart")]
        public void GivenIAddProductToTheCart()
        {
            _addtocartPage.ClickAddtoBasket();
        }

        [Given(@"I click view basket button")]
        public void GivenIClickViewBasketButton()
        {
            _addtocartPage.ClickViewBasket();
        }

        [Given(@"I see product added to basket")]
        public void GivenISeeProductAddedToBasket()
        {
            _addtocartPage.IsAddedProductDisplayed();
        }

        [Given(@"I click Proceed checkout cta button")]
        public void GivenIClickProceedCheckoutCtaButton()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
           js.ExecuteScript("window.scrollBy(0, 50);");
            _placeorderPage.ClickCheckoutcta();
        }

        [Given(@"I select cash and delivery mode of payment")]
        public void GivenISelectCashAndDeliveryModeOfPayment()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("window.scrollBy(0, 700);"); // Scrolls down 500 pixels
            _placeorderPage.ClickCOD();
            _placeorderPage.IsCheckoutDetailsPageDisplayed();
        }

        [When(@"I Click Place order cta button")]
        public void WhenIClickPlaceOrderCtaButton()
        {
            _placeorderPage.ClickPlaceorderCTA();
        }

        [Then(@"I should redirect to order details page")]
        public void ThenIShouldRedirectToOrderDetailsPage()
        {
            _placeorderPage.IsOrderDetailsPageDisplayed();
        }
    }
}
