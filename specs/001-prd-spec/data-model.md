# Data Model: Email Validation Library

## Overview
- 實體以純值物件呈現，避免共享狀態並利於測試。
- 所有欄位皆以不可變（init-only）方式建立，確保每次驗證流程相互獨立。

## Entities

### EmailValidationRequest
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `RawInput` | `string` | 呼叫端提供的 Email 字串（含原始空白） | 不可為 null；長度 <= 320（RFC 引導值）；建立時不變。|
| `Source` | `ValidationSource` (enum) | 來源流程（Registration、BatchImport、Audit） | 預設 Registration；用於後續記錄。|
| `TimestampUtc` | `DateTime` | 呼叫當下時間 | 僅供記錄與除錯。|

- **關聯**：一個 `EmailValidationRequest` 對應一個 `ValidationOutcome`。
- **狀態**：建立後不變；所有判斷邏輯在服務內部執行。

### ValidationOutcome
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `IsValid` | `bool` | 符合全部規則則為 `true` | 由服務運算得出。|
| `FailureReason` | `ValidationFailureCode?` | 若無效，標記對應規則（e.g., `MissingAt`, `MultipleAt`, `MissingDot`, `WhitespaceDetected`, `InvalidSymbol`, `EmptyLocal`, `EmptyDomain`） | 有效時為 null。|
| `NormalizedEmail` | `string?` | 有效案例提供 trim 且轉小寫的結果 | 僅當 `IsValid = true`。|

- **狀態轉換**：`IsValid=false` 時可搭配 `FailureReason` 形成錯誤報告；批次流程可根據失敗代碼分類輸出。

### ValidationBatchReport
| 欄位 | 型別 | 說明 | 驗證/限制 |
|------|------|------|-----------|
| `Total` | `int` | 批次總筆數 | 必須 >= 0。|
| `ValidCount` | `int` | 通過筆數 | 0 <= `ValidCount` <= `Total`。|
| `InvalidEntries` | `IReadOnlyList<ValidationOutcomeDetail>` | 詳細列出失敗案例（Email、原因、行號） | 用於 QA 與營運清單清理。|

### ValidationOutcomeDetail
| 欄位 | 型別 | 說明 |
|------|------|------|
| `OriginalEmail` | `string` | 原始輸入（trim 前） |
| `LineNumber` | `int?` | 來源檔案中的列號，單筆驗證則為 null |
| `FailureReason` | `ValidationFailureCode` | 對應規則編碼 |

## Enums
- `ValidationSource`：`Registration`, `BatchImport`, `Audit` – 協助日後追蹤統計。
- `ValidationFailureCode`：`EmptyInput`, `MissingAt`, `MultipleAt`, `EmptyLocal`, `EmptyDomain`, `MissingDot`, `DotAtEdge`, `WhitespaceDetected`, `InvalidSymbol`。

## Derived/Computed Rules
- Normalization：成功案例統一轉成 `lowerInvariant` 並回傳，方便後續儲存/比較。
- Failure aggregation：批次報告依 `FailureReason` 分組，可快速得知常見錯誤來源。

## Notes
- 不持久化資料；所有實體僅於記憶體存在一個請求生命週期內。
- 若未來需將報告寫入檔案，可在服務層外部另行處理，避免破壞 KISS/SOLID。
