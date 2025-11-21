using OfficeOpenXml;

namespace WebApplication1.Tools;

/// <summary>
/// 範例 Excel 檔案生成器
/// 執行此程式可以產生一個符合格式的範例 Excel 檔案
/// </summary>
public class SampleExcelGenerator
{
    public static void GenerateSampleExcel(string outputPath)
    {
        ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

        using var package = new ExcelPackage();

        // 建立第一個資料表：SRHeader
        var wsHeader = package.Workbook.Worksheets.Add("SRHeader");
        
        // 欄位名稱
        wsHeader.Cells[1, 1].Value = "SRGuid";
        wsHeader.Cells[1, 2].Value = "SRNo";
        wsHeader.Cells[1, 3].Value = "CustomerName";
        wsHeader.Cells[1, 4].Value = "CreateDate";
        wsHeader.Cells[1, 5].Value = "Status";
        
        // 資料型別
        wsHeader.Cells[2, 1].Value = "UNIQUEIDENTIFIER";
        wsHeader.Cells[2, 2].Value = "NVARCHAR(50)";
        wsHeader.Cells[2, 3].Value = "NVARCHAR(100)";
        wsHeader.Cells[2, 4].Value = "DATETIME";
        wsHeader.Cells[2, 5].Value = "INT";
        
        // 是否可為 NULL
        wsHeader.Cells[3, 1].Value = "N";
        wsHeader.Cells[3, 2].Value = "N";
        wsHeader.Cells[3, 3].Value = "Y";
        wsHeader.Cells[3, 4].Value = "N";
        wsHeader.Cells[3, 5].Value = "N";
        
        // 是否為主鍵
        wsHeader.Cells[4, 1].Value = "Y";
        wsHeader.Cells[4, 2].Value = "N";
        wsHeader.Cells[4, 3].Value = "N";
        wsHeader.Cells[4, 4].Value = "N";
        wsHeader.Cells[4, 5].Value = "N";
        
        // 外鍵（這個資料表沒有外鍵）
        wsHeader.Cells[5, 1].Value = "";
        wsHeader.Cells[5, 2].Value = "";
        wsHeader.Cells[5, 3].Value = "";
        wsHeader.Cells[5, 4].Value = "";
        wsHeader.Cells[5, 5].Value = "";

        // 建立第二個資料表：SRDetail
        var wsDetail = package.Workbook.Worksheets.Add("SRDetail");
        
        // 欄位名稱
        wsDetail.Cells[1, 1].Value = "DetailGuid";
        wsDetail.Cells[1, 2].Value = "SRGuid";
        wsDetail.Cells[1, 3].Value = "ItemName";
        wsDetail.Cells[1, 4].Value = "Quantity";
        wsDetail.Cells[1, 5].Value = "UnitPrice";
        wsDetail.Cells[1, 6].Value = "Amount";
        
        // 資料型別
        wsDetail.Cells[2, 1].Value = "UNIQUEIDENTIFIER";
        wsDetail.Cells[2, 2].Value = "UNIQUEIDENTIFIER";
        wsDetail.Cells[2, 3].Value = "NVARCHAR(200)";
        wsDetail.Cells[2, 4].Value = "INT";
        wsDetail.Cells[2, 5].Value = "DECIMAL(18,2)";
        wsDetail.Cells[2, 6].Value = "DECIMAL(18,2)";
        
        // 是否可為 NULL
        wsDetail.Cells[3, 1].Value = "N";
        wsDetail.Cells[3, 2].Value = "N";
        wsDetail.Cells[3, 3].Value = "N";
        wsDetail.Cells[3, 4].Value = "N";
        wsDetail.Cells[3, 5].Value = "N";
        wsDetail.Cells[3, 6].Value = "Y";
        
        // 是否為主鍵
        wsDetail.Cells[4, 1].Value = "Y";
        wsDetail.Cells[4, 2].Value = "N";
        wsDetail.Cells[4, 3].Value = "N";
        wsDetail.Cells[4, 4].Value = "N";
        wsDetail.Cells[4, 5].Value = "N";
        wsDetail.Cells[4, 6].Value = "N";
        
        // 外鍵
        wsDetail.Cells[5, 1].Value = "";
        wsDetail.Cells[5, 2].Value = "SRHeader.SRGuid";  // 外鍵參考 SRHeader 的 SRGuid
        wsDetail.Cells[5, 3].Value = "";
        wsDetail.Cells[5, 4].Value = "";
        wsDetail.Cells[5, 5].Value = "";
        wsDetail.Cells[5, 6].Value = "";

        // 格式化
        FormatWorksheet(wsHeader);
        FormatWorksheet(wsDetail);

        // 儲存檔案
        var file = new FileInfo(outputPath);
        package.SaveAs(file);
        
        Console.WriteLine($"範例 Excel 檔案已建立: {outputPath}");
    }

    private static void FormatWorksheet(ExcelWorksheet worksheet)
    {
        // 標題列格式
        using (var range = worksheet.Cells[1, 1, 1, worksheet.Dimension?.Columns ?? 1])
        {
            range.Style.Font.Bold = true;
            range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
            range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
        }

        // 自動調整欄寬
        worksheet.Cells.AutoFitColumns();
    }
}
