# 🛒 Интернет-магазин на ASP.NET Core

[![.NET](https://img.shields.io/badge/.NET-10.0-blue)](https://dotnet.microsoft.com/)
[![C#](https://img.shields.io/badge/C%23-12.0-purple)](https://learn.microsoft.com/dotnet/csharp/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8.0-green)](https://asp.net/)
[![Entity Framework](https://img.shields.io/badge/Entity%20Framework-8.0-orange)](https://learn.microsoft.com/ef/)
[![License](https://img.shields.io/badge/License-MIT-yellow)](LICENSE)

---

## 📝 О проекте

**Интернет-магазин** — это веб-приложение на **ASP.NET Core**, разработанное в рамках учебного курса.

Проект демонстрирует:
- **ASP.NET Core MVC** — создание веб-интерфейса
- **Entity Framework Core** — работа с базой данных
- **ASP.NET Core Identity** — регистрация и авторизация
- **Ролевая модель** — разграничение прав (admin/user)

---

## 🎯 Функциональные возможности

| Функция | Описание |
|---------|----------|
| ✅ **Регистрация** | Создание нового пользователя |
| ✅ **Вход / Выход** | Аутентификация пользователей |
| ✅ **Роли** | Разграничение прав (admin/user) |
| ✅ **Добавление товаров** | Только для администратора |
| ✅ **Редактирование товаров** | Только для администратора |
| ✅ **Удаление товаров** | Только для администратора |
| ✅ **Просмотр товаров** | Доступно всем пользователям |
| ✅ **Хранение в БД** | Все данные сохраняются в SQL Server |

---

## 🏗️ Архитектура

Проект построен на **N-Layer архитектуре**:
┌─────────────────────────────────────────────────────────────┐
│ Интерфейс (MVC) │
│ Views / Controllers │
└─────────────────────────┬───────────────────────────────────┘
▼
┌─────────────────────────────────────────────────────────────┐
│ Бизнес-логика (Services) │
│ IServiceProduct / ServiceProduct │
└─────────────────────────┬───────────────────────────────────┘
▼
┌─────────────────────────────────────────────────────────────┐
│ Доступ к данным (Data) │
│ UserContext / ProductContext │
│ Entity Framework Core │
└─────────────────────────┬───────────────────────────────────┘
▼
┌─────────────────────────────────────────────────────────────┐
│ База данных (SQL Server) │
│ (localdb) / (Express) │
└─────────────────────────────────────────────────────────────┘

---

## 📁 Структура проекта
ShopAppClean/
├── 📁 Controllers/
│ ├── HomeController.cs # Главная страница
│ └── ProductsController.cs # Управление товарами
├── 📁 Data/
│ ├── UserContext.cs # Контекст Identity
│ └── ProductContext.cs # Контекст товаров
├── 📁 Models/
│ └── Product.cs # Модель товара
├── 📁 Services/
│ ├── IServiceProduct.cs # Интерфейс сервиса
│ └── ServiceProduct.cs # Реализация сервиса
├── 📁 Views/
│ ├── Home/
│ │ └── Index.cshtml
│ ├── Products/
│ │ ├── Index.cshtml # Список товаров
│ │ ├── Create.cshtml # Добавление товара
│ │ ├── Edit.cshtml # Редактирование
│ │ └── Delete.cshtml # Удаление
│ └── Shared/
│ ├── _Layout.cshtml # Главный макет
│ └── _LoginPartial.cshtml # Вход/выход
├── 📄 Program.cs # Настройка приложения
├── 📄 appsettings.json # Конфигурация
└── 📄 ShopAppClean.csproj # Файл проекта

---

## 🛠️ Используемые технологии

| Компонент | Технология | Версия |
|-----------|------------|--------|
| **Фреймворк** | .NET Core | 10.0 |
| **Бэкенд** | ASP.NET Core MVC | 10.0 |
| **Язык** | C# | 12.0 |
| **ORM** | Entity Framework Core | 8.0 |
| **База данных** | SQL Server (LocalDB) | - |
| **Аутентификация** | ASP.NET Core Identity | 10.0 |
| **Фронтенд** | HTML / CSS / JavaScript | - |
| **CSS-фреймворк** | Bootstrap | 5.3 |

---

## 🚀 Быстрый старт

### Требования

- [.NET 10.0 SDK](https://dotnet.microsoft.com/download)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) или VS Code
- [SQL Server LocalDB](https://docs.microsoft.com/sql/database-engine/configure-windows/sql-server-localdb)

### Скачивание проекта

```bash
git clone https://github.com/zubkovtima-creator/ShopAppClean.git
cd ShopAppClean

---

Настройка и запуск

# Восстановление зависимостей
dotnet restore

# Создание базы данных
dotnet ef migrations add InitialCreate --context UserContext
dotnet ef database update --context UserContext

dotnet ef migrations add InitialCreate --context ProductContext
dotnet ef database update --context ProductContext

# Запуск
dotnet run --urls="https://localhost:5001"

Откройте браузер: https://localhost:5001

🔑 Настройка роли admin
Зарегистрируйтесь на сайте

Откройте SQL Server Object Explorer в Visual Studio

В таблице AspNetRoles добавьте: Id=1, Name=admin, NormalizedName=ADMIN

В таблице AspNetUserRoles добавьте: UserId=(ваш Id), RoleId=1

Выйдите и войдите заново

👨‍💻 Автор
zubkovtima-creator

GitHub: https://github.com/zubkovtima-creator

Email: zubkovtima2019@gmail.com

📄 Лицензия
Этот проект распространяется под лицензией MIT.

Сделано с ❤️ на .NET Core