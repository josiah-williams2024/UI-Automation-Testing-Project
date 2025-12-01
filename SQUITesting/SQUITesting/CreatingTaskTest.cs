// FILE               : CreatingTaskTest.cs
// PROJECT            : SQUITesting
// PROGRAMMER		  : Josiah Williams
// FIRST VERSION      : 2025-12-01
// DESCRIPTION        : This file is where a test for creating task 

using System;
using System.Collections;
using System.Collections.Generic;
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
    public class CreatingTaskTest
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
        public void CreateTask_AssigneeJosiah_ShowsJosiah()
        {
            //Arrange
            driver.Navigate().GoToUrl("http://localhost:8080/TaskTracker/");
            driver.Manage().Window.Size = new System.Drawing.Size(979, 1020);


            //Act
            driver.FindElement(By.Id("task-id")).Click();
            driver.FindElement(By.Id("task-id")).SendKeys("Task1");

            driver.FindElement(By.Id("task-desc")).Click();
            driver.FindElement(By.Id("task-desc")).SendKeys("This is a test desription");

            driver.FindElement(By.Id("task-assignee")).Click();
            driver.FindElement(By.Id("task-assignee")).SendKeys("Josiah");

            driver.FindElement(By.Id("task-priority")).Click();
            {
                var dropdown = driver.FindElement(By.Id("task-priority"));
                dropdown.FindElement(By.XPath("//option[. = 'Low']")).Click();
            }

            driver.FindElement(By.Id("add-btn")).Click();


            //Assert
            Assert.That(driver.FindElement(By.CssSelector("td:nth-child(3)")).Text, Is.EqualTo("Josiah"));
        }
    }
}
