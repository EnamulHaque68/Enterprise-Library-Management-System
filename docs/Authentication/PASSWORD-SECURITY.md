# Password Security & Policy Enforcement

## 1. Cryptographic Hashing Standard

All password storage adheres to the **PBKDF2 with HMAC-SHA256** standard implemented via ASP.NET Core Identity `PasswordHasher<T>`:

- **Key Derivation Function**: PBKDF2 (Password-Based Key Derivation Function 2)
- **Hash Algorithm**: HMAC-SHA256
- **Iteration Count**: 100,000 iterations (OWASP recommended standard)
- **Salt**: 128-bit cryptographically secure per-user unique salt
- **Subkey Length**: 256 bits

### Cryptographic Invariants
1. **Zero Plaintext Persistence**: Passwords are never written to database tables, logs, caches, or message queues.
2. **One-Way Irreversibility**: Passwords cannot be decrypted or reversed by administrators, developers, or compromised database dumps.
3. **Log Sanitization**: Serilog destructuring policies strip any field matching `password`, `token`, `secret`, or `hash`.

---

## 2. Enterprise Password Policy

Configured via `Security:PasswordPolicy`:

```json
{
  "Security": {
    "PasswordPolicy": {
      "RequiredLength": 8,
      "RequireDigit": true,
      "RequireLowercase": true,
      "RequireUppercase": true,
      "RequireNonAlphanumeric": true
    }
  }
}
```

### Validation Rules
- **Minimum Length**: 8 characters (12 recommended for administrative tiers).
- **Complexity**: Must contain at least one uppercase letter (`A-Z`), one lowercase letter (`a-z`), one numerical digit (`0-9`), and one non-alphanumeric special character (`!@#$%^&*()_+...`).
