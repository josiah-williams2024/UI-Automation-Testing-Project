// FILE               : UpdatingPriorityTests.cs
// PROJECT            : SQUITesting
// PROGRAMMER		  : Josiah Williams
// FIRST VERSION      : 2025-12-01
// DESCRIPTION        : This file is where a test for updating priortiy 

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
    internal class UpdatingPriorityTest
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
        public void UpdateTaskPriority_PriorityLow_ShowsHigh()
        {
            //Arrange
            driver.Navigate().GoToUrl("http://localhost:8080/TaskTracker/index.html");
            driver.Manage().Window.Size = new System.Drawing.Size(945, 1012);

            //Act Create Task then Update Task
            driver.FindElement(By.Id("task-id")).SendKeys("Task1");
            driver.FindElement(By.Id("task-desc")).SendKeys("This is a update test");
            driver.FindElement(By.Id("task-assignee")).SendKeys("Josiah");

            var dropdown = driver.FindElement(By.Id("task-priority"));
            dropdown.FindElement(By.XPath("//option[.='Low']")).Click();

            driver.FindElement(By.Id("add-btn")).Click();

            //Update Task Priority 
            driver.FindElement(By.LinkText("Update Task")).Click();
            driver.FindElement(By.Id("update-id")).SendKeys("Task1");
            driver.FindElement(By.Id("load-task-btn")).Click();
            var updateDropdown = driver.FindElement(By.Id("update-priority"));
            updateDropdown.FindElement(By.XPath("//option[.='High']")).Click();
            driver.FindElement(By.Id("update-btn")).Click();
            driver.SwitchTo().Alert().Accept();
            driver.FindElement(By.LinkText("Add Task")).Click();

            //Assert
            Assert.That(driver.FindElement(By.CssSelector("td:nth-child(4)")).Text, Is.EqualTo("High"));
        }
    }
}
