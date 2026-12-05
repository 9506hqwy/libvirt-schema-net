namespace LibvirtModel.Test;

#pragma warning disable CA1515
[TestClass]
public class VlanInterfaceTest
{
    [TestMethod]
    public void MinTest()
    {
        var intf = TestUtility.Deserialize<VlanInterface>("min.xml");
        Assert.IsNotNull(intf);
        Assert.AreEqual(VlanInterfaceCommon.Vlan, intf.Type);
        Assert.AreEqual(1u, intf.Vlan.Tag);
        Assert.AreEqual("name", intf.Vlan.Interface.Name);

        var xml = TestUtility.Serialize(intf);
        Assert.IsNotNull(xml);
    }
}
#pragma warning restore CA1515
