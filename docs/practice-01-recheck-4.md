---
object: course/chapter-01/practice-01.md
verdict: после исправлений
rubric: material-practice@1
object_sha: sha256:87a6560521721d261a4430c8d295e2f4dabf62dec71181c1d19b694f8e60a80f
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: opencode-go/deepseek-v4.1-flash
rework: 4
return_to: 1-p1
scores:
  outcomes: 4
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 4
  environment: 3
---

Рубрика: material-practice@1

## Проверка blocker'ов recheck-3

| Blocker recheck-3 | Статус | Подтверждение |
|---|---|---|
| Прогон `student-agent` относился к прежней версии текста | снят | `docs/student-run-1-p1.md:5` — `object_sha: sha256:87a65605…`; `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` вернул тот же отпечаток; `docs/student-run-1-p1.md:7` — `steps: 9`; шаг 9 описан в таблице (`:43`) |
| Красный прогон на `TODO` не подтверждён | снят | `docs/student-run-1-p1.md:21–22` — отрицательный контроль `Failed: 4, Passed: 3, Total: 7`, код 1; после возврата реализации снова 7/7 (`:106`, `:118`) |

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | Frontmatter (`practice-01.md:7–11`) совпадает с `plan.yml:98–102`: пререквизит `1-l1`, outcomes ПК 1.2 и ОК 2. Цель (`:31–35`) и шаги 2–8 тренируют типы, преобразования, `TryParse`, `checked`, nullable и тесты — разработку модуля по заданию и работу с документацией |
| walkthrough | 5 | 5 | `docs/student-run-1-p1.md` относится к текущей версии: `object_sha` совпал, `steps: 9`, все шаги пройдены, блокеров нет, время около 12 минут (`:14–29`, `:33–43`). Добавленный шаг 9 проверен |
| variants | 5 | 4 | 15 вариантов одного контракта (`practice-01.md:639–655`), у каждого свой набор данных и ожидаемое «Итого»; студент прогнал все 15, фактические итоги совпали до копейки (`docs/student-run-1-p1.md:24–26`, `:83–99`) |
| reference | 5 | 5 | `dotnet test solutions/practice-01/Checkout.slnx --nologo` — код 0, `Failed: 0, Passed: 7, Total: 7`; красный прогон на `return 0m;` — `Failed: 4, Passed: 3`, код 1 (`docs/student-run-1-p1.md:21–22`, `:109–118`). `exec_examples.py` на повторном прогретом прогоне — код 0, ошибок 0 |
| criteria | 4 | 4 | Восемь измеримых критериев (`practice-01.md:657–670`), сумма 10+15+10+15+15+10+15+10 = 100; контрольные вопросы (`:672–680`) и требования к репозиторию (`:682–689`) на месте. Оценка ниже 5: рубрика для 5 называет 2–5 критериев, здесь их восемь |
| environment | 3 | 4 | Версия SDK названа и объяснена: .NET SDK 10.0 создаёт `Checkout.slnx`, на .NET 8 будет `.sln` (`practice-01.md:28–29`); пути относительные, секретов нет. Но вывод шагов 2–6 зависит от текущей культуры: `CultureInfo.CurrentCulture = InvariantCulture` появляется только в шаге 7 (`:441`), поэтому на Windows с русской локалью ожидаемые `2499.90`, `0.3`, `(int) 2.5`, `598.00` напечатаются через запятую |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| major | `course/chapter-01/practice-01.md:165–175`, `207–220`, `362–386`; ожидаемые выводы `:183–188`, `:228–235`, `:330–343`, `:397–406` | В шагах 2–6 `Program.cs` не задаёт инвариантную культуру вывода. На Windows с русской локалью `Console.WriteLine` печатает `2499,90`, `0,3`, `(int) 2,5`, `598,00`, а ожидаемый вывод — с точкой; проверка шага 3 «`decimal` печатает ровно 0.3» на такой машине неверна. Прогон студента сделан на Linux (`docs/student-run-1-p1.md:16`), скриншоты — с macOS (`assets/screenshots/1-p1/step01-create-projects.png`, `step02-tryparse.png`); целевая русская локаль Windows не проверена | В начало `Program.cs` шагов 2–6 добавить `using System.Globalization;` и `CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;` (или форматировать значения через `ToString(CultureInfo.InvariantCulture)`) и повторить шаги; альтернатива — явно указать в шапке, что практика проверена только на Linux/macOS с инвариантной локалью | Код шагов 2–6 (`practice-01.md:167–175`, `209–220`, `364–386`) не содержит установки культуры; в шаге 7 она появляется (`:441`). `docs/student-run-1-p1.md:16` — Linux; скриншоты шагов 1–2 — macOS |
| minor | `course/chapter-01/practice-01.md:573–577` | Отрицательный контроль просит заменить `Total()` на `return 0m;` и вернуть реализацию, но не подсказывает сохранить копию файла или закоммитить состояние; студент сохранял копию вручную | Добавить фразу: «сохраните копию `OrderLine.cs` или закоммитьте текущее состояние, чтобы вернуть `Total()` одной командой» | `docs/student-run-1-p1.md:42`, `:50–62` — студент сделал копию, потому что текст этого не подсказал |
| minor | `course/chapter-01/practice-01.md:616–623` | `dotnet new gitignore` создаёт только `.gitignore`; текст читается так, будто команда создаёт и `README.md`. README студент создавал вручную | Разделить: «`dotnet new gitignore` создаёт `.gitignore`; `README.md` создайте вручную и заполните…» | `docs/student-run-1-p1.md:43`, `:64–75` — команда создала только `.gitignore` |
| minor | `course/chapter-01/practice-01.md:279`, `:330` | Одна и та же фраза «Ожидаемый вывод: первые четыре строки — из шага 3, ниже — новые» повторяется в шагах 4 и 5 дословно | Переформулировать второй раз или сказать это один раз перед шагом 4 | `python3 scripts/check_materials.py .`: `WARNING course/chapter-01/practice-01.md: фраза повторяется дважды` |
| minor | `scripts/exec_examples.py:63` | Первый прогон `exec_examples.py` на холодном кэше NuGet ушёл в таймаут 180 с и вернул код 1; повторный прогон занял 6.73 с и вернул 0. Это не дефект эталона, но проверка нестабильна на первом запуске | Прогревать кэш перед проверкой или увеличить таймаут; в отчёте фиксировать оба прогона | Первый прогон: `ERROR … таймаут 180 с`, код 1; повтор: `файлов 1, ошибок 0, предупреждений 0`, код 0, 6.73 с; прямой `dotnet test` — 7/7, код 0 |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` | 0 | `sha256:87a6560521721d261a4430c8d295e2f4dabf62dec71181c1d19b694f8e60a80f` |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет, предупреждений 80»; по `practice-01.md` — предупреждение о повторе фразы |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` (первый прогон) | 1 | `ERROR: эталон solutions/practice-01 не прошёл тесты / таймаут 180 с`; холодный кэш NuGet |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` (повтор) | 0 | «файлов 1, ошибок 0, предупреждений 0»; 6.73 с |
| `dotnet test solutions/practice-01/Checkout.slnx --nologo` | 0 | `Passed! - Failed: 0, Passed: 7, Skipped: 0, Total: 7` |
| `git status --short` | 0 | `M docs/student-run-1-p1.md`; текст практики относительно HEAD не менялся |
| `git diff --stat -- course/chapter-01/practice-01.md docs/student-run-1-p1.md` | 0 | изменён только `docs/student-run-1-p1.md`; `practice-01.md` без изменений |

**Можно ли отдавать преподавателю:** после исправлений
