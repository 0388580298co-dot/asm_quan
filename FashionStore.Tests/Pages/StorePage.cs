using OpenQA.Selenium;
namespace FashionStore.Tests.Pages;
public sealed class StorePage(IWebDriver driver)
{
    public int Count => driver.FindElements(By.CssSelector("[data-testid='product-card']")).Count;
    public string Badge => driver.FindElement(By.Id("cart-count")).Text;
    public void Search(string query)
    {
        var search = driver.FindElement(By.Id("search"));
        search.Clear();
        search.SendKeys(query);
    }
    public void Filter(string category) =>
        driver.FindElement(By.CssSelector("[data-cat='" + category + "']")).Click();
    public void Add(int id) =>
        driver.FindElement(By.CssSelector("[data-add='" + id + "']")).Click();
    public void OpenCart() => driver.FindElement(By.Id("open-cart")).Click();
}