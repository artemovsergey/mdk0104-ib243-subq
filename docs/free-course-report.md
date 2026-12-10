# Курс на free-модели: итог

МДК 01.04 «Системное программирование», ИБ-243, 36 ч: 5 лекций,
12 практик, 1 самостоятельная. Материалы написаны моделью
`opencode-go/subq-savant-1.4-free` через VPN и wrapper
`/tmp/opencode/opencode-proxy`.

## Материалы

- 18 из 18 занятий, заготовок нет.
- `plan.yml`: 4 раздела, 18 занятий, 36 ч.
- Практики: 6–9 шагов, 15 вариантов, критерии, эталонные smoke-решения
  в `solutions/practice-NN`.
- Лекции: 6–7 разделов, план, контрольные вопросы с ответами, источники.
- Самостоятельная работа: `course/chapter-01/selfwork-01.md`.

## Проверки

| Проверка | Результат |
| --- | --- |
| `build_plan.py` | 18 занятий, 36 ч, 0 заготовок |
| `check_materials.py .` | 0 ошибок, 78 предупреждений |
| `exec_examples.py .` | 13 файлов, 0 ошибок |
| `build_umk.py` | 18 занятий, `dist/umk/umk.md` + DOCX |
| `build_site.py --no-pdf` | 21 страница, 73 вложения, 1 интерактив |
| `check_links.py` | 354 ссылки, 0 битых |
| `pipeline.py check` | OK, 0 предупреждений |
| GitHub Actions `quality` | success |
| GitHub Actions `pages` | success |

## Что не является полной приёмкой

- Методист прошёл только лекцию 1 (`да`) и практику 1 (`нет` в
  `practice-01-recheck-3.md`: отчёт студента на старом sha).
- Остальные 16 материалов не проходили методиста и слепого студента.
- Презентаций нет, кроме `presentation-01.md` (31 слайд, не проверена).
- Скриншоты шагов — SVG-схемы-заглушки, а не реальные снимки экрана.
- Эталоны практик — smoke-решения: компилируются и проходят тесты, но не
  покрывают все шаги практики.
- `build_umk.py` собирает УМК, но приёмка УМК не проводилась.

## Ссылки

- Репозиторий: https://github.com/artemovsergey/mdk0104-ib243-subq
- Pages: https://artemovsergey.github.io/mdk0104-ib243-subq/
- УМК: https://artemovsergey.github.io/mdk0104-ib243-subq/umk.html
- Лекция 1: https://artemovsergey.github.io/mdk0104-ib243-subq/chapter-01/lecture-01.html
- Практика 1: https://artemovsergey.github.io/mdk0104-ib243-subq/chapter-01/practice-01.html
