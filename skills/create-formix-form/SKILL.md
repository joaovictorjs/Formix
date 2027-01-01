---
name: create-formix-form
description: Create, edit, and validate Formix (.formix) desktop form definitions that connect to databases, bind UI inputs to parameterized SQL queries, and export results to CSV or HTML reports (using Scriban templates). Use when asked to create a Formix form, generate or modify a .formix file, build a CSV or HTML report form for Formix, or debug .formix JSON schema, layout, SQL parameter bindings, or Scriban HTML templates.
license: MIT
metadata:
  author: joaovictorjs
  version: "1.0.0"
  repository: https://github.com/joaovictorjs/Formix
---

# Create a Formix Form

Formix is a desktop application for building and running parameterized SQL query forms saved as `.formix` JSON files. When a user runs a `.formix` file, Formix renders the form window, prompts for the database password if omitted, binds input values to `@parameter` placeholders in the SQL query, executes the query, generates the configured output (**CSV** or **HTML** rendered via Scriban), saves it to a temporary file, and opens it automatically.

## Workflow

1. **Gather requirements** (infer sensible defaults when the user leaves details open):
   - Form purpose, window title (also used as the exported filename prefix), and language.
   - Output format: `"csv"` (default) or `"html"` (with desired report visuals such as tables, KPI cards, charts, formatting, or print layout).
   - Filter/input fields needed (`textInput`, `dateInput`, `comboBox`, `checkBox`) and whether any are optional.
   - Database connection info (`provider`, `host`, `port`, `database`, `username`) — default to PostgreSQL placeholders (`"localhost"`, `5432`, `"mydb"`, `"postgres"`) if not provided.
   - SQL `SELECT` query (tables, columns, filters, sorting, and human-friendly column aliases).
2. **Design the layout** using a root vertical `group` for outer padding and consistent vertical spacing, and nested `horizontal` groups for side-by-side field pairs (such as start/end dates).
3. **Write the SQL query** using `@binding_name` parameters matching each input component's `binding` property, with explicit PostgreSQL type casts for nullable inputs when targeting PostgreSQL.
4. **Write the HTML template** (when `output.format` is `"html"`): create a self-contained HTML document using **Scriban native syntax** (`{{ ... }}`), injecting `{{ report_data }}` into `<script type="application/json" charset="utf-8" id="report-data">` and/or rendering `columns`, `rows`, `title`, and `generated_at` directly.
5. **Generate the `.formix` file** as clean, indented UTF-8 JSON following all critical rules below.
6. **Validate against the checklist** before finishing.

For the full property-by-property specification, read [references/schema.md](references/schema.md). For complete ready-to-use `.formix` files and SQL patterns, read [references/examples.md](references/examples.md). For machine-readable validation, see [assets/formix.schema.json](assets/formix.schema.json).

## Critical Rules

1. **`"type"` MUST be the FIRST property of every component object.**
   Formix uses `System.Text.Json` polymorphic deserialization without out-of-order metadata support. Placing `"id"` or `"name"` before `"type"` causes a `JsonException` on load. This applies to both top-level items in `components` and nested items inside `group.children`.
2. **Use only the 6 supported component types:**
   `"text"`, `"textInput"`, `"dateInput"`, `"comboBox"`, `"checkBox"`, `"group"`.
   Do not invent unsupported types (such as `"select"`, `"radioGroup"`, `"numberInput"`, `"button"`, or `"divider"`). Formix renders the **Execute Query** button automatically at the bottom of the window.
3. **Use `camelCase` for all JSON keys and enum strings.**
   Enum values are serialized as `camelCase` strings:
   - `output.format`: `"csv"` | `"html"`
   - `connection.provider`: `"postgreSql"` | `"mySql"` | `"sqlServer"`
   - `orientation`: `"vertical"` | `"horizontal"`
   - `alignment`: `"left"` | `"center"` | `"right"` | `"justify"`
   - `fontWeight`: `"thin"` | `"extraLight"` | `"light"` | `"normal"` | `"medium"` | `"semiBold"` | `"bold"` | `"extraBold"` | `"black"`
4. **Omit `"password"` from `connection` by default.**
   When `"password"` is omitted (or `null`/empty), Formix displays a secure password prompt before unlocking the form and tests the connection first. Only include `"password"` if the user explicitly asks to embed one.
5. **Cast nullable SQL parameters explicitly in PostgreSQL.**
   Untouched `textInput`, `dateInput`, and `comboBox` controls send `NULL` (`DBNull.Value`). Without explicit casts, PostgreSQL can fail with `could not determine data type of parameter` when a parameter is `NULL`.
   - Optional text filter: `NULLIF(TRIM(COALESCE(@search::text, '')), '') IS NULL OR col ILIKE '%' || TRIM(@search::text) || '%'`
   - Optional date filter: `@start_date::date IS NULL OR created_at >= @start_date::date`
   - Inclusive end date on `timestamp`/`timestamptz`: `@end_date::date IS NULL OR created_at < (@end_date::date + INTERVAL '1 day')`
   - Optional comboBox filter: `NULLIF(TRIM(COALESCE(@status::text, '')), '') IS NULL OR status = TRIM(@status::text)`
   - Numeric filter from `textInput`: `NULLIF(TRIM(COALESCE(@min_total::text, '')), '') IS NULL OR total >= NULLIF(TRIM(@min_total::text), '')::numeric`
   - Checkbox boolean: `(@only_active::boolean = false OR is_active = true)`
6. **Ensure unique `binding` names and unique UUID v4 `id`s.**
   Write `binding` without the leading `@` (e.g., `"start_date"`), and reference it in `query` as `@start_date`. Never reuse the same `binding` across two inputs.
7. **Always provide outer padding and spacing via a root `group`.**
   The Runner's root container has `Spacing="0"` and zero padding. Wrap the form body in a single vertical `group` with `margin: { "left": 16, "top": 16, "right": 16, "bottom": 16 }` and `spacing: 12` (or `14`).
8. **Respect `GroupPanel` horizontal sizing.**
   A `"horizontal"` group divides available width **equally** across all children. Keep horizontal rows to 2–3 fields and widen `window.width` (e.g., `480`–`640`) when placing fields side by side.
9. **Follow Scriban native syntax for HTML output reports.**
   When `output.format` is `"html"`, Formix renders `output.htmlTemplate` using **Scriban native syntax** (`Template.Parse`, **not** Liquid — use `{{ for x in list }}...{{ end }}` and `{{ if cond }}...{{ end }}`, never `{% ... %}`):
   - `output.htmlTemplate` MUST be non-empty; empty templates fail at runtime.
   - **Available context variables:**
     - `report_data` (`string`): HTML-safe `camelCase` JSON string `{ "columns": [...], "rows": [[...]] }` (escapes `<`, `>`, `&` as `\u003C`, `\u003E`, `\u0026` so it is safe inside `<script>`).
     - `columns` (`string[]`): Ordered list of query column names.
     - `rows` (`object?[][]`): Query row matrix (`null` for SQL `NULL`).
     - `title` (`string`): Form window title (`window.title`).
     - `generated_at` (`DateTime`): Local timestamp when the report was generated (compatible with Scriban `date.to_string`).
   - **Avoid stray `{{` or `}}` in CSS/JS:** Scriban parses `{{ ... }}` everywhere in the template. Never write adjacent braces like `{{` in inline CSS or JS literals; add whitespace (`{ {`) or wrap literal blocks in `{{ raw }}...{{ endraw }}`.
   - **Prefer self-contained HTML:** Keep CSS and JS inline so the generated temp `.html` file works offline in any browser. Include `@media print` rules for printable reports.
   - **Choose the right rendering approach:**
     - For **rich/interactive reports** (KPI cards, aggregations, formatting, sorting/filtering, SVG/Canvas charts), embed `<script type="application/json" charset="utf-8" id="report-data">{{ report_data }}</script>`, parse it in JS via `JSON.parse(document.getElementById('report-data').textContent)`, and populate the DOM safely with `textContent` (avoid `innerHTML` with raw DB values).
     - For **simple static/printable tables**, render directly with Scriban loops (`{{ for col in columns }}`, `{{ for row in rows }}`) and escape dynamic text with `| html.escape` (e.g., `{{ title | html.escape }}`).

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
  "output": {
    "format": "csv",
    "htmlTemplate": ""
  },
  "connection": {
    "provider": "postgreSql",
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
| `"comboBox"` | `label` (`string\|null`), `placeholder`, `options` (`{ label, value }[]`), `binding` | `string?` (`NULL` if unselected; selected option's `value` otherwise) |
| `"checkBox"` | `label` (`string\|null`), `isChecked` (`bool`), `binding` | `bool` (never `NULL`; defaults to `isChecked`) |
| `"group"` | `orientation` (`"vertical"\|"horizontal"`), `spacing` (`>=0`), `children` (`Component[]`) | _(container; children are scanned recursively)_ |

All components also accept: `id` (UUID v4 string), `name` (label in the Formix Builder tree), and `margin` (`{ "left", "top", "right", "bottom" }`, non-negative numbers).

## Layout & Sizing Guidelines

- **Window dimensions**: Start around `width: 460–520` for 1–2 column forms. Estimate `height` from content (~`70px` per labeled input row, ~`36px` per checkbox, ~`30–40px` per heading/description, plus ~`110px` for outer margins and the bottom Execute Query button). Set `resizable: true` for forms with many filters.
- **Typography hierarchy**:
  - Form title: `fontSize: 18`–`20`, `fontWeight: "semiBold"` or `"bold"`
  - Subtitle / helper text: `fontSize: 12`–`13`, `fontWeight: "normal"`
  - Section heading: `fontSize: 14`, `fontWeight: "semiBold"`, small `margin.top` (`4`–`8`)
- **Labels**: Setting `"label": null` or `""` hides the label element on `textInput`, `dateInput`, and `comboBox` cleanly without leaving extra blank space.
- **File naming**: Save files with the `.formix` extension (e.g., `sales-report.formix`). Users can open them in Formix Builder via **File → Open**, or run them directly via `Formix.exe sales-report.formix` (or double-clicking on Windows).

## Validation Checklist

Before returning a `.formix` file, verify:
- [ ] Valid UTF-8 JSON with `.formix` extension (no comments or trailing commas).
- [ ] `"type"` is the **first key** in every component object at every nesting depth.
- [ ] Only valid component types (`text`, `textInput`, `dateInput`, `comboBox`, `checkBox`, `group`) and documented properties are used.
- [ ] Every enum string uses exact `camelCase` spelling.
- [ ] `connection.port` is an integer between `1` and `65535` (or `null` if intentionally left blank for the user to fill in Builder), and `"password"` is omitted unless explicitly requested.
- [ ] Every `@parameter` in `query` matches a unique `binding` on an input component, and every nullable input (`textInput`, `dateInput`, `comboBox`) is cast explicitly in SQL.
- [ ] If `output.format` is `"html"`, `output.htmlTemplate` is a non-empty, self-contained HTML document using valid **Scriban native syntax** (no Liquid `{% %}` tags, no accidental `{{` in JS/CSS), safely escapes dynamic values (`html.escape` / `textContent`), and references only valid context variables (`report_data`, `columns`, `rows`, `title`, `generated_at`).
- [ ] Every component has a unique UUID v4 `id`, a clear `name`, and clean spacing via a padded root `group`.
