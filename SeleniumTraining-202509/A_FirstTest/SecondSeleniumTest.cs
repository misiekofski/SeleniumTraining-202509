using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SeleniumTraining_202509.FirstTest
{
    [TestFixture]
    public class SecondSeleniumTest
    {
        [Test]
        public void BingSearch_ForDotaInternation2025Winner()
        {
            var query = "Dota The Internationial 2025 winner";

            using var driver = new FirefoxDriver();
            driver.Navigate().GoToUrl("https://duckduckgo.com/");

            var wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));

            // Wait for the search box to be present and visible
            wait.Until(d => d.FindElement(By.Id("searchbox_input")).Displayed);

            var searchBox = driver.FindElement(By.Id("searchbox_input"));

            searchBox.Clear();
            searchBox.SendKeys(query + Keys.Enter);

            Thread.Sleep(5000);

            driver.Quit();
        }
    }
}
