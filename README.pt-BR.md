# Formix

[English](README.md) | Português (Brasil)

**Formix** é uma aplicação desktop para criar e executar visualmente formulários de consultas SQL parametrizadas (`.formix`) e exportar os resultados para CSV.

<img src="screenshots/screenshot_1.png" alt="Captura de tela do Formix" width="768" />

## ✨ Funcionalidades

- **Construtor Visual de Formulários**: Monte formulários com textos, campos de texto, seletores de data, caixas de seleção e grupos verticais/horizontais.
- **Editor SQL**: Escreva consultas parametrizadas usando placeholders `@binding` vinculados aos campos do formulário.
- **Suporte Multi-Banco**: Conecte-se a **PostgreSQL**, **MySQL** e **SQL Server**.
- **Execução e Exportação CSV**: Execute arquivos `.formix` diretamente (via duplo clique ou `Formix.exe <arquivo.formix>`), rode a consulta e abra automaticamente o resultado exportado em CSV UTF-8.
- **Prompt Seguro**: Solicita a senha do banco em tempo de execução quando ela não está salva no arquivo `.formix`.

## 🗄️ Provedores de Banco Suportados

- **PostgreSQL** (`Npgsql`)
- **MySQL** (`MySqlConnector`)
- **SQL Server** (`Microsoft.Data.SqlClient`)

## 🛠️ Tecnologias

- [.NET 11](https://dotnet.microsoft.com/)
- [Avalonia UI 12](https://avaloniaui.net/)
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/)

## 📦 Download

Instaladores e pacotes para **Windows (x64)** e **Linux (x64)** estão disponíveis na página de [Releases do GitHub](https://github.com/joaovictorjs/Formix/releases) (incluindo builds de desenvolvimento em pré-lançamento):

- **Windows**: Baixe e execute `Formix-*-win-x64-Setup.exe`
- **Linux**: Baixe e extraia `Formix-*-linux-x64.tar.gz` e execute `./Formix`

## 🚀 Como Executar

### Pré-requisitos

- [.NET 11 SDK](https://dotnet.microsoft.com/download)

### Executar a partir do código-fonte

```bash
git clone https://github.com/joaovictorjs/Formix.git
cd Formix
dotnet run --project src/Formix.csproj
```

## 🤖 Skill para Agentes de IA

Este repositório inclui a skill [`create-formix-form`](skills/create-formix-form/SKILL.md) para agentes de IA, permitindo criar, editar e validar arquivos `.formix` seguindo o schema JSON, regras de layout e vinculação de parâmetros SQL do projeto.

## 📄 Licença

Este projeto está licenciado sob a [Licença MIT](LICENSE).
