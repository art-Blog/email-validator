# Data Model: Email Validation Library

## Overview
- 模型保持 immutable，確保驗證流程純粹且易於測試。
- 單筆與批次流程皆以布林結果判定，不提供額外錯誤代碼，僅輸出無效 Email 清單供後續處理。

## Entities

### EmailValidationRequest
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `RawInput` | `string` | 呼叫端提供的 Email 字串（可含空白） | 不可為 null；長度 <= 320。|
| `Source` | `ValidationSource` (enum) | 來源流程（Registration、BatchImport、Audit） | 預設 Registration。|
| `TimestampUtc` | `DateTime` | 呼叫時間 | 僅供記錄。|

- **關聯**：一個 `EmailValidationRequest` 對應一個 `ValidationResult`。

### ValidationResult
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `IsValid` | `bool` | 代表此 Email 是否通過所有規則 | 由服務計算，無其他欄位。|

### BatchValidationSummary
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `Total` | `int` | 批次總筆數 | 必須 >= 0。|
| `ValidCount` | `int` | 通過筆數 | 0 <= `ValidCount` <= `Total`。|
| `InvalidEmails` | `IReadOnlyList<string>` | 未通過的 Email 字串清單 | 僅列出原始 Email，無錯誤代碼。|

## Enums
- `ValidationSource`: `Registration`, `BatchImport`, `Audit`。

## Derived/Computed Rules
- 批次流程僅輸出統計與無效清單，後續移除或記錄動作由呼叫端負責。
- 測試需驗證所有 FR-001~FR-010 規則，雖無錯誤代碼，但可透過特定案例命名來對應規則。

## Notes
- 不持久化資料；所有實體僅於單次驗證或批次處理期間存在。
- 若未來需要細節化錯誤資訊，須重新評估 KISS 原則並更新憲章檢查。
