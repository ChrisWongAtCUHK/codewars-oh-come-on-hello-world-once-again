namespace Solution.Tests;

public class SolutionTest
{
    [SetUp]
    public void Setup()
    {
    }

    [Test]
    public void CheckForHelloWorld()
    {
        Assert.That(Kata.F(), Is.EqualTo("Hello, world!"));
    }
}
