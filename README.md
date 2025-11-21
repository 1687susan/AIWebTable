# 📊 Excel 資料表建立工具

> 一個現代化的 Web 應用程式，讓您透過 Excel 檔案輕鬆定義並自動建立 SQL Server 資料表結構

[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-blue)](https://dotnet.microsoft.com/)
[![EPPlus](https://img.shields.io/badge/EPPlus-7.0-green)](https://github.com/EPPlusSoftware/EPPlus)
[![License](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE)

## ✨ 特色功能

- 🎨 **美觀的 UI 介面** - 漸層設計、拖放上傳、響應式佈局
- 📁 **Excel 解析** - 自動讀取 Excel 中的資料表定義
- 🔌 **連線測試** - 執行前先驗證 SQL Server 連線
- 🗂️ **Schema 管理** - 支援自訂 Schema，自動建立
- ✅ **完整錯誤處理** - 詳細的 SQL 錯誤訊息回饋
- 🔑 **主鍵與外鍵** - 支援複合主鍵和外鍵約束
- 📊 **範例產生器** - 內建工具快速產生測試檔案

## 🚀 快速開始

### 前置需求

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB、Express 或完整版)
- 現代瀏覽器（Chrome、Edge、Firefox 等）

### 安裝與執行

1. **克隆專案**（如果從 Git）
   ```powershell
   git clone <repository-url>
   cd AIWebTable
   ```

2. **啟動應用程式**
   ```powershell
   cd WebApplication1
   dotnet run
   ```

3. **開啟瀏覽器**
   
   訪問：http://localhost:5155

4. **產生範例檔案**（選用）
   ```powershell
   cd SampleGenerator
   dotnet run
   ```
   範例檔案會建立在桌面：`SampleTableDefinitions.xlsx`

## 📖 詳細文件

- 📘 [**完整使用指南**](USER_GUIDE.md) - 詳細的操作步驟與範例
- 🚀 [**快速開始**](QUICKSTART.md) - 5 分鐘上手指南
- 🔧 [**專案技術總結**](PROJECT_SUMMARY.md) - 架構與技術細節

---

## 📋 功能說明

這個工具可以讀取 Excel 檔案中的資料表定義，並自動在 SQL Server 中建立對應的資料表結構。

## 📊 Excel 檔案格式

### 工作表結構

每個工作表（Worksheet）代表一個資料表，工作表名稱即為資料表名稱。

### 欄位定義格式

| 行數 | 用途 | 說明 |
|------|------|------|
| 第1行 | 欄位名稱 | 資料表的欄位名稱 |
| 第2行 | 資料型別 | SQL Server 資料型別（如：INT, NVARCHAR(100), DATETIME 等）|
| 第3行 | 可為 NULL | Y = 可為 NULL，N = 不可為 NULL |
| 第4行 | 主鍵 | Y = 是主鍵，N = 非主鍵 |
| 第5行 | 外鍵 | 格式：資料表名稱.欄位名稱（例如：SRHeader.SRGuid）|

### 範例

#### 工作表：SRHeader

| SRGuid | SRNo | CreateDate | Status |
|--------|------|------------|--------|
| UNIQUEIDENTIFIER | NVARCHAR(50) | DATETIME | INT |
| N | N | N | N |
| Y | N | N | N |
|  |  |  |  |

#### 工作表：SRDetail

| DetailGuid | SRGuid | ItemName | Quantity |
|------------|--------|----------|----------|
| UNIQUEIDENTIFIER | UNIQUEIDENTIFIER | NVARCHAR(100) | INT |
| N | N | N | N |
| Y | N | N | N |
|  | SRHeader.SRGuid |  |  |

## 🚀 使用流程

1. **準備 Excel 檔案**
   - 依照上述格式建立 .xlsx 檔案
   - 每個工作表代表一個資料表

2. **上傳檔案**
   - 開啟網頁應用程式
   - 拖曳或點擊選擇 Excel 檔案
   - 點擊「開始上傳」

3. **設定 SQL 連線**
   - 輸入伺服器名稱（如：localhost 或 192.168.1.100）
   - 輸入資料庫名稱
   - 選擇驗證方式（Windows 驗證或 SQL Server 驗證）
   - 點擊「確認連線」

4. **選擇 Schema**
   - 輸入要建立資料表的 Schema 名稱（預設為 dbo）
   - 點擊「確認建立」

5. **查看結果**
   - 🟢 成功：顯示建立的資料表數量
   - 🔴 失敗：顯示詳細的錯誤訊息

## 📝 支援的 SQL Server 資料型別

常用資料型別：
- INT, BIGINT, SMALLINT, TINYINT
- DECIMAL(p,s), NUMERIC(p,s)
- FLOAT, REAL
- NVARCHAR(n), VARCHAR(n)
- NCHAR(n), CHAR(n)
- NTEXT, TEXT
- DATETIME, DATETIME2, DATE, TIME
- BIT
- UNIQUEIDENTIFIER
- VARBINARY(n), BINARY(n)

## ⚠️ 注意事項

1. **外鍵約束**：被參考的資料表必須先存在，建議按照依賴順序排列工作表

2. **資料型別一致**：外鍵欄位的資料型別必須與被參考欄位完全一致

3. **命名規則**：資料表和欄位名稱會自動移除空格和特殊字元

4. **主鍵定義**：可以定義複合主鍵（多個欄位標記為 Y）

5. **連線安全**：建議在安全的網路環境下使用，避免在公開網路輸入敏感資訊

## 🔧 技術特點

- 使用 EPPlus 處理 Excel 檔案
- 使用 Microsoft.Data.SqlClient 進行資料庫操作
- ASP.NET Core Minimal API
- 現代化的響應式前端介面
- 完整的錯誤處理和訊息回饋
