---
object: course/chapter-01/practice-01.md
verdict: да
rubric: material-practice@1
object_sha: sha256:a228028d3d1eb4da7917cef8d1470363fa8f46e3e470c4656e6888bf34ebbea6
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: opencode-go/deepseek-v4.1-flash
rework: 5
return_to: none
scores:
  outcomes: 4
  walkthrough: 5
  variants: 5
  reference: 5
  criteria: 4
  environment: 4
---

Рубрика: material-practice@1

## Проверка major recheck-4 (культура вывода в шагах 2–6)

Major снят. В сниппетах шагов 2, 3 и 6 теперь явно задаётся инвариантная
культура:

- шаг 2 — `using System.Globalization;` и
  `CultureInfo.CurrentCulture = CultureInfo.InvariantCulture;`
  (`course/chapter-01/practice-01.md:168–171`);
- шаг 3 — то же (`:213–216`);
- шаг 6 — то же (`:371–374`);
- шаг 7 — установка культуры была и раньше (`:447–450`).

Шаги 4 и 5 не задают культуру повторно, но это не дефект: шаг 4 дописывается в
конец файла после кода шага 3 (`:259–261`), а шаг 5 заменяет только код шага 4,
оставляя код шага 3 (`:315–316`). Значит, во всех шагах 2–6 культура уже
инвариантна, и ожидаемый вывод (`2499.90`, `0.3`, `0.30000000000000004`,
`(int) 2.5`, `598.00`, `538.20`) больше не зависит от русской локали Windows.

Подтверждение diff: `git diff -- course/chapter-01/practice-01.md` показывает
добавление `using System.Globalization;` и установки `CurrentCulture` именно в
блоки шагов 2, 3 и 6.

## Проверка остальных находок recheck-4

| Находка recheck-4 | Статус | Подтверждение |
|---|---|---|
| minor: отрицательный контроль не подсказывает сохранить копию `OrderLine.cs` | снят | `practice-01.md:583–584` — «сохраните копию `OrderLine.cs`» добавлено |
| minor: `dotnet new gitignore` читается как создание и `README.md` | остаётся | `practice-01.md:625–632` — по-прежнему «Создайте `.gitignore` и `README.md`…», далее только `dotnet new gitignore`; ручное создание README не названо |
| minor: фраза «Ожидаемый вывод: первые четыре строки — из шага 3, ниже — новые» повторяется дважды | остаётся | `practice-01.md:285`, `:336`; `check_materials.py` выдаёт предупреждение о повторе |
| minor: нестабильность `exec_examples.py` на холодном кэше NuGet | не воспроизвелась | повторный прогон — код 0, ошибок 0, предупреждений 0 |

## Оценки

| Критерий | Оценка | Порог | Чем подтверждено |
|----------|--------|-------|------------------|
| outcomes | 4 | 4 | Frontmatter (`practice-01.md:7–11`) совпадает с `plan.yml:93–112`: пререквизит `1-l1`, outcomes ПК 1.2 и ОК 2. Цель (`:31–35`) и шаги 2–8 тренируют типы, преобразования, `TryParse`, `checked`, nullable и тесты |
| walkthrough | 5 | 5 | `docs/student-run-1-p1.md:5` — `object_sha: sha256:a228028d…` совпадает с текущим файлом; `:3` — verdict `да`; `:7` — `steps: 9`; шаги 1–9 пройдены без блокеров (`:33–47`) |
| variants | 5 | 4 | 15 вариантов одного контракта (`practice-01.md:648–664`), у каждого свой набор данных и ожидаемое «Итого»; студент прогнал 15/15, фактические итоги совпали до копейки (`student-run-1-p1.md:27`) |
| reference | 5 | 5 | `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` — код 0, ошибок 0; внутри скрипт запускает `dotnet test` эталона (`scripts/exec_examples.py:238–239`). Красный контроль: `Failed: 4, Passed: 3, Total: 7`, код 1 (`student-run-1-p1.md:25`); после возврата — 7/7 (`:26`) |
| criteria | 4 | 4 | Восемь измеримых критериев (`practice-01.md:666–679`), сумма 10+15+10+15+15+10+15+10 = 100; контрольные вопросы (`:681–689`) и требования к репозиторию (`:691–698`) на месте. Ниже 5: рубрика для 5 называет 2–5 критериев, здесь их восемь |
| environment | 4 | 4 | Версия SDK названа и объяснена (`practice-01.md:28–29`: .NET SDK 10.0 создаёт `Checkout.slnx`); пути относительные, секретов нет; вывод шагов 2–7 теперь привязан к `InvariantCulture` (`:171`, `:216`, `:374`, `:450`) и не зависит от локали |

## Находки

| Severity | Место | Проблема | Что сделать | Чем подтверждено |
|----------|-------|----------|-------------|------------------|
| minor | `course/chapter-01/practice-01.md:625–632` | `dotnet new gitignore` создаёт только `.gitignore`; текст «Создайте `.gitignore` и `README.md`…» читается как будто команда создаёт оба файла | Явно разделить: «`dotnet new gitignore` создаёт `.gitignore`; `README.md` создайте вручную и заполните…» | `docs/student-run-1-p1.md:46` — README создан вручную |
| minor | `course/chapter-01/practice-01.md:285`, `:336` | Фраза «Ожидаемый вывод: первые четыре строки — из шага 3, ниже — новые» повторяется в шагах 4 и 5 дословно | Переформулировать второй раз | `python3 scripts/check_materials.py .`: `WARNING … фраза повторяется дважды` |
| minor | `course/chapter-01/practice-01.md:315–316` | «Замените только код шага 4 на код шага 5» не говорит, что считать «кодом шага 4» — весь добавленный блок или часть | Уточнить границы блока шага 4 | `docs/student-run-1-p1.md:123–125` — студент догадывался |
| minor | `course/chapter-01/practice-01.md:648–664` | `<br>` в таблице вариантов — разметка; при копировании исходника тег попадёт в название товара | Добавить: «каждый `<br>` — перевод строки, тег в файл не копируется» | `docs/student-run-1-p1.md:47`, `:108–119` |

## Прогоны

| Команда | Код | Итог |
|---------|-----|------|
| `python3 scripts/pipeline.py sha course/chapter-01/practice-01.md` | 0 | `sha256:a228028d3d1eb4da7917cef8d1470363fa8f46e3e470c4656e6888bf34ebbea6` — совпадает с `student-run-1-p1.md:5` |
| `python3 scripts/check_materials.py .` | 0 | «Материалы: ошибок нет, предупреждений 80»; по `practice-01.md` — предупреждение о повторе фразы |
| `python3 scripts/exec_examples.py . --only course/chapter-01/practice-01.md` | 0 | «Исполняемая документация: файлов 1, ошибок 0, предупреждений 0» |
| `dotnet test solutions/practice-01/Checkout.slnx --nologo` | — | Прямой запуск отклонён политикой оболочки (`Permission denied: shell`). Эквивалентная команда выполняется внутри `exec_examples.py` (`:238–239`) на том же эталоне и вернула код 0 |
| `git status --short` | 0 | `M course/chapter-01/practice-01.md`; `M docs/student-run-1-p1.md`; `?? docs/practice-01-recheck-4.md` |
| `git diff -- course/chapter-01/practice-01.md` | 0 | Добавлена инвариантная культура в шаги 2, 3, 6 и подсказка о копии `OrderLine.cs` |

**Можно ли отдавать преподавателю:** да
