namespace LibvirtModel.Test.Model;

#pragma warning disable CA1515
[TestClass]
public class BasicTypesTest : TestBase
{
    [TestMethod]
    public void Archnames()
    {
        var values = Enum.GetValues<Archnames>();
        Assert.HasCount(35, values);
    }

    [TestMethod]
    public void HostdevDriver()
    {
        const string expected = $@"
{XMLDECL}
<driver {XMLNS} />
";

        this.AssertXml<HostdevDriver>(expected);
    }

    [TestMethod]
    public void HostdevDriverName()
    {
        var values = Enum.GetValues<HostdevDriverName>();
        Assert.HasCount(3, values);
    }

    [TestMethod]
    public void Link()
    {
        const string expected = $@"
{XMLDECL}
<Link {XMLNS} />
";

        this.AssertXml<Link>(expected);
    }

    [TestMethod]
    public void Metadata()
    {
        const string expected = $@"
{XMLDECL}
<metadata {XMLNS} />
";

        this.AssertXml<Metadata>(expected);
    }

    [TestMethod]
    public void LinkState()
    {
        var values = Enum.GetValues<LinkState>();
        Assert.HasCount(7, values);
    }

    [TestMethod]
    public void Sourceinfoadapter()
    {
        const string expected = $@"
{XMLDECL}
<adapter {XMLNS} />
";

        this.AssertXml<Sourceinfoadapter>(expected);
    }

    [TestMethod]
    public void SourceinfoadapterParentaddr()
    {
        const string expected = $@"
{XMLDECL}
<SourceinfoadapterParentaddr {XMLNS} />
";

        this.AssertXml<SourceinfoadapterParentaddr>(expected);
    }

    [TestMethod]
    public void SourceinfoadapterParentaddrAddress()
    {
        const string expected = $@"
{XMLDECL}
<SourceinfoadapterParentaddrAddress {XMLNS} />
";

        this.AssertXml<SourceinfoadapterParentaddrAddress>(expected);
    }

    [TestMethod]
    public void Zpci()
    {
        const string expected = $@"
{XMLDECL}
<Zpci {XMLNS} />
";

        this.AssertXml<Zpci>(expected);
    }
}
#pragma warning restore CA1515
