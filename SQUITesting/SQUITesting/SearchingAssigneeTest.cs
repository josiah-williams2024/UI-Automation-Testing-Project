// FILE               : SearchingAssigneeTest.cs
// PROJECT            : SQUITesting
// PROGRAMMER		  : Josiah Williams
// FIRST VERSION      : 2025-12-01
// DESCRIPTION        : This file is where a test for searching assingee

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
    public class SearchingAssigneeTest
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
        public void SearchTask_TaskID1_ShowsTaskID1()
        {
            //Arrange
            driver.Navigate().GoToUrl("http://localhost:8080/TaskTracker/index.html");
            driver.Manage().Window.Size = new System.Drawing.Size(945, 1012);

            //Act Create Task and Search Task
            driver.FindElement(By.Id("task-id")).Click();
            driver.FindElement(By.Id("task-id")).SendKeys("Task1");
            driver.FindElement(By.Id("task-desc")).Click();
            driver.FindElement(By.Id("task-desc")).SendKeys("This is a search task test");
            driver.FindElement(By.Id("task-assignee")).Click();
            driver.FindElement(By.Id("task-assignee")).SendKeys("Bob");
            driver.FindElement(By.Id("task-priority")).Click();
            {
                var dropdown = driver.FindElement(By.Id("task-priority"));
                dropdown.FindElement(By.XPath("//option[. = 'Medium']")).Click();
            }
            driver.FindElement(By.Id("add-btn")).Click();
            {
                var element = driver.FindElement(By.Id("add-btn"));
                Actions builder = new Actions(driver);
                builder.MoveToElement(element).Perform();
            }
            {
                var element = driver.FindElement(By.TagName("body"));
                Actions builder = new Actions(driver);
                builder.MoveToElement(element, 0, 0).Perform();
            }
            //Search Task
            driver.FindElement(By.LinkText("Search Task")).Click();
            driver.FindElement(By.Id("search-btn")).Click();
            driver.FindElement(By.Id("search-input")).Click();
            driver.FindElement(By.Id("search-input")).SendKeys("Task1");
            driver.FindElement(By.Id("show-all-btn")).Click();

            //Assert
            Assert.That(driver.FindElement(By.CssSelector("td:nth-child(1)")).Text, Is.EqualTo("Task1"));
        }
    }
}


