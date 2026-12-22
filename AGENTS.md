# Project Guidelines for KAF International

## Admin Panel Standards

### 1. Drag & Drop Reordering (2-Item Swap)
All admin management tables with `DisplayOrder` must implement the exact drag-and-drop two-item swap pattern:
- **UI Table:**
  - First column is a drag-handle column (`<th style="width: 48px; text-align: center;"></th>`).
  - Each `<tr>` has `data-id="@item.Id"`.
  - The cell contains `<td class="drag-handle-cell" title="Drag to reorder"><span class="drag-handle-icon"><svg ...>...</svg></span></td>`.
- **SortableJS Behavior:**
  - Initialized on `tbody` with `handle: '.drag-handle-cell'`.
  - In `onStart`, capture `initialRows`.
  - In `onEnd`, perform a direct swap between `initialRows[evt.oldIndex]` and `initialRows[evt.newIndex]`, re-append rows, update `.order-badge` text `1, 2, 3...`, and trigger `.row-swapped` visual highlight.
  - POST `orderedIds` via AJAX to `/Admin/{Controller}/Update{Entity}Orders`.
- **Service & Backend:**
  - `UpdateDisplayOrdersAsync(List<int> orderedIds)` updates `DisplayOrder = index + 1`.

### 2. Deletion Display Order Shift
When deleting any entity that has a `DisplayOrder`:
- In `DeleteAsync(int id)`:
  - Capture `deletedOrder = entity.DisplayOrder`.
  - Remove the entity.
  - Query all subsequent items: `Where(x => x.Id != id && x.DisplayOrder > deletedOrder)`.
  - Decrement their `DisplayOrder` (`item.DisplayOrder--`).
  - Save changes so the sequence remains continuous (`1, 2, 3...`) with zero gaps.

### 3. Page Banners Management
- Main/listing inner page banner images, banner titles, and banner image alt texts (e.g. About Us, Services, Projects, News, Contact) are NOT placed inside section tables.
- They are managed centrally in the **Pages** section in the admin panel.
- Individual item detail pages (e.g. Service details, Project details, News details) upload their detail page banner image & alt text directly inside the item's Create/Edit form (falling back to the main page banner in **Pages** if left empty).

### 4. No Default / Seed Data
- Never insert or seed default dummy/demo data into database tables upon application startup or migration.
- Database tables must start completely empty; all pages and admin tables must exclusively display data that is created and saved in the database by the user.

### 5. Image Upload Fields with Circular Red Cross Mark Remove Button
All image upload fields across ALL admin management sections (both Create and Edit views) MUST implement the standard circular red cross mark (`&times;`) remove button:
- **Preview Container & Position:**
  - Placed directly inside the image input group under the file input.
  - Style: `position: relative; display: inline-block; margin-top: 14px; background: rgba(10, 15, 38, 0.8); border: 1px solid rgba(255, 255, 255, 0.12); border-radius: 10px; padding: 10px; width: fit-content;`
- **Cross Mark Button:**
  ```html
  <button type="button"
          id="removeImageButton"
          onclick="removeSelectedImage()"
          title="Remove image"
          style="position: absolute; top: -10px; right: -10px; width: 28px; height: 28px; border-radius: 50%; background: #ef4444; color: white; border: 2px solid #0c102a; font-size: 16px; font-weight: bold; cursor: pointer; display: inline-flex; align-items: center; justify-content: center; box-shadow: 0 2px 6px rgba(0,0,0,0.4); line-height: 1;">
      &times;
  </button>
  ```
- **Edit View Behavior:**
  - Includes `<input type="hidden" id="removeImage" name="removeImage" value="false" />`.
  - When existing image exists, it shows preview and cross button by default.
  - Clicking cross prompts confirmation `confirm("Remove this image? The removal will take effect when you save.")`. On confirm, clears file input, sets `removeImage.value = "true"`, and hides container.
  - Controller `Edit` POST receives `bool removeImage = false`, unlinks the old file from `wwwroot/uploads/...`, and sets the image path property to `null` (or empty string).

### 6. Standard Table Action Buttons (Edit / Delete)
All admin management tables MUST use the unified `.table-actions-group` design:
- **Options Column Markup:**
  ```html
  <td class="table-actions-cell">
      <div class="table-actions-group">
          <a asp-action="Edit" asp-route-id="@item.Id" class="btn-table-action btn-table-edit" title="Edit">
              <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                  <path d="M11 4H4a2 2 0 0 0-2 2v14a2 2 0 0 0 2 2h14a2 2 0 0 0 2-2v-7"></path>
                  <path d="M18.5 2.5a2.121 2.121 0 0 1 3 3L12 15l-4 1 1-4 9.5-9.5z"></path>
              </svg>
          </a>
          <form asp-action="Delete" asp-route-id="@item.Id" method="post" style="display:inline;" onsubmit="return confirm('Are you sure you want to delete this item?');">
              @Html.AntiForgeryToken()
              <button type="submit" class="btn-table-action btn-table-delete" title="Delete">
                  <svg width="14" height="14" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
                      <polyline points="3 6 5 6 21 6"></polyline>
                      <path d="M19 6v14a2 2 0 0 1-2 2H7a2 2 0 0 1-2-2V6m3 0V4a2 2 0 0 1 2-2h4a2 2 0 0 1 2 2v2"></path>
                      <line x1="10" y1="11" x2="10" y2="17"></line>
                      <line x1="14" y1="11" x2="14" y2="17"></line>
                  </svg>
              </button>
          </form>
      </div>
  </td>
  ```

### 7. Database Migrations on Field / Schema Changes
Whenever any database table field or entity property is added, modified, or removed:
- An EF Core migration MUST be created (`Migrations/{Timestamp}_{MigrationName}.cs` and its `.Designer.cs`).
- `KafgroupDbContextModelSnapshot.cs` must be kept updated to accurately reflect the model.
- The schema change must be applied and recorded in `__EFMigrationsHistory` so that any other developer or deployment environment running migrations will get the exact matching database schema.

### 8. Hierarchical Category-Based URLs for Details Pages
For every section or module that has detail pages (e.g. Projects, and any future modules with categorized detail views):
- **Canonical Hierarchical Routing:**
  - Detail pages MUST follow their parent category slug hierarchy: `/{category-slug}/{item-slug}` (e.g., `/completed-projects/{slug}`, `/ongoing-projects/{slug}`, `/international-projects/{slug}`, `/featured-mega-projects/{slug}`).
  - Flat, decoupled routes (e.g., `/project-details/{slug}` or `/{controller}/details/{id}`) are strictly prohibited for public links.
- **301 Permanent Redirects & Mismatch Protection:**
  - Any legacy, flat, or `.html` detail routes (e.g., `/project-details/{idOrSlug}`) must issue an HTTP 301 Permanent Redirect to `/{categorySlug}/{identifier}`.
  - Accessing an item by numeric ID must 301 redirect to its custom slug `/{categorySlug}/{item.PageUrl}` when a slug exists.
  - Accessing an item under an incorrect category URL (e.g. `/ongoing-projects/{completed-item-slug}`) must automatically detect the item's true category and 301 redirect to `/{correctCategorySlug}/{item-slug}`.
- **Hierarchical Breadcrumbs:**
  - Detail page breadcrumbs must display the complete category path: `Home` ➔ `{Category Title}` ➔ `{Item Title}`.
  - The middle `{Category Title}` breadcrumb MUST be an active clickable link pointing back to `/{category-slug}`.
- **Detail Page Banner & Fallback:**
  - Detail pages use their own hero banner image and alt text uploaded directly inside the item's Create/Edit form (falling back to the parent/main category's `Pages` table record if left empty; `ViewData["PageSlug"] = categorySlug;`).
- **SEO Title & Metadata Isolation:**
  - Detail pages set `ViewData["IsDetailPage"] = true;`, preserving the item's specific title (`{Item Title} - {Category Title}`) and description in `<title>` and `<meta name="description">` tags without being overwritten by the category's static SEO record.
- **Admin Management Dynamic URL Previews:**
  - All admin Create and Edit forms must dynamically display the exact category URL prefix (e.g., `/{category-slug}/`) in real-time as the category dropdown or URL slug input changes.

### 9. Proper Center-Aligned Admin Table Listings
All admin management listing tables (`.admin-table`) MUST maintain proper column alignment so every data cell aligns cleanly under its column header:
- Every table header (`<th>`) and data cell (`<td>`) MUST be center-aligned (`text-align: center; vertical-align: middle;`) so all values (order badges, thumbnails, English text, Arabic text, numbers, status pills, and action buttons) appear centered directly beneath their column name.
- `.table-actions-cell` (`Options` column) MUST also use `text-align: center;` to match the centered `Options` header.
- Multi-language values (e.g. English and Arabic titles/labels) MUST use dedicated columns (e.g. `Title (EN)` and `Title (AR)`) where Arabic text keeps `direction: rtl;` with `text-align: center;` inside `.admin-table td` so it never drifts toward adjacent columns.
