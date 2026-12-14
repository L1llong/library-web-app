 Отчёт по ЛР7: Каркас ASP.NET Core Web API

**Студент:** Чу Хоанг Лонг, группа ТРИС-1-23
**Проект:** АИС "БиблиоКонтроль" (МБУК "ЦБС" г. Казани)

---

## 1. Цель работы

Создать каркас backend на ASP.NET Core Web API с Swagger, служебными эндпоинтами `/health` и `/info`, правильной структурой папок (Controllers, Services, Models, Data) и регистрацией сервиса через Dependency Injection.

---

## 2. Дерево файлов backend

backend/
├── Controllers/
│   └── RequestsController.cs    # Контроллер для заявок (заготовка GET)
├── Services/
│   ├── IRequestService.cs       # Интерфейс сервиса
│   └── RequestService.cs        # Реализация сервиса
├── Models/
│   └── .gitkeep                 # Папка для моделей (ЛР8)
├── Data/
│   └── .gitkeep                 # Папка для доступа к данным (ЛР8)
├── Properties/
│   └── launchSettings.json      # Порт 5000
├── appsettings.json
├── appsettings.Development.json
├── backend.csproj
└── Program.cs                   # Точка входа, DI, Swagger

---

## 3. Настройка окружения

- Порт: `http://localhost:5000` (зафиксирован в `launchSettings.json`)
- Swagger: `http://localhost:5000/swagger`
- Среда: Development

---

## 4. Служебные эндпоинты

| Эндпоинт  | Метод | Ответ                                     | Назначение                               |
| --------- | ----- | ----------------------------------------- | ---------------------------------------- |
| `/health` | GET   | `"ok"`                                    | Проверка доступности процесса (liveness) |
| `/info`   | GET   | JSON с именем приложения, средой, версией | Информация о запущенном сервисе          |

**Важно:** `/health` не принимает данные заявки и не доказывает работу POST. Создание записей относится к ЛР8.

---

## 5. Бизнес-эндпоинты (заготовка)
| Эндпоинт        | Метод | Статус                             |
| --------------- | ----- | ---------------------------------- |
| `/api/requests` | GET   | Заглушка (полная реализация в ЛР8) |

## 6. Dependency Injection

Сервис зарегистрирован в `Program.cs`:
```
builder.Services.AddSingleton<IRequestService, RequestService>();
```
Контроллер получает сервис через конструктор:
```
public RequestsController(IRequestService requestService)
{
    _requestService = requestService;
}
```
Это позволяет контроллеру не создавать реализацию через new, что упрощает тестирование и замену реализации в будущем.

## Чеклист: `/health` ≠ создание

| Утверждение                                                  | да/нет |
| ------------------------------------------------------------ | ------ |
| `/health` возвращает `200` без тела записи (текст `ok`)      | да     |
| `/health` не принимает `title`, `bookId`, `description`      | да     |
| Успешный `/health` не доказывает работу `POST /api/requests` | да     |
| Создание записи относится к ЛР8                              | да     |
| README прямо объясняет это различие                          | да     |
| Swagger и `/health` проверены отдельно                       | да     |