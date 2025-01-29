using DemoProject.PageObjects;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using TechTalk.SpecFlow;
//for parallization workflow
[assembly: Parallelizable(ParallelScope.Fixtures)]


namespace DemoProject.StepDefinitions
{
    [Binding]
    
    public class AddToCartSteps
    {
        private readonly IWebDriver _driver;
        private AddtoCartPage _addtocartPage;

        public AddToCartSteps(IWebDriver driver)
        {
            _driver = driver;

            _addtocartPage = new AddtoCartPage(_driver); // Initialize LoginPage with the driver instance
        }




        [Given(@"I click on Shop Menu")]
        public void GivenIClickOnShopMenu()
        {
            _addtocartPage.ClickShopMenu();
        }

        [Given(@"I should navigate to shop Landing Page")]
        public void GivenIShouldNavigateToShopLandingPage()
        {
            _addtocartPage.IsShopLandingPageDisplayed();
        }

        [Given(@"I click on Product")]
        public void GivenIClickOnProduct()
        {
            IJavaScriptExecutor js = (IJavaScriptExecutor)_driver;
            js.ExecuteScript("window.scrollBy(0, 500);"); // Scrolls down 500 pixels

            _addtocartPage.ClickProduct();
        }

        [Given(@"I should redirect to Product details Page")]
        public void GivenIShouldRedirectToProductDetailsPage()
        {
            _addtocartPage.IsProductdetailsPageDisplayed();
        }

        [Given(@"I click on Add to basket button")]
        public void GivenIClickOnAddToBasketButton()
        {
            _addtocartPage.ClickAddtoBasket();
        }

        [When(@"I click on View basket cta button")]
        public void WhenIClickOnViewBasketCtaButton()
        {
            _addtocartPage.ClickViewBasket();
        }

        [Then(@"Added Product should be displayed in cart page")]
        public void ThenAddedProductShouldBeDisplayedInCartPage()
        {
            _addtocartPage.IsAddedProductDisplayed();
        }
    }
}
