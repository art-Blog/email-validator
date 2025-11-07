---

description: "Email validation task list"
---

# Tasks: Email Validation Library Specification

**Input**: Design documents from `/specs/001-prd-spec/`
**Prerequisites**: plan.md、spec.md、research.md、data-model.md、contracts/

> **語言要求**：所有任務描述、備註與檢查點必須以繁體中文 (zh-TW) 撰寫，除非為檔名或程式識別字。

**Tests**: 所有 User Story MUST 以失敗測試起手（單元 + 整合），並於實作後再次驗證。

**Organization**: 任務依 User Story 分組，確保每個故事可獨立實作與驗證。

## Format: `[ID] [P?] [Story] Description`

- **[P]**: 任務可平行進行（不同檔案且無相依）
- **[Story]**: US1、US2、US3，僅適用於對應 User Story 區段
- 需提供具體檔案路徑
- 共用邏輯必須包成服務，避免跨故事複製

## Path Conventions

- 原始碼：`src/EmailValidator/`
- 測試：`tests/Unit/`、`tests/Integration/`
- CLI 命令：`src/EmailValidator/Cli/`
- 文件／報告：`docs/` 或 `reports/`

---

## Phase 1: Setup (Shared Infrastructure)

**Purpose**: 建立解決方案骨架與測試專案。

- [ ] T001 建立資料夾與 `EmailValidator.sln`，包含 `src/EmailValidator/`、`tests/Unit/`、`tests/Integration/`
- [ ] T002 以 `dotnet new console` 初始化 `src/EmailValidator/EmailValidator.csproj` 並啟用 `nullable`、`implicit usings`
- [ ] T003 建立 `tests/Unit/EmailValidator.UnitTests.csproj` 與 `tests/Integration/EmailValidator.IntegrationTests.csproj`，加入 xUnit 參考並將兩者加入解決方案

---

## Phase 2: Foundational (Blocking Prerequisites)

**Purpose**: 建立共用模型、DI 組態與測試資料，所有故事須依賴此層。

- [ ] T004 設定 `src/EmailValidator/Program.cs` 使用 `Host.CreateApplicationBuilder` 並註冊 Logging/Configuration/DI
- [ ] T005 建立 `src/EmailValidator/Models/EmailValidationRequest.cs`、`ValidationOutcome.cs`、`ValidationFailureCode.cs`，定義欄位與不可變屬性
- [ ] T006 建立 `src/EmailValidator/Services/IEmailValidationService.cs` 介面（`ValidateSingleAsync`、`ValidateBatchAsync`）
- [ ] T007 [P] 建立 CLI 框架 `src/EmailValidator/Cli/CliModule.cs`，處理命令註冊與參數剖析
- [ ] T008 [P] 建立測試資料共用類別 `tests/Unit/TestData/EmailSamples.cs`，列出合法與不合法案例供 MemberData 使用
- [ ] T009 設定 `tests/Integration/Fixtures/ConsoleHostFixture.cs`，提供 CLI 執行環境給後續整合測試

---

## Phase 3: User Story 1 - 驗證註冊輸入 (Priority: P1) 🎯 MVP

**Goal**: 提供單筆 Email 驗證服務與 CLI 命令，阻擋註冊階段的無效輸入。
**Independent Test**: 單元測試驗證所有規則；整合測試透過 CLI `validate` 命令驗證一筆輸入的 pass/fail。

### Tests for User Story 1 (MANDATORY)

- [ ] T010 [P] [US1] 撰寫單元測試 `tests/Unit/EmailValidationServiceTests.cs` 覆蓋空字串、缺/多 `@`、空 local/domain、缺 `.`、含空白/控制字元、合法大小寫案例
- [ ] T011 [P] [US1] 建立整合測試 `tests/Integration/SingleValidationCliTests.cs`，模擬 CLI 命令 `validate --email <value>` 的輸入輸出

### Implementation for User Story 1

- [ ] T012 [US1] 實作 `src/EmailValidator/Services/EmailValidationService.cs` 單筆驗證邏輯（trim、符號白名單、規則對應 FailureReason）
- [ ] T013 [US1] 將服務註冊於 `Program.cs` 並注入 CLI 層，確保以介面呼叫
- [ ] T014 [US1] 實作 CLI 命令 `src/EmailValidator/Cli/ValidateEmailCommand.cs`，解析參數並輸出結果/錯誤碼
- [ ] T015 [US1] 建立 `docs/rules-summary.md` 的初稿（列出 FR-001~FR-010），供 QA 對照與 Story 3 後續擴充

**Checkpoint**: 單筆驗證流程可獨立 Demo，測試全數通過。

---

## Phase 4: User Story 2 - 批次名單清理 (Priority: P2)

**Goal**: 以串流方式驗證 CSV 名單，產出 BatchReport 並降低退信率。
**Independent Test**: 整合測試餵入含 10k 筆資料的檔案（可用生成檔案模擬），驗證報告統計與失敗紀錄。

### Tests for User Story 2 (MANDATORY)

- [ ] T016 [P] [US2] 在 `tests/Unit/BatchValidationServiceTests.cs` 使用 MemberData 模擬 chunk 處理與錯誤聚合
- [ ] T017 [P] [US2] 在 `tests/Integration/BatchValidationCliTests.cs` 使用暫存 CSV 檔案驗證 `batch` 命令輸出 JSON 報告

### Implementation for User Story 2

- [ ] T018 [US2] 擴充 `EmailValidationService` 或新增 `BatchValidationService` 於 `src/EmailValidator/Services/BatchValidationService.cs`，支援 chunk 迴圈與報告物件
- [ ] T019 [US2] 實作 CSV 讀取器 `src/EmailValidator/Infrastructure/CsvStreamReader.cs`，支援 1,000 筆 chunk 與記憶體保護
- [ ] T020 [US2] 實作 CLI 命令 `src/EmailValidator/Cli/ValidateBatchCommand.cs`，接受 `--input`、`--output`、`--chunk-size`
- [ ] T021 [US2] 實作報告輸出 `reports/BatchReportWriter.cs`，輸出成功/失敗統計與 `InvalidEntries`
- [ ] T022 [US2] 更新 `quickstart.md` 批次操作章節，加入 CLI 範例與報告格式

**Checkpoint**: 批次命令可處理 10k 筆資料並輸出 JSON 報告。

---

## Phase 5: User Story 3 - 品質稽核與規則對照 (Priority: P3)

**Goal**: 產出規則清單與測試對照報告，供 QA/合規審查。
**Independent Test**: Doc 測試比對規則文件與自動化測試結果，確保一一對應。

### Tests for User Story 3 (MANDATORY)

- [ ] T023 [P] [US3] 在 `tests/Unit/DocumentationConsistencyTests.cs` 比對 `docs/rules-summary.md` 與 FailureReason 列表一致性
- [ ] T024 [P] [US3] 在 `tests/Integration/RulesEndpointTests.cs` 驗證 `/validation/rules` API 或 CLI `rules` 命令輸出的內容

### Implementation for User Story 3

- [ ] T025 [US3] 擴充 `docs/rules-summary.md`，加入測試案例 ID 與描述，保持 zh-TW 敘述
- [ ] T026 [US3] 新增 CLI `src/EmailValidator/Cli/ShowRulesCommand.cs` 或 API handler，輸出規則摘要與測試 ID
- [ ] T027 [US3] 在 `contracts/email-validation.openapi.yaml` 補上 `/validation/rules` 節點範例與描述
- [ ] T028 [US3] 建立 `reports/TestCoverageReport.md`，列出自動化測試覆蓋率（連結 xUnit 測試名稱）

**Checkpoint**: QA 可直接根據文件/報告審查並驗證所有規則。

---

## Phase N: Polish & Cross-Cutting Concerns

- [ ] T029 針對 `EmailValidationService` 與 CLI 命令執行效能分析（BenchmarkDotNet 或簡易 Stopwatch），確保單筆 <100ms、批次 10k 筆 <5 秒
- [ ] T030 [P] 撰寫 `docs/operations-playbook.md`，描述如何於 Linux 主機部署與監控 console 服務
- [ ] T031 [P] 檢查 `AGENTS.md` 與 `quickstart.md`，同步最終命令與依賴資訊
- [ ] T032 執行整體 `dotnet test`、CLI 手動驗證與 `docs/rules-summary.md` 最終審核，準備發佈

---

## Dependencies & Execution Order

1. Setup (Phase 1) → 完成專案骨架與測試專案
2. Foundational (Phase 2) → 建立模型、介面、測試基礎
3. User Story 1 (P1) → MVP，可單獨交付
4. User Story 2 (P2) → 依賴 US1 服務，擴充批次能力
5. User Story 3 (P3) → 建立文件/規則對照，依賴前兩故事的輸出
6. Polish → 全面驗證與文件統整

## Parallel Opportunities

- Phase 2 的 T007/T008/T009 可平行進行（CLI 框架、測試資料、整合測試 Fixture）。
- US1 的測試 (T010/T011) 可平行，完成後才開始實作任務。
- US2 中的 CSV 讀取器 (T019) 與報告輸出 (T021) 可併行，只需在整合時同步。
- US3 的文件擴充 (T025) 與 CLI 命令 (T026) 可平行進行。

## Implementation Strategy

### MVP First (User Story 1)
1. 完成 Phase 1 + 2。
2. 先撰寫 US1 測試 → 實作服務與 CLI → 驗證。
3. 交付單筆驗證功能作為 MVP。

### Incremental Delivery
1. 在 MVP 基礎上加入 US2 批次功能，完成後即可支援名單清理。
2. 最後實作 US3 文件/稽核輸出，滿足合規需求。

### Parallel Team Strategy
- 團隊 A：專注 US1 測試與服務實作。
- 團隊 B：於 US1 完成後切入 US2 CSV/報告模組。
- 團隊 C：在 US2 進行期間準備 US3 文件與檢查工具，並驗證 OpenAPI。
