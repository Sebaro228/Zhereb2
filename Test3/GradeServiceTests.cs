using Console.Services;
using System.Globalization;

namespace Test3
{
    public class GradeServiceTests
    {
        [Fact]
        public void GetLetterGrade_ValidTest()
        {
            var service = new GradeService();
            var result = service.GetLetterGrade(85);
            Assert.Equal("B", result);
        }
    }
}