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
- `GET /api/Dictionary/GetChair` — кафедры.
- `GET /api/Dictionary/GetFaculty` — факультеты.
- `GET /api/Dictionary/GetSpeciality` — направления подготовки/специальности.
- `GET /api/Dictionary/GetSpecialization` — специализации/профили.
- `GET /api/Dictionary/GetForeignLanguage` — иностранные языки.
- `GET /api/Dictionary/GetGroup` — академические группы.
- `GET /api/Dictionary/GetDiscipline` — дисциплины.
- `GET /api/Dictionary/GetKindOfWork` — виды работ.

## Учебные планы (`PlanController`)
Все методы требуют access-токен.

- `GET /api/Plan/GetWorkingCurriculum` — рабочие учебные планы (РУП).
- `GET /api/Plan/GetCoreCurriculum` — базовые учебные планы (БУП).
- `GET /api/Plan/GetDisciplineCore?coreCurriculumId={id}` — дисциплины выбранного БУП. Параметр `coreCurriculumId` (long) обязателен.
- `GET /api/Plan/GetGroupsOfCoreCurriculum` — группы БУП.
- `GET /api/Plan/GetCompetencesOfCoreCurriculum` — компетенции БУП.
- `GET /api/Plan/GetSemestersOfCoreCurriculum` — семестры БУП.

## Студенты (`StudentController`)
Все методы требуют access-токен.

- `GET /api/Student/GetRating?studentId={id}&ratingFrom={min}&ratingTo={max}` — рейтинг студентов. Все параметры необязательны: фильтр по ID студента и диапазону значений `rating_value`.
- `GET /api/Student/GetStudent?studentId={id}&studentPersonId={personId}&studentUNS={reg}&studentGroupNumber={group}` — выборка студентов с фильтрами по идентификаторам, регистрационному номеру и номеру группы.
- `GET /api/Student/GetMarks?listYear={year}` — оценки за указанный год ведомости.
- `GET /api/Student/GetOrder?orderID={id}&orderDocNumber={number}&orderStudId={studentId}&orderStudUns={uns}` — приказы, фильтры по идентификаторам и номеру приказа.
- `GET /api/Student/GetKRVKR?diplomaID={id}&diplomaStudID={studentId}` — квалификационные работы (ВКР); фильтры по ID работы и студента.
- `GET /api/Student/GetStudentForeignLanguage` — иностранные языки студентов.
- `GET /api/Student/GetVacations` — отпуска студентов.
- `GET /api/Student/GetBenefits` — льготы студентов.
- `GET /api/Student/GetDisabilityGroups` — группы инвалидности.
- `GET /api/Student/GetEducationDocuments` — документы об образовании.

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
