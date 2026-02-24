using System;
using System.Collections.Generic;
using System.Linq;

namespace PrinterUtility.Util;

/// <summary>
///     打印机纸张尺寸
/// </summary>
public class PaperSpecificationUtil
{
    private static readonly HashSet<int> specificationHashSet;

    /// <summary>
    ///     规格列表
    /// </summary>
    private static readonly Dictionary<PaperSpecificationEnum, HashSet<int>> specificationDictionary = new()
    {
        //8410, 11890,
        //5940,8410,
        //4200,5940,
        //A3
        { PaperSpecificationEnum.A3, new HashSet<int> { 2970, 4200 } },
        //A4
        { PaperSpecificationEnum.A4, new HashSet<int> { 2100, 2970 } },
        { PaperSpecificationEnum.Photo4x6, new HashSet<int> { 1020, 1520 ,1050,1561} },      // 4×6寸 (102×152mm) 热升华
        { PaperSpecificationEnum.Photo5x3_5, new HashSet<int> { 1270, 850,921,1311 } },      // 4×6寸 (102×152mm)
        { PaperSpecificationEnum.Photo5x7, new HashSet<int> { 1270, 1780,1311,1810 } },    // 5×7寸 (127×178mm)
        { PaperSpecificationEnum.Photo6x8, new HashSet<int> { 1520, 2030,1561,2062 } },    // 6×8寸 (152×203mm)
        { PaperSpecificationEnum.Photo7x10, new HashSet<int> { 1780, 2540 } },   // 7×10寸 (178×254mm)
        { PaperSpecificationEnum.Photo8x10, new HashSet<int> { 2030, 2540 } },  // 8×10寸 (203×254mm)
        { PaperSpecificationEnum.Photo10x12, new HashSet<int> { 2540, 3050 } }, // 10×12寸 (254×305mm)
        { PaperSpecificationEnum.Photo12x18, new HashSet<int> { 3050, 4570 } }, // 12×18寸 (305×457mm)
        //image
        { PaperSpecificationEnum.Image, new HashSet<int> { 1270, 1780, 1520, 2030, 1780, 2540, 890,1020,3050,4570 } },
    };
    //照片尺寸
    // 4×6寸	4" × 6"	102 × 152 mm
    // 5×7 ：127 x 178 毫米
    // 6×8 ：152 x 203 毫米
    // 7×10：178 x 254 毫米
    // 8×10：203 × 254 毫米
    // 10×12：254 × 305 毫米
    // 12×18：305 × 457 毫米

    static PaperSpecificationUtil()
    {
        specificationHashSet = new HashSet<int>();
        foreach (var specificationDictionaryValue in specificationDictionary.Values)
            specificationHashSet.UnionWith(specificationDictionaryValue);
    }

    /// <summary>
    ///     获取纸张最接近的尺寸
    /// </summary>
    /// <returns></returns>
    private static int ApproachSize(int size)
    {
        var min = specificationHashSet.Where(x => Math.Abs(x - size) <= 10);
        return min.OrderBy(n => Math.Abs(size - n)).FirstOrDefault();
    }

    /// <summary>
    ///     根据纸张长度和宽度计算纸张尺寸
    /// </summary>
    /// <returns></returns>
    public static PaperSpecificationEnum ParseSizeByMillimeterString(string paperWidth, string paperLength)
    {
        var width = ApproachSize(Convert.ToInt32(paperWidth));
        var length = ApproachSize(Convert.ToInt32(paperLength));

        if (width == 0 || length == 0) return PaperSpecificationEnum.None;

        foreach (var itemTuple in specificationDictionary)
        {
            var itemTupleValue = itemTuple.Value;

            if (itemTupleValue.Contains(width) && itemTupleValue.Contains(length)) return itemTuple.Key;
        }

        return PaperSpecificationEnum.None;
    }
}

/// <summary>
///     国际标准A系列
/// </summary>
public enum PaperSpecificationEnum
{
    /// <summary>
    /// 未指定
    /// </summary>
    None = 0,

    /// <summary>
    /// A3 (297 × 420 mm)
    /// </summary>
    A3,

    /// <summary>
    /// A4 (210 × 297 mm)
    /// </summary>
    A4,

    /// <summary>
    /// 其他图片/照片类型（使用自定义尺寸）
    /// </summary>
    Image,

    /// <summary>
    /// 4×6寸照片 (102 × 152 mm)
    /// </summary>
    Photo4x6,


    /// <summary>
    /// 4×6寸照片 (102 × 152 mm)
    /// </summary>
    Photo5x3_5,

    /// <summary>
    /// 5×7寸照片 (127 × 178 mm)
    /// </summary>
    Photo5x7,

    /// <summary>
    /// 6×8寸照片 (152 × 203 mm)
    /// </summary>
    Photo6x8,

    /// <summary>
    /// 7×10寸照片 (178 × 254 mm)
    /// </summary>
    Photo7x10,

    /// <summary>
    /// 8×10寸照片 (203 × 254 mm)
    /// </summary>
    Photo8x10,

    /// <summary>
    /// 10×12寸照片 (254 × 305 mm)
    /// </summary>
    Photo10x12,

    /// <summary>
    /// 12×18寸照片 (305 × 457 mm)
    /// </summary>
    Photo12x18
}