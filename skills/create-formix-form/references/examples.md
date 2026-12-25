# Formix Form Examples & SQL Patterns

All examples below are valid `.formix` JSON files ready to open in Formix Builder or run directly in Formix Runner.

## Example 1: Sales Report (Date Range, Optional Text Filter, Status Checkbox)

Demonstrates:
- Padded root vertical `group` for uniform outer margin (`16`) and vertical spacing (`12`).
- Horizontal `group` dividing Start Date and End Date into equal 50/50 columns.
- Omitted `connection.password` so Formix prompts securely at runtime.
- Safe PostgreSQL parameter casts handling `NULL`, empty strings, and inclusive timestamp date ranges.

```json
{
  "window": {
    "title": "Sales Report",
    "width": 500,
    "height": 420,
    "resizable": false
  },
  "connection": {
    "host": "localhost",
    "port": 5432,
    "database": "sales_db",
    "username": "report_reader"
  },
  "query": "SELECT\n    o.id AS order_id,\n    o.created_at AS order_date,\n    c.name AS customer_name,\n    o.status,\n    o.total_amount\nFROM orders o\nINNER JOIN customers c ON c.id = o.customer_id\nWHERE (@start_date::date IS NULL OR o.created_at >= @start_date::date)\n  AND (@end_date::date IS NULL OR o.created_at < (@end_date::date + INTERVAL '1 day'))\n  AND (\n      NULLIF(TRIM(COALESCE(@customer_name::text, '')), '') IS NULL\n      OR c.name ILIKE '%' || TRIM(@customer_name::text) || '%'\n  )\n  AND (@include_canceled::boolean = true OR o.status <> 'canceled')\nORDER BY o.created_at DESC;",
  "components": [
    {
      "type": "group",
      "id": "11111111-1111-4111-8111-111111111101",
      "name": "Form Container",
      "margin": {
        "left": 16,
        "top": 16,
        "right": 16,
        "bottom": 16
      },
      "orientation": "vertical",
      "spacing": 12,
      "children": [
        {
          "type": "text",
          "id": "11111111-1111-4111-8111-111111111102",
          "name": "Title",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "text": "Sales Report",
          "fontSize": 20,
          "alignment": "left",
          "fontWeight": "semiBold"
        },
        {
          "type": "text",
          "id": "11111111-1111-4111-8111-111111111103",
          "name": "Subtitle",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 4
          },
          "text": "Export orders to CSV. Leave any filter blank to include all records.",
          "fontSize": 12,
          "alignment": "left",
          "fontWeight": "normal"
        },
        {
          "type": "group",
          "id": "11111111-1111-4111-8111-111111111104",
          "name": "Date Range Row",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "orientation": "horizontal",
          "spacing": 12,
          "children": [
            {
              "type": "dateInput",
              "id": "11111111-1111-4111-8111-111111111105",
              "name": "Start Date",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "Start Date",
              "binding": "start_date"
            },
            {
              "type": "dateInput",
              "id": "11111111-1111-4111-8111-111111111106",
              "name": "End Date",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "End Date",
              "binding": "end_date"
            }
          ]
        },
        {
          "type": "textInput",
          "id": "11111111-1111-4111-8111-111111111107",
          "name": "Customer Filter",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "label": "Customer Name",
          "placeholder": "e.g., Acme Corp",
          "binding": "customer_name"
        },
        {
          "type": "checkBox",
          "id": "11111111-1111-4111-8111-111111111108",
          "name": "Include Canceled Checkbox",
          "margin": {
            "left": 0,
            "top": 4,
            "right": 0,
            "bottom": 0
          },
          "label": "Include canceled orders",
          "isChecked": false,
          "binding": "include_canceled"
        }
      ]
    }
  ]
}
```

## Example 2: Quick Customer Lookup (Compact Single-Column Form)

Demonstrates a compact utility form with a single text search filter and an initially checked boolean option.

```json
{
  "window": {
    "title": "Customer Lookup",
    "width": 420,
    "height": 290,
    "resizable": false
  },
  "connection": {
    "host": "localhost",
    "port": 5432,
    "database": "crm_db",
    "username": "postgres"
  },
  "query": "SELECT\n    id,\n    full_name,\n    email,\n    phone,\n    is_active,\n    created_at\nFROM customers\nWHERE (\n    NULLIF(TRIM(COALESCE(@search::text, '')), '') IS NULL\n    OR full_name ILIKE '%' || TRIM(@search::text) || '%'\n    OR email ILIKE '%' || TRIM(@search::text) || '%'\n)\n  AND (@only_active::boolean = false OR is_active = true)\nORDER BY full_name ASC;",
  "components": [
    {
      "type": "group",
      "id": "22222222-2222-4222-8222-222222222201",
      "name": "Main Container",
      "margin": {
        "left": 16,
        "top": 16,
        "right": 16,
        "bottom": 16
      },
      "orientation": "vertical",
      "spacing": 12,
      "children": [
        {
          "type": "text",
          "id": "22222222-2222-4222-8222-222222222202",
          "name": "Header",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "text": "Customer Lookup",
          "fontSize": 18,
          "alignment": "left",
          "fontWeight": "semiBold"
        },
        {
          "type": "textInput",
          "id": "22222222-2222-4222-8222-222222222203",
          "name": "Search Input",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "label": "Name or Email",
          "placeholder": "Type a name or email fragment...",
          "binding": "search"
        },
        {
          "type": "checkBox",
          "id": "22222222-2222-4222-8222-222222222204",
          "name": "Only Active Checkbox",
          "margin": {
            "left": 0,
            "top": 2,
            "right": 0,
            "bottom": 0
          },
          "label": "Only active customers",
          "isChecked": true,
          "binding": "only_active"
        }
      ]
    }
  ]
}
```

## Example 3: Multi-Section Inventory & Financial Audit (Resizable, Nested Groups, Numeric Cast)

Demonstrates:
- Multiple labeled sections using `"text"` headings with `margin.top`.
- Parsing optional numeric thresholds from `textInput` safely in PostgreSQL.
- `resizable: true` for a taller form with several rows.

```json
{
  "window": {
    "title": "Inventory Audit",
    "width": 540,
    "height": 520,
    "resizable": true
  },
  "connection": {
    "host": "db.internal.local",
    "port": 5432,
    "database": "erp",
    "username": "auditor"
  },
  "query": "SELECT\n    p.sku,\n    p.name AS product_name,\n    w.code AS warehouse,\n    s.quantity_on_hand,\n    p.unit_cost,\n    (s.quantity_on_hand * p.unit_cost) AS stock_value,\n    s.updated_at\nFROM stock_balances s\nINNER JOIN products p ON p.id = s.product_id\nINNER JOIN warehouses w ON w.id = s.warehouse_id\nWHERE (\n    NULLIF(TRIM(COALESCE(@sku::text, '')), '') IS NULL\n    OR p.sku ILIKE TRIM(@sku::text) || '%'\n)\n  AND (\n    NULLIF(TRIM(COALESCE(@warehouse::text, '')), '') IS NULL\n    OR UPPER(w.code) = UPPER(TRIM(@warehouse::text))\n)\n  AND (\n    NULLIF(TRIM(COALESCE(@max_qty::text, '')), '') IS NULL\n    OR s.quantity_on_hand <= NULLIF(TRIM(@max_qty::text), '')::integer\n)\n  AND (@updated_since::date IS NULL OR s.updated_at >= @updated_since::date)\n  AND (@only_zero_stock::boolean = false OR s.quantity_on_hand <= 0)\nORDER BY w.code ASC, p.sku ASC;",
  "components": [
    {
      "type": "group",
      "id": "33333333-3333-4333-8333-333333333301",
      "name": "Root Layout",
      "margin": {
        "left": 16,
        "top": 16,
        "right": 16,
        "bottom": 16
      },
      "orientation": "vertical",
      "spacing": 12,
      "children": [
        {
          "type": "text",
          "id": "33333333-3333-4333-8333-333333333302",
          "name": "Form Title",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "text": "Inventory Audit Export",
          "fontSize": 20,
          "alignment": "left",
          "fontWeight": "bold"
        },
        {
          "type": "text",
          "id": "33333333-3333-4333-8333-333333333303",
          "name": "Product Section Header",
          "margin": {
            "left": 0,
            "top": 4,
            "right": 0,
            "bottom": 0
          },
          "text": "Product & Warehouse",
          "fontSize": 14,
          "alignment": "left",
          "fontWeight": "semiBold"
        },
        {
          "type": "group",
          "id": "33333333-3333-4333-8333-333333333304",
          "name": "SKU and Warehouse Row",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "orientation": "horizontal",
          "spacing": 12,
          "children": [
            {
              "type": "textInput",
              "id": "33333333-3333-4333-8333-333333333305",
              "name": "SKU Prefix",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "SKU Prefix",
              "placeholder": "e.g., PRD-",
              "binding": "sku"
            },
            {
              "type": "textInput",
              "id": "33333333-3333-4333-8333-333333333306",
              "name": "Warehouse Code",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "Warehouse Code",
              "placeholder": "e.g., WH-SP",
              "binding": "warehouse"
            }
          ]
        },
        {
          "type": "text",
          "id": "33333333-3333-4333-8333-333333333307",
          "name": "Stock Filters Header",
          "margin": {
            "left": 0,
            "top": 8,
            "right": 0,
            "bottom": 0
          },
          "text": "Thresholds & Dates",
          "fontSize": 14,
          "alignment": "left",
          "fontWeight": "semiBold"
        },
        {
          "type": "group",
          "id": "33333333-3333-4333-8333-333333333308",
          "name": "Threshold and Date Row",
          "margin": {
            "left": 0,
            "top": 0,
            "right": 0,
            "bottom": 0
          },
          "orientation": "horizontal",
          "spacing": 12,
          "children": [
            {
              "type": "textInput",
              "id": "33333333-3333-4333-8333-333333333309",
              "name": "Max Quantity",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "Max Quantity on Hand",
              "placeholder": "e.g., 50",
              "binding": "max_qty"
            },
            {
              "type": "dateInput",
              "id": "33333333-3333-4333-8333-333333333310",
              "name": "Updated Since",
              "margin": {
                "left": 0,
                "top": 0,
                "right": 0,
                "bottom": 0
              },
              "label": "Updated Since",
              "binding": "updated_since"
            }
          ]
        },
        {
          "type": "checkBox",
          "id": "33333333-3333-4333-8333-333333333311",
          "name": "Only Out of Stock",
          "margin": {
            "left": 0,
            "top": 4,
            "right": 0,
            "bottom": 0
          },
          "label": "Only items with zero or negative stock",
          "isChecked": false,
          "binding": "only_zero_stock"
        }
      ]
    }
  ]
}
```

## Reusable PostgreSQL Parameter Patterns

### Optional Case-Insensitive Contains Search (`textInput`)
```sql
WHERE (
    NULLIF(TRIM(COALESCE(@search::text, '')), '') IS NULL
    OR name ILIKE '%' || TRIM(@search::text) || '%'
)
```

### Optional Comma-Separated List (`textInput`, e.g., `"pending, paid"`)
```sql
WHERE (
    NULLIF(TRIM(COALESCE(@statuses::text, '')), '') IS NULL
    OR status = ANY(
        ARRAY(
            SELECT TRIM(val)
            FROM UNNEST(STRING_TO_ARRAY(@statuses::text, ',')) AS val
            WHERE TRIM(val) <> ''
        )
    )
)
```

### Inclusive Date Range on `timestamp` / `timestamptz` (`dateInput`)
```sql
WHERE (@start_date::date IS NULL OR created_at >= @start_date::date)
  AND (@end_date::date IS NULL OR created_at < (@end_date::date + INTERVAL '1 day'))
```

### Optional Numeric Comparison from `textInput`
```sql
WHERE (
    NULLIF(TRIM(COALESCE(@min_amount::text, '')), '') IS NULL
    OR total_amount >= NULLIF(TRIM(@min_amount::text), '')::numeric
)
```

### Conditional Toggle (`checkBox`)
```sql
-- When checked, restrict to active rows; when unchecked, include all rows
WHERE (@only_active::boolean = false OR is_active = true)
```
