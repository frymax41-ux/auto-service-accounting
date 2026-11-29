# Система учета автосервиса

Учебный проект по предметной области № 24. C#, .NET 8, ASP.NET Core Web API, System.Text.Json, HTML/CSS/JavaScript. Веб-интерфейс обращается к API через fetch.

## Запуск Windows
1. Установить [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (SDK, не Runtime).
2. Распаковать проект и запустить Start.bat. При первом запуске нужен интернет для восстановления пакета Swagger.
3. Интерфейс: http://127.0.0.1:5080/ ; Swagger: http://127.0.0.1:5080/swagger/index.html .
4. Для демонстрации ООП запустить Demo.bat. Для остановки сервера нажать Ctrl+C в его окне.

Альтернативный запуск: `dotnet run --urls http://127.0.0.1:5080` из корня проекта.

## Архитектура
- Models — модель заявки, DTO, перечисление статусов; инкапсуляция статуса, наследование модели от общих полей ввода.
- Controllers — REST API; разделение модели, представления и контроллера (MVC-подобная организация веб-приложения).
- Services — Service Layer, проверка входных данных.
- Repositories — Repository, асинхронное JSON-хранилище с сериализацией и блокировкой операций.
- wwwroot — пользовательский интерфейс.
- Data/requests.json — демонстрационные данные, сохраняются после перезапуска.
- Program.cs — Dependency Injection, singleton репозиторий и scoped сервис.

## API
| Метод | Маршрут | Назначение |
|---|---|---|
| GET | /api/requests | Список |
| GET | /api/requests/{id} | Получение по ID |
| POST | /api/requests | Создание |
| PUT | /api/requests/{id} | Изменение |
| PUT | /api/requests/{id}/status | Изменение статуса |
| DELETE | /api/requests/{id} | Удаление |

Статусы: New, InProgress, Done, Cancelled. Приоритеты: Low, Normal, High. Для изменения статуса передать JSON `{"status":"Done"}`. POST принимает title, authorName, car, plate, phone, description, mechanic, cost, priority. Ответы: 200, 201, 204, 400, 404, 500.

## Проверка
Открыть интерфейс, создать заказ, изменить его стоимость, сменить статус, перезапустить сервер, проверить сохранение, удалить тестовый заказ. Проверить GET и POST в Swagger. Запустить Demo.bat для снимка ООП. Для отчета сохранить реальные скриншоты консоли, JSON, Swagger, главной страницы, создания и итогового сценария. Скрипт Test-Api.ps1 проверяет API на отдельном временном JSON-файле, не затрагивая демонстрационные данные.

## GitHub
Создать пустой репозиторий `auto-service-accounting` на https://github.com/new. В корне проекта выполнить `git init`, `git add .`, `git commit -m "Initial version"`, `git branch -M main`, `git remote add origin https://github.com/ВАШ_ЛОГИН/auto-service-accounting.git`, `git push -u origin main`. Либо загрузить распакованные файлы через Add file → Upload files. Не загружать реальные персональные данные. Проект предназначен для локального учебного использования, без авторизации.
