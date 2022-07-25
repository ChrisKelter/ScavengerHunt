using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;
using OpenQA.Selenium.Support.UI;

namespace Test.System.Pom;

public class DropDownPrimeNG
{
    private readonly By _selectBy;
    private IWebDriver _driver;
    private IWebElement _select;
    private readonly Actions _actions;
    private readonly Dictionary<string, IWebElement> _options = new Dictionary<string, IWebElement>();
    public DropDownPrimeNG(string selectId, IWebDriver driver)
    {
        _driver = driver;
        _actions = new Actions(_driver);
        _selectBy = By.Id(selectId);
        _select = _driver.FindElement(_selectBy);
    }

    public void SelectByText(string text)
    {
        _select.Click();
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);
        FindElement(text)?.Click();
        /*var position = DropDownPosition(text);
        if (position > 0)
        {
            for (int i = 0; i < position; i++)
            {
                _actions.SendKeys(Keys.Down);
            }

            _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(10);


            _actions.SendKeys(Keys.Enter);
        }*/
    }

    private int DropDownPosition(string text)
    {
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ =>
            _driver.FindElement(By.TagName("p-dropdownitem")));
        _driver.Manage().Timeouts().ImplicitWait = TimeSpan.FromSeconds(5);

        var elements = _select.FindElements(By.TagName("p-dropdownitem"));
        if (elements is not null)
        {
            var texts = elements.Select(e => e.GetAttribute("textContent")).ToList();
            return texts.FindIndex(t => t == text);
        }

        return -1;
    }
    

    private IWebElement? FindElement(string text)
    {
        new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ =>
            _select.FindElements(By.TagName("p-dropdownitem")).Count > 0);
        var elements = _select.FindElements(By.TagName("p-dropdownitem"));
        if (elements is not null)
        {
            foreach (var webElement in elements)
            {
                var el = webElement.FindElement(By.TagName("span"));
                string optionText = "";
                new WebDriverWait(_driver, SeleniumTestBase.DefaultTimeOut).Until(_ =>
                {
                    el = webElement.FindElement(By.TagName("span"));
                    return el is not null;
                });
                optionText = el.GetAttribute("textContent");
                Console.WriteLine(el.GetAttribute("textContent"));

                if (optionText == text)
                {
                    _actions.DoubleClick(el).Perform();
                    break;
                }
            }
        }

        return null;
    }
}