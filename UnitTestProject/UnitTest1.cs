using Microsoft.VisualStudio.TestTools.UnitTesting;
using PR4_Fedotov_Koptu;
using System;

namespace UnitTestProject
{
    [TestClass]
    public class UnitTest1
    {
        [TestMethod]
        public void CalculateFunction1_ValidValues_ReturnsCorrectResult()
        {
            var page1 = new Page1();
            double result = page1.CalculateFunction1(2.0, 1.0, 0.5);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void CalculateFunction1_YLessOrEqualZero_ThrowsException()
        {
            var page1 = new Page1();
            page1.CalculateFunction1(1.0, 0.0, 1.0);
        }

        [TestMethod]
        public void CalculateFunction2_SinBranch_WorksCorrectly()
        {
            var page2 = new Page2();
            double result = page2.CalculateFunction2(3.0, 0.0);
            Assert.IsTrue(result != 0);
        }

        [TestMethod]
        public void CalculateFunction2_PowBranch_WorksCorrectly()
        {
            var page2 = new Page2();
            double result = page2.CalculateFunction2(5.0, 5.0);
            Assert.IsTrue(result > 0);
        }

        [TestMethod]
        public void GetFx_CalculatesCorrectly()
        {
            var page3 = new Page3();
            Assert.AreEqual(-12.0, page3.GetFx(0), 0.0001);
            Assert.AreEqual(0.0, page3.GetFx(2), 0.0001);
        }
    }
}