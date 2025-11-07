# Quickstart: Email Validation Library

## 1. 安裝與建置
1. 確認已安裝 .NET SDK 10.0。`dotnet --version` 若非 10.x 則升級。
2. 於專案根目錄執行 `dotnet restore`，確保 CLI、測試專案皆完成還原。

## 2. 執行測試（TDD 流程）
1. 撰寫/更新 `tests/Unit/EmailValidationServiceTests.cs` 的資料驅動案例後，執行：
   ```bash
   dotnet test tests/Unit/EmailValidator.UnitTests.csproj --filter FullyQualifiedName~EmailValidation
   ```
2. 實作完成後，執行整合測試：
   ```bash
   dotnet test tests/Integration/EmailValidator.IntegrationTests.csproj
   ```
3. CI 需確保所有測試全數通過後才允許合併。

## 3. 使用 CLI 驗證
1. 建置主專案：
   ```bash
   dotnet publish src/EmailValidator/EmailValidator.csproj -c Release
   ```
2. 單筆驗證：
   ```bash
   ./bin/Release/net10.0/publish/email-validator validate --email user@example.com
   ```
3. 批次驗證：
   ```bash
   ./email-validator batch --input ./samples/list.csv --output ./reports/result.json
   ```
   - CSV 需含 `email` 欄位，選填 `lineNumber`。

## 4. 檢視規則與報告
- `./email-validator rules`：輸出所有 FR-001~FR-010 規則、描述與測試編號。
- 批次命令會在 `--output` 指定位置生成 `BatchReport` JSON，包含通過/失敗統計與詳細錯誤。

## 5. 常見疑難排解
| 情境 | 處理方式 |
|------|----------|
| 測試失敗顯示 `InvalidSymbol` | 確認輸入僅包含英數與 `+ . - _`，其餘符號需在呼叫端先清理。|
| 批次大量輸入導致 OOM | 確認 `--chunk-size` 參數為 1000（預設），避免一次載入全部資料。|
| CLI 输出為英文 | 目前 CLI 訊息可在 `Resources/Strings.zh-TW.resx` 調整。

## 6. 後續步驟
- 依 `/contracts/email-validation.openapi.yaml` 與 `spec.md` 需求撰寫 `tasks.md`，拆解 User Story。
- 若新增其他語言規則或外部整合，請更新 `research.md` 與 `data-model.md` 並重新檢查憲章門檻。
