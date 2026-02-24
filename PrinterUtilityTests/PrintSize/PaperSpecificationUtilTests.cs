using Microsoft.VisualStudio.TestTools.UnitTesting;
using PrinterUtility.Util;

namespace PrinterUtility.PrintSize.Tests
{
    /// <summary>
    ///     测试获取打印纸张尺寸
    /// </summary>
    [TestClass]
    public class PaperSpecificationUtilTests
    {
        [TestMethod]
        public void ParseSizeByMillimeterStringTest()
        {
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("100", "200") ==
                          PaperSpecificationEnum.None);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2970", "4200") ==
                          PaperSpecificationEnum.A3);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2960", "4190") ==
                          PaperSpecificationEnum.A3);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2980", "4210") ==
                          PaperSpecificationEnum.A3);

            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2960", "4210") ==
                          PaperSpecificationEnum.A3);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2980", "4100") ==
                          PaperSpecificationEnum.None);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2980", "4100") ==
                          PaperSpecificationEnum.None);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2980", "4100") ==
                          PaperSpecificationEnum.None);


            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2100", "2970") ==
                          PaperSpecificationEnum.A4);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2090", "2980") ==
                          PaperSpecificationEnum.A4);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2110", "2960") ==
                          PaperSpecificationEnum.A4);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2100", "2990") ==
                          PaperSpecificationEnum.None);


            // 图片


            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("1270", "2030") ==
                          PaperSpecificationEnum.Image);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("1270", "1780") ==
                          PaperSpecificationEnum.Image);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("1780", "2540") ==
                          PaperSpecificationEnum.Image);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("2032", "1270") ==
                          PaperSpecificationEnum.Image);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("1270", "1778") ==
                          PaperSpecificationEnum.Image);
            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("1270", "889") ==
                          PaperSpecificationEnum.Image);

            Assert.IsTrue(PaperSpecificationUtil.ParseSizeByMillimeterString("0", "0") == PaperSpecificationEnum.None);
        }
    }
}