using Console.Services;
using System.Globalization;

namespace Test3
{
    public class GradeServiceTests
    {
        [Fact]
        public void GetLetterGradeTest()
        {
            var service = new GradeService();
            var result = service.GetLetterGrade(85);
            Assert.Equal("B", result);
        }
        [Fact]
        public void GetGPATest()
        {
            var service = new GradeService();
            var scores = new List<double> { 90, 80, 70 };
            var result = service.GetGPA(scores);
            Assert.Equal(80, result);
        }
        [Fact]
        public void IsPassingTest()
        {
            var service = new GradeService();
            var result = service.IsPassing(75);
            Assert.True(result);
        }
        [Fact]
        public void GetGradeDescriptionTest()
        {
            var service = new GradeService();
            var expected = "Excellent";
            var result = service.GetGradeDescription("A");
            Assert.Equal(expected, result);
        }
        [Fact]
        public void IsExcellentTest()
        {
            var service = new GradeService();
            var result = service.IsExcellent(95);
            Assert.True(result);
        }
    }
}