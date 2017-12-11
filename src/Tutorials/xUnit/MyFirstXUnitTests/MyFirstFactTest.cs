using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Xunit;

namespace MyFirstXUnitTests
{
    public class MyFirstFactTest
    {
        //https://xunit.github.io/docs/getting-started-desktop.html
        [Fact]
        //Facts are tests which are always true. They test invariant conditions.
        public void PassingTest()
        {
            Assert.Equal(4, Add(2, 2));
        }

        [Fact]

        public void FailingTest()
        {
            Assert.Equal(5, Add(2, 2));
        }

        int Add(int x, int y)
        {
            return x + y;
        }
    }
}
