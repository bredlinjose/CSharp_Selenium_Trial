namespace TestAutomation.SeleniumPractice
{
    public class FirstCode
    {
        [SetUp]
        public void Setup()
        {
            Console.WriteLine("Setup");
        }

        //[Test]
        public void Test1()
        {
            Console.WriteLine("Current Time: " + DateTime.Now.ToString("F"));
            Console.WriteLine("Test1");
            Assert.Pass();
        }

        //[Test]
        public void Test2()
        {
            Console.WriteLine("Current Time: " + DateTime.Now.ToString("F"));
            Console.WriteLine("Test2");
            Assert.Pass();
        }

        [TearDown]
        public void TearDown()
        {
            Console.WriteLine("Tear Down");
        }
    }
}