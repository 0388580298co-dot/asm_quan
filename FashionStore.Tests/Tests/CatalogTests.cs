using FashionStore.Tests.Infrastructure;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using NUnit.Framework;

namespace FashionStore.Tests.Tests;

[TestFixture]
public sealed class CatalogTests : BaseTest
{
    private WebDriverWait Wait => new(Driver, TimeSpan.FromSeconds(8));

    private int ProductCount =>
        Driver.FindElements(By.CssSelector("[data-testid='product-card']")).Count;

    private void OpenCart()
    {
        Driver.FindElement(By.Id("open-cart")).Click();
        Wait.Until(d => d.FindElement(By.Id("cart")).GetDomAttribute("class")!.Contains("open"));
    }

    [Test]
    public void Sort_LowToHigh_PutsCheapestProductFirst()
    {
        new SelectElement(Driver.FindElement(By.Id("sort"))).SelectByValue("low");

        var firstPrice = Driver.FindElement(
            By.CssSelector("[data-testid='product-card'] .product-price")).Text;

        Assert.That(firstPrice, Is.EqualTo("129.000 ₫"));
    }

    [Test]
    public void Sort_HighToLow_PutsMostExpensiveProductFirst()
    {
        new SelectElement(Driver.FindElement(By.Id("sort"))).SelectByValue("high");

        var firstCard = Driver.FindElement(By.CssSelector("[data-testid='product-card']"));
        Assert.That(firstCard.Text, Does.Contain("Đồng hồ Minimal"));
        Assert.That(firstCard.Text, Does.Contain("799.000 ₫"));
    }

    [Test]
    public void Search_NoMatchingProduct_ShowsEmptyState()
    {
        var search = Driver.FindElement(By.Id("search"));
        search.SendKeys("san-pham-khong-ton-tai");

        Assert.That(ProductCount, Is.EqualTo(0));
        Assert.That(Driver.FindElement(By.Id("empty-state")).Displayed, Is.True);
        Assert.That(Driver.FindElement(By.Id("count")).Text, Is.EqualTo("0 sản phẩm"));
    }

    [Test]
    public void ClearFilters_RestoresAllFortyProducts()
    {
        Driver.FindElement(By.CssSelector("[data-cat='Váy']")).Click();
        Assert.That(ProductCount, Is.EqualTo(10));

        Driver.FindElement(By.Id("clear-filters")).Click();

        Assert.That(ProductCount, Is.EqualTo(40));
        Assert.That(Driver.FindElement(By.Id("search")).GetAttribute("value"), Is.Empty);
    }

    [Test]
    public void WishlistToggle_CanBeTurnedOff()
    {
        Driver.FindElement(By.CssSelector("[data-wish='1']")).Click();
        Driver.FindElement(By.Id("wishlist-toggle")).Click();
        Assert.That(ProductCount, Is.EqualTo(1));

        Driver.FindElement(By.Id("wishlist-toggle")).Click();

        Assert.That(ProductCount, Is.EqualTo(40));
    }

    [Test]
    public void CartQuantity_DecrementUpdatesBadge()
    {
        Driver.FindElement(By.CssSelector("[data-add='1']")).Click();
        OpenCart();
        Driver.FindElement(By.CssSelector("[data-plus='1']")).Click();
        Driver.FindElement(By.CssSelector("[data-minus='1']")).Click();

        Assert.That(Driver.FindElement(By.Id("cart-count")).Text, Is.EqualTo("1"));
        Assert.That(Driver.FindElement(By.Id("total")).Text, Is.EqualTo("189.000 ₫"));
    }

    [Test]
    public void Cart_IsSavedAfterPageRefresh()
    {
        Driver.FindElement(By.CssSelector("[data-add='1']")).Click();
        Driver.Navigate().Refresh();

        Wait.Until(d => d.FindElement(By.Id("cart-count")).Text == "1");
        Assert.That(Driver.FindElement(By.Id("cart-count")).Text, Is.EqualTo("1"));
    }

    [Test]
    public void Checkout_RequiredFieldsPreventInvalidSubmission()
    {
        Driver.FindElement(By.CssSelector("[data-add='1']")).Click();
        OpenCart();
        Driver.FindElement(By.Id("checkout")).Click();
        Wait.Until(d => d.FindElement(By.Id("modal")).GetDomAttribute("class")!.Contains("open"));

        var form = Driver.FindElement(By.Id("form"));
        var isValid = (bool)((IJavaScriptExecutor)Driver)
            .ExecuteScript("return arguments[0].checkValidity();", form)!;

        Assert.That(isValid, Is.False);
        Assert.That(Driver.FindElement(By.Id("message")).Text, Is.Empty);
    }
}
