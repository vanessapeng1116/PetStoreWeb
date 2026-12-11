# 汪喵選物 PetStoreWeb

以 **ASP.NET Core (.NET 10)**、**Entity Framework Core** 與 **MySQL (`petstore_web`)** 建構的寵物用品電商 Web 應用程式，涵蓋品牌首頁、貓狗分類商品瀏覽、購物車交易與庫存補貨通知機制。

## 技術架構

- **後端框架**：ASP.NET Core MVC (.NET 10.0)
- **資料存取**：Entity Framework Core + `MySql.EntityFrameworkCore`
- **身分驗證**：ASP.NET Core Identity + Google OAuth + Email / 手機驗證流程
- **前端介面**：Razor Views + Bootstrap / CSS / JavaScript

## 主要功能

- **品牌首頁與商品分類瀏覽（`/`、`/Product`）**：提供獨立品牌首頁與貓（`Cat`）、狗（`Dog`）分類商品篩選及種子資料初始化（`DbSeeder`）。
- **會員註冊、登入與驗證（`/Account`）**：整合 ASP.NET Core Identity、Google 第三方登入與雙通道聯絡資訊驗證。
- **購物車與結帳交易（`/Cart`）**：支援購物車商品管理、移除項目、結帳交易處理與併發控制。
- **庫存監控與補貨通知（`/Inventory` 與背景服務）**：包含低庫存提醒（低於 10 件）、缺貨商品補貨訂閱、未讀通知追蹤與後台庫存監控服務。

## 本機啟動方式

1. **確認資料庫與設定**
   - 啟動本機 MySQL 服務並建立對應資料庫（`petstore_web`）。
   - 確認 `appsettings.Development.json` 或本機環境變數／User Secrets 中的連線字串與外部驗證設定。

2. **還原套件並套用 Migration**
   ```bash
   dotnet restore
   dotnet ef database update
