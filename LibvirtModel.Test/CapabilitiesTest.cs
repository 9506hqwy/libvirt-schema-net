namespace LibvirtModel.Test;

#pragma warning disable CA1515
[TestClass]
public class CapabilitiesTest
{
    [TestMethod]
    public void MinTest()
    {
        var cap = TestUtility.Deserialize<Capabilities>("min.xml");
        Assert.IsNotNull(cap);
        Assert.AreEqual(Archnames.Aarch64, cap.Host.Cpu.Arch);
        Assert.AreEqual("name", cap.Host.Cpu.Feature[0].Name);
        Assert.AreEqual(1u, cap.Host.Cpu.Pages[0].Size);
        Assert.AreEqual("model", cap.Host.Secmodel[0].Model);
        Assert.AreEqual("doi", cap.Host.Secmodel[0].Doi);
        Assert.AreEqual("type", cap.Host.Secmodel[0].Baselabel[0].Type);
        Assert.AreEqual("label", cap.Host.Secmodel[0].Baselabel[0].Value);
        Assert.AreEqual(CapabilitiesOstype.Linux, cap.Guest[0].OsType);
        Assert.AreEqual(Archnames.Aarch64, cap.Guest[0].Arch.Name);
        Assert.AreEqual(CapabilitiesWordsize.N32, cap.Guest[0].Arch.Wordsize);
        Assert.AreEqual("machine1", cap.Guest[0].Arch.Machine[0].Value);
        Assert.AreEqual(Virttype.Qemu, cap.Guest[0].Arch.Domain[0].Type);
        Assert.AreEqual("machine2", cap.Guest[0].Arch.Domain[0].Machine[0].Value);

        var xml = TestUtility.Serialize(cap);
        Assert.IsNotNull(xml);
    }
}
#pragma warning restore CA1515
