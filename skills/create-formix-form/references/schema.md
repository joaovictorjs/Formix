# Formix `.formix` Schema & Runtime Reference

This reference documents the exact serialization format, UI rendering behavior, and PostgreSQL execution semantics of Formix.

## 1. File Format & Serialization

- **File extension**: `.formix`
- **Encoding**: UTF-8 JSON (`application/json`)
- **Deserializer behavior** (`FormFileService`):
  - `PropertyNamingPolicy = CamelCase` (`PropertyNameCaseInsensitive = true` on read; always write canonical `camelCase`).
  - `JsonStringEnumConverter(CamelCase)` — all enums are `camelCase` strings.
  - Polymorphic discriminator property name is `"type"` (`[JsonPolymorphic(TypeDiscriminatorPropertyName = "type")]`).
  - `AllowOutOfOrderMetadataProperties` is **disabled** (default `false`): **`"type"` MUST be the very first key in every component JSON object**, including nested children inside `"group"`.

## 2. Root Object (`FormDefinition`)

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `window` | `WindowProps` | `{}` | Runner window title, dimensions, and resize behavior. |
| `output` | `OutputProps` | `{ "format": "csv", "htmlTemplate": "" }` | Output format (`csv` or `html`) and Scriban HTML template. |
| `connection` | `ConnectionProps` | `{}` | Database connection details. |
| `query` | `string` | `""` | SQL query executed on submit. |
| `components` | `Component[]` | `[]` | Ordered list of root UI components rendered top-to-bottom. |

## 3. `window` (`WindowProps`)

| Property | Type | Default | Constraints & Notes |
| :--- | :--- | :--- | :--- |
| `title` | `string` | `"Formix"` | Shown in the Runner window title bar, passed as `title` to HTML templates, **and** sanitized as the exported temp filename prefix (`%TEMP%/Formix/<Title>_<yyyyMMdd_HHmmss>_<8hex>.<ext>`, truncated to 64 chars). |
| `width` | `number` | `450` | Window width in Avalonia DIPs (`>= 0`). Recommended `420`–`640`. |
| `height` | `number` | `450` | Window height in Avalonia DIPs (`>= 0`). Must accommodate the scrollable body plus the bottom accent Execute Query button (`Margin="12"`). |
| `resizable` | `boolean` | `false` | Maps to both `CanResize` and `CanMaximize` on the Runner window. |

## 3.1 `output` (`OutputProps`)

| Property | Type | Default | Constraints & Notes |
| :--- | :--- | :--- | :--- |
| `format` | `string` | `"csv"` | `"csv"` or `"html"`. Determines which `IOutputStrategy` processes the `QueryResult`. |
| `htmlTemplate` | `string` | `""` | Scriban native HTML template used when `format` is `"html"`. Must be non-whitespace when `format` is `"html"` or execution returns an error (`Output_Error_EmptyHtmlTemplate`). Ignored when `format` is `"csv"`. |

## 4. `connection` (`ConnectionProps`)

Formix supports **PostgreSQL** (`"postgreSql"`, default), **MySQL** (`"mySql"`), and **SQL Server** (`"sqlServer"`) with a 5-second connection timeout (`Pooling = false`).

| Property | Type | Default | Validation & Runtime Behavior |
| :--- | :--- | :--- | :--- |
| `provider` | `string` | `"postgreSql"` | Database provider: `"postgreSql"`, `"mySql"`, or `"sqlServer"`. |
| `host` | `string` | `""` | Required when testing connection or executing query. Whitespace is trimmed. |
| `port` | `integer \| null` | `null` | Required when testing connection or executing query. Must be `1`..`65535` (defaults: PostgreSQL `5432`, MySQL `3306`, SQL Server `1433`). |
| `database` | `string` | `""` | Database name. Whitespace is trimmed. |
| `username` | `string` | `""` | Database user/role name. Whitespace is trimmed. |
| `password` | `string` _(optional)_ | omitted | Serialized only when non-null. When omitted, `null`, or `""`, the Runner dims the form and opens a modal password dialog requiring a successful connection test before the user can interact with the form. **Omit by default for security.** |

## 5. Components (`Component` hierarchy)

### 5.1 Base Properties (All Components)

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `type` | `string` | _(required)_ | **Must be the first JSON key.** One of `"text"`, `"textInput"`, `"dateInput"`, `"comboBox"`, `"checkBox"`, `"group"`. |
| `id` | `string` (UUID) | auto-generated | Unique GUID v4 (e.g., `"3f2504e0-4f89-41d3-9a0c-0305e82c3301"`). |
| `name` | `string` | `""` | Component name displayed in the Formix Builder component tree. |
| `margin` | `ComponentMargin` | `{ "left": 0, "top": 0, "right": 0, "bottom": 0 }` | Outer margin around the component in DIPs. All 4 sides (`left`, `top`, `right`, `bottom`) are non-negative numbers. |

### 5.2 `"type": "text"` (`TextComponent`)

Renders an Avalonia `TextBlock` with `TextWrapping="Wrap"`.

| Property | Type | Default | Valid Values / Constraints |
| :--- | :--- | :--- | :--- |
| `text` | `string` | `""` | Static display text. |
| `fontSize` | `number` | `14` | Must be `> 0` (values `<= 0` fall back to `14` on load). |
| `alignment` | `string` | `"left"` | `"left"`, `"center"`, `"right"`, `"justify"`. |
| `fontWeight` | `string` | `"normal"` | Recommended (shown in Builder dropdown): `"thin"`, `"extraLight"`, `"light"`, `"normal"`, `"medium"`, `"semiBold"`, `"bold"`, `"extraBold"`, `"black"`. _(The model also accepts `"semiLight"` and `"extraBlack"`, though they are not listed in the Builder ComboBox.)_ |

### 5.3 `"type": "textInput"` (`TextInputComponent`)

Renders a vertical `StackPanel` (`Spacing="6"`) containing an optional label `TextBlock` and a `TextBox`.

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `label` | `string \| null` | `null` | Text shown above the input. Hidden when `null` or `""`. |
| `placeholder` | `string` | `""` | Watermark text shown inside the empty `TextBox`. |
| `binding` | `string \| null` | `null` | SQL parameter name (without `@`, e.g., `"customer_name"`). |

- **Runtime parameter value**: `string?`
  - Untouched input → `null` → sent as `DBNull.Value` (`SQL NULL`).
  - Typed then cleared → `""` (empty string).
  - Non-empty input → exact user text (not auto-trimmed; use `TRIM(...)` in SQL if desired).

### 5.4 `"type": "dateInput"` (`DateInputComponent`)

Renders a vertical `StackPanel` (`Spacing="6"`) containing an optional label `TextBlock` and a full-width `CalendarDatePicker`.

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `label` | `string \| null` | `null` | Text shown above the date picker. Hidden when `null` or `""`. |
| `binding` | `string \| null` | `null` | SQL parameter name (without `@`, e.g., `"start_date"`). |

- **Runtime parameter value**: `DateTime?`
  - Unselected → `null` → sent as `DBNull.Value` (`SQL NULL`).
  - Selected → `DateTime` with `DateTimeKind.Unspecified` at `00:00:00`. Cast to `::date` or `::timestamp` in PostgreSQL.
- **Note**: `DateInputComponent` has no `placeholder` or `defaultDate` property.

### 5.5 `"type": "comboBox"` (`ComboBoxComponent`)

Renders a vertical `StackPanel` (`Spacing="6"`) containing an optional label `TextBlock` and a full-width `ComboBox`.

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `label` | `string \| null` | `null` | Text shown above the combobox. Hidden when `null` or `""`. |
| `placeholder` | `string` | `""` | Watermark text shown when no option is selected (`PlaceholderText`). |
| `options` | `ComboBoxOption[]` | `[]` | Selectable items (`{ "label": string, "value": string }`). `label` is displayed in the dropdown; `value` is bound to the SQL parameter. |
| `binding` | `string \| null` | `null` | SQL parameter name (without `@`, e.g., `"status"`). |

- **Runtime parameter value**: `string?`
  - Unselected → `null` → sent as `DBNull.Value` (`SQL NULL`).
  - Selected → the selected option's `value` string (an option with `"value": ""` sends `""`).
- **Note**: `ComboBoxComponent` has no pre-selected option property (`selectedOption` starts as `null` when the form opens). Include an explicit `"All"` option with `"value": ""` (and treat both `NULL` and `""` as unfiltered in SQL) when users should be able to clear the selection.

### 5.6 `"type": "checkBox"` (`CheckBoxComponent`)

Renders an Avalonia `CheckBox` with inline text.

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `label` | `string \| null` | `null` | Label text displayed next to the checkbox. |
| `isChecked` | `boolean` | `false` | Initial checked state when the form opens. |
| `binding` | `string \| null` | `null` | SQL parameter name (without `@`, e.g., `"only_active"`). |

- **Runtime parameter value**: `bool` (never `NULL`; maps directly to PostgreSQL `boolean`).

### 5.7 `"type": "group"` (`GroupComponent`)

Renders an `ItemsControl` backed by Formix's custom `GroupPanel`.

| Property | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `orientation` | `string` | `"vertical"` | `"vertical"` or `"horizontal"`. |
| `spacing` | `number` | `0` | Gap in DIPs between adjacent children (`>= 0`). |
| `children` | `Component[]` | `[]` | Nested child components (including nested groups). |

- **Vertical layout**: Children stretch to the container's full width and stack top-to-bottom separated by `spacing`.
- **Horizontal layout**: `GroupPanel` splits available width **equally** across all visible children:
  `childWidth = max(0, (availableWidth - spacing * (visibleCount - 1)) / visibleCount)`.
  All children in a horizontal row receive the same height (the tallest child's desired height).

## 6. Query Execution & Output Semantics

1. When the user clicks **Execute Query**, Formix recursively traverses `components` (depth-first, including `group.children`).
2. For each `InputComponent` with a non-whitespace `binding`, Formix strips any leading `@` and whitespace (`binding.Trim().TrimStart('@')`), prefixes `@`, and binds `dbParameter.Value = value ?? DBNull.Value`.
3. Formix executes the SQL command via `ExecuteReaderAsync` and materializes a `QueryResult(IReadOnlyList<string> Columns, IReadOnlyList<IReadOnlyList<object?>> Rows)` (`DBNull` becomes `null`; 0 columns returns empty lists).
4. Formix dispatches the `QueryResult` to the output strategy selected by `output.format`:

### 6.1 CSV Output (`"format": "csv"`)

- Writes all columns and rows to RFC-4180 CSV using `CultureInfo.InvariantCulture` (comma delimiter, `null` rendered as an empty field).
- Saves to `%TEMP%/Formix/<SanitizedWindowTitle>_<yyyyMMdd_HHmmss>_<8hex>.csv` encoded as **UTF-8 with BOM** (for Excel compatibility) and opens it via OS shell execution (`UseShellExecute = true`).
- If the query returns 0 columns, an empty CSV is written; Formix forms should execute `SELECT` queries (or CTEs terminating in `SELECT`).

### 6.2 HTML Output (`"format": "html"`)

- Validates that `output.htmlTemplate` is not null/whitespace (otherwise returns `Output_Error_EmptyHtmlTemplate`).
- Parses `output.htmlTemplate` using **Scriban native syntax** (`Template.Parse`, not Liquid). Any syntax errors are returned directly to the user in an error dialog.
- Serializes `QueryResult` to JSON (`report_data`) using `System.Text.Json`:
  - `PropertyNamingPolicy = JsonNamingPolicy.CamelCase` → `{ "columns": ["..."], "rows": [[...]] }`
  - `JavaScriptEncoder.Default` → escapes `<`, `>`, `&` as `\u003C`, `\u003E`, `\u0026`, preventing `</script>` breakout when embedded inside `<script type="application/json" charset="utf-8" id="report-data">{{ report_data }}</script>`.
  - `NumberHandling = JsonNumberHandling.AllowNamedFloatingPointLiterals` → supports `NaN`/`Infinity` values without throwing.
- Renders the template asynchronously with a `ScriptObject` exposing:

| Scriban Variable | .NET Type | Description |
| :--- | :--- | :--- |
| `report_data` | `string` | HTML-safe `camelCase` JSON string `{ "columns": [...], "rows": [[...]] }`. |
| `columns` | `IReadOnlyList<string>` | Ordered column names returned by the query. |
| `rows` | `IReadOnlyList<IReadOnlyList<object?>>` | Ordered row matrix (`null` for SQL `NULL`). |
| `title` | `string` | `window.title` (or `""` if null). |
| `generated_at` | `DateTime` | Local timestamp (`DateTime.Now`) when the report was rendered (compatible with Scriban `date.*` functions such as `date.to_string`). |

- Saves the rendered HTML to `%TEMP%/Formix/<SanitizedWindowTitle>_<yyyyMMdd_HHmmss>_<8hex>.html` encoded as **UTF-8 without BOM** and opens it in the system's default browser via OS shell execution (`UseShellExecute = true`).
