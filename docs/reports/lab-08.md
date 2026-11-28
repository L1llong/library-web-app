# Отчёт по ЛР8: REST API заявок

**Студент:** Чу Хоанг Лонг, группа ТРИС-1-23
**Проект:** АИС "БиблиоКонтроль" (МБУК "ЦБС" г. Казани)

---

## 1. Цель работы

Реализовать REST API для главного объекта (заявки на выдачу книги): создание, чтение списка, чтение одной записи, назначение исполнителя, смена статуса. Обеспечить предсказуемые коды ответов (200, 201, 400, 404, 409, 500) и безопасное логирование.

---

## 2. Дерево файлов backend

backend/
├── Controllers/
│   └── RequestsController.cs        # 5 эндпоинтов + маппинг исключений
├── Dtos/
│   ├── CreateRequestRequest.cs      # Входной DTO создания (без status)
│   ├── RequestResponse.cs           # Выходной DTO
│   ├── AssigneeRequest.cs           # DTO назначения
│   └── StatusRequest.cs             # DTO смены статуса
├── Models/
│   └── Request.cs                   # Сущность (в памяти)
├── Services/
│   ├── IRequestService.cs           # Интерфейс
│   └── RequestService.cs            # Бизнес-логика + исключения
├── Properties/
│   └── launchSettings.json          # Порт 5000
├── appsettings.json
├── backend.csproj
└── Program.cs                       # DI, Swagger

---

## 3. Маршруты и коды ответов

| Метод | Путь                          | Успех    | Отказы               |
| ----- | ----------------------------- | -------- | -------------------- |
| POST  | `/api/requests`               | 201      | 400 (валидация), 500 |
| GET   | `/api/requests`               | 200 `[]` | 500                  |
| GET   | `/api/requests/{id}`          | 200      | 404, 500             |
| PATCH | `/api/requests/{id}/assignee` | 200      | 404, 500             |
| PATCH | `/api/requests/{id}/status`   | 200      | 400, 404, 409, 500   |

**Пустой список возвращает 200 и `[]`, не 404** (требование методички).

---

## 4. Проверка сценариев (ТК3)

| №   | Сценарий                     | Ожидаемый код | Факт                                                               |
| --- | ---------------------------- | ------------- | ------------------------------------------------------------------ |
| 1   | Успешное создание            | 201           | `id=3`, `number=REQ-2026-003`, `status=New`, `assigneeUserId=null` |
| 2   | Короткий title "abc"         | 400           | "minimum length of 5"                                              |
| 3   | GET /999999                  | 404           | "Заявка с id=999999 не найдена"                                    |
| 4   | PATCH status без исполнителя | 409           | "Нарушение правила процесса                                        |
| 5   | Учебный сбой                 | 500           | Безопасное сообщение без stack trace                               |

## 5. Безопасный 500 и лог

**Что видит клиент** (сценарий 5):
```
{
  "type": "https://tools.ietf.org/html/rfc9110#section-15.6.1",
  "title": "Не удалось создать заявку",
  "status": 500,
  "traceId": "..."
}
```
- нет stack trace
- нет путей к файлам
- нет тела запроса
- нет секретов
  
Что видит разработчик в логе (терминал dotnet run):
```
fail: backend.Controllers.RequestsController[0]
      CreateRequest failed; title=Война и мир; error=InvalidOperationException
```

## 6. Коллекция запросов
Файл ```/docs/api-collection/requests.postman_collection.json``` содержит 6 запросов,
покрывающих все коды ответов (201, 400, 404, 409, 200).

Импорт: Postman → Import → выбрать файл → базовый URL http://localhost:5000.