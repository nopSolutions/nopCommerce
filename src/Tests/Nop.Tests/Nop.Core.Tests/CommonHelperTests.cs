using AwesomeAssertions;
using Nop.Core;
using NUnit.Framework;

namespace Nop.Tests.Nop.Core.Tests;

[TestFixture]
public class CommonHelperTests
{
    [Test]
    public void CanGetTypedValue()
    {
        CommonHelper.To<int>("1000").Should().BeOfType(typeof(int));
        CommonHelper.To<int>("1000").Should().Be(1000);
    }

    [Test]
    [SetCulture("tr-TR")]
    public void EnsureOnlyAllowedHtmlKeepsUpperCaseTagsRegardlessOfCurrentCulture()
    {
        CommonHelper.EnsureOnlyAllowedHtml("<UL><LI>one</LI></UL><I>two</I>")
            .Should().Be("<ul><li>one</li></ul><i>two</i>");
    }

    [Test]
    [SetCulture("tr-TR")]
    public void SnakeCaseToPascalCaseDoesNotDependOnCurrentCulture()
    {
        CommonHelper.SnakeCaseToPascalCase("SHIPPING_INFO").Should().Be("ShippingInfo");
    }
}