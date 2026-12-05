namespace LibvirtModel.Test;

#pragma warning disable CA1515
[TestClass]
public class DomainsnapshotTest
{
    [TestMethod]
    public void MinTest()
    {
        var snapshot = TestUtility.Deserialize<Domainsnapshot>("min.xml");
        Assert.IsNotNull(snapshot);

        var xml = TestUtility.Serialize(snapshot);
        Assert.IsNotNull(xml);
    }
}
#pragma warning restore CA1515
