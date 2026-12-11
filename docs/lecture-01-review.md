---
object: course/chapter-01/lecture-01.md
verdict: да
rubric: material-lecture@1
object_sha: sha256:b8c31a2ff9bc3c550e21582de7cfde1c6a96e96c830177a3d4eb8f8baba02d5a
reviewed_at: 2026-12-11
reviewer: methodist-agent
model: opencode-go/deepseek-v4.1-flash
rework: 1
return_to: none
scores:
  topic: 5
  facts: 5
  mechanics: 5
  code: 5
  structure: 4
  sources: 4
---

Рубрика: material-lecture@1

## Что изменилось

Исправлены только пути к двум схемам:

- строка 72: `diagrams/1-l1/program-lifecycle.svg` → `assets/diagrams/1-l1/program-lifecycle.svg`;
- строка 662: `diagrams/1-l1/value-vs-reference.svg` → `assets/diagrams/1-l1/value-vs-reference.svg`.

## Проверка

- Оба файла существуют и не пусты: `course/chapter-01/assets/diagrams/1-l1/program-lifecycle.svg` (5548 байт) и `course/chapter-01/assets/diagrams/1-l1/value-vs-reference.svg` (5049 байт).
- `git diff` между версией `sha256:51accb2f…` и текущей содержит только две строки со ссылками; текст, код, структура и источники не затронуты.
- `python3 scripts/check_links.py` — проверено 354 локальные ссылки, битых 0.
- `python3 scripts/check_materials.py .` — ошибок нет; предупреждения относятся к другим занятиям.
- Оценки по topic/facts/mechanics/code/structure/sources не изменились: 5/5/5/5/4/4.

**Можно ли отдавать преподавателю:** да.
