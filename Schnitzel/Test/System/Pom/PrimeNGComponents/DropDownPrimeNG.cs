using System.Collections.Generic;
using OpenQA.Selenium;
using OpenQA.Selenium.Interactions;

namespace Test.System.Pom;

public class DropDownPrimeNG
{
    private IWebElement _select;
    private readonly Actions _actions;
    private readonly Dictionary<string, IWebElement> _options = new Dictionary<string, IWebElement>();
    public DropDownPrimeNG(IWebElement dropdown, IWebDriver driver)
    {
        _actions = new Actions(driver);
        _select = dropdown;
    }

    public void SelectByText(string text)
    {
        _select.Click();
        findElement(text)?.Click();
    }

    private IWebElement? findElement(string text)
    {
        var elements = _select.FindElements(By.TagName("p-dropdownitem"));
        if (elements is not null)
        {
            foreach (var webElement in elements)
            {
                var el = webElement.FindElement(By.TagName("span"));
                if (el?.Text == text)
                {
                    _actions.DoubleClick(el).Perform();
                    break;
                }
            }
        }

        return null;
    }
}