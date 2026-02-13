# Avtobus1 — сервис сокращения URL
## Что делает программа

- **Создание короткой ссылки** — пользователь передаёт длинный URL, сервис возвращает короткий (непредсказуемый код).
- **Редирект** — переход по короткой ссылке перенаправляет на исходный URL и увеличивает счётчик переходов.
- **Список ссылок** — отображение всех записей: длинный URL, короткий URL, дата создания, количество переходов.
- **Редактирование** — изменение длинного URL у существующей записи.
- **Удаление** — удаление записи.
- **Кэширование** — при первом запросе по shortCode данные берутся из БД и сохраняются в Redis; при повторных — ответ берётся из кэша, счётчик переходов обновляется в БД.

---

## Технологии

| Слой | Технологии |
|------|-------------|
| **Backend** | .NET 9, ASP.NET Core Minimal API, C# |
| **Frontend** | HTML, CSS, JavaScript (статическая раздача) |
| **БД** | MariaDB 11, Entity Framework Core 9, Pomelo MySQL |
| **Кэш** | Redis 7, IDistributedCache (StackExchange.Redis) |
| **Контейнеры** | Docker, Docker Compose (опционально: backend, frontend, MariaDB, Redis) |

Архитектура бэкенда: Domain, Application (сервисы, Result, DTO), Infrastructure (EF Core, репозитории, Redis-кэш), Web (Minimal API). Используются паттерны Repository и Result (без исключений для бизнес-ошибок).

---

## Запуск

### Вариант 1: Локально (БД и Redis в Docker)

1. Поднять MariaDB и Redis:
   ```bash
   docker compose up -d
   ```
2. Запустить приложение:
   ```bash
   cd server
   dotnet run --project src/Avtobus1.Web
   ```
3. В браузере открыть адрес из консоли (например, `http://localhost:5103`). Статика и API обслуживаются одним приложением.

Строки подключения задаются в `server/src/Avtobus1.Web/appsettings.json`: `ConnectionStrings:Database` и `ConnectionStrings:Cache` (localhost:3306 и localhost:6379).

### Вариант 2: Всё в Docker (backend + frontend + MariaDB + Redis)

1. Собрать и запустить все сервисы:
   ```bash
   docker compose up -d --build
   ```
2. Открыть в браузере: **http://localhost:8080 (порт 80 отдаёт frontend; он проксирует `/api/` и `/r/` на backend).

В этом режиме backend подключается к `mariadb` и `redis` по именам сервисов (переменные окружения в `docker-compose.yml`).

---

## Swagger

Swagger UI включается только в среде **Development**.

- При локальном запуске (`dotnet run`) среда по умолчанию — Development. После старта приложения перейти по адресу:
  - **http://localhost:5103/swagger**.
- При запуске через Docker backend работает в Production, Swagger отключён. Чтобы тестировать API через Swagger при Docker-запуске, можно временно в `docker-compose.yml` задать `ASPNETCORE_ENVIRONMENT: Development` для сервиса `backend` и при необходимости пробросить порт 8080 backend’а на хост, затем открыть `http://localhost:8080/swagger`.

---

## API (эндпоинты)

Базовый путь при локальном запуске: `http://localhost:5103`. При работе через Docker за frontend: `http://localhost` (запросы к API идут через тот же хост, nginx проксирует на backend).

| Метод | Путь | Описание |
|-------|------|----------|
| **POST** | `/api/shorten` | Создать короткую ссылку. Тело: `{ "url": "https://example.com" }`. Ответ 201: longUrl, shortUrl, shortCode, createdAt. Ошибки валидации — 400 с `{ "error": "..." }`. |
| **GET** | `/api/links` | Список всех ссылок. Ответ 200: массив объектов с полями id, longUrl, shortUrl, shortCode, createdAt, clickCount. |
| **PUT** | `/api/links/{id}` | Изменить длинный URL. Тело: `{ "url": "https://new-url.com" }`. Успех — 204. Ошибки — 400 с `{ "error": "..." }`. |
| **DELETE** | `/api/links/{id}` | Удалить ссылку. Успех — 204. Если запись не найдена — 404 с `{ "error": "..." }`. |
| **GET** | `/r/{shortCode}` | Редирект по короткому коду: 302 на длинный URL, счётчик переходов увеличивается. Если shortCode не найден — 404. |

Примеры:

- Создать ссылку: `POST /api/shorten` с телом `{"url":"https://example.com"}`.
- Перейти по короткой ссылке: в браузере открыть `http://localhost:5103/r/Abc12XyZ` (или `http://localhost/r/Abc12XyZ` при Docker).
