# Formix

English | [Português (Brasil)](README.pt-BR.md)

**Formix** is a desktop application for visually building and running parameterized SQL query forms (`.formix`) and exporting results to CSV or HTML reports.

<img src="screenshots/screenshot_1.png" alt="Formix Screenshot" width="768" />

## ✨ Features

- **Visual Form Builder**: Design forms with text, text inputs, date pickers, comboboxes, checkboxes, and vertical/horizontal groups.
- **SQL & HTML Editors**: Write parameterized SQL queries using `@binding` placeholders linked to form inputs, and customize HTML report templates using [Scriban](https://github.com/scriban/scriban).
- **Multi-Database Support**: Connect to **PostgreSQL**, **MySQL**, and **SQL Server**.
- **Form Runner & Output Formats**: Run `.formix` files directly (via double-click or `Formix.exe <file.formix>`), execute queries, and automatically open the exported **UTF-8 CSV** or **HTML** report.
- **Secure Prompt**: Prompts for the database password at runtime when omitted from the `.formix` file.

## 🗄️ Supported Database Providers

- **PostgreSQL** (`Npgsql`)
- **MySQL** (`MySqlConnector`)
- **SQL Server** (`Microsoft.Data.SqlClient`)

## 🛠️ Tech Stack

- [.NET 11](https://dotnet.microsoft.com/)
- [Avalonia UI 12](https://avaloniaui.net/)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)
- [Scriban](https://github.com/scriban/scriban)

## 📦 Download

Installers and packages for **Windows (x64)** and **Linux (x64)** are available on the [GitHub Releases](https://github.com/joaovictorjs/Formix/releases) page (including pre-release development builds):

- **Windows**: Download and run `Formix-*-win-x64-Setup.exe`
- **Linux**: Download and extract `Formix-*-linux-x64.tar.gz`, then run `./Formix`

## 🚀 Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

### Run from source

```bash
git clone https://github.com/joaovictorjs/Formix.git
cd Formix
dotnet run --project src/Formix.csproj
```

## 🤖 Agent Skill

This repository includes the [`create-formix-form`](skills/create-formix-form/SKILL.md) skill for AI coding agents, enabling them to create, edit, and validate `.formix` form definitions following the project's JSON schema, layout rules, SQL parameter bindings, and Scriban HTML report templates.

## 📄 License

This project is licensed under the [MIT License](LICENSE).
