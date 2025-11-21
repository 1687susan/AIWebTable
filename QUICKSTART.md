# 🚀 快速開始指南

## 啟動應用程式

1. **啟動 Web 應用程式**
   ```powershell
   cd WebApplication1
   dotnet run
   ```

2. **開啟瀏覽器**
   
   應用程式會在 `http://localhost:5155` 啟動

## 產生範例 Excel 檔案（選用）

如果需要測試用的範例 Excel 檔案：

```powershell
cd SampleGenerator
dotnet run
```

這會在桌面建立 `SampleTableDefinitions.xlsx` 檔案。

## 使用流程示範

### 步驟 1: 上傳 Excel 檔案
- 拖曳或選擇 Excel 檔案（.xlsx 格式）
- 系統會自動解析檔案內容
- 顯示資料表數量

### 步驟 2: 設定 SQL Server 連線
填寫連線資訊：
- **伺服器名稱**: 例如 `localhost` 或 `(localdb)\MSSQLLocalDB`
- **資料庫名稱**: 例如 `TestDB`
- **驗證方式**:
  - ✅ Windows 驗證（推薦用於本機開發）
  - SQL Server 驗證（需輸入帳號密碼）

### 步驟 3: 選擇 Schema
- 預設為 `dbo`
- 可自訂 Schema 名稱，系統會自動建立

### 步驟 4: 查看執行結果
- 🟢 **成功**: 顯示已建立的資料表數量
- 🔴 **失敗**: 顯示詳細錯誤訊息

## 技術架構

### 後端技術
- **ASP.NET Core 8.0** - Minimal API 架構
- **EPPlus** - Excel 檔案處理
- **Microsoft.Data.SqlClient** - SQL Server 連線
- **依賴注入** - 服務生命週期管理

### 前端技術
- **純 HTML/CSS/JavaScript** - 無需額外框架
- **Fetch API** - RESTful API 呼叫
- **拖放上傳** - 現代化檔案上傳體驗
- **Modal 對話框** - 漸進式流程引導

### 專案結構
```
WebApplication1/
├── Program.cs                    # 應用程式入口與 API 端點
├── Models/                       # 資料模型
│   ├── TableDefinition.cs        # 資料表定義
│   ├── ConnectionRequest.cs      # 連線請求
│   ├── CreateTablesRequest.cs    # 建立資料表請求
│   └── CreateTablesResponse.cs   # 建立資料表回應
├── Services/                     # 服務層
│   ├── ExcelService.cs           # Excel 處理服務
│   ├── SqlConnectionService.cs   # SQL 連線服務
│   └── TableCreationService.cs   # 資料表建立服務
├── Tools/                        # 工具類別
│   └── SampleExcelGenerator.cs   # 範例檔案產生器
└── wwwroot/                      # 靜態檔案
    └── index.html                # 前端介面
```

## API 端點

### POST /api/upload-excel
上傳並解析 Excel 檔案
- **Request**: FormData (file)
- **Response**: { fileName, tableCount, tables }

### POST /api/test-connection
測試資料庫連線
- **Request**: ConnectionRequest
- **Response**: { success, message, connectionString }

### POST /api/create-tables
建立資料表
- **Request**: CreateTablesRequest
- **Response**: CreateTablesResponse

## 常見問題

### Q: 支援哪些 Excel 格式？
A: 僅支援 `.xlsx` 格式（Excel 2007 及以上版本）

### Q: 如何定義複合主鍵？
A: 在第 4 行將多個欄位標記為 "Y"

### Q: 外鍵順序有要求嗎？
A: 是的，被參考的資料表必須先建立，建議按照依賴順序排列工作表

### Q: 連線字串安全嗎？
A: 連線字串僅暫存於伺服器記憶體中，處理完成後即清除

### Q: 可以自動產生範例檔案嗎？
A: 可以，執行 `SampleExcelGenerator` 即可產生範例 Excel 檔案

## 下一步

1. ✅ 測試基本功能
2. 📝 根據需求調整 Excel 格式
3. 🔧 擴充支援更多 SQL Server 功能（索引、預設值等）
4. 🔐 加強安全性（加密連線字串、使用者驗證）
5. 📊 新增資料表結構視覺化

## 支援與回饋

如有問題或建議，請查看 `README.md` 獲取更多詳細資訊。
