namespace LibvirtModel.Test;

#pragma warning disable CA1515
[TestClass]
public class DomaincheckpointTest
{
    [TestMethod]
    public void MinTest()
    {
        var point = TestUtility.Deserialize<Domaincheckpoint>("min.xml");
        Assert.IsNotNull(point);

        var xml = TestUtility.Serialize(point);
        Assert.IsNotNull(xml);
    }
}
#pragma warning restore CA1515
