---
object: course/chapter-01/practice-01.md
verdict: после исправлений
rubric: material-practice@1
object_sha: sha256:2c499230b777dd250485060964ff397bddd84ab5ef194779738ef9be64c1c52d
reviewed_at: 2026-12-10
reviewer: methodist-agent
model: subq-savant-1.4-free
rework: 0
return_to: 1-p1
scores:
  outcomes: 5
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 5
  environment: 3
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 5 | 4 | Практика тренирует именно ПК 1.2 (разработка модуля по заданию: разбор данных, преобразования, тесты) и ОК 2 (работа с документацией Microsoft Learn); пререквизит 1-l1 назван и покрыт лекцией-опорой |
| walkthrough | 5 | 5 | `docs/student-run-1-p1.md`: verdict `да`, object_sha совпадает с текущим, все 8 шагов пройдены без блокеров примерно за 15 минут из 2 часов |
| variants | 5 | 4 | 15 вариантов одного контракта (данные заказа + ожидаемое «Итого»); все 15 сумм пересчитаны вручную по формуле `Total()` — совпали; любой вариант заменяем |
| reference | 5 | 5 | `solutions/practice-01/src/Checkout/OrderLine.cs` и `Program.cs` дословно совпадают с текстом практики; 7 тестов проверяют приёмку (разбор, скидку, округление); `dotnet test` в отчёте студента — код 0, 7 из 7 |
| criteria | 5 | 4 | 8 измеримых критериев, сумма 100; контрольные вопросы и требования к репозиторию на месте |
| environment | 3 | 4 | Пути нейтральные, секретов нет, но версия .NET SDK нигде не названа; дерево и проверка шага 1 требуют `Checkout.slnx`, который создаётся не на всех версиях SDK |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| major | `course/chapter-01/practice-01.md:39`, `:100`, `:630` | Материал не называет требуемую версию .NET SDK, хотя все команды и ожидаемый `Checkout.slnx` зависят от неё. На .NET 8 `dotnet new sln` создаёт `Checkout.sln`, и проверка шага 1 не сходится | Указать требуемую версию SDK в начале практики и в требованиях к окружению (например, .NET SDK 10.0) либо перейти на `Checkout.sln`, совместимый со старыми SDK | `docs/student-run-1-p1.md:75–81, 93`; поиск `SDK` и `.NET <число>` по практике не даёт совпадений |
| minor | `course/chapter-01/practice-01.md:558` | Ожидаемый вывод restore («1 of 2 projects are up-to-date for restore») не совпадает с фактическим («All projects are up-to-date for restore») | Привести ожидаемый вывод к фактическому или пометить, что строки restore зависят от версии SDK | `docs/student-run-1-p1.md:37–55` |
| minor | `course/chapter-01/practice-01.md` (ожидаемый вывод шага 6) | Компилятор печатает `warning CS8629: Nullable value type may be null` до вывода программы, в ожидаемом выводе его нет; объяснение есть только ниже, в «Если пошло не так» (`:395`) | Добавить предупреждение в ожидаемый вывод с пояснением, что это нормально для шага про nullable | `docs/student-run-1-p1.md:57–73`; `practice-01.md:395` |
| minor | `course/chapter-01/practice-01.md:481–486` | В сниппете тестов нет `using Xunit;`: `[Fact]` и `Assert` компилируются только за счёт implicit using шаблона SDK 10, на другом шаблоне будет CS0246 | Добавить `using Xunit;` в сниппет и в эталон `solutions/practice-01/tests/Checkout.Tests/OrderLineTests.cs` | `docs/student-run-1-p1.md:83–89`; эталонный файл тестов содержит только `using Checkout;` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` | 0 | `sha256:2c499230b777dd250485060964ff397bddd84ab5ef194779738ef9be64c1c52d` |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет» (16 заготовок проверены только по frontmatter) |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` | 0 | файлов 1, ошибок 0, предупреждений 0 |
| `python3 scripts/pipeline.py check` | 0 | OK: проверка пройдена, предупреждений 0 |
| `dotnet test solutions/practice-01 --nologo` | не запущен | Оболочка отклоняет команду (Permission denied). Прогон зафиксирован в `docs/student-run-1-p1.md`: `dotnet test` — код 0, 7 из 7 |

**Можно ли отдавать преподавателю:** после исправлений
