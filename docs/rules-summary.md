# Email 驗證規則摘要

| 規則編號 | 描述 | 對應測試案例 |
|----------|------|---------------|
| FR-001 | 提供可重複使用的單筆 Email 驗證服務 | EmailValidationServiceTests.Valid_email_returns_true |
| FR-002 | 驗證前先 trim，空字串視為無效 | EmailValidationServiceTests.Trimmed_empty_is_invalid |
| FR-003 | Email 僅允許且必須一個 @ | EmailValidationServiceTests.Multiple_at_are_invalid |
| FR-004 | local 與 domain 都須至少一個字元 | EmailValidationServiceTests.Empty_local_or_domain_invalid |
| FR-005 | domain 需含 . 且不可在開頭或結尾 | EmailValidationServiceTests.Domain_requires_dot |
| FR-006 | 含空白或控制字元的 Email 一律無效 | EmailValidationServiceTests.White_space_invalid |
| FR-007 | 驗證忽略大小寫差異 | EmailValidationServiceTests.Case_insensitive |
| FR-008 | 服務僅輸出布林結果 | EmailValidationServiceTests.Boolean_only_output |
| FR-009 | 提供規則文件與測試對照 | DocumentationConsistencyTests.Rules_match_catalog |
| FR-010 | local-part 只允許英數與 + . - _ | EmailValidationServiceTests.Symbol_whitelist |
