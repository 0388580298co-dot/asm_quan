using FashionStore.Tests.Infrastructure;
using FashionStore.Tests.Pages;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace FashionStore.Tests.Tests;

[TestFixture]
public sealed class StoreTests : BaseTest
{
    private StorePage Store => new(Driver);

    private void ClickCheckout()
    {
        Store.OpenCart();
        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.FindElement(By.Id("cart")).GetDomAttribute("class")?.Contains("open") == true);
        var checkout = wait.Until(d =>
        {
            var element = d.FindElement(By.Id("checkout"));
            return element.Displayed && element.Enabled ? element : null;
        });
        // The cart drawer can animate while the test runner is headless.
        ((IJavaScriptExecutor)Driver).ExecuteScript("arguments[0].click();", checkout);
    }

    [Test]
    public void Smoke_HomePageLoads()
    {
        Assert.That(Driver.Title, Does.Contain("FASHION STORE"));
        Assert.That(Store.Count, Is.EqualTo(8));
    }

    [Test]
    public void Search_FiltersCatalog()
    {
        Store.Search("Linen");
        Assert.That(Store.Count, Is.EqualTo(1));
        Assert.That(Driver.PageSource, Does.Contain("Áo sơ mi Linen"));
    }

    [Test]
    public void CategoryFilter_ShowsTwoShirts()
    {
        Store.Filter("Áo");
        Assert.That(Store.Count, Is.EqualTo(2));
    }

    [Test]
    public void AddToCart_UpdatesBadgeAndTotal()
    {
        Store.Add(1);
        Assert.That(Store.Badge, Is.EqualTo("1"));
        Store.OpenCart();
        Assert.That(Driver.FindElement(By.Id("total")).Text, Is.EqualTo("189.000 ₫"));
    }

    [Test]
    public void Checkout_ValidDetailsCompletesOrder()
    {
        Store.Add(2);
        ClickCheckout();

        Driver.FindElement(By.Id("name")).SendKeys("Nguyen Van An");
        Driver.FindElement(By.Id("email")).SendKeys("an@example.com");
        Driver.FindElement(By.Id("phone")).SendKeys("0901234567");
        Driver.FindElement(By.Id("address")).SendKeys("12 Nguyen Hue, Da Nang");
        Driver.FindElement(By.CssSelector("#form button[type='submit']")).Click();

        var wait = new WebDriverWait(Driver, TimeSpan.FromSeconds(5));
        wait.Until(d => d.FindElement(By.Id("message")).Text.Contains("Đặt hàng thành công"));
        Assert.That(Driver.FindElement(By.Id("message")).Text, Does.Contain("Đặt hàng thành công"));
        Assert.That(Store.Badge, Is.EqualTo("0"));
    }

    [Test]
    public void EmptyCart_CannotOpenCheckout()
    {
        ClickCheckout();
        Assert.That(Driver.FindElement(By.Id("modal")).GetDomAttribute("class"), Does.Not.Contain("open"));
    }
}