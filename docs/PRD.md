## Email Validation Library（V1）
### 目標
提供一個可在後端引用的 Email 格式檢查方法。
### 介面
`public static bool ValidateEmail(string input);`
### 判斷規則
- `input` 先 `trim()`。
- 不可為空。
- 必須且只有一個 `@`。
- `@` 前後皆需至少一個字元。
- domain 必須包含 `.`。
- 含空白或控制字元視為無效。
- 大小寫不影響判斷。
### 回傳
- `true`：符合以上規則
- `false`：其餘情況