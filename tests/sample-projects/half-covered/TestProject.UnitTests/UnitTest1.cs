namespace TestProject.UnitTests;

public class UnitTest1
{
    [Test]
    public async Task TestClass1Covered()
    {
        var result = Class1.Covered("test");
        await Assert.That(result).IsEqualTo("test");
    }

    [Test]
    public async Task TestProgramCovered()
    {
        var result = Program.Covered("test");
        await Assert.That(result).IsEqualTo("test");
    }
}
