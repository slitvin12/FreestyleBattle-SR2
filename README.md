<p align="center">
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/"><img src="docs/media/banner.webp" width="100%" alt="Freestyle Battle 1.0.0 — мод для Slime Rancher 2"></a>
</p>

<p align="center">
  <a href="https://github.com/slitvin12/FreestyleBattle-SR2/releases/latest"><img src="docs/media/btn-download.png" width="31%" alt="Скачать Freestyle Battle v1.0.0"></a>
  <a href="docs/MANUAL.md"><img src="docs/media/btn-manual.png" width="29%" alt="Открыть руководство"></a>
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/"><img src="docs/media/btn-site.png" width="26%" alt="Открыть сайт мода"></a>
</p>

<p align="center">
  <strong>Голосовые рэп-баттлы со слаймами, дикими ларго, Таррами и Гордо для Slime Rancher 2.</strong><br>
  <a href="#установка">Установка</a> · <a href="https://github.com/slitvin12/FreestyleBattle-SR2/releases/latest">Релиз 1.0.0</a> · <a href="docs/MANUAL.md">Полное руководство</a> · <a href="https://slitvin12.github.io/FreestyleBattle-SR2/?lang=en" lang="en">English</a>
</p>

## Как проходит баттл

Попробуй всосать дикого слайма, ларго, Тарра или Гордо вакпаком — поток остановится, откроется заставка **VS** и пойдёт отсчёт `3 · 2 · 1` под один из 100 битов. Сначала слайм зачитывает куплет нарезками собственного голоса, пока внизу прокручивается 5-строчная таблица (`перевод с розового`, `перевод с таррского` и т. д.), а рядом всплывают короткие фразочки. Затем наступает твой ход (`СТРОКА 1/4`): следи за шариком по долям и заканчивай строку целевым словом-рифмой в микрофон — офлайн-модель Vosk проверяет попадание в такт в реальном времени.

<p align="center">
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/#battle"><img src="docs/media/battle-mob.webp" width="49%" alt="Ход слайма: таблица перевода и облачко с фразочкой"></a>
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/#battle"><img src="docs/media/battle-player.webp" width="49%" alt="Ход игрока: сетка долей, комбо и термометр до −273°"></a>
</p>

## Итоги и судьи

Точные попадания остужают термометр до `−273°` (`Абсолютный ноль`) и замораживают соперника. Судью можно выбрать в меню **`F8`**: офлайн-режим **Только ритм** без ключей, **Gemini**, **Groq** или любой OpenAI-совместимый API, включая локальные **Ollama** и **LM Studio**. Подробный разбор каждого боя хранится в планшете **`J`**.

<p align="center">
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/#battle"><img src="docs/media/battle-result.webp" width="49%" alt="Итог баттла: сравнение температур, репутация и Абсолютный ноль −273°"></a>
  <a href="https://slitvin12.github.io/FreestyleBattle-SR2/#judges"><img src="docs/media/settings.webp" width="49%" alt="Меню настроек F8: псевдоним, судья, язык и микрофон"></a>
</p>

| Тир | Кто выходит | Раунды и строки | Победа |
| :--- | :--- | :--- | :--- |
| **1 · Мелочь** | Pink, Cotton, Tabby, Phosphor, Puddle, Yolky | 1 × 4 строки (порог 25%) | Разблокировка для вакпака; после 5 побед вид боится тебя и сдаётся сразу |
| **2 · Шпана** | Rock, Honey, Angler, Batty, Flutter, Fire, Rad | 1 × 6 строк (порог 40%) | Разблокировка для вакпака; страх вида после 3 побед |
| **3 · Середняк** | Boom, Crystal, Hunter, Ringtail, Twin, Sloomber, Quantum, Mosaic, Tsundere | 2 × 6 строк (порог 50%) | Разблокировка для вакпака (дикий ларго успокаивается); страх после 3 побед |
| **4 · Серьёзный** | Saber, Dervish, Tangle, Shadow, Quicksilver, Glitch, Gold, Lucky | 2 × 8 строк (порог 60%) | Разблокировка для вакпака; страх вида после 3 побед |
| **5 · Босс** | Tarr, любой Gordo | 3 × 8 строк (порог 70%) | Тарр уничтожается, Гордо сразу лопается с наградами |

Слаймы, выпущенные из собственного вакпака на ранчо, остаются разблокированными. При поражении Беатрикс получает урон и теряет `Loyalty`, а слаймы начинают подкалывать тебя прямо на ходу.

## Установка

Нужны **Slime Rancher 2 1.3.0** для Windows и [MelonLoader 0.7+](https://github.com/LavaGang/MelonLoader/releases). CottonLibrary не требуется.

1. Установи MelonLoader, запусти игру один раз и закрой, чтобы появились папки `Mods` и `UserData`.
2. [Скачай архив релиза Freestyle Battle 1.0.0](https://github.com/slitvin12/FreestyleBattle-SR2/releases/latest).
3. Распакуй архив в корень папки `Slime Rancher 2`: DLL попадёт в `Mods\`, а биты, рифмы, `NVorbis.dll` и модели Vosk — в `UserData\FreestyleBattle\`.
4. Запусти игру и нажми **`F8`**, чтобы задать псевдоним, проверить микрофон и при желании откалибровать задержку.

```text
Slime Rancher 2/
├── Mods/
│   └── FreestyleBattle.dll
└── UserData/
    └── FreestyleBattle/
        ├── beats/
        ├── gui/
        ├── lib/NVorbis.dll
        ├── rhymes/
        ├── sounds/
        └── vosk/
```

<details>
<summary><b>Как проверить, что мод загрузился, и настроить микрофон?</b></summary>

В `MelonLoader\Latest.log` должны быть строки `FreestyleBattle v1.0.0 initialized`, `Loaded 100 beats from beats.json` и `Vosk model 'ru' loaded ready.` (или `'en'`). В игре нажми **`F8` → Микрофон**, выбери устройство записи Windows, проверь шкалу сигнала и запусти калибровку по метроному («та!» на 8 щелчков). Если микрофона нет, на вкладке «Баттл» можно включить режим симуляции.

</details>

<details>
<summary><b>Как подключить ИИ-судью или локальную нейросеть (Ollama / LM Studio)?</b></summary>

Открой **`F8` → Связь с ИИ**. Для Gemini или Groq достаточно вставить ключ и при необходимости указать прокси (`хост:порт` или `socks5://...`). Для локальной модели через Ollama (`http://127.0.0.1:11434/v1`) или LM Studio (`http://127.0.0.1:1234/v1`) укажи URL и имя модели в блоке «Свой API», оставь ключ пустым и при отсутствии поддержки аудио выставь `"CustomAudio": "none"` в `config.json`. Подробнее — в [руководстве](docs/MANUAL.md#ии-судьи-и-локальная-нейросеть).

</details>

<details>
<summary><b>Язык, сохранения и удаление мода</b></summary>

По умолчанию `Language` стоит в `auto`: мод сам подхватывает текущий язык Slime Rancher 2 и переключает интерфейс, куплеты и модель Vosk между RU и EN (в `F8` можно переключить вручную без перезапуска). Прогресс и история баттлов хранятся отдельно на каждый сейв в `UserData\FreestyleBattle\saves\`, ванильные `.sav`-файлы не изменяются. Для удаления достаточно убрать `Mods\FreestyleBattle.dll`.

</details>

## Документация

[Механики](docs/MANUAL.md#механики-и-перехват-вакпака) · [Тиры и 33 вида](docs/MANUAL.md#тиры-и-виды-слаймов) · [Голос и Vosk](docs/MANUAL.md#голос-vosk-и-калибровка) · [ИИ-судьи](docs/MANUAL.md#ии-судьи-и-локальная-нейросеть) · [Конфиг и сейвы](docs/MANUAL.md#язык-конфиг-и-сохранения) · [Сборка из исходников](docs/MANUAL.md#сборка-из-исходников) · [Сообщить об ошибке](https://github.com/slitvin12/FreestyleBattle-SR2/issues)

---

Автор мода — [slitvin12](https://github.com/slitvin12). Freestyle Battle — бесплатный неофициальный фанатский мод, вдохновлённый оригинальным Minecraft-модом Freestyle Battle. Slime Rancher, персонажи и игровые материалы © Monomi Park. [Подробнее о материалах](docs/MANUAL.md#права).
