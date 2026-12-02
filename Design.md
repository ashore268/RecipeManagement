# Design

Complete this document for **Part B**.

## 1. Saved recipe collection

I selected `HashSet<int>` for the saved/favourite recipe feature. A `HashSet` stores unique integer recipe IDs and is backed by a hash table.

- **Add:** `Add` returns `true` when a new ID is inserted and `false` when it is already present, so duplicate prevention is built in.
- **Remove:** `Remove` deletes an ID in average O(1) time and returns `false` if the ID was not stored.
- **Membership check:** `Contains` uses the hash code to find an ID in average O(1) time.
- **Duplicate prevention:** a set cannot hold the same value twice, which matches the rule that a recipe can only be saved once.
- **Order:** the saved order is not assessed, so the unordered nature of a `HashSet` is acceptable.

## 2. Integration

The Part B features are added to the same `RecipeManager` class and operate directly on the existing `_recipes` dictionary built in Part A, so they always work against the same catalogue. The two LINQ searches and the protein report query `_recipes.Values`, filtering and ordering the stored `Recipe` objects without changing them. The saved-recipe feature validates each ID against `_recipes` before adding it to its own `HashSet<int>`, which keeps saved IDs consistent with the catalogue. Because Part B reuses the Part A fields and public methods, the original Part A behaviour and tests continue to work unchanged while the new features are integrated alongside them.


## 3. Basic complexity

| Operation | Structure | Expected complexity | Reason |
| --- | --- | --- | --- |
| Lookup recipe by ID | Dictionary | Average O(1) | Hash-based key lookup. |
| Traverse cooking plan | LinkedList | O(n) | Each planned recipe may need to be visited. |
| Complete next instruction | Queue | O(1) | The item at the front is removed. |
| LINQ title/ingredient search | Recipe collection | O(n) | Each recipe may need to be inspected. |
| Check whether a recipe is saved | HashSet<int> | Average O(1) | `Contains` uses the hash code to locate the key without scanning all items. |

