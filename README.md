# GUV API

Описание REST API для работы с учебными планами, словарями и студентами. Все примеры приведены для версии `v1` и предполагают работу с JSON.

## Базовые требования
- Базовый путь: `/api`.
- Версионирование: эндпоинты помечены атрибутом `ApiVersion(1)` и вызываются как `/api/{controller}/{action}` или `/api/v1/{controller}/{action}` (в зависимости от настроек маршрутизации в хост-приложении).
- Формат данных: `application/json`.
- Все защищённые эндпоинты требуют заголовок `Authorization: Bearer <access_token>`.

## Аутентификация
Используется пара access/refresh токенов. Полученный access-токен передаётся в заголовке `Authorization` для вызовов защищённых методов.

### Получить access и refresh токены
`POST /api/Auth/Login`

Тело запроса:
```json
{
  "userName": "string",
  "password": "string"
}
```
Пример запроса:
```bash
curl -X POST "https://example.com/api/Auth/Login" \
     -H "Content-Type: application/json" \
     -d '{"userName":"user","password":"pass"}'
```
Ответ:
```json
{
  "userName": "string",
  "access": {
    "token": "jwt",
    "validTo": "2024-12-31T23:59:59"
  },
  "refresh": {
    "token": "string",
    "createdOnUTC": "2024-01-01T00:00:00",
    "validToOnUTC": "2024-02-01T00:00:00"
  }
}
```

### Обновить access токен по refresh
`POST /api/Auth/GetAccessToken`

Тело запроса:
```json
{
  "refreshToken": "string"
}
```
Пример запроса:
```bash
curl -X POST "https://example.com/api/Auth/GetAccessToken" \
     -H "Content-Type: application/json" \
     -d '{"refreshToken":"<refresh_token>"}'
```
Ответ:
```json
{
  "userName": "string",
  "access": {
    "token": "jwt",
    "validTo": "2024-12-31T23:59:59"
  }
}
```

## Словари (`DictionaryController`)
Все методы требуют действующий access-токен. Возвращают коллекции справочников.

- `GET /api/Dictionary/GetFormOfEducation` — формы обучения.

  ```bash
  curl "https://example.com/api/Dictionary/GetFormOfEducation" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetChair` — кафедры.

  ```bash
  curl "https://example.com/api/Dictionary/GetChair" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetFaculty` — факультеты.

  ```bash
  curl "https://example.com/api/Dictionary/GetFaculty" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetSpeciality` — направления подготовки/специальности.

  ```bash
  curl "https://example.com/api/Dictionary/GetSpeciality" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetSpecialization` — специализации/профили.

  ```bash
  curl "https://example.com/api/Dictionary/GetSpecialization" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetForeignLanguage` — иностранные языки.

  ```bash
  curl "https://example.com/api/Dictionary/GetForeignLanguage" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetGroup` — академические группы.

  ```bash
  curl "https://example.com/api/Dictionary/GetGroup" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetDiscipline` — дисциплины.

  ```bash
  curl "https://example.com/api/Dictionary/GetDiscipline" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Dictionary/GetKindOfWork` — виды работ.

  ```bash
  curl "https://example.com/api/Dictionary/GetKindOfWork" \
       -H "Authorization: Bearer <access_token>"
  ```

## Учебные планы (`PlanController`)
Все методы требуют access-токен.

- `GET /api/Plan/GetWorkingCurriculum` — рабочие учебные планы (РУП).

  ```bash
  curl "https://example.com/api/Plan/GetWorkingCurriculum" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Plan/GetCoreCurriculum` — базовые учебные планы (БУП).

  ```bash
  curl "https://example.com/api/Plan/GetCoreCurriculum" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Plan/GetDisciplineCore?coreCurriculumId={id}` — дисциплины выбранного БУП. Параметр `coreCurriculumId` (long) обязателен.

  ```bash
  curl "https://example.com/api/Plan/GetDisciplineCore?coreCurriculumId=123" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Plan/GetGroupsOfCoreCurriculum` — группы БУП.

  ```bash
  curl "https://example.com/api/Plan/GetGroupsOfCoreCurriculum" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Plan/GetCompetencesOfCoreCurriculum` — компетенции БУП.

  ```bash
  curl "https://example.com/api/Plan/GetCompetencesOfCoreCurriculum" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Plan/GetSemestersOfCoreCurriculum` — семестры БУП.

  ```bash
  curl "https://example.com/api/Plan/GetSemestersOfCoreCurriculum" \
       -H "Authorization: Bearer <access_token>"
  ```

## Студенты (`StudentController`)
Все методы требуют access-токен.

- `GET /api/Student/GetRating?studentId={id}&ratingFrom={min}&ratingTo={max}` — рейтинг студентов. Все параметры необязательны: фильтр по ID студента и диапазону значений `rating_value`.

  ```bash
  curl "https://example.com/api/Student/GetRating?studentId=1&ratingFrom=50&ratingTo=90" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetStudent?studentId={id}&studentPersonId={personId}&studentUNS={reg}&studentGroupNumber={group}` — выборка студентов с фильтрами по идентификаторам, регистрационному номеру и номеру группы.

  ```bash
  curl "https://example.com/api/Student/GetStudent?studentGroupNumber=101" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetMarks?listYear={year}` — оценки за указанный год ведомости.

  ```bash
  curl "https://example.com/api/Student/GetMarks?listYear=2024" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetOrder?orderID={id}&orderDocNumber={number}&orderStudId={studentId}&orderStudUns={uns}` — приказы, фильтры по идентификаторам и номеру приказа.

  ```bash
  curl "https://example.com/api/Student/GetOrder?orderDocNumber=42" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetKRVKR?diplomaID={id}&diplomaStudID={studentId}` — квалификационные работы (ВКР); фильтры по ID работы и студента.

  ```bash
  curl "https://example.com/api/Student/GetKRVKR?diplomaStudID=12345" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetStudentForeignLanguage` — иностранные языки студентов.

  ```bash
  curl "https://example.com/api/Student/GetStudentForeignLanguage" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetVacations` — отпуска студентов.

  ```bash
  curl "https://example.com/api/Student/GetVacations" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetBenefits` — льготы студентов.

  ```bash
  curl "https://example.com/api/Student/GetBenefits" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetDisabilityGroups` — группы инвалидности.

  ```bash
  curl "https://example.com/api/Student/GetDisabilityGroups" \
       -H "Authorization: Bearer <access_token>"
  ```

- `GET /api/Student/GetEducationDocuments` — документы об образовании.

  ```bash
  curl "https://example.com/api/Student/GetEducationDocuments" \
       -H "Authorization: Bearer <access_token>"
  ```

## Пример вызова
```bash
# Получить токены
curl -X POST "https://example.com/api/Auth/Login" \
     -H "Content-Type: application/json" \
     -d '{"userName":"user","password":"pass"}'

# Запрос справочника кафедр
curl "https://example.com/api/Dictionary/GetChair" \
     -H "Authorization: Bearer <access_token>"
```

Документ охватывает все публичные контроллеры (`Auth`, `Dictionary`, `Plan`, `Student`) и отражает набор параметров, принимаемых их методами.
