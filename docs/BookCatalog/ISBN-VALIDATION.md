# ISBN Validation & Normalization Standard
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Overview & Supported Standards

The system implements strict validation and normalization for **ISBN-10** and **ISBN-13** via the `IIsbnValidator` service (`LMS.BuildingBlocks.Contracts.Catalog.IsbnValidator`).

### Supported Formats:
- **ISBN-10**: 10 characters (9 digits + 1 check digit `0-9` or `X`).
- **ISBN-13**: 13 digits starting with `978` or `979`.
- Hyphenated / spaced inputs (e.g. `978-0-13-468599-1` or `0-306-40615-2`) are normalized transparently.

---

## 2. Checksum Algorithms

### 2.1 ISBN-10 Modulo 11 Algorithm
$$\sum_{i=1}^{10} (11 - i) \times d_i \equiv 0 \pmod{11}$$
- If the final check value is 10, the check character is represented by upper-case `X`.
- Example: `0-8044-2957-X` $\rightarrow$ Valid.

### 2.2 ISBN-13 Modulo 10 Algorithm
$$\left(\sum_{i=1}^{12} w_i \times d_i + d_{13}\right) \equiv 0 \pmod{10} \quad \text{where } w_i = \begin{cases} 1 & i \text{ odd} \\ 3 & i \text{ even} \end{cases}$$
- The 13th digit satisfies:
$$d_{13} = \left(10 - \left(\sum_{i=1}^{12} w_i \times d_i \pmod{10}\right)\right) \pmod{10}$$

---

## 3. Optionality for Antiquarian / Special Works

- Books without an ISBN (e.g. rare manuscripts, historical volumes printed before 1970, regional pamphlets) are permitted.
- `ISBN13` and `ISBN10` fields are nullable. When null or empty, validation passes without error.
