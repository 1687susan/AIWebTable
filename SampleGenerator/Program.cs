using OfficeOpenXml;
using System.Drawing;

ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

Console.WriteLine("📊 Excel 資料表定義範例產生器");
Console.WriteLine("================================\n");

var outputPath = args.Length > 0 
    ? args[0] 
    : Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "SampleTableDefinitions.xlsx");

using var package = new ExcelPackage();

// 建立第一個資料表：SRHeader
var wsHeader = package.Workbook.Worksheets.Add("SRHeader");

// 欄位定義
wsHeader.Cells[1, 1].Value = "SRGuid";
wsHeader.Cells[1, 2].Value = "SRNo";
wsHeader.Cells[1, 3].Value = "CustomerName";
wsHeader.Cells[1, 4].Value = "CreateDate";
wsHeader.Cells[1, 5].Value = "Status";

wsHeader.Cells[2, 1].Value = "UNIQUEIDENTIFIER";
wsHeader.Cells[2, 2].Value = "NVARCHAR(50)";
wsHeader.Cells[2, 3].Value = "NVARCHAR(100)";
wsHeader.Cells[2, 4].Value = "DATETIME";
wsHeader.Cells[2, 5].Value = "INT";

wsHeader.Cells[3, 1].Value = "N";
wsHeader.Cells[3, 2].Value = "N";
wsHeader.Cells[3, 3].Value = "Y";
wsHeader.Cells[3, 4].Value = "N";
wsHeader.Cells[3, 5].Value = "N";

wsHeader.Cells[4, 1].Value = "Y";
wsHeader.Cells[4, 2].Value = "N";
wsHeader.Cells[4, 3].Value = "N";
wsHeader.Cells[4, 4].Value = "N";
wsHeader.Cells[4, 5].Value = "N";

// 建立第二個資料表：SRDetail
var wsDetail = package.Workbook.Worksheets.Add("SRDetail");

wsDetail.Cells[1, 1].Value = "DetailGuid";
wsDetail.Cells[1, 2].Value = "SRGuid";
wsDetail.Cells[1, 3].Value = "ItemName";
wsDetail.Cells[1, 4].Value = "Quantity";
wsDetail.Cells[1, 5].Value = "UnitPrice";
wsDetail.Cells[1, 6].Value = "Amount";

wsDetail.Cells[2, 1].Value = "UNIQUEIDENTIFIER";
wsDetail.Cells[2, 2].Value = "UNIQUEIDENTIFIER";
wsDetail.Cells[2, 3].Value = "NVARCHAR(200)";
wsDetail.Cells[2, 4].Value = "INT";
wsDetail.Cells[2, 5].Value = "DECIMAL(18,2)";
wsDetail.Cells[2, 6].Value = "DECIMAL(18,2)";

wsDetail.Cells[3, 1].Value = "N";
wsDetail.Cells[3, 2].Value = "N";
wsDetail.Cells[3, 3].Value = "N";
wsDetail.Cells[3, 4].Value = "N";
wsDetail.Cells[3, 5].Value = "N";
wsDetail.Cells[3, 6].Value = "Y";

wsDetail.Cells[4, 1].Value = "Y";
wsDetail.Cells[4, 2].Value = "N";
wsDetail.Cells[4, 3].Value = "N";
wsDetail.Cells[4, 4].Value = "N";
wsDetail.Cells[4, 5].Value = "N";
wsDetail.Cells[4, 6].Value = "N";

wsDetail.Cells[5, 2].Value = "SRHeader.SRGuid";  // 外鍵

// 建立第三個資料表：Products
var wsProducts = package.Workbook.Worksheets.Add("Products");

wsProducts.Cells[1, 1].Value = "ProductId";
wsProducts.Cells[1, 2].Value = "ProductCode";
wsProducts.Cells[1, 3].Value = "ProductName";
wsProducts.Cells[1, 4].Value = "Category";
wsProducts.Cells[1, 5].Value = "Price";
wsProducts.Cells[1, 6].Value = "Stock";
wsProducts.Cells[1, 7].Value = "IsActive";

wsProducts.Cells[2, 1].Value = "INT";
wsProducts.Cells[2, 2].Value = "NVARCHAR(30)";
wsProducts.Cells[2, 3].Value = "NVARCHAR(100)";
wsProducts.Cells[2, 4].Value = "NVARCHAR(50)";
wsProducts.Cells[2, 5].Value = "DECIMAL(18,2)";
wsProducts.Cells[2, 6].Value = "INT";
wsProducts.Cells[2, 7].Value = "BIT";

wsProducts.Cells[3, 1].Value = "N";
wsProducts.Cells[3, 2].Value = "N";
wsProducts.Cells[3, 3].Value = "N";
wsProducts.Cells[3, 4].Value = "Y";
wsProducts.Cells[3, 5].Value = "N";
wsProducts.Cells[3, 6].Value = "N";
wsProducts.Cells[3, 7].Value = "N";

wsProducts.Cells[4, 1].Value = "Y";
wsProducts.Cells[4, 2].Value = "N";
wsProducts.Cells[4, 3].Value = "N";
wsProducts.Cells[4, 4].Value = "N";
wsProducts.Cells[4, 5].Value = "N";
wsProducts.Cells[4, 6].Value = "N";
wsProducts.Cells[4, 7].Value = "N";

// 格式化工作表
FormatWorksheet(wsHeader, "服務請求主檔");
FormatWorksheet(wsDetail, "服務請求明細");
FormatWorksheet(wsProducts, "產品資料");

// 儲存檔案
var file = new FileInfo(outputPath);
package.SaveAs(file);

Console.WriteLine($"✅ 範例檔案已建立: {outputPath}\n");
Console.WriteLine("📋 包含的資料表:");
Console.WriteLine("   1. SRHeader - 服務請求主檔 (5 欄位)");
Console.WriteLine("   2. SRDetail - 服務請求明細 (6 欄位，含外鍵)");
Console.WriteLine("   3. Products - 產品資料 (7 欄位)\n");
Console.WriteLine("💡 請使用此檔案測試 Web 應用程式！");

void FormatWorksheet(ExcelWorksheet ws, string description)
{
    // 標題列格式（第 1 行：欄位名稱）
    using (var range = ws.Cells[1, 1, 1, ws.Dimension?.Columns ?? 1])
    {
        range.Style.Font.Bold = true;
        range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
        range.Style.Fill.BackgroundColor.SetColor(Color.LightBlue);
        range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
    }

    // 自動調整欄寬
    ws.Cells.AutoFitColumns();
}
