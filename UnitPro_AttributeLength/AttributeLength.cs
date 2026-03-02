using Microsoft.VisualStudio.TestTools.UnitTesting;
using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace UnitPro_AttributeLength
{
    [TestClass]
    public class AttributeLength
    {
        private IWebDriver _driver;
        By _username = By.Id("username");
        By _password = By.Id("password");
        By _login = By.Id("login");
        [TestInitialize]
        public void DriverInit()
        {
            _driver = new ChromeDriver();
            _driver.Navigate().GoToUrl("https://adactinhotelapp.com/");
            _driver.Manage().Window.Maximize();
        }
        [TestCleanup]
        public void DriverCleanup()
        {
            if (_driver != null)
            {
                _driver.Quit();
                _driver = null;
            }
        }
        [TestMethod]
        public void TC_LoginPageFiledLength()
        {
            string _user = "nagalakshmin";
            string _pwd = "l@kshmin";
            WebDriverWait _wait=new WebDriverWait(_driver,TimeSpan.FromSeconds(10));
            IWebElement _userfield=_wait.Until(ExpectedConditions.ElementIsVisible((_username)));
            _userfield.SendKeys(_user);
            string _enteredUser = _userfield.GetAttribute("value");
            int lengthofuser = _enteredUser.Length;
            IWebElement _pwdfield=_driver.FindElement(_password);
            _pwdfield.SendKeys(_pwd);
            string _enteredPwd = _pwdfield.GetAttribute("value");
            int lengthofpwd = _enteredPwd.Length;
            _driver.FindElement(_login).Click();

            Console.WriteLine("user field length: " + lengthofuser);
            Console.WriteLine("password field length: " + lengthofpwd);
        }
    }
}
