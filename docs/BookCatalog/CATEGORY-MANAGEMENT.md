# Category Management Guide
## Enterprise Multi-Tenant Library Management System (Module M04)

---

## 1. Hierarchical Category Model: `catalog.Categories`

```csharp
public class Category : BaseTenantEntity
{
    public string Name { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public Guid? ParentCategoryId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    public Category? ParentCategory { get; set; }
    public ICollection<Category> SubCategories { get; set; } = new List<Category>();
    public ICollection<Book> Books { get; set; } = new List<Book>();
}
```

---

## 2. Circular Hierarchy Detection

Categories form a directed acyclic tree (DAG). When creating or updating a category, circular ancestry is strictly prevented:
```csharp
if (request.ParentCategoryId.HasValue)
{
    if (request.ParentCategoryId.Value == id)
        return Result.Failure<CategoryDto>(Error.Validation("Category.CircularHierarchy", "A category cannot be its own parent."));

    var currentParentId = request.ParentCategoryId;
    var visited = new HashSet<Guid> { id };

    while (currentParentId.HasValue)
    {
        if (visited.Contains(currentParentId.Value))
            return Result.Failure<CategoryDto>(Error.Validation("Category.CircularHierarchy", "Circular parent-child relationship detected."));

        visited.Add(currentParentId.Value);
        var ancestor = await _dbContext.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == currentParentId.Value && !c.IsDeleted);
        currentParentId = ancestor?.ParentCategoryId;
    }
}
```

---

## 3. Referential Constraints
- **Subcategory Guard**: Cannot delete category if it has active child categories (`SubCategories.Any(sc => !sc.IsDeleted)`).
- **Book Association Guard**: Cannot delete category if books reference it (`Books.Any(b => !b.IsDeleted)`).
- **Code Uniqueness**: Enforced per tenant via `IX_Categories_TenantId_Code`.
