# Data Model: Email Validation Library

## Overview
- 模型保持 immutable，確保驗證流程純粹且易於測試。
- 單筆流程僅以布林結果判定，不提供額外錯誤代碼；若外部需要批次清理，需自行迭代呼叫並彙整結果。

## Entities

### EmailValidationRequest
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `RawInput` | `string` | 呼叫端提供的 Email 字串（可含空白） | 不可為 null；長度 <= 320。|
| `Source` | `ValidationSource` (enum) | 來源流程（Registration、Audit） | 預設 Registration。|
| `TimestampUtc` | `DateTime` | 呼叫時間 | 僅供記錄。|

- **關聯**：一個 `EmailValidationRequest` 對應一個 `ValidationResult`。

### ValidationResult
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `IsValid` | `bool` | 代表此 Email 是否通過所有規則 | 由服務計算，無其他欄位。|

## Enums
- `ValidationSource`: `Registration`, `Audit`。

## Derived/Computed Rules
- 所有規則結果最終匯總為布林值；若呼叫端需要紀錄無效輸入，應在外層依 `IsValid=false` 自行收集。
- 測試需驗證所有 FR-001~FR-010 規則，雖無錯誤代碼，但可透過特定案例命名來對應規則。

## Notes
- 不持久化資料；所有實體僅於單次驗證期間存在。
- 若未來需要批次或細節化錯誤資訊，須重新評估 KISS 原則並更新憲章檢查。
