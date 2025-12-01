// FILE               : ValidateCheckCreatingTaskTests.cs
// PROJECT            : SQUITesting
// PROGRAMMER		  : Josiah Williams
// FIRST VERSION      : 2025-12-01
// DESCRIPTION        : This file is where a test to make sure that validation for creating a task works by comparing the
//                    : table from before and after


using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Remote;
using OpenQA.Selenium.Support.UI;
using OpenQA.Selenium.Interactions;
using NUnit.Framework;
namespace SQUITesting
{
    [TestFixture]
    public class ValidateCheckCreatingTaskTest
    {
        private IWebDriver driver;
        public IDictionary<string, object> vars { get; private set; }
        private IJavaScriptExecutor js;
        [SetUp]
        public void SetUp()
        {
            driver = new ChromeDriver();
            js = (IJavaScriptExecutor)driver;
            vars = new Dictionary<string, object>();
        }
        [TearDown]
        protected void TearDown()
        {
            driver.Quit();
        }
        [Test]
        public void CheckInvalidCreateTask_TableCount0_AfterTableCount0()
        {
            //Arrange
            driver.Navigate().GoToUrl("http://localhost:8080/TaskTracker/index.html");
            driver.Manage().Window.Size = new System.Drawing.Size(945, 1012);
            driver.FindElement(By.Id("task-desc")).SendKeys("This is a validation test");
            driver.FindElement(By.Id("task-assignee")).SendKeys("Josiah");
            var dropdown = driver.FindElement(By.Id("task-priority"));
            dropdown.FindElement(By.XPath("//option[.='Low']")).Click();

            // ACT – capture row count clicking Add
            int rowCountBefore = driver.FindElements(By.CssSelector("table tbody tr")).Count;

            // Try to submit WITHOUT Task ID
            driver.FindElement(By.Id("add-btn")).Click();

            // Assert that row for table is the same after incorreclty adding task
            int rowCountAfter = driver.FindElements(By.CssSelector("table tbody tr")).Count;
            Assert.That(rowCountAfter, Is.EqualTo(rowCountBefore));
        }
    }


}
