# 🎯 Excel 資料表建立工具 - 完整使用指南

## 📦 專案已完成！

您現在擁有一個完整的 Web 應用程式，可以將 Excel 檔案中定義的資料表結構自動建立到 SQL Server 資料庫中。

---

## 🚀 立即開始

### 步驟 1: 產生範例 Excel 檔案

開啟 PowerShell，執行以下命令：

```powershell
cd c:\Users\user\AIWebTable\SampleGenerator
dotnet run
```

✅ 範例檔案會自動建立在您的**桌面**，檔名為 `SampleTableDefinitions.xlsx`

範例檔案包含 3 個資料表：
- **SRHeader** - 服務請求主檔（5 個欄位）
- **SRDetail** - 服務請求明細（6 個欄位，含外鍵）
- **Products** - 產品資料（7 個欄位）

### 步驟 2: 啟動 Web 應用程式

在 PowerShell 中執行：

```powershell
cd c:\Users\user\AIWebTable\WebApplication1
dotnet run
```

✅ 您會看到：
```
Now listening on: http://localhost:5155
Application started. Press Ctrl+C to shut down.
```

### 步驟 3: 開啟瀏覽器

在瀏覽器中開啟：**http://localhost:5155**

您會看到一個美觀的藍紫色漸層介面 🎨

---

## 💻 完整操作流程示範

### 第一步：上傳 Excel 檔案

1. **方法一**：拖曳桌面上的 `SampleTableDefinitions.xlsx` 到網頁中央的虛線框
2. **方法二**：點擊虛線框，選擇檔案

✅ 成功後會顯示：
- 檔案名稱
- 資料表數量
- 「開始上傳」按鈕

3. 點擊 **「開始上傳」** 按鈕

### 第二步：設定 SQL Server 連線

會彈出「SQL Server 連線資訊」視窗：

#### 本機開發環境（推薦）

**使用 LocalDB**：
```
伺服器名稱: (localdb)\MSSQLLocalDB
資料庫名稱: TestDB
☑️ 使用 Windows 驗證
```

**使用完整版 SQL Server**：
```
伺服器名稱: localhost
資料庫名稱: TestDB
☑️ 使用 Windows 驗證
```

#### SQL Server 驗證

如果使用 SQL Server 帳號密碼：
```
伺服器名稱: localhost
資料庫名稱: TestDB
☐ 使用 Windows 驗證
使用者名稱: sa
密碼: YourPassword
```

點擊 **「確認連線」** 按鈕

✅ 系統會測試連線，成功後自動進入下一步

### 第三步：選擇 Schema

會彈出「選擇資料表位置」視窗：

```
Schema 名稱: dbo
```

- 使用預設的 `dbo` 即可
- 或輸入自訂名稱，如 `Sales`、`HR` 等

點擊 **「確認建立」** 按鈕

### 第四步：查看結果

#### 🟢 成功範例
```
🟢 成功: 資料庫 Schema 建立成功！共建立 3 個 Table。
```

#### 🔴 失敗範例
```
🔴 失敗: 建立失敗，請查看錯誤日誌。

錯誤詳情：
• 無法建立 Table [SRDetail]，因為外鍵 [SRGuid] 
  參考的 Table [SRHeader] 欄位 [SRGuid] 可能不存在或型別不符。
```

---

## 🔍 驗證結果

### 使用 SQL Server Management Studio (SSMS)

1. 連線到您的 SQL Server
2. 展開 **資料庫** → **TestDB** → **資料表**
3. 您應該會看到：
   - `dbo.SRHeader`
   - `dbo.SRDetail`
   - `dbo.Products`

### 使用 SQL 查詢

```sql
-- 查看所有資料表
SELECT TABLE_SCHEMA, TABLE_NAME
FROM INFORMATION_SCHEMA.TABLES
WHERE TABLE_TYPE = 'BASE TABLE'
ORDER BY TABLE_NAME;

-- 查看 SRHeader 結構
EXEC sp_help 'dbo.SRHeader';

-- 查看外鍵
SELECT 
    OBJECT_NAME(f.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME(f.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
FROM sys.foreign_keys AS f
INNER JOIN sys.foreign_key_columns AS fc 
    ON f.object_id = fc.constraint_object_id;
```

---

## 📊 自訂您的 Excel 檔案

### Excel 格式規則

每個工作表（Sheet）= 一個資料表（Table）

#### 必要的 5 行定義

| 行號 | 用途 | 範例 |
|------|------|------|
| 1 | 欄位名稱 | `OrderId`, `CustomerName`, `OrderDate` |
| 2 | 資料型別 | `INT`, `NVARCHAR(100)`, `DATETIME` |
| 3 | 可為 NULL | `N` (不可), `Y` (可) |
| 4 | 主鍵 | `Y` (是), `N` (否) |
| 5 | 外鍵 | `Customers.CustomerId` (資料表.欄位) |

### 實際範例

**工作表名稱**: Orders

|  | A | B | C | D |
|--|---|---|---|---|
| 1 | OrderId | CustomerId | OrderDate | TotalAmount |
| 2 | INT | INT | DATETIME | DECIMAL(18,2) |
| 3 | N | N | N | N |
| 4 | Y | N | N | N |
| 5 |  | Customers.CustomerId |  |  |

### 支援的資料型別

**數值型別**：
- `INT`, `BIGINT`, `SMALLINT`, `TINYINT`
- `DECIMAL(18,2)`, `NUMERIC(10,5)`
- `FLOAT`, `REAL`

**字串型別**：
- `NVARCHAR(100)`, `VARCHAR(50)`
- `NCHAR(10)`, `CHAR(5)`
- `NVARCHAR(MAX)`, `VARCHAR(MAX)`

**日期時間**：
- `DATETIME`, `DATETIME2`, `DATE`, `TIME`

**其他**：
- `BIT` (布林值)
- `UNIQUEIDENTIFIER` (GUID)
- `VARBINARY(MAX)` (二進位)

---

## ⚠️ 常見問題解決

### 問題 1: 連線失敗

**錯誤訊息**：
```
SQL 連線失敗: A network-related or instance-specific error...
```

**解決方案**：
1. 確認 SQL Server 服務已啟動
2. 檢查伺服器名稱是否正確
3. 確認資料庫已存在（或有建立資料庫的權限）
4. 檢查防火牆設定

### 問題 2: 外鍵建立失敗

**錯誤訊息**：
```
無法建立 Table [OrderDetails]，因為外鍵 [OrderId] 
參考的 Table [Orders] 欄位型別不符。
```

**解決方案**：
1. 確認被參考的資料表已先建立
2. 檢查外鍵欄位與參考欄位的**資料型別完全一致**
   - ❌ 錯誤：`INT` 參考 `BIGINT`
   - ✅ 正確：`INT` 參考 `INT`

### 問題 3: 資料表已存在

**錯誤訊息**：
```
There is already an object named 'Orders' in the database.
```

**解決方案**：
1. 刪除現有資料表：
   ```sql
   DROP TABLE dbo.Orders;
   ```
2. 或使用不同的 Schema 名稱

### 問題 4: Excel 解析失敗

**錯誤訊息**：
```
Excel 檔案中沒有找到有效的資料表定義
```

**解決方案**：
1. 確認 Excel 檔案格式正確（至少 4 行資料）
2. 第一行必須有欄位名稱
3. 第二行必須有資料型別
4. 工作表不能是空白的

---

## 🎓 進階技巧

### 1. 複合主鍵

在第 4 行將多個欄位標記為 `Y`：

|  | A | B | C |
|--|---|---|---|
| 1 | OrderId | LineNumber | ProductId |
| 2 | INT | INT | INT |
| 3 | N | N | N |
| 4 | Y | Y | N |

結果：`PRIMARY KEY (OrderId, LineNumber)`

### 2. 多個工作表的順序

如果有外鍵依賴，請依照順序排列工作表：

1. ✅ `Customers` (被參考)
2. ✅ `Orders` (參考 Customers)
3. ✅ `OrderDetails` (參考 Orders)

### 3. 使用不同 Schema 組織

```
Schema 名稱: Sales
```
建立：`Sales.Orders`, `Sales.OrderDetails`

```
Schema 名稱: HR
```
建立：`HR.Employees`, `HR.Departments`

---

## 📚 相關文件

- **README.md** - 詳細說明與 Excel 格式規範
- **QUICKSTART.md** - 快速開始指南
- **PROJECT_SUMMARY.md** - 專案技術總結

---

## 🎉 恭喜！

您現在已經掌握了：
- ✅ 如何使用 Excel 定義資料表結構
- ✅ 如何上傳並建立資料表
- ✅ 如何處理外鍵和主鍵
- ✅ 如何解決常見問題

開始建立您自己的資料表吧！🚀

---

**需要幫助？** 查看錯誤訊息的詳細資訊，所有 SQL 錯誤都會完整顯示在介面上。
