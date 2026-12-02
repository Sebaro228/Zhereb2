using System.Collections;

namespace Zhereb2.Tests.Tests
{
    public class AppointmentPriceTestData : IEnumerable<object[]>
    {
        public IEnumerator<object[]> GetEnumerator()
        {
            yield return new object[] { 500.0, false, 500.0 };
            yield return new object[] { 500.0, true, 400.0 };
            yield return new object[] { 1000.0, true, 800.0 };
            yield return new object[] { 0.0, false, 0.0 };
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
