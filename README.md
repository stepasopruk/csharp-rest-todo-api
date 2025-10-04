# 🧩 Todo REST API (C# + ASP.NET Core)

Простой REST API для управления задачами (ToDo), написанный на C# с использованием ASP.NET Core и Entity Framework Core (SQLite).

## 🚀 Возможности
- Получение списка задач (`GET /api/todos`)
- Получение задачи по ID (`GET /api/todos/{id}`)
- Создание новой задачи (`POST /api/todos`)
- Обновление задачи (`PUT /api/todos/{id}`)
- Удаление задачи (`DELETE /api/todos/{id}`)

## 🛠️ Технологии
- ASP.NET Core 8
- Entity Framework Core
- SQLite
- Swagger (OpenAPI)

## 💻 Запуск проекта

```bash
git clone https://github.com/ТВОЙ_НИК/csharp-rest-todo-api.git
cd csharp-rest-todo-api/TodoApi
dotnet run
```
После запуска открой:
👉 https://localhost:5001/swagger

## 🧠 О проекте

Создан для демонстрации базовых принципов REST API:
- CRUD операции
- Работа с базой данных
- Документация API через Swagger
