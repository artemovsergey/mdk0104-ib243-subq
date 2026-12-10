---
object: course/chapter-01/practice-01.md
verdict: нет
rubric: material-practice@1
object_sha: sha256:ad976dfc555e6faefa09c2b25bf03336324aa6d6e7f6e9ba675e4b3dc99e07ba
reviewed_at: 2026-12-10
reviewer: methodist-agent
model: opencode-go/subq-savant-1.4-free
rework: 1
return_to: 1-p1
scores:
  outcomes: 5
  walkthrough: 3
  variants: 5
  reference: 5
  criteria: 5
  environment: 5
---

Рубрика: material-practice@1

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 5 | 4 | Frontmatter (`practice-01.md:9–11`) совпадает с `plan.yml:100–102`: ПК 1.2, ОК 2; пререквизит 1-l1 назван (`:27`) и покрыт лекцией-опорой. Шаги тренируют разбор строки, преобразования, `checked`, nullable и тесты — это и есть «разработка модуля по заданию» и работа с документацией |
| walkthrough | 3 | 5 | `docs/student-run-1-p1.md` есть с вердиктом `да`, но его `object_sha` — `sha256:2c499230…` (`:5`), а текущая версия практики — `sha256:ad976dfc…`. Прогон сделан по тексту до правок; для проверяемой версии обязательного прогона нет |
| variants | 5 | 4 | 15 вариантов одного контракта (`:589–605`). Все 15 «Итого» пересчитаны по формуле `Total()` (`Price*Quantity*(100-Discount)/100` с `Math.Round(..., ToEven)`) — совпали с таблицей, включая получек (вариант 14: 541.215 → 541.22). Любой вариант заменяем |
| reference | 5 | 5 | `solutions/practice-01/src/Checkout/OrderLine.cs:1–42` и `Program.cs:1–29` дословно совпадают с текстом (`practice-01.md:121–162`, `:418–447`); `tests/Checkout.Tests/OrderLineTests.cs:1–65` совпадает с `:485–549`. Семь тестов проверяют приёмку (разбор, запятая, скидка, округление, точность), а не реализацию. `dotnet test` в этой оболочке не запускался; зелёность 7/7 зафиксирована в `docs/student-run-1-p1.md` для того же кода эталона |
| criteria | 5 | 4 | 8 измеримых критериев (`:609–620`), сумма 10+15+10+15+15+10+15+10 = 100; контрольные вопросы (`:622–630`) и требования к репозиторию (`:632–639`) на месте |
| environment | 5 | 4 | Требуемая версия SDK названа и объяснена: .NET SDK 10.0, `Checkout.slnx` против `Checkout.sln` на .NET 8 (`:28–29`). Пути нейтральные, секретов и чужих данных в тексте нет |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| blocker | `docs/student-run-1-p1.md:5` | Прогон `student-agent` относится к прежней версии текста: `object_sha: sha256:2c499230…`, тогда как текущий файл — `sha256:ad976dfc…`. Рубрика требует прогон именно проверяемой версии; без него `walkthrough` не может получить пороговые 5 | Прогнать `student-agent` по текущей версии практики и обновить отчёт (`object_sha`, `verdict`), не меняя саму практику | `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` → `sha256:ad976dfc555e6faefa09c2b25bf03336324aa6d6e7f6e9ba675e4b3dc99e07ba`; `docs/student-run-1-p1.md:5` → `sha256:2c499230b777dd250485060964ff397bddd84ab5ef194779738ef9be64c1c52d` |
| minor | `course/chapter-01/practice-01.md:379–386` | В ожидаемом выводе шага 6 нет предупреждения `CS8629: Nullable value type may be null`, которое компилятор печатает перед выводом программы; пояснение есть только ниже, в «Если пошло не так» (`:397–400`) | Добавить предупреждение в ожидаемый вывод или строку «предупреждение CS8629 ожидаемо, см. ниже» прямо перед блоком | `docs/student-run-1-p1.md:29`, `:57–73` |
| minor | `course/chapter-01/practice-01.md:560–568` | Строки restore показаны как «фрагмент фактического прогона», но зависят от кэша NuGet: на первом прогоне будет `1 of 2 projects are up-to-date for restore`, на повторном — `All projects are up-to-date for restore` | Пометить, что строки restore не сверяются, а критерий шага — последняя строка `Passed!` с `Failed: 0`, `Passed: 7`, `Total: 7` | `docs/student-run-1-p1.md:37–55` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` | 0 | `sha256:ad976dfc555e6faefa09c2b25bf03336324aa6d6e7f6e9ba675e4b3dc99e07ba` |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет» (16 заготовок проверены только по frontmatter) |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` | 0 | файлов 1, ошибок 0, предупреждений 0 |
| `python3 scripts/pipeline.py check` | 0 | OK: проверка пройдена, предупреждений 0 |
| `dotnet test solutions/practice-01 --nologo` | не запущен | Команда вне разрешённого списка и недоступна в этой оболочке; прогон 7 из 7 зафиксирован в `docs/student-run-1-p1.md` |

**Можно ли отдавать преподавателю:** нет
