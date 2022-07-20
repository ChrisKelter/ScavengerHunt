using OpenQA.Selenium;

namespace Test.System.Pom;

public class RegistrationPage : Pom
{
    private readonly IWebElement _username;
    private readonly IWebElement _firstname;
    private readonly IWebElement _lastname;
    private readonly IWebElement _email;
    private readonly IWebElement _birthday;
    private readonly DropDownPrimeNG _genderDropDown;
    private readonly IWebElement _password;
    private readonly IWebElement _passwordConfirm;
    private readonly IWebElement _terms;
    private readonly IWebElement _submit;
    private readonly By _registerMessageById = By.Id("register_success");

    public RegistrationPage(IWebDriver driver, string baseUrl) : base(driver, baseUrl + "/registration")
    {
        _username = driver.FindElement(By.Id("username"));
        _firstname = driver.FindElement(By.Id("firstname"));
        _lastname = driver.FindElement(By.Id("lastname"));
        _email = driver.FindElement(By.Id("email"));
        _birthday = driver.FindElement(By.Id("birthday"));
        var gender = driver.FindElement(By.Id("gender-dropdown"));
        _genderDropDown = new DropDownPrimeNG(gender, driver);
        _password = driver.FindElement(By.Id("password"));
        _passwordConfirm = driver.FindElement(By.Id("passwordConfirm"));
        _terms = driver.FindElement(By.Id("terms"));
        _submit = driver.FindElement(By.Id("register"));
    }
    
    public void SetUsername(string value) => _username.SendKeys(value);
    public void SetFirstname(string value) => _firstname.SendKeys(value);
    public void SetLastname(string value) => _lastname.SendKeys(value);
    public void SetEmail(string value) => _email.SendKeys(value);
    public void SetBirthday(string value)
    {
        _birthday.Click();
        _birthday.SendKeys(value);
    }

    public void SelectGender(string value) => _genderDropDown.SelectByText(value);
    public void SetPassword(string value) => _password.SendKeys(value);
    public void SetPasswordConfirm(string value) => _passwordConfirm.SendKeys(value);
    public void ToogleTerms() => _terms.Click();
    public void Submit() => _submit.Click();

    public void Register(string username = "", string firstname = "", string lastname = "", string email = "",
        string birthday = "", string gender = "", string password = "", string passwordConfirm = "", bool terms = false)
    {
        SetUsername(username);
        SetFirstname(firstname);
        SetLastname(lastname);
        SetEmail(email);
        SetBirthday(birthday);
        SelectGender(gender);
        SetPassword(password);
        SetPasswordConfirm(passwordConfirm);
        if (terms) ToogleTerms();
        Submit();
    }

    public bool RegisterSuccessMessageDisplayed => ElementDisplayed(_registerMessageById);

    public void WaitForRegisterSuccessMessage() => WaitForElementDisplayed(_registerMessageById);
}