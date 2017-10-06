//https://xunit.github.io/docs/getting-started-desktop.html
//nuget Xunit.runner.visualstudio
//Test >> Windows >> testExplorer


using System;
using Xunit;

namespace Tests
{
    public class Tests
    {
        [Fact]
        public void Test1() 
        {
            Assert.True(true);
        }
    }
}
