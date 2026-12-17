'use strict';

const find = selector => document.querySelector(selector);
const all = selector => Array.from(document.querySelectorAll(selector));
const english = new URL(location.href).searchParams.get('lang') === 'en';
const localize = (ru, en) => english ? en : ru;
const reduceMotion = matchMedia('(prefers-reduced-motion: reduce)');

const language = find('#language');
const header = find('header');
const menu = find('.menu');
const tabs = all('[role="tab"]');
const stagePanel = find('#stage-panel');
const shotImg = find('#shot-img');
const shotLink = find('#shot-link');
const shotTitle = find('#shot-title');
const shotDesc = find('#shot-desc');
const shotNote = find('#shot-note');
const lightbox = find('#lightbox');
const lbImg = find('#lb-img');
const lbTitle = find('#lb-title');

if (english) {
  document.documentElement.lang = 'en';
  document.title = 'Freestyle Battle — a mod for Slime Rancher 2';
  all('[data-en]').forEach(el => { el.textContent = el.dataset.en; });
  all('[data-label]').forEach(el => el.setAttribute('aria-label', el.dataset.label));
  all('[data-alt-en]').forEach(el => el.setAttribute('alt', el.dataset.altEn));
  language.textContent = 'RU';
  language.lang = 'ru';
  language.setAttribute('aria-label', 'Русский');
}

function languageURL() {
  const url = new URL(location.href);
  if (english) url.searchParams.delete('lang');
  else url.searchParams.set('lang', 'en');
  language.href = url.href;
}
languageURL();
window.addEventListener('hashchange', languageURL);

function setMenu(open) {
  header.classList.toggle('open', open);
  menu.setAttribute('aria-expanded', String(open));
}
menu.addEventListener('click', () => setMenu(!header.classList.contains('open')));
document.addEventListener('click', e => {
  if (!menu.contains(e.target) && !header.contains(e.target)) setMenu(false);
});
document.addEventListener('keydown', e => {
  if (e.key === 'Escape' && header.classList.contains('open')) {
    setMenu(false);
    menu.focus();
  }
});
header.addEventListener('focusout', e => {
  if (!header.contains(e.relatedTarget)) setMenu(false);
});

const shots = {
  mob: {
    file: 'media/battle-mob.webp',
    title: localize('Ход слайма', "Slime's turn"),
    desc: localize(
      'Попытка всосать дикого слайма ставит сцену: заставка VS, отсчёт 3–2–1 и куплет соперника в пятистрочном караоке с переводом со слаймового. Поверх бита слайм нарезает собственный голос и кидает короткие фразочки в облаке.',
      'Trying to vac a wild slime triggers the show: a split-screen VS intro, 3-2-1 countdown, and the slime\'s verse scrolling in a 5-row translated karaoke table. The slime chops its own SR2 voice clips on beat and drops side-quips overhead.'
    ),
    note: localize(
      'У всех 33 видов слаймов SR2, диких ларго, Тарра и Гордо есть свои куплеты и реплики на русском и английском.',
      'All 33 SR2 slime species, feral largos, Tarr, and Gordos have custom RU & EN verses and quips.'
    )
  },
  player: {
    file: 'media/battle-player.webp',
    title: localize('Твой ход', 'Your turn'),
    desc: localize(
      'Заканчивай каждую строку целевым словом в правой плашке, пока шарик прыгает по долям бита. Попадания поднимают комбо и опускают термометр от +30° до обледенения и −273°.',
      'End each bar on the boxed target rhyme word as the ball bounces across the beat. Clean hits build your combo and drop the thermometer from +30° into frost and −273°.'
    ),
    note: localize(
      'Встроенный Vosk распознаёт голос на ПК без интернета; в F8 есть калибровка задержки микрофона.',
      'Built-in Vosk recognizes speech locally offline; press F8 for metronome mic-latency calibration.'
    )
  },
  result: {
    file: english ? 'media/battle-result-en.webp' : 'media/battle-result.webp',
    title: localize('Абсолютный ноль −273°', 'Absolute Zero −273°'),
    desc: localize(
      'В финале судья сравнивает температуру соперника с твоей, выводит вердикт и обновляет репутацию (Loyalty). Победа открывает захват слайма, успокаивает дикого ларго, уничтожает Тарра или лопает Гордо.',
      'At the finish, the judge compares the slime\'s temperature against yours, calls the verdict, and updates Loyalty. Winning unlocks suction, calms feral largos, destroys Tarrs, or bursts Gordos.'
    ),
    note: localize(
      'После нескольких побед над одним видом все слаймы этого вида начинают бояться и сдаются вакпаку сами.',
      'Win enough battles against one species and every slime of that kind fears you and surrenders to your vacpack.'
    )
  },
  settings: {
    file: 'media/settings.webp',
    title: localize('Настройки по F8', 'Settings on F8'),
    desc: localize(
      'В одном окне настраиваются рэп-псевдоним, язык (Авто по языку игры, RU или EN), выбор судьи, устройство микрофона с живым индикатором уровня и ключи API.',
      'One menu controls your rapper alias, language (Auto from game locale, RU, or EN), judge mode, Windows microphone picker with live signal meter, and API keys.'
    ),
    note: localize(
      'Можно играть в офлайн-режиме «Только ритм» или подключить Gemini, Groq, Ollama и LM Studio.',
      'Play offline with Rhythm-only judging or connect Gemini, Groq, Ollama, or LM Studio.'
    )
  },
  tablet: {
    file: 'media/tablet.webp',
    title: localize('Планшет разбора по J', 'Battle tablet on J'),
    desc: localize(
      'Планшет хранит историю до 50 баттлов отдельно для каждого сохранения: вердикт, проценты толпы, комментарий судьи, лучшую строку, твои строчки и куплет слайма.',
      'The tablet keeps up to 50 battles per save file: verdict, crowd percentages, judge comment, best line, your lines, and the slime\'s verse side by side.'
    ),
    note: localize(
      'Открывается в любой момент клавишей J и не вмешивается в файлы сохранений самой игры.',
      'Open anytime with J; history is stored separately and never alters Slime Rancher 2 save files.'
    )
  }
};

let currentKey = '';
function selectShot(tab) {
  const key = tab.dataset.shot;
  if (!shots[key] || currentKey === key) return;
  const initial = !currentKey;
  currentKey = key;
  const item = shots[key];

  tabs.forEach(other => {
    const active = other === tab;
    other.setAttribute('aria-selected', String(active));
    other.tabIndex = active ? 0 : -1;
  });

  stagePanel.setAttribute('aria-labelledby', tab.id);
  shotImg.src = item.file;
  shotImg.alt = item.title;
  shotLink.href = item.file;
  shotTitle.textContent = item.title;
  shotDesc.textContent = item.desc;
  shotNote.textContent = item.note;

  if (!initial && !reduceMotion.matches) {
    find('.entry').animate([{ opacity: .35, transform: 'translateY(8px)' }, { opacity: 1, transform: 'none' }], { duration: 220 });
  }
}

tabs.forEach((tab, i) => {
  tab.addEventListener('click', () => selectShot(tab));
  tab.addEventListener('keydown', e => {
    const dest = {
      ArrowLeft: (i + tabs.length - 1) % tabs.length,
      ArrowRight: (i + 1) % tabs.length,
      Home: 0,
      End: tabs.length - 1
    }[e.key];
    if (dest === undefined) return;
    e.preventDefault();
    tabs[dest].focus();
    selectShot(tabs[dest]);
  });
});
selectShot(tabs[0]);

if (typeof lightbox.showModal === 'function') {
  shotLink.addEventListener('click', e => {
    if (e.ctrlKey || e.metaKey || e.shiftKey || e.altKey) return;
    e.preventDefault();
    const item = shots[currentKey] || shots.mob;
    lbImg.src = item.file;
    lbImg.alt = item.title;
    lbTitle.textContent = item.title;
    lightbox.showModal();
  });
  find('#lb-close').addEventListener('click', () => lightbox.close());
  lightbox.addEventListener('click', e => {
    if (e.target === lightbox) lightbox.close();
  });
}
