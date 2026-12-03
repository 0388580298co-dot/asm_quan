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
    private WebDriverWait Wait => new(Driver, TimeSpan.FromSeconds(8));

    private void OpenCartAndWait()
    {
        Store.OpenCart();
        Wait.Until(d => d.FindElement(By.Id("cart")).Displayed &&
                        d.FindElement(By.Id("cart")).GetDomAttribute("class")!.Contains("open"));
    }

    [Test]
    public void Smoke_HomePageLoads()
    {
        Assert.That(Driver.Title, Does.Contain("FASHIONSTORE"));
        Assert.That(Store.Count, Is.EqualTo(40));
    }

    [Test]
    public void Search_FiltersCatalog()
    {
        Store.Search("Linen");
        Assert.That(Store.Count, Is.EqualTo(1));
        Assert.That(Driver.PageSource, Does.Contain("Áo sơ mi Linen"));
    }

    [Test]
    public void CategoryFilter_ShowsTenShirts()
    {
        Store.Filter("Áo");
        Assert.That(Store.Count, Is.EqualTo(10));
    }

    [Test]
    public void AddToCart_UpdatesBadgeAndTotal()
    {
        Store.Add(1);
        Assert.That(Store.Badge, Is.EqualTo("1"));
        OpenCartAndWait();
        Wait.Until(d => d.FindElement(By.Id("total")).Text.Length > 0);
        Assert.That(Driver.FindElement(By.Id("total")).Text, Is.EqualTo("189.000 ₫"));
    }

    [Test]
    public void CartQuantity_CanBeIncreasedAndRemoved()
    {
        Store.Add(1);
        OpenCartAndWait();
        Driver.FindElement(By.CssSelector("[data-plus='1']")).Click();
        Assert.That(Store.Badge, Is.EqualTo("2"));
        Driver.FindElement(By.CssSelector("[data-remove='1']")).Click();
        Assert.That(Store.Badge, Is.EqualTo("0"));
    }

    [Test]
    public void Checkout_ValidDetailsCompletesOrder()
    {
        Store.Add(2);
        OpenCartAndWait();
        Driver.FindElement(By.Id("checkout")).Click();
        Wait.Until(d => d.FindElement(By.Id("modal")).GetDomAttribute("class")!.Contains("open"));

        Driver.FindElement(By.Id("name")).SendKeys("Nguyen Van An");
        Driver.FindElement(By.Id("email")).SendKeys("an@example.com");
        Driver.FindElement(By.Id("phone")).SendKeys("0901234567");
        Driver.FindElement(By.Id("address")).SendKeys("12 Nguyen Hue, Da Nang");
        Driver.FindElement(By.CssSelector("#form button[type='submit']")).Click();

        Wait.Until(d => d.FindElement(By.Id("message")).Text.Contains("Đặt hàng thành công"));
        Assert.That(Driver.FindElement(By.Id("message")).Text, Does.Contain("Đặt hàng thành công"));
        Assert.That(Store.Badge, Is.EqualTo("0"));
    }

    [Test]
    public void EmptyCart_CannotOpenCheckout()
    {
        OpenCartAndWait();
        Assert.That(Driver.FindElement(By.Id("checkout")).Enabled, Is.False);
        Driver.FindElement(By.Id("checkout")).Click();
        Assert.That(Driver.FindElement(By.Id("modal")).GetDomAttribute("class"), Does.Not.Contain("open"));
    }

    [Test]
    public void Wishlist_CanBeFiltered()
    {
        Driver.FindElement(By.CssSelector("[data-wish='1']")).Click();
        Driver.FindElement(By.Id("wishlist-toggle")).Click();
        Assert.That(Store.Count, Is.EqualTo(1));
        Assert.That(Driver.PageSource, Does.Contain("Áo thun Essential"));
    }
}