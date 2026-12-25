---
name: create-formix-form
description: Create, edit, and validate Formix (.formix) desktop form definitions that connect to PostgreSQL, bind UI inputs to parameterized SQL queries, and export results to CSV. Use when asked to create a Formix form, generate or modify a .formix file, build a PostgreSQL report form for Formix, or debug .formix JSON schema, layout, or SQL parameter bindings.
license: MIT
metadata:
  author: joaovictorjs
  version: "1.0.0"
  repository: https://github.com/joaovictorjs/Formix
---

# Create a Formix Form

Formix is a desktop application for building and running parameterized PostgreSQL query forms saved as `.formix` JSON files. When a user runs a `.formix` file, Formix renders the form window, prompts for the database password if omitted, binds input values to `@parameter` placeholders in the SQL query, executes the query against PostgreSQL, saves the result set as a UTF-8 CSV file, and opens it automatically.

## Workflow

1. **Gather requirements** (infer sensible defaults when the user leaves details open):
   - Form purpose, window title (also used as the exported CSV filename prefix), and language.
   - Filter/input fields needed (`textInput`, `dateInput`, `checkBox`) and whether any are optional.
   - PostgreSQL connection info (`host`, `port`, `database`, `username`) — use placeholders like `"localhost"`, `5432`, `"mydb"`, `"postgres"` if not provided.
   - PostgreSQL `SELECT` query (tables, columns, filters, sorting, and human-friendly column aliases for CSV export).
2. **Design the layout** using a root vertical `group` for outer padding and consistent vertical spacing, and nested `horizontal` groups for side-by-side field pairs (such as start/end dates).
3. **Write the PostgreSQL query** using `@binding_name` parameters matching each input component's `binding` property, with explicit PostgreSQL type casts for nullable inputs.
4. **Generate the `.formix` file** as clean, indented UTF-8 JSON following all critical rules below.
5. **Validate against the checklist** before finishing.

For the full property-by-property specification, read [references/schema.md](references/schema.md). For complete ready-to-use `.formix` files and SQL patterns, read [references/examples.md](references/examples.md). For machine-readable validation, see [assets/formix.schema.json](assets/formix.schema.json).

## Critical Rules

1. **`"type"` MUST be the FIRST property of every component object.**
   Formix uses `System.Text.Json` polymorphic deserialization without out-of-order metadata support. Placing `"id"` or `"name"` before `"type"` causes a `JsonException` on load. This applies to both top-level items in `components` and nested items inside `group.children`.
2. **Use only the 5 supported component types:**
   `"text"`, `"textInput"`, `"dateInput"`, `"checkBox"`, `"group"`.
   Do not invent unsupported types (such as `"comboBox"`, `"select"`, `"numberInput"`, `"button"`, or `"divider"`). Formix renders the **Execute Query** button automatically at the bottom of the window.
3. **Use `camelCase` for all JSON keys and enum strings.**
   Enum values are serialized as `camelCase` strings:
   - `orientation`: `"vertical"` | `"horizontal"`
   - `alignment`: `"left"` | `"center"` | `"right"` | `"justify"`
   - `fontWeight`: `"thin"` | `"extraLight"` | `"light"` | `"normal"` | `"medium"` | `"semiBold"` | `"bold"` | `"extraBold"` | `"black"`
4. **Omit `"password"` from `connection` by default.**
   When `"password"` is omitted (or `null`/empty), Formix displays a secure password prompt before unlocking the form and tests the connection first. Only include `"password"` if the user explicitly asks to embed one.
5. **Cast nullable SQL parameters explicitly in PostgreSQL.**
   Untouched `textInput` and `dateInput` controls send `NULL` (`DBNull.Value`). Without explicit casts, PostgreSQL can fail with `could not determine data type of parameter` when a parameter is `NULL`.
   - Optional text filter: `NULLIF(TRIM(COALESCE(@search::text, '')), '') IS NULL OR col ILIKE '%' || TRIM(@search::text) || '%'`
   - Optional date filter: `@start_date::date IS NULL OR created_at >= @start_date::date`
   - Inclusive end date on `timestamp`/`timestamptz`: `@end_date::date IS NULL OR created_at < (@end_date::date + INTERVAL '1 day')`
   - Numeric filter from `textInput`: `NULLIF(TRIM(COALESCE(@min_total::text, '')), '') IS NULL OR total >= NULLIF(TRIM(@min_total::text), '')::numeric`
   - Checkbox boolean: `(@only_active::boolean = false OR is_active = true)`
6. **Ensure unique `binding` names and unique UUID v4 `id`s.**
   Write `binding` without the leading `@` (e.g., `"start_date"`), and reference it in `query` as `@start_date`. Never reuse the same `binding` across two inputs.
7. **Always provide outer padding and spacing via a root `group`.**
   The Runner's root container has `Spacing="0"` and zero padding. Wrap the form body in a single vertical `group` with `margin: { "left": 16, "top": 16, "right": 16, "bottom": 16 }` and `spacing: 12` (or `14`).
8. **Respect `GroupPanel` horizontal sizing.**
   A `"horizontal"` group divides available width **equally** across all children. Keep horizontal rows to 2–3 fields and widen `window.width` (e.g., `480`–`640`) when placing fields side by side.

## Quick Schema Reference

### Root Object

```json
{
  "window": {
    "title": "Sales Report",
    "width": 480,
    "height": 420,
    "resizable": false
  },
  "connection": {
    "host": "localhost",
    "port": 5432,
    "database": "app_db",
    "username": "postgres"
  },
  "query": "SELECT ...",
  "components": []
}
```

### Component Summary

| `type` | Specific Properties | SQL Runtime Value (`GetValue()`) |
| :--- | :--- | :--- |
| `"text"` | `text`, `fontSize` (`>0`, default `14`), `alignment`, `fontWeight` | _(not an input)_ |
| `"textInput"` | `label` (`string\|null`), `placeholder`, `binding` | `string?` (`NULL` if untouched, `""` if cleared) |
| `"dateInput"` | `label` (`string\|null`), `binding` | `DateTime?` (`NULL` if unselected; midnight `00:00:00`) |
| `"checkBox"` | `label` (`string\|null`), `isChecked` (`bool`), `binding` | `bool` (never `NULL`; defaults to `isChecked`) |
| `"group"` | `orientation` (`"vertical"\|"horizontal"`), `spacing` (`>=0`), `children` (`Component[]`) | _(container; children are scanned recursively)_ |

All components also accept: `id` (UUID v4 string), `name` (label in the Formix Builder tree), and `margin` (`{ "left", "top", "right", "bottom" }`, non-negative numbers).

## Layout & Sizing Guidelines

- **Window dimensions**: Start around `width: 460–520` for 1–2 column forms. Estimate `height` from content (~`70px` per labeled input row, ~`36px` per checkbox, ~`30–40px` per heading/description, plus ~`110px` for outer margins and the bottom Execute Query button). Set `resizable: true` for forms with many filters.
- **Typography hierarchy**:
  - Form title: `fontSize: 18`–`20`, `fontWeight: "semiBold"` or `"bold"`
  - Subtitle / helper text: `fontSize: 12`–`13`, `fontWeight: "normal"`
  - Section heading: `fontSize: 14`, `fontWeight: "semiBold"`, small `margin.top` (`4`–`8`)
- **Labels**: Setting `"label": null` or `""` hides the label element on `textInput` and `dateInput` cleanly without leaving extra blank space.
- **File naming**: Save files with the `.formix` extension (e.g., `sales-report.formix`). Users can open them in Formix Builder via **File → Open**, or run them directly via `Formix.exe sales-report.formix` (or double-clicking on Windows).

## Validation Checklist

Before returning a `.formix` file, verify:
- [ ] Valid UTF-8 JSON with `.formix` extension (no comments or trailing commas).
- [ ] `"type"` is the **first key** in every component object at every nesting depth.
- [ ] Only valid component types (`text`, `textInput`, `dateInput`, `checkBox`, `group`) and documented properties are used.
- [ ] Every enum string uses exact `camelCase` spelling.
- [ ] `connection.port` is an integer between `1` and `65535` (or `null` if intentionally left blank for the user to fill in Builder), and `"password"` is omitted unless explicitly requested.
- [ ] Every `@parameter` in `query` matches a unique `binding` on an input component, and every nullable input (`textInput`, `dateInput`) is cast explicitly in SQL.
- [ ] Every component has a unique UUID v4 `id`, a clear `name`, and clean spacing via a padded root `group`.
