using System;
using System.Collections.Generic;

namespace FreestyleBattle
{
    public static class SlimeVerses
    {
        private static readonly Random Rng = new Random();

        private static readonly string[] PrefixesRu = { "MC", "Лил", "Биг", "Янг", "Кид", "Сэр", "Царь", "Дон", "DJ" };
        private static readonly string[] RootsRu =
        {
            "Вакпак", "Плорт", "Слайм", "Кубничка", "Кристалл", "Джетпак", "Корал",
            "Ларго", "Пульсар", "Медоед", "Радуга", "Вулкан", "Звезда", "Рифмач", "Нектар"
        };
        private static readonly string[] SuffixesRu = { "", "", "", " 2007", " Бэби", "-Бой", " Младший", " Про" };

        private static readonly string[] PrefixesEn = { "MC", "Lil", "Big", "Young", "Kid", "Sir", "King", "Don", "DJ" };
        private static readonly string[] RootsEn =
        {
            "Vacpack", "Plort", "Slime", "Cuberry", "Crystal", "Jetpack", "Corral",
            "Largo", "Pulsar", "Honey", "Rainbow", "Starlight", "Beat", "Sludge", "Nectar"
        };
        private static readonly string[] SuffixesEn = { "", "", "", " 2007", " Baby", " Boy", " Jr.", " Pro" };

        public static string RandomPlayerAlias(string lang)
        {
            if (Cfg.NormalizeLang(lang) == "en")
            {
                return PrefixesEn[Rng.Next(PrefixesEn.Length)] + " "
                     + RootsEn[Rng.Next(RootsEn.Length)]
                     + SuffixesEn[Rng.Next(SuffixesEn.Length)];
            }
            return PrefixesRu[Rng.Next(PrefixesRu.Length)] + " "
                 + RootsRu[Rng.Next(RootsRu.Length)]
                 + SuffixesRu[Rng.Next(SuffixesRu.Length)];
        }

        private sealed class SpeciesPack
        {
            public string[] AliasesRu;
            public string[] AliasesEn;
            public string[] IntrosRu;
            public string[] IntrosEn;
            // Meetings 2..5 (index 0 = meeting 2, 1 = meeting 3, 2 = meeting 4, 3 = meeting 5 / final stand)
            public string[] MeetingsRu;
            public string[] MeetingsEn;
            public string[][] VersesRu;
            public string[][] VersesEn;
            public string[] WinRu;
            public string[] WinEn;
            public string[] LoseRu;
            public string[] LoseEn;
            public string[] FearRu;
            public string[] FearEn;
            public string[] TauntsRu;
            public string[] TauntsEn;
        }

        private static readonly Dictionary<string, SpeciesPack> Packs = new Dictionary<string, SpeciesPack>(StringComparer.OrdinalIgnoreCase)
        {
            // ======================== TIER 1 (4 lines, 1 round, 5 wins) ========================
            ["pink"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Розовый", "Лил Бубльгум", "Розовый Бит", "Жвачный Кинг" },
                AliasesEn = new[] { "MC Bubblegum", "Lil Pink", "Chewy Beat" },
                IntrosRu = new[]
                {
                    "Эй, %s, в вакпак не лезу — сначала докажи, что шаришь в ритме!",
                    "Я розовый, но панчи острые. Готова сгореть под бит, %s?",
                    "Думаешь, раз я первый на Радужных полях — можно просто всосать? Погнали!"
                },
                IntrosEn = new[]
                {
                    "Hey %s, I ain't getting vacced for free — prove your flow first!",
                    "Soft and pink outside, pure heat on the mic. Ready to lose, %s?"
                },
                MeetingsRu = new[]
                {
                    "Опять ты, %s? В прошлый раз мне просто морковка в горло попала!",
                    "Слышал, ты наших на полях разносишь. Ну щас проверим твой флоу!",
                    "Эй, %s, весь луг уже шепчется! Хватит троллить розовых, отвечай за бит!",
                    "Последний рубеж, %s! Если вынесешь и меня — все розовые в панике разбегутся!"
                },
                MeetingsEn = new[]
                {
                    "You again, %s? Last time I choked on a pogofruit, rematch!",
                    "Word on Rainbow Fields is you're cooking pinks. Not today!",
                    "Everyone on the meadow is shaking! I'm ending your streak right now!",
                    "Final stand, %s! Beat me and every Pink Slime on the island will fear you!"
                },
                VersesRu = new[]
                {
                    new[] { "Я розовый как жвачка, но твёрже чем алмаз,", "На Радужных полях я тут за главный бас.", "Твой вакпак шумит, как старый пылесос,", "Сегодня твой фристайл уедет под откос!" },
                    new[] { "Ем всё подряд — от курицы до груши,", "Сейчас мои куплеты порвут тебе уши.", "Прыгаю по полю, а не в твою трубу,", "Попади сначала в бит — потом бери судьбу!" },
                    new[] { "Ты бегаешь по лугу с пушкой наперевес,", "Но на этом бите у тебя полный стресс.", "Я капля позитива, но в рифмах динамит,", "Твой слабенький куплет уже в траве лежит!" }
                },
                VersesEn = new[]
                {
                    new[] { "Pink like bubblegum, harder than a diamond stone,", "Out on Rainbow Fields I sit upon the vocal throne.", "Your vacpack hums loud like a dusty old machine,", "While I drop the cleanest bars you have ever seen!" },
                    new[] { "I eat every veggie, every hen and every fruit,", "Now I'm chewing up your verse from the crown to the boot.", "Bouncing on the grass, never trapped inside your tank,", "Drop a real rhyme now or watch your rhythm sink!" }
                },
                WinRu = new[] { "Розовый, да удалый! Иди гуляй, %s!", "Всосать не вышло — зато какой концерт послушала!" },
                WinEn = new[] { "Pink power wins! Better luck next vac, %s!", "No suction today — just pure lyrical bounce!" },
                LoseRu = new[] { "Ладно, ладно, круто читаешь... засасывай!", "Окей, %s, ты реально раскачала поля!" },
                LoseEn = new[] { "Alright, alright, that flow was cold... vac me up!", "Okay %s, you own Rainbow Fields!" },
                FearRu = new[] { "Ой-ой, это же %s! Не читай больше, лезу в вакпак сам!", "Только не фристайл! Забирай меня в загон, я молчу!" },
                FearEn = new[] { "Uh-oh, it's %s! Don't spit, I'll jump into the vacpack myself!" },
                TauntsRu = new[] { "Глядите, %s идёт! Даже розовый слайм читает лучше!", "О, наш любимый новичок! Вакпак не урони, %s!" },
                TauntsEn = new[] { "Look, it's %s! Even a fresh Pink Slime spits harder!" }
            },

            ["cotton"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Ушастый", "Пушистый Флоу", "Хлопок-99", "Лил Латук" },
                AliasesEn = new[] { "MC Long-Ears", "Cotton Flow", "Lil Lettuce" },
                IntrosRu = new[]
                {
                    "Уши длинные — слышу каждую фальшивую ноту, %s!",
                    "Не тяни за хвост, %s, лучше кинь пару строчек в бит!",
                    "Прыг-скок по траве, и сразу на сцену. Лови хлопковый грув!"
                },
                IntrosEn = new[]
                {
                    "Big ears hear every off-beat stumble, %s!",
                    "Hands off my cotton tail — step up to the mic instead!"
                },
                MeetingsRu = new[]
                {
                    "Прыг... опять ты, %s? Я только водный салат дожевал!",
                    "Уши навострил — говорят, ты жёстко читаешь. Проверим!",
                    "Все ушастые на полях в шоке от тебя, %s! Беру реванш за стаю!",
                    "Последний прыжок за честь хлопковых! Не сдамся без боя, %s!"
                },
                MeetingsEn = new[]
                {
                    "Hop... you again, %s? I just finished my water lettuce!",
                    "Ears up — heard you've been roasting Cotton Slimes. Let's see!",
                    "The whole warren is talking about you, %s! Time for payback!",
                    "Last hop for Cotton pride! Beat me and we all surrender, %s!"
                },
                VersesRu = new[]
                {
                    new[] { "Прыжок до неба, уши на макушке,", "Я делаю хип-хоп на зелёной опушке.", "Твой рэп как морковка — немного суховат,", "А я тут пушистый, но в бите пират!" },
                    new[] { "Мягкий снаружи, внутри ураган,", "Твой микрофон попадёт в мой капкан.", "Хлопковый стиль разлетается в пух,", "Сейчас потеряешь и ритм, и дух!" },
                    new[] { "Хрумкаю салат, залетаю на бит,", "Мой пушистый флоу как мотор тарахтит.", "Ты машешь вакпаком, но ловишь лишь ветер,", "Я главный ушастый на этом свете!" }
                },
                VersesEn = new[]
                {
                    new[] { "High hop to the sky, ears perked to the beat,", "Dropping fluffy bars on this emerald street.", "Your flow's dry as dirt, mine's fresh like lettuce,", "Step inside the ring and you're gonna regret this!" },
                    new[] { "Soft as pure cotton, sharp as a blade,", "Every single syllable carefully laid.", "You swing that vacpack, catching only thin air,", "While I bounce off the groove without a single care!" }
                },
                WinRu = new[] { "Ушастый снова на коне! Прыг-скок, пока, %s!", "Разнёс тебя в пух и прах!" },
                WinEn = new[] { "Fluffy victory! Hop-hop, see ya, %s!" },
                LoseRu = new[] { "Уши вянут от твоего флоу... сдаюсь!", "Ладно, %s, перепрыгнула меня по ритму!" },
                LoseEn = new[] { "My ears are drooping... that was too cold, I yield!" },
                FearRu = new[] { "Только не баттл, %s! Я тихонько посижу в слоте...", "Ушки прижал, хвост поджал — засасывай скорее!" },
                FearEn = new[] { "No battle please, %s! Ears down, I'm hopping right in!" },
                TauntsRu = new[] { "Прыг-скок, это же %s! Слышу фальшь за километр!", "Морковкой бы тебя угостить, %s, но ты и бит прожуёшь криво!" },
                TauntsEn = new[] { "Hop-hop, it's %s! My long ears still hurt from your last verse!" }
            },

            ["tabby"] = new SpeciesPack
            {
                AliasesRu = new[] { "Кот Мурлыка", "Полосатый Дрип", "Табби-МС", "Лил Хвостатый" },
                AliasesEn = new[] { "MC Purr", "Striped Drip", "Lil Tabby" },
                IntrosRu = new[]
                {
                    "Мяу, %s! У меня девять жизней и десять куплетов!",
                    "Сейчас поцарапаю твой рейтинг. Выходи на бит!",
                    "Бодну лбом в микрофон и заберу твой плорт — погнали!"
                },
                IntrosEn = new[]
                {
                    "Meow, %s! Nine lives and ten times your flow!",
                    "Bout to scratch your reputation on this beat. Step up!"
                },
                MeetingsRu = new[]
                {
                    "Мяу... опять ты, %s? Я тогда просто на камень отвлёкся!",
                    "Шиплю на бит! Говорят, ты укладываешь котов. Не сегодня!",
                    "Хвост трубой, %s! Наши полосатые требуют жёсткого реванша!",
                    "Последняя жизнь вида, %s! Зарычу как лев, если надо!"
                },
                MeetingsEn = new[]
                {
                    "Meow... you again, %s? I got distracted by a shiny hen!",
                    "Claws out — heard you're taming Tabbies on the mic. Try me!",
                    "Tail high, %s! All striped slimes want payback!",
                    "Last stand for Tabby kind, %s! Bring your sharpest rhymes!"
                },
                VersesRu = new[]
                {
                    new[] { "Полоски на спине, как клавиши рояля,", "Мои лапки в такт по поляне стучали.", "Ты ищешь курочку, а нашла кота,", "На этом бите у тебя пустота!" },
                    new[] { "Мурчу в микрофон, и толпа замирает,", "Любой ларго рядом со мной подпевает.", "Прыгну на голову, украду твой плорт,", "Мяуровый стиль — это высший сорт!" },
                    new[] { "Виляю хвостом и сбиваю прицел,", "Я самый шустрый кот в этой куче дел.", "Ты щёлкаешь кнопкой, но ритм уплыл,", "Мяу-панч на финал — и твой пыл остыл!" }
                },
                VersesEn = new[]
                {
                    new[] { "Stripes across my back like keys on a grand,", "Bopping to the rhythm across the whole land.", "You came chasing hens, got a tiger instead,", "My purr hits so hard it's rattling your head!" },
                    new[] { "Boop your nose once, then I steal the whole show,", "Every largo nearby starts nodding to my flow.", "You aim that vacpack, I leap out of sight,", "Tabby on the mic wins the crown tonight!" }
                },
                WinRu = new[] { "Мяу-ау! Не на того кота нарвалась, %s!", "Поцарапал твой ритм в клочья!" },
                WinEn = new[] { "Meow! Messed with the wrong kitty, %s!" },
                LoseRu = new[] { "Фрр... ладно, ты царица этого двора, %s.", "Урчу от уважения... забирай меня в корал!" },
                LoseEn = new[] { "Purr... okay, you're top cat on this ranch, %s." },
                FearRu = new[] { "Шшш! Молчу, молчу, забирай меня скорее, %s!", "Лапки кверху! Только не новый дисс!" },
                FearEn = new[] { "Hiss! Okay okay, paws up, vac me right in, %s!" },
                TauntsRu = new[] { "Мяу, гляньте кто пришёл — любимая царапка всего острова, %s!", "Даже каменистая курица читает ровнее тебя, %s!" },
                TauntsEn = new[] { "Meow, look who wandered in — the island's favorite scratching post, %s!" }
            },

            ["phosphor"] = new SpeciesPack
            {
                AliasesRu = new[] { "Неон Крыло", "Ночной Светляк", "Фосфор-Бит", "Лил Лампа" },
                AliasesEn = new[] { "Neon Wing", "Night Glow", "Phosphor Beat" },
                IntrosRu = new[]
                {
                    "Свечу ярче твоих софитов, %s. Проверим твой свет?",
                    "Ночь — моё время. Зачитай, если не ослепнешь!",
                    "Крылышки бзз-бзз, неон на максимум — погнали баттл!"
                },
                IntrosEn = new[]
                {
                    "Glowing brighter than your spotlights, %s. Ready to shine?",
                    "Night belongs to us. Spit your bars before sunrise!"
                },
                MeetingsRu = new[]
                {
                    "Бзз... опять ты, %s? В прошлый раз мне солнце в глаза светило!",
                    "В пещере уже шепчутся про тебя. Посмотрим, чей свет ярче!",
                    "Усики искрятся, %s! Сегодня я ослеплю тебя чистым флоу!",
                    "Последний вылет стаи, %s! Если погасишь меня — мы сдадимся навеки!"
                },
                MeetingsEn = new[]
                {
                    "Bzz... you again, %s? Sunlight threw off my timing last time!",
                    "The whole cavern knows your name now. Let's test your glow!",
                    "Antennae sparking, %s! I'm blinding you with bars tonight!",
                    "Final flight for Phosphor pride, %s! Don't hold back!"
                },
                VersesRu = new[]
                {
                    new[] { "Крылья жужжат, я парю над травой,", "Днём пропадаю, но ночью живой.", "Неоновый свет заливает экран,", "Ты в моих рифмах попала в капкан!" },
                    new[] { "Кубничка сладкая, как мой припев,", "Сверкаю в темноте, как ночной королев.", "Твой джетпак сдохнет, пока ты взлетишь,", "А я над головой зачитаю в тишь!" },
                    new[] { "Мерцаю в пещере, как диско-шар,", "Мои ночные панчи разводят пожар.", "Тебе нужен солнечный щит от меня,", "Но даже под крышей не скроешь провал!" }
                },
                VersesEn = new[]
                {
                    new[] { "Wings go buzz as I float above the grass,", "Vanish in the daytime, shine when shadows pass.", "Neon little beacon lighting up the night,", "Catching every beat in a dazzling flight!" },
                    new[] { "Cuberry sweet like the hooks that I drop,", "Hovering high while your jetpack's gonna stop.", "Disco in the cavern, glowing blue and gold,", "Let's see if your verse can survive in the cold!" }
                },
                WinRu = new[] { "Потухла, %s? Светляк улетает в ночь!", "Ослепил тебя своим стилем!" },
                WinEn = new[] { "Lights out, %s! This firefly owns the night!" },
                LoseRu = new[] { "Твой бит горит ярче солнца... ой, не сжигай!", "Сдаюсь, %s, только поставь солнечный щит в загоне!" },
                LoseEn = new[] { "Your flow burns brighter than dawn... okay, I'm yours!" },
                FearRu = new[] { "Тушу фонарик, %s! Только не читай мне дисс!", "Складываю крылья! Забирай, пока солнце не встало!" },
                FearEn = new[] { "Dimming my lantern, %s! Folding my wings, take me in!" },
                TauntsRu = new[] { "Эй, %s, даже в полной темноте видно, как ты мажешь мимо бита!", "Бзз-бзз! Лечу посмотреть на твой очередной провал, %s!" },
                TauntsEn = new[] { "Hey %s, even in pitch darkness everyone sees your misses!" }
            },

            ["puddle"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Лужица", "Чистый Дрип", "Аква-Флоу", "Скромный Пруд" },
                AliasesEn = new[] { "MC Puddle", "Pure Drip", "Aqua Flow" },
                IntrosRu = new[]
                {
                    "Ой... я вообще-то стесняюсь толпы, %s... но бит включился!",
                    "Буль-буль! Не брызгайся, лучше прокатись по моей волне!",
                    "Тихий омут, %s — а строчки глубокие! Погнали!"
                },
                IntrosEn = new[]
                {
                    "Oh... I'm kinda shy around crowds, %s... but that beat's nice!",
                    "Splish-splash! Quiet pond, deep bars — let's flow!"
                },
                MeetingsRu = new[]
                {
                    "Буль... опять ты, %s? Я аж покраснел... но щас зачитаю!",
                    "У нас в пруду не больше четырёх, но про тебя знают все!",
                    "Не подходи так близко, я смущаюсь — но на бите я цунами!",
                    "Последний ручеёк, %s! Перечитаешь меня — все лужицы станут твоими!"
                },
                MeetingsEn = new[]
                {
                    "Blub... you again, %s? I'm blushing, but let's go!",
                    "Only four of us fit in a pond, yet we all know your rhymes!",
                    "I might be shy, %s, but on this beat I'm a tidal wave!",
                    "Final ripple, %s! Beat me and every Puddle Slime surrenders!"
                },
                VersesRu = new[]
                {
                    new[] { "Лежу себе в прудике, тихо журчу,", "Но если заденут — волной окачу.", "Мой стиль — это чистый прозрачный дрип,", "А твой микрофон под водой бы охрип!" },
                    new[] { "Мне не нужна еда, мне хватает воды,", "А ты без моих плортов не выйдешь из беды.", "Стеснительный вид, но железный такт,", "Что я тебя смою — доказанный факт!" },
                    new[] { "Буль-буль на первой, плеск на второй,", "Качаю весь пруд под луной голубой.", "Не ставь рядом пятого — я застыжусь,", "Зато на баттле вообще не прогнусь!" }
                },
                VersesEn = new[]
                {
                    new[] { "Chilling in the pond where the water stays cool,", "Step into my puddle and I'll take you to school.", "Pure liquid drip, crystal clear on the beat,", "Washing out your verse till you admit defeat!" },
                    new[] { "Don't need veggies or fruit, just a splash of the stream,", "Floating real quiet like a watery dream.", "Shy when it's crowded, fierce when it's one-on-one,", "Watch the ripple hit hard when my chorus is done!" }
                },
                WinRu = new[] { "Ой, я победил?! Прости, %s... буль-буль!", "Смыло тебя моей скромной волной!" },
                WinEn = new[] { "Oh, I won?! Sorry %s... splish-splash!" },
                LoseRu = new[] { "Ой, я весь покраснел... только в воду меня посади, %s!", "Ладно, пересох мой куплет... забирай!" },
                LoseEn = new[] { "I'm blushing bright red... just put me in a pond, %s!" },
                FearRu = new[] { "Буль! Я слишком стесняюсь баттлить с %s! Засасывай!", "Прячусь под кувшинкой! Сдаюсь без битвы!" },
                FearEn = new[] { "Blub! Too shy to battle %s! Just vac me to a pond!" },
                TauntsRu = new[] { "Даже я, тихоня из пруда, не мажу так мимо бита, %s...", "Буль-буль... %s, твоя репутация пошла ко дну!" },
                TauntsEn = new[] { "Even a shy pond slime hits better timing than you, %s..." }
            },

            ["yolky"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Желток", "Яичный Король", "Йолки-Бит", "Лил Омлет" },
                AliasesEn = new[] { "MC Yolky", "Golden Yolk", "Lil Omelette" },
                IntrosRu = new[]
                {
                    "Меня хрен найдёшь в курятнике, %s — а теперь попробуй перечитать!",
                    "Я редкий, как золотой желток. Не разбейся об мой бит!",
                    "Куры меня обожают, а ты сейчас сядешь в скорлупу, %s!"
                },
                IntrosEn = new[]
                {
                    "Rare as a golden egg in the coop, %s — let's crack this beat!",
                    "Hens adore me, now let's see if you survive my scramble!"
                },
                MeetingsRu = new[]
                {
                    "Эй, %s! Опять в курятник полезла? Я ещё не вылупился до конца!",
                    "Редкая встреча — и снова ты! Щас зажарю твой флоу как яичницу!",
                    "Все куры Оранжереи за меня болеют, %s! Не подведу!",
                    "Последняя скорлупа, %s! Победишь — сам запрыгну в твой курятник!"
                },
                MeetingsEn = new[]
                {
                    "Hey %s! Raiding the coop again? My shell's thicker this time!",
                    "Rare spawn meets rare rematch — let's scramble your rhythm!",
                    "Every hen on the ranch is clucking for me, %s!",
                    "Last shell standing, %s! Beat me and I'll guard your coop forever!"
                },
                VersesRu = new[]
                {
                    new[] { "Я выскочил из гнезда прямо на бит,", "Мой жёлтый блеск весь курятник слепит.", "Ты бегаешь кругом, ищешь мой след,", "А я уже сделал из текста омлет!" },
                    new[] { "Куры в восторге, петухи в ряду,", "Я приношу удачу в каждом саду.", "Скорлупка трещит — это басы гремят,", "Твои слабые строки всмятку летят!" },
                    new[] { "Редкий как клад, золотой как рассвет,", "Вкуснее моих панчей на острове нет.", "Осторожней с вакпаком, не расколи,", "Сегодня победа за мной — смотри!" }
                },
                VersesEn = new[]
                {
                    new[] { "Popped out the nest straight onto the mic,", "Rarest little slime that you're ever gonna strike.", "Hens love the glow, roosters nod to the bass,", "Scrambling your lines right here in this place!" },
                    new[] { "Sunny-side up, never cracking under stress,", "Your off-beat flow is an overcooked mess.", "Golden little yolk with a rhythm so tight,", "I'm hatching a win on this beat tonight!" }
                },
                WinRu = new[] { "Расколол тебя как скорлупку, %s!", "Вот это глазунья из твоего флоу!" },
                WinEn = new[] { "Cracked your flow wide open, %s!" },
                LoseRu = new[] { "Ой, вкрутую сварила меня, %s... тащи в курятник!", "Ладно, %s, ты реально золотой ранчер!" },
                LoseEn = new[] { "Hard-boiled my verse, %s... carry me to the coop!" },
                FearRu = new[] { "Не разбивай меня рифмой, %s! Сам в курятник пойду!", "Ой, всё, сворачиваюсь в скорлупу — забирай!" },
                FearEn = new[] { "Don't crack me with rhymes, %s! I'll hop in the coop myself!" },
                TauntsRu = new[] { "Я вылупляюсь раз в сто лет — и сразу вижу позор %s!", "Даже птенец в гнезде держит бит лучше тебя, %s!" },
                TauntsEn = new[] { "I spawn once in a blue moon just to see %s flop on the mic!" }
            },

            // ======================== TIER 2 (6 lines, 1 round, 3 wins) ========================
            ["rock"] = new SpeciesPack
            {
                AliasesRu = new[] { "Каменный Бас", "Шипастый MC", "Рок-Глыба", "Хард-Рокер" },
                AliasesEn = new[] { "Stone Bass", "Spiky MC", "Boulder Flow" },
                IntrosRu = new[]
                {
                    "Панк-рок и твёрдые шипы — попробуй прокатиться против меня, %s!",
                    "У меня вместо сердца булыжник, а в горле чистый металл!",
                    "Сворачиваюсь в шар и качусь по твоему биту! Держись!"
                },
                IntrosEn = new[]
                {
                    "Hard rock and sharp spikes — try rolling against me, %s!",
                    "Heart of granite, voice of heavy metal. Drop the beat!"
                },
                MeetingsRu = new[]
                {
                    "Снова ты, %s? В прошлый раз у меня шип затупился!",
                    "В Тлеющей долине все камни дрожат от слухов о тебе. Проверим!",
                    "Последний валун на твоём пути, %s! Сдвинешь меня — мы твои!",
                    "Последняя скала, %s! Расколешь меня — весь каменный род поклонится!"
                },
                MeetingsEn = new[]
                {
                    "You again, %s? My spikes were dull last time — let's roll!",
                    "Ember Valley rocks are rumbling about you. Show me why!",
                    "One boulder left in your path, %s! Try to crack this rhythm!",
                    "Final cliff, %s! Break me and Rock Slimes bow to you!"
                },
                VersesRu = new[]
                {
                    new[] { "Шипы на затылке, качусь как валун,", "На этом бите я тяжёлый чугун.", "Сердцесвёкла в пузе, в глазах огонёк,", "Твой слабенький флоу — это просто дымок!", "Ударишься больно о мой речитатив,", "Я главный здесь рокер и вечный мотив!" },
                    new[] { "Синий как сталь, закалённый в горах,", "Сворачиваюсь в шар и навожу страх.", "Хрустит под ногами базальтовый гравий,", "Я в этом баттле не знаю здесь правил!", "Твоя пушка жужжит, но броня не трещит,", "Каменный бит тебя в пыль превратит!" },
                    new[] { "Из Тлеющей долины качусь на разгон,", "Мой тяжёлый куплет — как бетонный заслон.", "Ты ищешь простую рифму в траве,", "А я бью аккордом прямо по голове!", "Не вытянешь темп — улетишь за порог,", "На этом острове вечен лишь рок!" }
                },
                VersesEn = new[]
                {
                    new[] { "Spikes on my crown as I roll like a stone,", "Heavy metal rhythm right down to the bone.", "Heart beet fuel keeps my bassline loud,", "While your shaky verse gets lost in the crowd!", "Hit my armor once and you'll bounce right back,", "Rock Slime rolling all over this track!" },
                    new[] { "Forged in the canyon, tough as raw ore,", "Spinning like a boulder across the dance floor.", "Your vacpack hums, but it can't move a peak,", "Your off-beat timing is looking real weak!", "Brace for the impact, feel the earth quake,", "That's the sound of your streak about to break!" }
                },
                WinRu = new[] { "Разбилась о скалу, %s! Рок жив!", "Прокатился катком по твоему куплету!" },
                WinEn = new[] { "Shattered against the rock, %s! Heavy metal wins!" },
                LoseRu = new[] { "Ты пробила гранит... уважуха, %s.", "Ладно, убираю шипы — отличный рок-н-ролл!" },
                LoseEn = new[] { "You cracked solid granite... respect, %s." },
                FearRu = new[] { "Всё-всё, прячу шипы, забирай в вакпак, %s!", "Не дроби меня панчами! Сам качусь в загон!" },
                FearEn = new[] { "Spikes retracted! Don't shatter me, %s, vac me up!" },
                TauntsRu = new[] { "Эй, %s, у камня и то чувства ритма больше!", "Смотрите, %s идёт — сейчас опять об бит споткнётся!" },
                TauntsEn = new[] { "Hey %s, an actual boulder has better rhythm than you!" }
            },

            ["honey"] = new SpeciesPack
            {
                AliasesRu = new[] { "Сладкий Бит", "МС Медовик", "Золотая Капля", "Нектар-Кинг" },
                AliasesEn = new[] { "Sweet Beat", "MC Honeycomb", "Golden Drip" },
                IntrosRu = new[]
                {
                    "Сладкий на вид, %s, но в моих рифмах увязнешь намертво!",
                    "Мята-манго зарядила мой голос. Попробуй не слипнуться!",
                    "Звёздный берег пахнет мёдом — и твоим скорым провалом, %s!"
                },
                IntrosEn = new[]
                {
                    "Sweet as honey, %s, till you get stuck in my flow!",
                    "Mint Mango fueled my verse. Try not to get glued to the floor!"
                },
                MeetingsRu = new[]
                {
                    "Опять ты за моим плортом, %s? Слишком жирно будет!",
                    "Липкий реванш! На этот раз не вырвешься из моего грува!",
                    "Весь Звёздный берег гудит, как улей, %s! Защищаю пасеку!",
                    "Последняя капля мёда, %s! Перечитаешь — и я растаю сам!"
                },
                MeetingsEn = new[]
                {
                    "Back for my plorts, %s? You're getting too greedy!",
                    "Sticky rematch! You won't escape this groove twice!",
                    "Starlight Strand is buzzing like a hive, %s!",
                    "Last drop of honey, %s! Beat me and the whole hive bows!"
                },
                VersesRu = new[]
                {
                    new[] { "Янтарный блеск и соты на голове,", "Я самый ценный слайм в этой траве.", "Запах мёда манит тебя в западню,", "Я твой слабый текст в сиропе утоплю!", "Мята-манго дарит идеальный вкус,", "А на твоём баттле — сплошной конфуз!" },
                    new[] { "Липкий флоу тянется, как свежий нектар,", "На Звёздном берегу я местный суперстар.", "Все слаймы бегут за моим плортом в ряд,", "А от твоих рифм даже пчёлы грустят!", "Сладкая ловушка захлопнулась в такт,", "Ты влипла по уши — и это факт!" },
                    new[] { "Тёплый как солнце, густой как мёд,", "Каждая строчка прямо в цель идёт.", "Ты думала, я милый десерт на обед?", "Но от моих панчей потемнеет свет!", "Увязла в долях, потеряла припев,", "Король Медовик — это чистый шедевр!" }
                },
                VersesEn = new[]
                {
                    new[] { "Amber glow shining with a crown of gold,", "Sweetest little rapper in the story told.", "Mint Mango flavor in every single line,", "Sticky as syrup and twice as fine!", "You get caught in my groove, can't lift your feet,", "Glued to the floor by this honeycomb beat!" },
                    new[] { "Starlight Strand smells like victory today,", "While your shaky lyrics just melt away.", "Every slime chases the plorts I drop,", "My golden cadence is never gonna stop!", "Too sweet to handle, too slick to catch,", "You picked the wrong hive for a freestyle match!" }
                },
                WinRu = new[] { "Прилипла к полу, %s? Сладкая победа!", "Мёдом намазано — а не по зубам!" },
                WinEn = new[] { "Stuck in the honey, %s? Sweet victory!" },
                LoseRu = new[] { "Ох, растопила меня, %s... забирай на ранчо!", "Ладно, твой бит ещё слаще мяты-манго!" },
                LoseEn = new[] { "You melted my honeycomb, %s... take me home!" },
                FearRu = new[] { "Не растапливай меня панчами, %s! Сам течу в вакпак!", "Сдаюсь, %s, дарю все плорты без боя!" },
                FearEn = new[] { "Don't melt me with rhymes, %s! Pouring myself into the vacpack!" },
                TauntsRu = new[] { "У %s настолько кислый флоу, что даже мёд сворачивается!", "Липнешь к поражениям быстрее, чем к моему плорту, %s!" },
                TauntsEn = new[] { "%s has a flow so sour it curdles fresh honey!" }
            },

            ["angler"] = new SpeciesPack
            {
                AliasesRu = new[] { "Глубокий Бас", "Фонарик-МС", "Удильщик Бита", "Клёвый Рифмач" },
                AliasesEn = new[] { "Deep Sea Bass", "MC Lantern", "Angler Hook" },
                IntrosRu = new[]
                {
                    "Смотри на огонёк, %s... вспышка — и ты уже на крючке!",
                    "Из морских глубин прямо на микрофон! Выдержишь давление?",
                    "Ослеплю фонариком, а потом зачитаю до самого дна!"
                },
                IntrosEn = new[]
                {
                    "Watch the pretty light, %s... FLASH — hooked on my beat!",
                    "Straight from the deep sea to the mic. Handle the pressure!"
                },
                MeetingsRu = new[]
                {
                    "Бульк! Опять клюнула на мой фонарик, %s?",
                    "Зубастый реванш! Сегодня мой припев оглушит весь берег!",
                    "Весь риф трещит от твоего имени, %s! Но я не мелкая рыбёшка!",
                    "Последний улов, %s! Перечитаешь — и морское дно твоё!"
                },
                MeetingsEn = new[]
                {
                    "Splash! Took the bait again, %s?",
                    "Razor teeth ready — my flash is gonna stun your rhythm!",
                    "The whole reef knows your name, %s, but I'm no minnow!",
                    "Last catch of the tide, %s! Beat me and the reef yields!"
                },
                VersesRu = new[]
                {
                    new[] { "Фонарик над носом — сияет маяк,", "Ты смотришь на свет и сбиваешь такт.", "Морская курица — мой любимый пир,", "А я сегодня съем твой эфир!", "Вспышка в глаза — и ты стоишь столбом,", "Глубоководный бас накрывает как гром!" },
                    new[] { "Я выплыл с рифов, где темно и тихо,", "Но на бите я выдаю всё лихо.", "Острый прикус и светлый крючок,", "Ты попалась в сети, мой дружок!", "Плеск прибоя качает мою строку,", "Сегодня твой скилл уйдёт к маяку!" },
                    new[] { "Думаешь, я просто смешная рыбёшка?", "Подожди секунду — оглохнешь немножко.", "Мои басы тянут на самое дно,", "Твой слабенький голос не слышно давно!", "Включаю вспышку на четвёртой доле,", "Оставляю тебя в полном бессилье в поле!" }
                },
                VersesEn = new[]
                {
                    new[] { "Lantern on my head glowing bright in the dark,", "One flash of light leaves a blinding spark.", "Sea Hen for dinner, your verse for dessert,", "Deep-ocean basslines are gonna hurt!", "Hook, line, and sinker — you fell for the glow,", "Dragged to the bottom by my underwater flow!" },
                    new[] { "Rising from the tide with a toothy grin,", "Watch how a reef boss reels in the win.", "Flashbang chorus makes your timing freeze,", "While I surf every bar with oceanic ease!", "Your vacpack splashes but the hook stays tight,", "Angler owns the harbor and the mic tonight!" }
                },
                WinRu = new[] { "Попалась на крючок, %s! Вспышка и финал!", "На дно пошёл твой фристайл!" },
                WinEn = new[] { "Hook, line, and sinker, %s! Stunned by the light!" },
                LoseRu = new[] { "Фонарик погас... ладно, %s, хороший улов!", "Ты сорвалась с крючка и вынесла меня!" },
                LoseEn = new[] { "Lantern dimmed... nice catch, %s, you win!" },
                FearRu = new[] { "Прячу фонарик, не слеплю! Забирай меня, %s!", "Всё, я тихая рыбёшка — сам в вакпак заплыву!" },
                FearEn = new[] { "Turning off my light! No flash, vac me up, %s!" },
                TauntsRu = new[] { "Эй, %s, тебя даже без вспышки ослепить несложно!", "Клюёшь на каждый промах, %s! Клёвый лузер!" },
                TauntsEn = new[] { "Hey %s, you didn't even need my flash to miss every beat!" }
            },

            ["batty"] = new SpeciesPack
            {
                AliasesRu = new[] { "Вампир Бита", "Лил Бэтти", "Пещерный Эхо", "Крыло Ночи" },
                AliasesEn = new[] { "Beat Vampire", "Lil Batty", "Cave Echo" },
                IntrosRu = new[]
                {
                    "В темноте я слышу каждый твой промах, %s! Хи-хи!",
                    "Упал с потолка прямо на этот бит! Проверим твой слух?",
                    "Гранаты сладкие, пещера тёмная, а мои панчи кусачие!"
                },
                IntrosEn = new[]
                {
                    "Echolocation catches every beat you miss, %s! Hee-hee!",
                    "Dropped from the cave ceiling right onto this track!"
                },
                MeetingsRu = new[]
                {
                    "Писк! Опять ты в моей пещере, %s? Свет выключи!",
                    "Эхо разнесло весть о тебе. Сейчас проверим, кто громче!",
                    "Хватит гонять летучих, %s! В темноте я втрое злее!",
                    "Последний вылет из грота, %s! Не проиграю без боя!"
                },
                MeetingsEn = new[]
                {
                    "Squeak! Back in my cave, %s? Turn down the lights!",
                    "The cavern echoes with your name. Let's test my sonar!",
                    "Stop bullying bats, %s! In the dark I'm triple trouble!",
                    "Final flight from the grotto, %s! Bring it on!"
                },
                VersesRu = new[]
                {
                    new[] { "Вишу вниз головой и качаю грот,", "Мой ультразвук твои рифмы порвёт.", "Гранат сочный — заряжает мой клык,", "Я к ночным баттлам давно привык!", "Эхо по стенам разносит мой бас,", "Ты в темноте проиграла сейчас!" },
                    new[] { "Фиолетовые крылья, хитрый прищур,", "Я в этой пещере — главный дежурный.", "Эхолокация ловит фальшивый слог,", "Твой микрофон от стыда промок!", "Если голоден — стану в два раза быстрей,", "Беги на свет, пока я не злей!" },
                    new[] { "Пискну на первой, вдарю на третьей,", "Я самый дерзкий вампир на планете.", "В Тлеющей долине пещера — мой клуб,", "А ты на бите — обыкновенный нуб!", "Складывай крылья, гаси фонари,", "Бэтти забрал эту ночь — смотри!" }
                },
                VersesEn = new[]
                {
                    new[] { "Hanging upside down while the cavern shakes,", "My sonar catches every slip you make.", "Pomegranite juice got my vocals sharp,", "Singing like a shadow in the deep dark!", "Echoes bounce back every bar I spit,", "Your flashlight flickers while my flow stays lit!" },
                    new[] { "Purple little wings cutting through the gloom,", "Turning this cave into a concert room.", "Hungry in the dark means double the speed,", "I'm the midnight menace that you didn't need!", "No daylight saving can bail you out,", "Batty takes the crown without a single doubt!" }
                },
                WinRu = new[] { "Хи-хи! Эхо твоей боли звучит красиво, %s!", "Ночь за Бэтти! Лети на солнце греться!" },
                WinEn = new[] { "Hee-hee! The cave echoes with your defeat, %s!" },
                LoseRu = new[] { "Ой, оглушила мой сонар, %s... падаю в вакпак!", "Ладно, твоя читка реально пробила пещеру!" },
                LoseEn = new[] { "Jammed my sonar, %s... dropping straight into your vac!" },
                FearRu = new[] { "Писк! Прячусь под крыло, %s, только не читай!", "Сдаюсь, %s! Поставь мне тёмный загон, ладно?" },
                FearEn = new[] { "Squeak! Hiding under my wings, %s, just vac me!" },
                TauntsRu = new[] { "Мой сонар пищит от ужаса, когда ты подходишь, %s!", "Хи-хи, %s! Даже летучие мыши смеются в пещере!" },
                TauntsEn = new[] { "My sonar screams whenever %s walks past!" }
            },

            ["flutter"] = new SpeciesPack
            {
                AliasesRu = new[] { "Мотылёк Флоу", "Нектар-Дива", "МС Крылышко", "Порхающий Бит" },
                AliasesEn = new[] { "Moth Flow", "Nectar Diva", "MC Flutter" },
                IntrosRu = new[]
                {
                    "Порхаю легко, а жалю словами больно, %s!",
                    "Нектар Лунной росы в крови — мой голос звучит как шёлк!",
                    "Думаешь, раз я нежный мотылёк — не выдам жёсткий дисс?"
                },
                IntrosEn = new[]
                {
                    "Float like a moth, sting like a punchline, %s!",
                    "Moondew Nectar on my tongue — watch me glide over this beat!"
                },
                MeetingsRu = new[]
                {
                    "Ой, опять ты, %s? Я только пыльцу с крыльев стряхнул!",
                    "На Звёздном берегу цветы шепчут твоё имя. Проверим магию!",
                    "Нежный вид обманчив, %s! Сегодня мои крылья поднимут бурю!",
                    "Последний танец над цветами, %s! Выстоишь — покоришь нас всех!"
                },
                MeetingsEn = new[]
                {
                    "Oh, you again, %s? I just dusted off my wings!",
                    "The blossoms whisper your name. Let's test your grace!",
                    "Delicate wings, savage bars, %s! Watch this storm!",
                    "Final dance over the flowers, %s! Show me your best!"
                },
                VersesRu = new[]
                {
                    new[] { "Золотые крылья режут ночной бриз,", "Мой плавный флоу — это чистый каприз.", "Лунный нектар пью с высоких цветков,", "А тебя разнесу без лишних слов!", "Ты машешь пушкой, но я парю выше,", "Мой лёгкий бит даже звёзды слышат!" },
                    new[] { "Порхаю в такт, не касаясь земли,", "Твои тяжёлые строчки в траву полегли.", "Я редкий гость у цветущих ветвей,", "И в каждом слоге в сто раз нежней!", "Но не обманывайся этим теплом,", "Сейчас мой куплет накроет как гром!" },
                    new[] { "Пыльца искрится под лунным лучом,", "Твои попытки здесь ни при чём.", "Грация, ритм и воздушный полёт —", "В этом баттле тебя никто не спасёт!", "Ещё один взмах — и побит твой рекорд,", "Порхающий стиль забирает аккорд!" }
                },
                VersesEn = new[]
                {
                    new[] { "Golden wings gliding on the starlight breeze,", "Delivering velvet bars with effortless ease.", "Sipping Moondew Nectar from the blossoms high,", "While your heavy footsteps can't touch the sky!", "Soft as silk, yet my rhythm cuts clean,", "Prettiest knockout you have ever seen!" },
                    new[] { "Pollen sparkles as I dance on the snare,", "Your vacpack swings at the empty air.", "Grace in every measure, poison in the hook,", "You're reading clumsy lines from a dusty book!", "One more flutter and the battle is mine,", "Watch a fragile moth completely outshine!" }
                },
                WinRu = new[] { "Изящно и без усилий, %s! Порхаю дальше!", "Красота и ритм победили!" },
                WinEn = new[] { "Effortless grace, %s! Fluttering away with the win!" },
                LoseRu = new[] { "Ах, какая подача, %s! Складываю крылышки...", "Ладно, только найди мне нектар на ранчо!" },
                LoseEn = new[] { "Such artistry, %s! Folding my wings... got any nectar?" },
                FearRu = new[] { "Не сдувай пыльцу своим флоу, %s! Лечу в вакпак!", "Сдаюсь, %s, ты слишком холодна для моих крыльев!" },
                FearEn = new[] { "Don't blow the dust off my wings, %s! Flying right in!" },
                TauntsRu = new[] { "Фи, %s, у тебя грация как у каменного ларго!", "Порхаю мимо и хихикаю над твоим ритмом, %s!" },
                TauntsEn = new[] { "My word, %s, you've got the rhythm of a falling crate!" }
            },

            ["fire"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Пепел", "Огненный Панч", "Искра-Бит", "Жаркий Флоу" },
                AliasesEn = new[] { "MC Ash", "Fire Punch", "Ember Flow" },
                IntrosRu = new[]
                {
                    "Осторожней, %s — мои куплеты горят жарче лавы!",
                    "Питаюсь пеплом, а на ужин сожгу твой микрофон!",
                    "Устроим прожарку прямо в инсинераторе, %s?"
                },
                IntrosEn = new[]
                {
                    "Careful, %s — my bars burn hotter than magma!",
                    "I eat pure ash, and tonight I'm roasting your mic!"
                },
                MeetingsRu = new[]
                {
                    "Пшш! Опять ты, %s? Воду убери, давай честно на бите!",
                    "Раздуваю пламя! Сегодня твой лёд точно растает!",
                    "Вся лава кипит от твоих побед, %s! Пора тебя поджарить!",
                    "Последняя искра, %s! Потушишь меня — признаем тебя королевой холода!"
                },
                MeetingsEn = new[]
                {
                    "Tss! Back again, %s? Put the water away and spit!",
                    "Fanning the flames! Your cold flow melts tonight!",
                    "The magma's boiling over your streak, %s!",
                    "Final ember, %s! Freeze me and Fire Slimes bow down!"
                },
                VersesRu = new[]
                {
                    new[] { "Живу в корыте с золой и огнём,", "Мой бит пылает и ночью, и днём.", "Ты хочешь холодный абсолютный ноль?", "А я подкину в костёр ещё боль!", "Искры летят от каждой строки,", "Убирай от меня свои руки, беги!" },
                    new[] { "Я маленькое пламя, но жгу как вулкан,", "Твой микрофон превратится в туман.", "Подсыпь мне пепла — и выдам куплет,", "Горячее трека на острове нет!", "Шипишь как вода на горячем стекле,", "Ты проиграла в моей же золе!" },
                    new[] { "Красный и яркий, как уголь в печи,", "Если не тянешь — просто молчи.", "Тлеющая долина — мой родной дом,", "Я зажигаю куплеты огнём!", "Мой термометр всегда на плюс сто,", "Перечитать меня не сможет никто!" }
                },
                VersesEn = new[]
                {
                    new[] { "Living in the ash trough, glowing bright red,", "Dropping scorching lyrics right over your head.", "You want Absolute Zero, I'm bringing the flame,", "Melting every syllable out of your name!", "Sparks fly high on the fourth downbeat,", "Step out the kitchen if you can't take heat!" },
                    new[] { "Tiny little ember with a volcanic core,", "Setting every measure ablaze on the floor.", "Feed me some ash and I'll torch the whole track,", "Turning your vacpack straight into black!", "Hiss like steam when you miss your rhyme,", "Fire Slime cooking you right on time!" }
                },
                WinRu = new[] { "Поджарил тебя до корочки, %s!", "Вот это прожарка! Где твой холод?!" },
                WinEn = new[] { "Roasted to a crisp, %s! Where's your chill now?!" },
                LoseRu = new[] { "Пшшш... потушила меня ледяным флоу, %s!", "Ой, замёрз! Только посади меня в золу!" },
                LoseEn = new[] { "Tsss... your cold bars snuffed my flame, %s!" },
                FearRu = new[] { "Не морозь меня, %s! Сам прыгаю в корыто с пеплом!", "Ой, холодно! Сдаюсь без единой искры!" },
                FearEn = new[] { "Too cold, %s! Don't freeze me, jumping straight into the ash!" },
                TauntsRu = new[] { "Ха, %s! От твоей читки даже костёр тухнет от скуки!", "Пепла подкинь, %s — хоть что-то полезное сделаешь!" },
                TauntsEn = new[] { "Ha, %s! Your flow is so dry it puts out campfires!" }
            },

            ["rad"] = new SpeciesPack
            {
                AliasesRu = new[] { "Радиоактивный MC", "Уран-235", "Зелёный Фон", "Изотоп-Бит" },
                AliasesEn = new[] { "Radioactive MC", "Uranium-235", "Green Aura" },
                IntrosRu = new[]
                {
                    "Счётчик Гейгера зашкаливает? Это от моего флоу, %s!",
                    "Подходи в ауру, %s — если выдержишь дозу рифм!",
                    "Прямиком из классики SR1 с ядерным басом! Погнали!"
                },
                IntrosEn = new[]
                {
                    "Geiger counter screaming? That's my flow, %s!",
                    "Step inside the green aura if you can handle the rads!"
                },
                MeetingsRu = new[]
                {
                    "Тик-тик-тик! Опять ты, %s? Свинцовый жилет надела?",
                    "Фон растёт! Прошлый раз был полураспад, щас будет цепная реакция!",
                    "Аура на максимум, %s! Весь берег светится от нашей схватки!",
                    "Критическая масса, %s! Вынесешь меня — и реактор заглушен!"
                },
                MeetingsEn = new[]
                {
                    "Tick-tick! Back again, %s? Hope you brought lead!",
                    "Radiation spiking — last time was warm-up, now it's fission!",
                    "Aura maxed out, %s! The whole strand is glowing green!",
                    "Critical mass, %s! Beat me and we shut the core down!"
                },
                VersesRu = new[]
                {
                    new[] { "Зелёная аура — мой личный прожектор,", "Внутри меня крутится атомный вектор.", "Постоишь рядом — закружится взгляд,", "Мои строчки бьют на сто мегаватт!", "Ока-ока в пузе, энергия прёт,", "Кто полезет без защиты — сразу упадёт!" },
                    new[] { "Счётчик трещит, как виниловый бит,", "Мой ядерный флоу сквозь стены пробит.", "Я легенда из первой части игры,", "Мои куплеты опасней жары!", "Радиация капает в каждый такт,", "Что ты сляжешь на ранчо — стопудовый факт!" },
                    new[] { "Свечусь в темноте кислотным огнём,", "Мы этот остров с битом разнесём.", "Твоя шкала здоровья мигает красным,", "Спорить со мной было делом напрасным!", "Плутоний в груди, изоляция ноль,", "Я — ядерный король, а ты просто ноль!" }
                },
                VersesEn = new[]
                {
                    new[] { "Green neon aura is my spotlight ring,", "Atomic reaction every time I sing.", "Stand too close and your meter turns red,", "Hundred megawatts shaking up your head!", "Oca-Oca fuel keeping fission alive,", "Only top MCs are gonna survive!" },
                    new[] { "Geiger counter clicking like a hi-hat snare,", "Classic SR1 legend floating in the air.", "Radioactive punchlines piercing your suit,", "While your off-beat rhymes go completely mute!", "Half-life zero for your shaky flow,", "Watch the reactor put on a show!" }
                },
                WinRu = new[] { "Получила дозу, %s? Беги на ранчо отлёживаться!", "Атомная победа! Счётчик зашкалил!" },
                WinEn = new[] { "Rad meter maxed, %s! Back to the ranch to recover!" },
                LoseRu = new[] { "Ты пробила мой щит... фон падает до нуля, %s!", "Вот это охлаждение реактора! Забирай!" },
                LoseEn = new[] { "Core cooled down to zero... respect, %s!" },
                FearRu = new[] { "Выключаю ауру, %s! Только не новый дисс!", "Заглушил реактор! Засасывай, не облучу!" },
                FearEn = new[] { "Shutting off my aura, %s! No more rads, vac me!" },
                TauntsRu = new[] { "Эй, %s, от твоих рифм фонит хуже, чем от моей ауры!", "Тик-тик-тик... это счётчик твоих поражений, %s!" },
                TauntsEn = new[] { "Hey %s, your rhymes are more toxic than my aura!" }
            },

            // ======================== TIER 3 (6 lines, 2 rounds, 3 wins) ========================
            ["boom"] = new SpeciesPack
            {
                AliasesRu = new[] { "Тротил-MC", "Бумовый Взрыв", "Детонатор", "Пиро-Бит" },
                AliasesEn = new[] { "TNT-MC", "Boom Blast", "Detonator" },
                IntrosRu = new[]
                {
                    "Тик-так, %s! Успеешь дочитать до взрыва?!",
                    "Сейчас бахнет так, что все загоны задрожат!",
                    "Трещины светятся — значит, микрофон сейчас взорвётся!"
                },
                IntrosEn = new[]
                {
                    "Tick-tock, %s! Can you finish before I blow?!",
                    "Bout to drop a blast that rattles every corral!"
                },
                MeetingsRu = new[]
                {
                    "Снова ты, %s? Фитиль ещё тлеет — погнали второй заход!",
                    "В прошлый раз была хлопушка. Сегодня будет настоящий фейерверк!",
                    "Порох сухой, трещины алые, %s! Разнесу тебя по кусочкам!",
                    "Финальная детонация, %s! Выдержишь ударную волну — я твой!"
                },
                MeetingsEn = new[]
                {
                    "Back again, %s? Fuse is still lit — round two!",
                    "Last time was a sparkler. Tonight it's dynamite!",
                    "Cracks glowing crimson, %s! Brace for shockwaves!",
                    "Final detonation, %s! Survive this blast and I yield!"
                },
                VersesRu = new[]
                {
                    new[] { "Светятся трещины — значит пора,", "Сейчас взорвётся моя детвора.", "Твой куплет сырой, как бочка с водой,", "А я поджигаю весь берег собой!", "Раз, два, три — и пошла детонация,", "Прячься за скалы, тут нет эвакуации!" },
                    new[] { "Ударная волна сносит всё со скалы,", "Мои басы громче твоей похвалы.", "Хочешь мой плорт? Сначала выдержи жар,", "Я главный пироман, и я начинаю пожар!", "Если промажешь — улетишь на ранчо,", "Сегодня будет громко, не выйдет иначе!" },
                    new[] { "Курочка-тернистая — мой любимый заряд,", "После обеда мои панчи гремят.", "Задержка три секунды — и снова БА-БАХ,", "Твоя уверенность рассыпалась в прах!", "Не подходи близко без брони на груди,", "Мой взрывной припев уже на пути!" }
                },
                VersesEn = new[]
                {
                    new[] { "Glowing bright cracks mean it's time to ignite,", "Bout to blow the roof off the island tonight.", "Your lyrics are soggy, my fuse burns fast,", "One wrong syllable and you're caught in the blast!", "Three, two, one — feel the bassline shake,", "Boom Slime leaving crater marks in my wake!" },
                    new[] { "Shockwave hits hard, sends you flying away,", "Nobody survives when I detonate the play.", "Briar Hen fuel keeps the fireworks loud,", "While your tiny voice disappears in the cloud!", "Miss one beat and you're back at the base,", "Explosion of rhymes right here in your face!" }
                },
                WinRu = new[] { "БУМ! Разлетелись твои рифмы по всему острову, %s!", "Детонация прошла успешно!" },
                WinEn = new[] { "BOOM! Scattered your rhymes across the valley, %s!" },
                LoseRu = new[] { "Пшш... фитиль потух. Ты круче, %s!", "Обезвредила меня одним куплетом... забирай!" },
                LoseEn = new[] { "Fizzle... you defused my fuse, %s! Take me!" },
                FearRu = new[] { "Не взрываюсь, честно, %s! Только не дисси!", "Тушу фитиль! Я тихий, засасывай скорее!" },
                FearEn = new[] { "No booming, I swear, %s! Fuse out, vac me!" },
                TauntsRu = new[] { "БАХ! Ой, прости %s, это не я взорвался — это твой рейтинг!", "Тик-так, %s! От твоей читки даже фитиль гаснет!" },
                TauntsEn = new[] { "BOOM! Oh sorry %s, that was just your reputation exploding!" }
            },

            ["crystal"] = new SpeciesPack
            {
                AliasesRu = new[] { "Алмазный Шип", "Кристалл-MC", "Острая Грань", "Кварц-Флоу" },
                AliasesEn = new[] { "Diamond Spike", "Crystal MC", "Sharp Facet" },
                IntrosRu = new[]
                {
                    "По полу растут шипы, %s — наступишь мимо бита и ой!",
                    "Я прозрачный, как твои отмазки, но режу как алмаз!",
                    "Кристальный звон и ледяной блеск — попробуй не порезаться!"
                },
                IntrosEn = new[]
                {
                    "Crystal spikes on the floor, %s — one misstep hurts!",
                    "Clear as quartz, sharp as diamonds. Let's cut this beat!"
                },
                MeetingsRu = new[]
                {
                    "Опять ты, %s? Воду принесла? На бите вода не спасёт!",
                    "Вырастил новые кристаллы специально под твой куплет!",
                    "Вулканические пещеры звенят от ярости, %s! Береги ноги!",
                    "Последний алмазный рубеж, %s! Разобьёшь — мы твои!"
                },
                MeetingsEn = new[]
                {
                    "Back again, %s? Splash water all you want, my flow stays sharp!",
                    "Grew a fresh patch of spikes just for your verse!",
                    "The crystal caves ring loud, %s! Watch your step!",
                    "Final diamond stand, %s! Shatter me and we bow!"
                },
                VersesRu = new[]
                {
                    new[] { "Фиолетовый кварц вырастает из пола,", "Для твоих ботинок плохая здесь школа.", "Странный лук хрустит — это мой перекус,", "А в моих куплетах отточенный вкус!", "Каждая рифма — как острый кристалл,", "Ты ещё не начала, а ритм уже пал!" },
                    new[] { "Переливаюсь в пещере, как драгоценный клад,", "Мой голос звенит на тысячи ватт.", "Плеснёшь водой — шипы пропадут,", "Но мои панчи тебя всё равно найдут!", "Твёрже алмаза моя подача,", "Сегодня на бите не жди удачи!" },
                    new[] { "Раз, два — поле в шипах вокруг,", "Ты кружишь на месте, замкнулся круг.", "Твой вакпак бессилен, пока я блещу,", "Ни одной ошибки тебе не прощу!", "Хрустальный бит режет воздух в клочья,", "Победа моя — и это точно!" }
                },
                VersesEn = new[]
                {
                    new[] { "Violet spikes erupting straight from the ground,", "Every beat I drop has a crystalline sound.", "Odd Onion crunching keeps my energy high,", "While your awkward lines just fracture and die!", "Splash all the water you want on my feet,", "Nothing can dissolve this diamond-hard beat!" },
                    new[] { "Facet by facet, gleaming sharp in the cave,", "No fancy vacpack is gonna save.", "Step off the rhythm and you're walking on glass,", "Crystal Slime schooling you right in this class!", "Cleanest reflection, razor-edge hook,", "Shattered your confidence with just one look!" }
                },
                WinRu = new[] { "Порезалась об мой флоу, %s? Блестяще!", "Чистый алмаз против битого стекла!" },
                WinEn = new[] { "Cut yourself on my facets, %s? Brilliant!" },
                LoseRu = new[] { "Ох, треснула моя броня... блестяще, %s!", "Ты чище самого дорогого бриллианта — сдаюсь!" },
                LoseEn = new[] { "You cracked my crystal... dazzling flow, %s!" },
                FearRu = new[] { "Прячу шипы, %s! Не бей по стеклу, сам залезу!", "Ой, только не алмазный дисс! Я мирный!" },
                FearEn = new[] { "Hiding my spikes, %s! Don't shatter me, vac me up!" },
                TauntsRu = new[] { "Осторожней, %s, твоя самооценка и так хрупче кристалла!", "Дзинь-дзинь! Это твои шансы на победу разбились, %s!" },
                TauntsEn = new[] { "Careful %s, your ego's more fragile than a wet crystal!" }
            },

            ["hunter"] = new SpeciesPack
            {
                AliasesRu = new[] { "Тень Засады", "Невидимый Клык", "Хантер-Х", "Ночной Хищник" },
                AliasesEn = new[] { "Ambush Shadow", "Invisible Fang", "Hunter-X" },
                IntrosRu = new[]
                {
                    "Я был прямо за твоей спиной, %s. Теперь ты под прицелом бита!",
                    "Улыбка в темноте — это всё, что ты увидишь перед проигрышем!",
                    "Прыжок из невидимости прямо на первую долю! Готова?"
                },
                IntrosEn = new[]
                {
                    "I was right behind you, %s. Now you're locked in my sights!",
                    "A glowing grin in the dark is all you'll see before you lose!"
                },
                MeetingsRu = new[]
                {
                    "Шшш... опять ты, %s? На этот раз я точно не выдам себя!",
                    "Улыбка шире, когти острее — охота на тебя только началась!",
                    "Ты перехитрила наших разведчиков, %s. Но меня не поймаешь!",
                    "Последняя засада в лесу, %s! Засечёшь мой бит — мы твои!"
                },
                MeetingsEn = new[]
                {
                    "Shh... you again, %s? Won't blow my cover this time!",
                    "Wider grin, sharper claws — the hunt is back on!",
                    "You outsmarted our scouts, %s, but not the alpha!",
                    "Final ambush in the woods, %s! Catch my beat and we yield!"
                },
                VersesRu = new[]
                {
                    new[] { "Пропал из виду — и снова на сцене,", "Читаю из тени, ломаю колени.", "Твоя реакция медленней улитки,", "Напрасно считаешь свои попытки!", "Клыки наготове, прицел на успех,", "В лесу сегодня останется смех!" },
                    new[] { "Ты смотришь по сторонам, но я уже близко,", "Моя подача как хищная киска.", "Кокорык на ужин, а ты на десерт,", "Под этим битом окончен концерт!", "Я невидимка, но слышен везде,", "Ты тонешь в ритме, как в тёмной воде!" },
                    new[] { "Только глаза блестят из кустов,", "Мой тихий куплет к атаке готов.", "Покорми меня вовремя — стану ручным,", "Но на баттле я буду предельно злым!", "Шаг влево, шаг вправо — ты снова в тени,", "Сегодня охотник тебя обогнал, взгляни!" }
                },
                VersesEn = new[]
                {
                    new[] { "Vanish from sight, then I strike on the snare,", "Floating like a phantom right out of thin air.", "Roostro for dinner, your verse for a snack,", "Ambush from behind on this midnight track!", "Only my glowing eyes left in the trees,", "Hunter on the mic brings you down to your knees!" },
                    new[] { "You're spinning around trying to track my sound,", "Silent paws stepping without touching the ground.", "Feed me or face me, you're already late,", "Stepped in my snare and you sealed your own fate!", "Invisible menace with a lethal bite,", "The predator takes the whole forest tonight!" }
                },
                WinRu = new[] { "Охота удалась, %s. Иди тренируй слух!", "Исчезаю в тумане с твоей победой!" },
                WinEn = new[] { "Hunt complete, %s. Go train your ears!" },
                LoseRu = new[] { "Выхожу из тени... ты меня засекла, %s!", "Ладно, %s, вот это реакция! Убираю когти!" },
                LoseEn = new[] { "Stepping out of stealth... you caught me clean, %s!" },
                FearRu = new[] { "Я тут, я видимый, %s! Пожалуйста, не читай!", "Больше не прячусь! Засасывай, только без баттла!" },
                FearEn = new[] { "I'm right here, totally visible, %s! Please don't spit!" },
                TauntsRu = new[] { "Бу! Ха-ха, видела бы ты своё лицо, %s!", "Прятаться от тебя даже неинтересно, %s — ты сама мимо пройдёшь!" },
                TauntsEn = new[] { "Boo! Haha, you jump every time, %s — easy prey!" }
            },

            ["ringtail"] = new SpeciesPack
            {
                AliasesRu = new[] { "Хитрый Енот", "Каменный Плут", "Рингтейл-MC", "Ночной Вор" },
                AliasesEn = new[] { "Sly Bandit", "Stone Statue", "Ringtail MC" },
                IntrosRu = new[]
                {
                    "Днём я статуя, %s, а сейчас украду твой бит и все плорты!",
                    "Хитрая ухмылка и полосатый хвост — держи карманы, %s!",
                    "Я съем всё на поляне, а потом и твой микрофон!"
                },
                IntrosEn = new[]
                {
                    "Statue by day, mic thief by night — watch your pockets, %s!",
                    "Sly grin, striped tail — bout to steal your whole show!"
                },
                MeetingsRu = new[]
                {
                    "Хе-хе, опять ты, %s? Прикинулся камнем — не сработало!",
                    "В прошлый раз я просто притворялся статуей! Щас покажу трюк!",
                    "Все еноты Порошковой бухты в деле, %s! Заберу твои очки!",
                    "Последняя афера, %s! Раскусишь меня — сам окаменею в загоне!"
                },
                MeetingsEn = new[]
                {
                    "Hehe, you again, %s? Playing statue didn't fool you huh?",
                    "Last time was a decoy! Watch this real heist on the beat!",
                    "Every bandit on the island is watching, %s!",
                    "Final heist, %s! Catch me out and I'll go straight!"
                },
                VersesRu = new[]
                {
                    new[] { "Днём прикинусь камнем, не моргну и глазом,", "А ночью заберу всю твою базу разом.", "Полосатый хвост и бандитская маска,", "Для тебя этот баттл — не добрая сказка!", "Ем без остановки, даже когда сыт,", "А твой слабый текст в моей пасти скрыт!" },
                    new[] { "Хитрый как лиса, но с лицом енота,", "Обмануть ранчера — любимая работа.", "Ты думала, я статуя в тени у скалы?", "Сюрприз, Беатрикс — получай панчи злы!", "Мои рифмы скользкие, как ночной побег,", "Оставляю тебя тут без сил и без денег!" },
                    new[] { "Ухмылка до ушей, за пазухой твой плорт,", "Рингтейл на бите — это чёрный спорт.", "Солнце село — и включился мой мотор,", "Ты проиграла этот хитрый спор!", "Можешь звать охрану, можешь звать котов,", "А я уже сбежал с кучей новых строф!" }
                },
                VersesEn = new[]
                {
                    new[] { "Stone cold statue when the sun's in the sky,", "Midnight bandit when the moon rides high.", "Striped tail swishing with a mischievous grin,", "I'll eat all your fruit and I'll steal your win!", "Never get full even after a feast,", "Ringtail on the track is a sneaky beast!" },
                    new[] { "Thought I was a garden rock sitting in the shade?", "Surprise, Beatrix — look at the trap I laid!", "Quick little paws snatch the beat right away,", "Leaving you speechless with nothing to say!", "Mask on my face and a pocket full of gold,", "Slickest little crook in the stories told!" }
                },
                WinRu = new[] { "Хе-хе! Увёл победу прямо из-под носа, %s!", "Классическое ограбление на бите!" },
                WinEn = new[] { "Hehe! Stole the win right under your nose, %s!" },
                LoseRu = new[] { "Попался с поличным... ладно, %s, всё возвращаю!", "Окей-окей, прикидываюсь камнем — забирай!" },
                LoseEn = new[] { "Caught red-handed... okay %s, turning to stone, take me!" },
                FearRu = new[] { "Я камень! Просто статуя! Не читай мне, %s!", "Сдаюсь, %s, ничего не крал, сам в вакпак лезу!" },
                FearEn = new[] { "I'm just a statue! Don't look, don't rap, vac me, %s!" },
                TauntsRu = new[] { "Хе-хе, %s! У тебя даже украсть нечего — ритма-то нет!", "Днём я камень, но даже камень двигается лучше тебя, %s!" },
                TauntsEn = new[] { "Hehe, %s! Nothing worth stealing — you got zero rhythm!" }
            },

            ["twin"] = new SpeciesPack
            {
                AliasesRu = new[] { "Дуэт Близнецов", "Двойной Флоу", "Твин-Бит", "Два-в-Одном" },
                AliasesEn = new[] { "Twin Duo", "Double Flow", "MC Gemini" },
                IntrosRu = new[]
                {
                    "Нас двое на один микрофон, %s — готовься к двойному удару!",
                    "— Привет, %s! — Пока, %s! Стерео-дисс в два голоса!",
                    "Серый лабиринт прислал нас вдвоём. Потянешь дуэт?"
                },
                IntrosEn = new[]
                {
                    "Two voices on one mic, %s — ready for stereo trouble?",
                    "Hi %s! Bye %s! Double trouble from the Grey Labyrinth!"
                },
                MeetingsRu = new[]
                {
                    "Два раза в одну воронку, %s? Щас удвоим скорость!",
                    "Один за ритм, второй за панчи — в этот раз не уйдёшь!",
                    "Синхрон на сто процентов, %s! Двоих сразу не перечитаешь!",
                    "Последний дуэт, %s! Победишь нас — оба хором сдадимся!"
                },
                MeetingsEn = new[]
                {
                    "Double rematch, %s? We're doubling the tempo too!",
                    "One holds the rhythm, one drops the roast — no escape!",
                    "Synced at 100%, %s! You can't out-rap a stereo pair!",
                    "Final duet, %s! Beat us and we both surrender in harmony!"
                },
                VersesRu = new[]
                {
                    new[] { "Слева один голос, справа второй,", "Наш стерео-флоу затмевает прибой.", "Полярная вишня — двойной витамин,", "Ты тут одна, а наш тандем един!", "Синхронно на первой, вдвоём на четвёртой,", "Твой слабенький куплет уже полумёртвый!" },
                    new[] { "Я начинаю — а брат продолжает,", "Наш двойной куплет всё вокруг поражает.", "Из Серого лабиринта мы вышли вдвоём,", "И вдвоём этот бит до конца заберём!", "В глазах у тебя уже двоится ритм,", "Близнецы задают недоступный алгоритм!" },
                    new[] { "Две улыбки, два голоса, один общий такт,", "Что ты проиграешь — двойной это факт.", "Блестим как созвездие в тишине стен,", "Для твоего вакпака тут полный плен!", "Один — в левое ухо, другой — прямо в лоб,", "От нашей подачи тебя бросит в озноб!" }
                },
                VersesEn = new[]
                {
                    new[] { "Left side hits first, then the right side chimes,", "Stereo synergy doubling every rhyme.", "Polar Cherry fuel keeps our harmony tight,", "Two against one on the stage tonight!", "Synced on the kick and locked on the snare,", "Twin Slimes ruling the labyrinth air!" },
                    new[] { "I start the bar — and my twin brings the hook,", "You're seeing double everywhere that you look.", "Born in the Grey Labyrinth, sparkling bright,", "Splitting your focus till you lose the fight!", "Two grins glowing, one unstoppable flow,", "Twice the rhythm and twice the show!" }
                },
                WinRu = new[] { "Двойная победа! Два-ноль в нашу пользу, %s!", "Стерео-разнос! Попробуй ещё!" },
                WinEn = new[] { "Double victory! Two-to-zero, %s!" },
                LoseRu = new[] { "Ого... вынесла обоих сразу, %s!", "Ладно-ладно, хором сдаёмся — забирай!" },
                LoseEn = new[] { "Whoa... knocked out both of us at once, %s!" },
                FearRu = new[] { "Оба в шоке! Не читай, %s, лезем в вакпак хором!", "— Бежим! — Поздно, сдаёмся оба!" },
                FearEn = new[] { "Both of us surrender! Don't spit, %s, vac us together!" },
                TauntsRu = new[] { "— Смотри, %s идёт! — Ха-ха, опять в одну калитку проиграет!", "Два голоса — и оба смеются над твоим флоу, %s!" },
                TauntsEn = new[] { "Look, it's %s! Both of us are laughing in stereo!" }
            },

            ["sloomber"] = new SpeciesPack
            {
                AliasesRu = new[] { "Сонный Бас", "МС Дрёма", "Лил Подушка", "Колыбельный Кинг" },
                AliasesEn = new[] { "Sleepy Bass", "MC Snooze", "Dreamy Flow" },
                IntrosRu = new[]
                {
                    "Зев... %s, разбудила меня зря — сейчас усыплю тебя рифмой...",
                    "Облачко сна накрывает поляну... не усни на второй доле, %s!",
                    "Я читаю во сне — и всё равно ровнее тебя!"
                },
                IntrosEn = new[]
                {
                    "Yawn... woke me up for this, %s? Bout to put your flow to sleep...",
                    "Dream cloud drifting in — try not to nap on the downbeat!"
                },
                MeetingsRu = new[]
                {
                    "Хрр... опять ты, %s? Дай досмотреть сон про победу!",
                    "Протёр глаза — теперь я бодрый, а вот ты щас захрапишь!",
                    "Ты разбудила весь Сонный зал, %s! Включаю кошмарный бит!",
                    "Последняя колыбельная, %s! Выстоишь — пойду спать в твой загон!"
                },
                MeetingsEn = new[]
                {
                    "Zzz... you again, %s? Let me finish my dream!",
                    "Eyes half open now — and I'm still smoother than you!",
                    "You woke up the whole Dreamland, %s! Nightmare verse incoming!",
                    "Final lullaby, %s! Stay awake and I'll nap in your corral!"
                },
                VersesRu = new[]
                {
                    new[] { "Облако дрёмы плывёт надо мной,", "Мой тихий флоу уносит покой.", "Я с закрытыми глазами попадаю в такт,", "А ты зеваешь в микрофон — и это факт!", "Пухлый как подушка, мягкий как плед,", "Но в этом сне тебе пощады нет!" },
                    new[] { "Кэнди-курочка снилась всю ночь,", "А ты пришла и гонишь сон прочь.", "Ладно, %s, получай колыбельный дисс,", "Твой слабый ритм уже поехал вниз!", "Раз овечка, два — ты мимо бита,", "Спи спокойно, карта твоя бита!" },
                    new[] { "Лоу-фай вайб и облачный грув,", "Я на расслабоне делаю лучший мув.", "Пока ты суетишься и жмёшь вакпак,", "Я лёжа на облаке держу весь такт!", "Баю-бай, ранчер, гаси свой свет,", "У Сонного слайма промахов нет!" }
                },
                VersesEn = new[]
                {
                    new[] { "Floating on a cloud of lavender haze,", "Spitting lo-fi bars in a dreamy daze.", "Eyes half shut and I still ride the snare,", "While you stumble awake in the midnight air!", "Soft as a pillow, smooth as a dream,", "Rocking your verse like a gentle stream!" },
                    new[] { "Candied Hen visions drifting through my head,", "Woke me from my nap, now you're wishing you fled.", "Count one sheep, two sheep — you missed the cue,", "Lullaby knockout coming straight for you!", "Chillest little boss on the labyrinth floor,", "Goodnight, Beatrix — you can't take any more!" }
                },
                WinRu = new[] { "Спокойной ночи, %s... зев... слишком легко!", "Убаюкал твой флоу до самого утра!" },
                WinEn = new[] { "Sweet dreams, %s... yawn... too easy!" },
                LoseRu = new[] { "Ого, аж проснулся от такого холода, %s! Забирай!", "Ладно, в твоём загоне хотя бы посплю..." },
                LoseEn = new[] { "Whoa, that cold flow woke me right up, %s! Take me!" },
                FearRu = new[] { "Зев... не читай, %s, я сам в тёплый загон спать пойду!", "Слишком громко и круто... сдаюсь, хрр..." },
                FearEn = new[] { "Yawn... too cold, %s, I'll just go nap in your vacpack!" },
                TauntsRu = new[] { "Зев... %s, твои куплеты лучше любого снотворного!", "Хрр... разбудите меня, когда %s научится попадать в бит..." },
                TauntsEn = new[] { "Yawn... %s, your verses cure insomnia instantly!" }
            },

            ["quantum"] = new SpeciesPack
            {
                AliasesRu = new[] { "Квантовый Парадокс", "Шрёдингер-МС", "Фазовый Сдвиг", "Призрак Бита" },
                AliasesEn = new[] { "Quantum Paradox", "MC Schrodinger", "Phase Shift" },
                IntrosRu = new[]
                {
                    "Я и здесь, и не здесь, %s — посмотрим, попадёшь ли в мой тайминг!",
                    "В другой реальности ты уже проиграла, %s!",
                    "Прохожу сквозь стены загона и сквозь твою защиту!"
                },
                IntrosEn = new[]
                {
                    "I'm here and not here, %s — try hitting my timeline!",
                    "In ninety-nine other realities, you already lost!"
                },
                MeetingsRu = new[]
                {
                    "Дежавю, %s? В параллельном мире победил я — исправим это здесь!",
                    "Голодный квантовый проходит сквозь любые барьеры. Держись!",
                    "Сдвиг фазы на полную, %s! Все мои двойники вышли на бит!",
                    "Коллапс реальности, %s! Победишь здесь — и во всех мирах я твой!"
                },
                MeetingsEn = new[]
                {
                    "Deja vu, %s? In timeline B I crushed you — let's fix timeline A!",
                    "Hungry Quantum walks through walls and weak defenses!",
                    "Full phase shift, %s! Every ghost copy is on the mic!",
                    "Wave collapse, %s! Win here and every reality bows!"
                },
                VersesRu = new[]
                {
                    new[] { "Двойник слева, двойник справа,", "Моя суперпозиция — чистая слава.", "Фазовый лимон заряжает мой бит,", "В любой вселенной я буду элит!", "Сквозь стены загона прохожу налегке,", "Ты держишь пустоту в дрожащей руке!" },
                    new[] { "Мерцаю жёлтым, и вот я за спиной,", "Не уследишь за квантовой волной.", "То ли я в корале, то ли уже на воле,", "А ты застряла на второй своей доле!", "Кот Шрёдингера слушает мой припев,", "Твой провал предсказан без лишних слов!" },
                    new[] { "Прыгну в будущее, вернусь с куплетом,", "Свет мой ярче любого дуэта.", "Кисло-лимонный взрыв в твоих ушах,", "Учёные спорят, а ты уже в слезах!", "Парадокс времени сломал твой такт,", "Квантовый король — это точный факт!" }
                },
                VersesEn = new[]
                {
                    new[] { "Ghost on the left, phantom on the right,", "Superposition glowing golden and bright.", "Phase Lemon fuel keeps my timeline bent,", "Leaving you guessing where the real beat went!", "Walk right through corral walls when I'm fed up,", "You're holding empty air in your vacpack cup!" },
                    new[] { "Jump to the future, come back with a hook,", "Bending the rules of the physics textbook.", "Schrodinger's slime — both winning and crowned,", "While your shaky cadence falls to the ground!", "One phase shift and your rhythm's undone,", "In every dimension, Quantum's number one!" }
                },
                WinRu = new[] { "Коллапс волны не в твою пользу, %s!", "Во всех вселенных бит за мной!" },
                WinEn = new[] { "Wave function collapsed against you, %s!" },
                LoseRu = new[] { "Во всех ста реальностях ты вынесла меня, %s...", "Ладно, фиксирую позицию — засасывай!" },
                LoseEn = new[] { "Across a hundred timelines you still cooked me, %s..." },
                FearRu = new[] { "Я остаюсь в этой реальности, %s, лезу в трубу!", "Не телепортируюсь! Только не читай мне дисс!" },
                FearEn = new[] { "Staying right in this timeline, %s — vac me in!" },
                TauntsRu = new[] { "Я заглянул в тысячу миров, %s — ты проигрываешь во всех!", "Даже мой призрак-двойник держит бит ровнее тебя, %s!" },
                TauntsEn = new[] { "Checked a thousand realities, %s — you flopped in every single one!" }
            },

            ["mosaic"] = new SpeciesPack
            {
                AliasesRu = new[] { "Стеклянный Призматик", "Радужный Осколок", "Мозаика-МС", "Витраж-Бит" },
                AliasesEn = new[] { "Glass Prismatic", "Rainbow Shard", "Mosaic MC" },
                IntrosRu = new[]
                {
                    "Ослеплю тебя бликом, а потом добью строчкой, %s!",
                    "Сотня граней, тысяча цветов — держи солнечный удар!",
                    "Осторожней с огненными искрами — мой бит жжёт как стекло!"
                },
                IntrosEn = new[]
                {
                    "Blind you with a glint, finish you with a bar, %s!",
                    "A hundred glass facets, a thousand sparks — step up!"
                },
                MeetingsRu = new[]
                {
                    "Блестяще, опять ты, %s! На этот раз грани не дрогнут!",
                    "Серебряный пастернак дал мне искру — щас вспыхнет всё поле!",
                    "Все витражи дрожат от нашей дуэли, %s! Готовь очки!",
                    "Последний блик, %s! Перечитаешь — и моя мозаика твоя!"
                },
                MeetingsEn = new[]
                {
                    "Dazzling — you again, %s! My facets hold strong this time!",
                    "Silver Parsnip lit my glints — watch the sparks fly!",
                    "Every shard is humming, %s! Put your shades on!",
                    "Final prism flash, %s! Beat me and I'm yours!"
                },
                VersesRu = new[]
                {
                    new[] { "Блещу на солнце, как витражи,", "Свои пустые панчи лучше придержи.", "Осколки света летят с высоты,", "Сгорит от стыда всё, что скажешь ты!", "Серебряный пастернак даёт мне запал,", "Твой слабый ритм на стекло упал!" },
                    new[] { "Сто пятнадцать граней, радужный перелив,", "Я самый стильный слайм, пока я жив.", "Искры над головой — это не салют,", "Сейчас они прямо под ноги упадут!", "Хрустальный звон на четвёртой доле,", "Ты проиграла в солнечном поле!" },
                    new[] { "Стеклянная броня отражает твой взгляд,", "Мои куплеты как призмы горят.", "Ты жмёшь на вакпак, но видишь лишь блик,", "Твой голос дрожит, микрофон поник!", "Один луч света — и вспышка огня,", "Никому не затмить сегодня меня!" }
                },
                VersesEn = new[]
                {
                    new[] { "Shining in the sun like stained-glass art,", "Every single glint tears your verse apart.", "Silver Parsnip fuel makes the sparkles drop,", "Fiery little glints gonna make you hop!", "Rainbow refraction on every beat,", "Mosaic brings the dazzling heat!" },
                    new[] { "Hundred glass facets catching all the light,", "Brightest little star on the mic tonight.", "You aim your vacpack, blinded by the shine,", "Losing your place on the very first line!", "Prismatic rhythm, crystal-clear sound,", "Mosaic leaves sparks all over the ground!" }
                },
                WinRu = new[] { "Ослепительная победа, %s! Чистый кристалл!", "Сияю ярче твоей карьеры!" },
                WinEn = new[] { "Blinding victory, %s! Pure stained-glass perfection!" },
                LoseRu = new[] { "Мои грани звенят... ты разбила этот бит, %s!", "Вот это блеск — признаю поражение!" },
                LoseEn = new[] { "My facets are ringing... you shattered that beat, %s!" },
                FearRu = new[] { "Не бей по стеклу, %s! Я сам залезу в вакпак!", "Тушу блики, не поджигаю! Забирай скорее!" },
                FearEn = new[] { "Don't crack my glass, %s! Dimming my glints, vac me!" },
                TauntsRu = new[] { "Ой, %s, даже в моих гранях твоё отражение сбивается с бита!", "Блестящий провал ожидает тебя снова, %s!" },
                TauntsEn = new[] { "Even your reflection in my glass is off-beat, %s!" }
            },

            ["tsundere"] = new SpeciesPack
            {
                AliasesRu = new[] { "МС Не-Очень-То", "Цун-Флоу", "Бака-Бит", "Смущённый Панч" },
                AliasesEn = new[] { "MC Not-Like-I-Care", "Tsun Flow", "Baka Beat" },
                IntrosRu = new[]
                {
                    "Н-не то чтобы я хотел баттлиться именно с тобой, %s! Просто бит классный, бака!",
                    "Хмпф! Не смотри на меня так, %s! Я сейчас тебя разнесу... но не думай лишнего!",
                    "Я готовил этот куплет вовсе не для тебя! Просто так совпало!"
                },
                IntrosEn = new[]
                {
                    "I-it's not like I wanted to battle YOU, %s! The beat just started, b-baka!",
                    "Hmph! Don't get the wrong idea — I'm only roasting you because you're in my way!"
                },
                MeetingsRu = new[]
                {
                    "О-опять ты?! Не думай, что я ждал реванша, %s!",
                    "Хмпф! В прошлый раз я просто поддался! Не обольщайся!",
                    "Т-ты неплохо читаешь... ТО ЕСТЬ УЖАСНО! Давай ещё раз, бака!",
                    "Ладно, последний раунд! Если выиграешь — я... н-не то чтобы буду рад пойти на ранчо!"
                },
                MeetingsEn = new[]
                {
                    "Y-you again?! Don't think I was waiting for a rematch, %s!",
                    "Hmph! I totally let you win last time! Don't flatter yourself!",
                    "Y-your flow is kinda good... I MEAN TERRIBLE! Go again!",
                    "Fine, one last battle! If you win I guess I'll come to your ranch... n-not that I want to!"
                },
                VersesRu = new[]
                {
                    new[] { "Не думай, что я ради тебя стараюсь,", "Просто под этот бит я всегда качаюсь.", "Щёки горят? Это просто от жары,", "Не лезь со своим вакпаком до поры!", "Бака-ранчер, попади хотя бы в такт,", "Что я тебя сильнее — очевидный факт!" },
                    new[] { "Хмпф, смотришь на меня? Отвернись сейчас!", "Я выдам куплет — и потухнешь за раз.", "Ну ладно, псевдоним у тебя ничего...", "Ой, забудь! Не говорила я того!", "Мой гордый флоу не прощает обид,", "Сейчас докажу, кто тут держит бит!" },
                    new[] { "Думаешь, приручишь меня парой строф?", "Я не из тех доверчивых лохов!", "Купила бы сначала мне вкусный плод...", "Т-то есть мне ничего не надо, вот!", "Лови мой дисс — и не смей улыбаться,", "Я не собираюсь так просто сдаваться!" }
                },
                VersesEn = new[]
                {
                    new[] { "Don't think I practiced this verse for you,", "I just like rhyming — it's what I do!", "Blushing? No way, it's just warm outside,", "Step back with that vacpack and swallow your pride!", "B-baka rancher, can't even stay on time,", "Now watch how a pro delivers a rhyme!" },
                    new[] { "Hmph, staring at me? Look somewhere else!", "I'm stacking up punchlines right off the shelf.", "Okay maybe your last line wasn't bad...", "W-wait, forget I said that — now I'm mad!", "Don't smile at me when you're about to lose,", "I'm crushing this beat any way I choose!" }
                },
                WinRu = new[] { "Хмпф! Так тебе и надо, бака %s! ...ты не ушиблась?", "Я победил! Но можешь попробовать ещё... если хочешь!" },
                WinEn = new[] { "Hmph! Serves you right, %s! ...w-wait, are you okay?" },
                LoseRu = new[] { "Н-ну и ладно! Забирай в свой дурацкий загон, %s! ...спасибо.", "Пф, просто повезло! ...но бит был классный." },
                LoseEn = new[] { "F-fine! Take me to your silly ranch, %s! ...not that I'm happy about it." },
                FearRu = new[] { "Л-ладно, иду в вакпак сам, %s! Только не смейся, бака!", "Н-не читай больше! Твой флоу слишком крутой, я смущаюсь!" },
                FearEn = new[] { "F-fine, I'll hop in myself, %s! Stop looking at me, baka!" },
                TauntsRu = new[] { "Хмпф, %s! Не то чтобы мне было жаль, что ты всем проигрываешь...", "Бака %s! Хоть потренируйся немного, стыдно смотреть!" },
                TauntsEn = new[] { "Hmph, %s! Not like I care that you keep losing, b-baka!" }
            },

            // ======================== TIER 4 (8 lines, 2 rounds, 3 wins) ========================
            ["saber"] = new SpeciesPack
            {
                AliasesRu = new[] { "Древний Клык", "Саблезуб-MC", "Доисторический Бас", "Рёв Бухты" },
                AliasesEn = new[] { "Ancient Fang", "Saber MC", "Prehistoric Bass" },
                IntrosRu = new[]
                {
                    "Я пережил ледниковый период, %s — думаешь, твой флоу холоднее?!",
                    "РРР! Клыки острые, громокурица в зубах — выходи на древний бит!",
                    "Порошковая бухта помнит мамонтов, а тебя забудет через минуту!"
                },
                IntrosEn = new[]
                {
                    "I survived the Ice Age, %s — think your flow is colder?!",
                    "ROAR! Ancient fangs ready — step up to a prehistoric beat!"
                },
                MeetingsRu = new[]
                {
                    "РРР! Снова ты, %s? Снежки в прошлый раз не считались!",
                    "Древний инстинкт проснулся — сейчас я порву твой микрофон!",
                    "Вся Порошковая бухта дрожит от нашего реванша, %s!",
                    "Последний рёв старой эпохи, %s! Покоришь меня — покоришь историю!"
                },
                MeetingsEn = new[]
                {
                    "ROAR! Back in the snow, %s? No snowballs saving you now!",
                    "Ancient instincts awake — bout to chew up your mic!",
                    "Powderfall Bluffs shakes for our rematch, %s!",
                    "Final roar of the Ice Age, %s! Beat me and history bows!"
                },
                VersesRu = new[]
                {
                    new[] { "Два длинных клыка, как сабли из льда,", "Я помню, когда здесь стояла вода.", "Громокурица — пища древних царей,", "А ты убегаешь от диких зверей!", "Мой рёв сотрясает снега на скалах,", "Твоя смелость растаяла в двух словах!", "Прыгаю выше обледенелых вершин,", "Саблезуб на бите — властелин один!" },
                    new[] { "Миллионы лет я оттачивал рык,", "К ледяному холоду давно привык.", "Ты хочешь мороз на минус двести семьдесят?", "Меня даже вечные льды не страшат!", "Снежки наготове? Бросай хоть сто штук,", "Мой древний куплет выбьет пушку из рук!", "От Порошковой бухты до самой земли,", "Мои басы эхом сквозь вечность прошли!" },
                    new[] { "Первобытная мощь и свирепый прыжок,", "Ты на этом бите — обычный пирожок.", "Рву тишину, как свирепый тайфун,", "Я старше всех звёзд и старше всех лун!", "Если сбилась на пятой — уже не вставай,", "Дикий клык отправляет тебя в край!", "Уважай динозавров и древний речитатив,", "Саблезубый MC навсегда здесь жив!" }
                },
                VersesEn = new[]
                {
                    new[] { "Twin ivory fangs sharp as glacial steel,", "I've been roaring loud since the world was real.", "Thundercluck feast keeps my jawbone strong,", "While you fumble the beat on a simple song!", "Powderfall Bluffs echoes every growl,", "Watch an ancient beast take your rhythm foul!", "Survived the Ice Age, ain't scared of your chill,", "Saber Slime reigning on top of the hill!" },
                    new[] { "Million-year pedigree, primal attack,", "Tearing every syllable off of this track.", "Toss your little snowballs, I'll leap right through,", "Dropping fossil-grade punchlines straight at you!", "One mighty roar makes the icicles fall,", "I'm the apex predator standing tall!", "Respect the old blood or get sent to the snow,", "Prehistoric king of the freestyle flow!" }
                },
                WinRu = new[] { "РРР! Древняя мощь раздавила тебя, %s!", "В ледниковый период ты бы не выжила!" },
                WinEn = new[] { "ROAR! Ancient power crushed your verse, %s!" },
                LoseRu = new[] { "Ого... холоднее ледникового периода! Уважаю, %s!", "Прячу клыки — ты достойна древнего племени!" },
                LoseEn = new[] { "Whoa... colder than the Ice Age! Respect, %s!" },
                FearRu = new[] { "Урр... прячу клыки, %s! Ты страшнее метеорита!", "Сдаюсь, %s, только не морозь меня снова!" },
                FearEn = new[] { "Grr... fangs away, %s! You're scarier than a meteor!" },
                TauntsRu = new[] { "Даже вымершие мамонты двигались быстрее тебя, %s!", "РРР! Смеюсь над твоим флоу уже миллион лет, %s!" },
                TauntsEn = new[] { "Even extinct mammoths moved smoother than you, %s!" }
            },

            ["dervish"] = new SpeciesPack
            {
                AliasesRu = new[] { "Вихрь Бита", "МС Торнадо", "Сатурн-Флоу", "Циклон-8" },
                AliasesEn = new[] { "Whirlwind Beat", "MC Tornado", "Saturn Flow" },
                IntrosRu = new[]
                {
                    "Раскручу тебя в торнадо, %s — не удержишь даже микрофон!",
                    "Кольцо вокруг меня крутится быстрее твоих мыслей!",
                    "Ураган на восемь долей — пристегни джетпак, %s!"
                },
                IntrosEn = new[]
                {
                    "Spinning you into a cyclone, %s — hold onto your mic!",
                    "My ring orbits faster than your rhymes can land!"
                },
                MeetingsRu = new[]
                {
                    "Вжух! Опять ты в эпицентре, %s? Сдует же!",
                    "Ветер усилился до десяти баллов — лови второй вихрь!",
                    "Все загоны в округе летают по небу, %s! Пора тебя закружить!",
                    "Последний шторм, %s! Устоишь в центре циклона — я твой!"
                },
                MeetingsEn = new[]
                {
                    "Whoosh! Back in the eye of the storm, %s?",
                    "Gale force rising — catch this second cyclone!",
                    "Corrals are flying sky-high, %s! Let's spin!",
                    "Final hurricane, %s! Stand tall in my storm and I bow!"
                },
                VersesRu = new[]
                {
                    new[] { "Фиолетовый вихрь, кольцо как Сатурн,", "Мои куплеты несут штормовой штурм.", "Колючая груша — мой сладкий заряд,", "От моих оборотов все слаймы летят!", "Закручу твой вакпак, унесу в облака,", "Твоя рифма слаба и до боли легка!", "Ветер свистит на все восемь долей,", "Не сбежишь от стихии — держись поплотней!" },
                    new[] { "Кручусь как волчок на предельной скорости,", "Оставляю соперников в полной невесомости.", "Голодный дервиш — это хаос в загоне,", "А на бите я всегда на троне!", "Поднимаю в воздух и плорты, и кур,", "Мой вихревой стиль — это чистый ажур!", "Попробуй не сбиться, пока кружится пол,", "Сегодня циклон забивает свой гол!" },
                    new[] { "Свист урагана вступает в припев,", "Вокруг меня вертится солнечный свет.", "Ты стоишь на ветру, замерзает рука,", "А мой флоу пролетает сквозь облака!", "Смерч забирает твои жалкие слова,", "От моих оборотов пойдёт кругом голова!", "Ещё один виток — и ты улетела,", "Против стихии ты явно не поспела!" }
                },
                VersesEn = new[]
                {
                    new[] { "Saturn ring spinning at hurricane speed,", "Prickle Pear fuel is all that I need.", "Tornado twisting everything in the pen,", "Sending your plorts flying skyward again!", "Try standing steady while the floor spins round,", "My cyclone vocals lift you off the ground!", "Eight bars of fury in the eye of the gale,", "Hold your hat tight or your rhythm will fail!" },
                    new[] { "Whirling like a dervish on a cosmic track,", "No heavy vacpack can pull this storm back.", "Dust clouds rising as I double the pace,", "Spinning sharp punchlines right into your face!", "Dizzy from the tempo, slipping off the beat,", "Caught in a twister of total defeat!", "One final gust blows your verses away,", "Tornado takes the trophy today!" }
                },
                WinRu = new[] { "Сдуло тебя как пушинку, %s! Вжух!", "Ураган прошёл — от твоего рэпа ни следа!" },
                WinEn = new[] { "Blew you clean away, %s! Whoosh!" },
                LoseRu = new[] { "Ой, голова закружилась... торможу, %s!", "Ты пробила сам центр торнадо — снимаю кольцо!" },
                LoseEn = new[] { "Whoa, I'm dizzy... slowing down, you beat the storm, %s!" },
                FearRu = new[] { "Штиль! Полный штиль, %s! Не кручусь, забирай!", "Убираю вихрь! Только не читай мне дисс!" },
                FearEn = new[] { "Calm breeze only, %s! No twisters, vac me in!" },
                TauntsRu = new[] { "Вжух! Слышишь свист, %s? Это ветер в твоём микрофоне!", "Тебя даже лёгкий ветерок с бита сдувает, %s!" },
                TauntsEn = new[] { "Whoosh! That whistling sound is the empty air in your verse, %s!" }
            },

            ["tangle"] = new SpeciesPack
            {
                AliasesRu = new[] { "Цветок Раздора", "МС Лиана", "Тэнгл-Бит", "Колючий Стебель" },
                AliasesEn = new[] { "Thorn Blossom", "MC Vine", "Tangle Beat" },
                IntrosRu = new[]
                {
                    "Понюхай мой цветок, %s... апчхи! А лианы уже опутали бит!",
                    "Достану тебя из-под земли — как крашеную курочку через забор!",
                    "Пыльца в воздухе, корни под ногами — бежать некуда, %s!"
                },
                IntrosEn = new[]
                {
                    "Smell my blossom, %s... achoo! My vines already grabbed the beat!",
                    "Reaching underground to snag your win like a Painted Hen!"
                },
                MeetingsRu = new[]
                {
                    "Опять ты в моей клумбе, %s? Корни уже тянутся!",
                    "Апчхи! Пыльца сбила мне прошлый такт — щас будет жёстко!",
                    "Весь сад в лианах, %s! Попробуй распутать мой куплет!",
                    "Последний бутон, %s! Срежешь мой ритм — завяну в твоём загоне!"
                },
                MeetingsEn = new[]
                {
                    "Trampling my garden again, %s? Roots are moving!",
                    "Achoo! Pollen messed up my last verse — not today!",
                    "Vines wrapping every corner, %s! Try untangling this flow!",
                    "Last bloom standing, %s! Cut my rhythm and I'm yours!"
                },
                VersesRu = new[]
                {
                    new[] { "Красивый цветочек сидит на макушке,", "Но я не цветочек в девичьей кадушке.", "Лианы под землёй хватают добычу,", "На этом бите я громко зарычу!", "Крашеная курица — мой главный трофей,", "А ты запуталась в сети ветвей!", "Пыльца вызывает чиханье вокруг,", "Мой хищный куплет замкнул этот круг!" },
                    new[] { "Тихо сижу, будто милый бутон,", "А корни уже обвили микрофон.", "Ты думала, стенка загона спасёт?", "Лиана сквозь камень до цели дойдёт!", "Восемь тяжёлых, цепких строк,", "Я преподам тебе дикий урок!", "Пыльца в носу — и ты сбила свой темп,", "Цветок Раздора ставит свой штемп!" },
                    new[] { "Джунгли проснулись под этот бит,", "Каждый мой стебель шипами покрыт.", "Не рви меня с грядки без уваженья,", "Получишь в ответ моё наступленье!", "Хватаю ритм, как добычу в траве,", "Ни одной лишней мысли в моей голове!", "Заплетён твой язык, потерян припев,", "Зелёный хищник звучит как шедевр!" }
                },
                VersesEn = new[]
                {
                    new[] { "Pretty red flower perched right on my crown,", "While sneaky long vines snake underground.", "Snatching Painted Hens from three pens away,", "Now I'm grabbing your mic on this sunny day!", "One puff of pollen makes the whole crowd sneeze,", "Tangle Slime ruling with botanical ease!", "Roots wrap tight around your off-beat flow,", "Nowhere to run when the jungle starts to grow!" },
                    new[] { "Thought I was a houseplant sitting in the dirt?", "One thorny punchline is gonna make it hurt!", "Creeping through the soil, popping up on beat,", "Tripping up your cadence right beneath your feet!", "Eight bars blooming, venomous and sweet,", "Watch a wild flower hand you defeat!", "Try to snip the stem and two more grow back,", "Jungle king owning every inch of this track!" }
                },
                WinRu = new[] { "Запуталась в лианах, %s? Апчхи — будь здорова!", "Клумба за мной! Иди поливай морковку!" },
                WinEn = new[] { "Tangled up in my vines, %s? Achoo — bless you!" },
                LoseRu = new[] { "Ох, подрезала мои лианы... ладно, %s, сажай в сад!", "Твой мороз заморозил мой бутон — сдаюсь!" },
                LoseEn = new[] { "Snipped my vines clean... okay %s, plant me at home!" },
                FearRu = new[] { "Спрятал лианы под землю, %s! Не читай, сам в вакпак!", "Не чихаю, не кусаюсь! Забирай меня скорее!" },
                FearEn = new[] { "Vines retracted, %s! No pollen, vac me right up!" },
                TauntsRu = new[] { "Апчхи! Прости %s, у меня аллергия на плохие рифмы!", "Даже сорняк на грядке растёт ровнее твоего бита, %s!" },
                TauntsEn = new[] { "Achoo! Sorry %s, I'm allergic to terrible rhythm!" }
            },

            ["shadow"] = new SpeciesPack
            {
                AliasesRu = new[] { "Тень Лабиринта", "МС Шэдоу", "Чёрный Блиц", "Ночной Силуэт" },
                AliasesEn = new[] { "Labyrinth Shadow", "MC Shadow", "Dark Blitz" },
                IntrosRu = new[]
                {
                    "Думаешь, поймаешь тень вакпаком, %s?! Поймай сначала мой ритм!",
                    "Я мелькаю в Сером лабиринте быстрее твоего взгляда!",
                    "Выстрели в меня рифмой — или я растворюсь в темноте!"
                },
                IntrosEn = new[]
                {
                    "Think you can catch a shadow, %s?! Catch my tempo first!",
                    "Zipping through the Grey Labyrinth faster than your eyes!"
                },
                MeetingsRu = new[]
                {
                    "Снова пересеклись в коридоре, %s? Я стал ещё быстрее!",
                    "Теневой плорт просто так не падает — заслужи его на бите!",
                    "Серый лабиринт темнеет, %s! Ни одна искра тебя не спасёт!",
                    "Последняя тень, %s! Перечитаешь — и темнота отступит!"
                },
                MeetingsEn = new[]
                {
                    "Crossed paths in the halls again, %s? I'm even faster now!",
                    "Shadow Plorts don't drop for free — earn 'em on the mic!",
                    "The Grey Labyrinth grows darker, %s! No light can save you!",
                    "Final shadow, %s! Out-rap the dark and we scatter!"
                },
                VersesRu = new[]
                {
                    new[] { "Чёрный силуэт скользит по стене,", "Ты ищешь мой след в глухой тишине.", "Вакпак меня вовсе не может забрать,", "Тебе лишь остаётся в панике стрелять!", "Я мчусь сквозь залы быстрее стрелы,", "Твои пустые строки до смешного малы!", "Вспышка теней — и пропал мой след,", "В Сером лабиринте равных мне нет!" },
                    new[] { "Ты хочешь мой плорт для секретных врат?", "Но на этом бите я в десять раз круче, брат.", "Бегаю зигзагом от твоих снарядов,", "И крошу твой флоу без всяких преград!", "Темнота — мой плащ, тишина — мой щит,", "Мой призрачный бас сквозь камень звучит!", "Моргнёшь на секунду — меня уже нет,", "Оставил тебе лишь проигрышный след!" },
                    new[] { "Неуловимый, быстрый, как ночной сквозняк,", "Твой микрофон попал в полный мрак.", "Восемь чётких ударов из самой глубины,", "Здесь не работает магия дневной весны!", "Попробуй угнаться за тенью своей,", "Мой ритм уносит всё дальше и злей!", "Серый лабиринт запомнит этот счёт,", "Тень побеждает — а свет подождёт!" }
                },
                VersesEn = new[]
                {
                    new[] { "Dark silhouette gliding over cold stone,", "Grey Labyrinth halls are my private throne.", "Vacpack can't suck me, you gotta shoot fast,", "One blink of an eye and the shadow's already past!", "Chasing my plorts for those secret doors?", "Better fix your flow on these labyrinth floors!", "Eight bars of midnight, swift as a dart,", "Vanishing cleanly after tearing you apart!" },
                    new[] { "Slipping through the cracks like smoke in the night,", "Too quick for your aim, too slick for your sight.", "Every shot misses while my bass hits true,", "Casting a long dark shadow over you!", "No corral holds me, no cage stays shut,", "Razor-sharp rhythm with a phantom cut!", "Blink one second and I'm out of the frame,", "Shadow Slime undefeated in this freestyle game!" }
                },
                WinRu = new[] { "Растворился в темноте с твоей победой, %s!", "Тень не поймать — и не перечитать!" },
                WinEn = new[] { "Vanished into the dark with your trophy, %s!" },
                LoseRu = new[] { "Ого... ты поймала саму тень! Лови респект, %s!", "Вот это скорость — сдаюсь и бросаю плорты!" },
                LoseEn = new[] { "Whoa... you actually caught a shadow! Respect, %s!" },
                FearRu = new[] { "Исчезаю! Не стреляй рифмой, %s, я и так в панике!", "Тень боится тебя, %s! Убегаю без баттла!" },
                FearEn = new[] { "Scattering! Don't shoot rhymes, %s, I'm out of here!" },
                TauntsRu = new[] { "Мелькнул мимо — и уже вижу, как ты мажешь, %s!", "Даже своя тень от тебя сбежала бы от стыда, %s!" },
                TauntsEn = new[] { "Zipped past — even your own shadow's embarrassed by your flow, %s!" }
            },

            ["gold"] = new SpeciesPack
            {
                AliasesRu = new[] { "Золотой Джекпот", "24 Карата", "МС Золото", "Блестящий Кинг" },
                AliasesEn = new[] { "Golden Jackpot", "24 Karat", "MC Gold" },
                IntrosRu = new[]
                {
                    "Раз в жизни такой шанс, %s! Перечитай меня — или уйду в закат!",
                    "Я стою целое состояние, а твой флоу — медный грош!",
                    "Золотая лихорадка на бите! Успеешь, пока я не исчез?!"
                },
                IntrosEn = new[]
                {
                    "Once-in-a-lifetime encounter, %s! Out-rap me before I vanish!",
                    "I'm worth a fortune in Newbucks — your flow's worth pocket change!"
                },
                MeetingsRu = new[]
                {
                    "Ого, снова поймала Золотого, %s? Везучая — но на бите я дороже!",
                    "Второй джекпот не выпадает просто так — покажи золотой стандарт!",
                    "Сияю на миллион ньюбаксов, %s! Не по зубам такой каратик!",
                    "Последний слиток, %s! Победишь — и золото мира твоё!"
                },
                MeetingsEn = new[]
                {
                    "Caught a Gold Slime twice, %s? Lucky — now prove the skill!",
                    "Second jackpot ain't free — show me 24-karat bars!",
                    "Worth a million Newbucks, %s! Try matching this shine!",
                    "Final bullion, %s! Beat me and the treasury is yours!"
                },
                VersesRu = new[]
                {
                    new[] { "Двадцать четыре карата, чистейший блеск,", "От моего появления у всех в глазах всплеск.", "Ты ищешь золотой имбирь по всем краям,", "А я раздаю элитный стиль по долям!", "Один мой плорт — и ты миллионер,", "Но я для тебя недоступный пример!", "Пять секунд славы — и я пропаду,", "Оставив тебя на пустом берегу!" },
                    new[] { "Самый редкий гость на Радужном острове,", "Мои куплеты отлиты в золоте просто.", "Твоя пушка дрожит, когда видишь мой свет,", "Но купить эту победу монетой нет!", "Звонкий как слиток, быстрый как блик,", "Я вынесу тебя в один короткий миг!", "Хватай микрофон, пока я не сбежал,", "Золотой чемпион здесь правит бал!" },
                    new[] { "Курс на маркете взлетает до небес,", "Когда Золотой на сцену залез.", "Твои ньюбаксы тают на моих глазах,", "От элитного флоу ты осталась в слезах!", "Сверкаю в такт, не сбавляю темп,", "Я ставлю на треке свой золотой штемп!", "Не успела поймать — ищи по кустам,", "С таким ритмом не видать тебе слитков там!" }
                },
                VersesEn = new[]
                {
                    new[] { "Twenty-four karat, pure legendary shine,", "Every rancher dreams of a plort like mine.", "Hunting Gilded Ginger across the whole map,", "While I'm dropping solid gold on this freestyle track!", "Blink for a second and I'm gone in a flash,", "Leaving you broke with zero Newbuck cash!", "Eight bars of luxury, priceless and rare,", "Try keeping up with a true billionaire!" },
                    new[] { "Plort Market skyrockets whenever I speak,", "Your bargain-bin lyrics are looking real weak.", "Hands shaking hard when you spot my gleam,", "Winning this battle is just a pipe dream!", "Pure bullion cadence, heavy and bright,", "Running away with the jackpot tonight!", "Can't buy rhythm with a pocket of coins,", "Gold Slime laughing as the crowd all joins!" }
                },
                WinRu = new[] { "Джекпот ушёл в закат! Не по карману я тебе, %s!", "Чистое золото против дешёвой подделки!" },
                WinEn = new[] { "Jackpot vanished! Out of your price range, %s!" },
                LoseRu = new[] { "Ого... вот это платиновый флоу! Ты заслужила золото, %s!", "Снимаю корону — чистейшая проба!" },
                LoseEn = new[] { "Whoa... platinum-grade flow! You earned the gold, %s!" },
                FearRu = new[] { "Не надо дисса, %s! Осыпаюсь золотом и убегаю!", "Блеск померк перед легендой — сдаюсь!" },
                FearEn = new[] { "No diss needed, %s! Dropping my shine and bowing out!" },
                TauntsRu = new[] { "Я стою тысячи ньюбаксов, %s, а твой бит — ноль без палочки!", "Редкий случай: золото само пришло посмотреть на твой провал, %s!" },
                TauntsEn = new[] { "I'm worth thousands of Newbucks, %s, and your flow's on clearance!" }
            },

            ["lucky"] = new SpeciesPack
            {
                AliasesRu = new[] { "Кот Удачи", "МС Джекпот", "Манеки-Бит", "Звонкая Монета" },
                AliasesEn = new[] { "Lucky Cat", "MC Jackpot", "Coin Drop" },
                IntrosRu = new[]
                {
                    "Дзинь-дзинь, %s! Мяса не дашь — зато получишь звонкий дисс!",
                    "Монетка на лбу блестит к победе — моей, а не твоей!",
                    "Удачливый кот на бите! Проверим, улыбнётся ли тебе фортуна?"
                },
                IntrosEn = new[]
                {
                    "Ka-ching, %s! No meat needed — just pure lucky bars!",
                    "Coin on my forehead shining for MY win, not yours!"
                },
                MeetingsRu = new[]
                {
                    "Мяу-дзинь! Опять встретились, %s? Дважды удача не даётся!",
                    "Подбрасываю монетку: орёл — я победил, решка — ты проиграла!",
                    "Фортуна капризна, %s! Сегодня все монеты падают в мою копилку!",
                    "Последний бросок костей, %s! Перечитаешь — и джекпот твой!"
                },
                MeetingsEn = new[]
                {
                    "Meow-ching! Met again, %s? Lightning doesn't strike twice!",
                    "Flip a coin: heads I win, tails you lose!",
                    "Lady Luck is fickle, %s — all coins drop for me today!",
                    "Final roll of the dice, %s! Beat me and take the pot!"
                },
                VersesRu = new[]
                {
                    new[] { "Белая шерсть и монетка во лбу,", "Я на этом острове верчу судьбу.", "Люблю курочку, но ещё больше бит,", "Под мои куплеты кошелёк звенит!", "Ты ждёшь халявы и дождь ньюбаксов,", "А получишь серию жёстких панчей!", "Прыгну высоко, звякну на прощанье,", "Тебе не поможет даже гаданье!" },
                    new[] { "Дзинь на первой, мяу на четвёртой,", "Твой микрофон сегодня точно стёртый.", "Машу тебе лапкой — это знак судьбы,", "С такими рифмами не выйдешь из беды!", "Я талисман богатства, король удачи,", "А ты в этом раунде точно заплачешь!", "Серия комбо, и касса полна,", "Удачливый кот забирает сполна!" },
                    new[] { "Ловишь меня, как счастливый билет,", "Но шансов на выигрыш у тебя тут нет.", "Редкий как комета, быстрый как кот,", "Каждая строчка в десятку идёт!", "Монетка звенит — и толпа кричит,", "От моих басов весь берег дрожит!", "Фортуна со мной, а тебе — ноль,", "Удачливый MC играет главную роль!" }
                },
                VersesEn = new[]
                {
                    new[] { "White coat gleaming with a coin on my brow,", "Lady Luck's favorite taking over right now.", "Love a juicy hen, love a crispy snare,", "Raining down rhymes like Newbucks in the air!", "Wave my lucky paw as your combo drops,", "My golden streak is never gonna stop!", "Ka-ching on the downbeat, meow on the hook,", "You're running out of luck — just take a look!" },
                    new[] { "Rare as a comet, slick as a cat,", "Every bar I drop lands right on the mat.", "Flipping golden coins while you fumble your line,", "Fortune's smiling bright and the victory's mine!", "Eight straight measures of pure jackpot heat,", "Putting your flow in the cheap back seat!", "Hear the coins jingle when I finish my verse,", "Lucky Slime blessing — for you it's a curse!" }
                },
                WinRu = new[] { "Дзинь-дзинь! Фортуна сегодня на моей стороне, %s!", "Удача любит тех, кто попадает в бит!" },
                WinEn = new[] { "Ka-ching! Fortune favors the beat, %s!" },
                LoseRu = new[] { "Дзинь... вот это везение и скилл, %s! Бросаю монеты!", "Ладно, ты сорвала главный джекпот!" },
                LoseEn = new[] { "Ka-ching... pure skill AND luck, %s! Take the jackpot!" },
                FearRu = new[] { "Мяу-дзинь! Забирай удачу, %s, только не баттл!", "Лапка устала махать — сдаюсь без боя!" },
                FearEn = new[] { "Meow-ching! Take all my luck, %s, no battle please!" },
                TauntsRu = new[] { "Даже я, Кот Удачи, не смогу спасти твой рейтинг, %s!", "Дзинь-дзинь! Похоже, сегодня не твой день, %s!" },
                TauntsEn = new[] { "Even a Lucky Slime can't save your luck today, %s!" }
            },

            ["quicksilver"] = new SpeciesPack
            {
                AliasesRu = new[] { "Ртутный Блитц", "МС Квиксильвер", "Молния-300", "Серебряный Треск" },
                AliasesEn = new[] { "Mercury Blitz", "MC Quicksilver", "Lightning-300" },
                IntrosRu = new[]
                {
                    "Двести ударов в минуту? Для меня это прогулка, %s!",
                    "Я серебряная молния — успеешь хотя бы вдохнуть?!",
                    "Электричество в жилах, ртуть под ногами — обгони меня на бите!"
                },
                IntrosEn = new[]
                {
                    "Two hundred BPM? That's a slow jog for me, %s!",
                    "Liquid silver lightning — try keeping up with my speed!"
                },
                MeetingsRu = new[]
                {
                    "Вжик! Опять ты на трассе, %s? Считай секунды!",
                    "В прошлый раз я притормозил из вежливости. Сейчас жму газ в пол!",
                    "Разряд в тысячу вольт, %s! Нимбл-долина дрожит от скорости!",
                    "Финальный круг, %s! Обгонишь молнию — признаю чемпионкой!"
                },
                MeetingsEn = new[]
                {
                    "Zzoom! Back on the track, %s? Check your stopwatch!",
                    "I tapped the brakes last time. Full throttle now!",
                    "Thousand volts surging, %s! Nimble Valley is shaking!",
                    "Final lap, %s! Outrun lightning and you take the crown!"
                },
                VersesRu = new[]
                {
                    new[] { "Серебряная вспышка, искры из-под ног,", "Я быстрее пули и быстрее тревог.", "Электрический заряд питает мой бит,", "От моей скорости микрофон дымит!", "Ты целишься вакпаком в пустое место,", "С таким замедлением тут неинтересно!", "Дабл-тайм на пятой, молния на восьмой,", "Не угнаться ранчеру за ртутной волной!" },
                    new[] { "Трасса Мочи Майлз — мой домашний трек,", "Я самый быстрый слайм за целый век.", "Ты только открыла рот — я уже дочитал,", "И твой слабый припев по пути обогнал!", "Разряд статический бьёт прямо в цель,", "Мой темп закручивает бешеную карусель!", "Секунда промедленья — и ты позади,", "Ртутный чемпион всегда впереди!" },
                    new[] { "Жидкий металл и грозовой накал,", "Такого спидфлоу остров не видал.", "Каждая доля — как удар током в бит,", "От напряжения воздух вокруг звенит!", "Не успеваешь за шариком? Значит провал,", "Мой сверхзвуковой куплет тебя сдул наповал!", "Финишная черта блестит передо мной,", "Квиксильвер оставляет тебя за спиной!" }
                },
                VersesEn = new[]
                {
                    new[] { "Silver streak flashing with sparks on the ground,", "Faster than lightning and faster than sound.", "Electric pulse charging every single line,", "While your slow delivery falls far behind!", "You aim that vacpack at where I used to be,", "Nobody on the track can catch up to me!", "Double-time cadence hitting like a bolt,", "Quicksilver handing you a megavolt jolt!" },
                    new[] { "Mochi's racetrack is my playground turf,", "Riding electric waves like a cosmic surf.", "Before you inhale I already dropped eight,", "Leaving your lyrics at the starting gate!", "Liquid mercury gleaming sleek and bright,", "Breaking the sound barrier on the mic tonight!", "Checkered flag waving, you're miles in the dust,", "Quicksilver wins — it's an absolute must!" }
                },
                WinRu = new[] { "Вжик! Пока ты моргнула, я уже выиграл, %s!", "Сверхзвуковой разнос!" },
                WinEn = new[] { "Zzoom! Blinked once and you already lost, %s!" },
                LoseRu = new[] { "Тормоза визжат... ты реально обогнала молнию, %s!", "Вот это реакция! Сдаю кубок скорости!" },
                LoseEn = new[] { "Screeching brakes... you actually outran lightning, %s!" },
                FearRu = new[] { "Улетаю в точку! Не догоняй меня рифмой, %s!", "Сбрасываю скорость — забирай, чемпионка!" },
                FearEn = new[] { "Zooming away! Don't chase me with bars, %s!" },
                TauntsRu = new[] { "Вжик! Ты такая медленная, %s, что я успел сбегать за плортом и вернуться!", "Черепаха и то попадает в бит быстрее тебя, %s!" },
                TauntsEn = new[] { "Zzoom! You're so slow, %s, I ran two laps while you missed one beat!" }
            },

            ["glitch"] = new SpeciesPack
            {
                AliasesRu = new[] { "0xGLITCH", "МС Баг-404", "Битый Флоу", "Виктор-Вирус" },
                AliasesEn = new[] { "0xGLITCH", "MC Bug-404", "Corrupted Flow" },
                IntrosRu = new[]
                {
                    "Ош-ш-шибка 404: твой ритм не найден, %s! Ха-ха-ха!",
                    "Я прятался под видом дерева, а теперь сломаю твой микрофон!",
                    "Битые пиксели, чистый дисс — добро пожаловать в симуляцию, %s!"
                },
                IntrosEn = new[]
                {
                    "Err-rr-or 404: your rhythm not found, %s! Ha-ha!",
                    "Disguised as a tree, now I'm crashing your whole flow!"
                },
                MeetingsRu = new[]
                {
                    "П-перезагрузка! Опять ты, %s? Брызгалку Виктора убери!",
                    "Мой код обновился до версии 2.0 — теперь без багов, только панчи!",
                    "Симуляция трещит по швам, %s! Сломаю твоё комбо в ноль!",
                    "Критический сбой, %s! Если пропатчишь меня — сам удалюсь!"
                },
                MeetingsEn = new[]
                {
                    "R-reboot! You again, %s? Put Viktor's debug spray away!",
                    "Patched myself to v2.0 — zero bugs, all punchlines!",
                    "The simulation is glitching hard, %s! Crashing your combo!",
                    "Fatal exception, %s! Patch me now and the glitch surrenders!"
                },
                VersesRu = new[]
                {
                    new[] { "З-з-зелёный шум и кривая улыбка,", "Твой выход на сцену — системная ошибка.", "Прикинулся камнем, потом стал кустом,", "А теперь бью тебя цифровым хлыстом!", "Байт за байтом ломаю твой такт,", "Что симуляция моя — доказанный факт!", "Синий экран уже близко, смотри,", "Глитч перепишет твои очки на нули!" },
                    new[] { "Я вырвался прямо из лабы Виктора,", "Мой куплет острее любого вектора.", "Пиксели пляшут под кибер-бас,", "Я хакну твой рейтинг за один только раз!", "Сбой распознаванья, задержка на максимум,", "Твой флоу упал ниже всяких минимумов!", "Нажми перезапуск, проверь провода,", "Из моего баттла не уйти никогда!" },
                    new[] { "Ноль-один-ноль — это ритм моей крови,", "Твои слабые строчки вообще не в теме.", "Я вирус в системе, я призрак в сети,", "Попробуй от моего дисса уйти!", "Дублирую голос, сбиваю прицел,", "Я самый безумный в списке дел!", "Синтаксис сломан, финал на экране,", "Оставляю тебя в цифровом тумане!" }
                },
                VersesEn = new[]
                {
                    new[] { "Z-z-static grin hiding inside a fake rock,", "Corrupting your tempo right off the clock.", "Escaped from Viktor's lab straight into the beat,", "Turning your combo into system defeat!", "Byte by byte I'm scrambling your rhyme,", "Throwing fatal errors every single time!", "Blue screen loading right in front of your eyes,", "Glitch Slime taking over all your highs!" },
                    new[] { "Zero-one-zero is the pulse in my code,", "Overheating your vacpack into overload.", "Pixels flicker fast on the eighth downbeat,", "No debug spray can cool this cyber heat!", "Memory leak draining all of your score,", "Crashing your confidence right through the floor!", "Alt-F4 couldn't save you today,", "0xGLITCH hacking the victory away!" }
                },
                WinRu = new[] { "СИНИЙ ЭКРАН! Твой флоу крашнулся, %s!", "Error 200: победа за Глитчем!" },
                WinEn = new[] { "BLUE SCREEN! Your flow just crashed, %s!" },
                LoseRu = new[] { "Ош-шибка... меня пропатчили! Круто, %s!", "Сбой защиты... сдаюсь, только не дебажь!" },
                LoseEn = new[] { "Err-ror... I just got patched! Clean win, %s!" },
                FearRu = new[] { "403 Forbidden! Не читай мне, %s, сам сворачиваюсь!", "Отключаюсь от сети! Забирай, только без дисса!" },
                FearEn = new[] { "403 Forbidden! Logging off, vac me up, %s!" },
                TauntsRu = new[] { "Warning: обнаружен критически низкий уровень флоу у %s!", "Хе-хе, %s — у тебя в ритме больше багов, чем во мне!" },
                TauntsEn = new[] { "Warning: critically low rhythm detected in %s!" }
            },

            // ======================== SPECIAL: FERAL LARGO (Tier 3-4, 8 lines) ========================
            ["feral"] = new SpeciesPack
            {
                AliasesRu = new[] { "ДИКИЙ ЛАРГО", "Бешеный Клык", "Озверевший MC", "Голодный Зверь" },
                AliasesEn = new[] { "FERAL LARGO", "Rabid Fang", "Hungry Beast" },
                IntrosRu = new[]
                {
                    "РРР-РАУНД! Я голодный и злой — перечитай меня или получишь укус, %s!",
                    "Злой ларго на пути! Успокой меня рифмой, если смелая!",
                    "Никакой еды не хочу — хочу разнести тебя под этот бит, %s!"
                },
                IntrosEn = new[]
                {
                    "GRR-ROUND ONE! Hungry and furious — out-rap me or get bitten, %s!",
                    "Feral Largo blocking your path! Calm me down with bars if you dare!"
                },
                MeetingsRu = new[]
                {
                    "РРР! Опять ты, %s?! Меня не успокоишь так просто!",
                    "Голод сводит с ума, а твой бит бесит ещё сильнее!",
                    "Все дикие ларго в каньоне рычат твоё имя, %s! Готовься!",
                    "Последний рык, %s! Укротишь меня — стану шёлковым!"
                },
                MeetingsEn = new[]
                {
                    "GRR! You again, %s?! I won't calm down that easy!",
                    "Starving mad and your face makes it worse — spit!",
                    "Every feral in the canyon growls your name, %s!",
                    "Final snarl, %s! Tame me on the beat and I'll chill!"
                },
                VersesRu = new[]
                {
                    new[] { "Красные глаза и оскал до ушей,", "Я злее любых диких каменных змей.", "Не корми меня словом — давай настоящий бит,", "Сейчас твой костюмчик от страха сгорит!", "Два вида в одном, и двойной напор,", "Ты проиграла этот жаркий спор!", "Один промах — и сразу удар в бок,", "Я выбью из тебя весь ранчерский прок!" },
                    new[] { "Голод кипит, но я злой не от пустоты,", "Меня бесит, как криво рифмуешь ты!", "Рычу на весь каньон, эхо бьёт по скалам,", "Мои панчи стреляют по всем каналам!", "Попробуй остудить мою дикую злость,", "Я вырву победу, как сладкую кость!", "Выдержишь темп — стану добрым как мёд,", "Не выдержишь — значит, тебе не везёт!" },
                    new[] { "Прыжок на три метра, зубы как ножи,", "Свои отговорки при себе придержи!", "Смешались два слайма — получился кошмар,", "На этом бите я устрою пожар!", "Не спасёт ни джетпак, ни кубничка в кармане,", "Ты застряла со мной в этом диком капкане!", "Последняя строчка, максимальный рык,", "Я к победам в каньоне давно привык!" }
                },
                VersesEn = new[]
                {
                    new[] { "Red eyes glowing with a ferocious grin,", "Double-slime fury ready to begin.", "Don't toss me fruit — give me bars that bite,", "Your vacpack won't save you in this wild fight!", "Two species fused into twice the rage,", "Tearing right across this canyon stage!", "Miss one beat and you feel the slam,", "Feral Largo showing just how wild I am!" },
                    new[] { "Starving mad, and your rhymes make me growl,", "Every single syllable fierce and foul.", "Leaping through the air with a savage roar,", "Pinning your confidence straight to the floor!", "Cool me down if your flow's really cold,", "Otherwise watch your HP fold!", "Eight bars of chaos, no time to hide,", "Wildest beast on the island side!" }
                },
                WinRu = new[] { "РРР! Слабовато для ранчера, %s! Получай!", "Укусил прямо за самооценку!" },
                WinEn = new[] { "GRR! Too weak for a rancher, %s! Take the bite!" },
                LoseRu = new[] { "Фух... ладно, успокоила... классный бит, %s.", "Злость прошла! Твой флоу вкуснее любого фрукта!" },
                LoseEn = new[] { "Phew... okay, I'm calm... sick flow, %s." },
                FearRu = new[] { "Ой, узнаю этот голос, %s! Я уже не дикий, честно!", "Успокоился сам! Только не читай мне дисс!" },
                FearEn = new[] { "Oh, I know that voice, %s! I'm totally calm now, honest!" },
                TauntsRu = new[] { "РРР! Даже сытый я бы тебя перечитал, %s!", "Смотрите, бесплатный обед пришёл — это же %s!" },
                TauntsEn = new[] { "GRR! Even on a full stomach I'd chew up your flow, %s!" }
            },

            // ======================== TIER 5 BOSSES (8 lines, 3 rounds, 1 win) ========================
            ["tarr"] = new SpeciesPack
            {
                AliasesRu = new[] { "ЧЁРНЫЙ ТАРР", "Пожиратель Битов", "Радужная Чума", "Кошмар Ранчо" },
                AliasesEn = new[] { "PITCH TARR", "Beat Devourer", "Rainbow Plague" },
                IntrosRu = new[]
                {
                    "МНЕ НЕ НУЖНА ВОДА! Я СОЖРУ ТВОЙ РЭП И ВЕСЬ ТВОЙ ОСТРОВ, %s!",
                    "Три раунда против тьмы, %s! Ошибёшься — станешь обедом!",
                    "Радужная слизь кипит! Попробуй заморозить самого Тарра!"
                },
                IntrosEn = new[]
                {
                    "WATER WON'T SAVE YOU! I'LL DEVOUR YOUR FLOW AND YOUR RANCH, %s!",
                    "Three rounds against pure darkness, %s! Slip once and you're dinner!"
                },
                MeetingsRu = new[]
                {
                    "НЕВОЗМОЖНО! Ты выжила?! Щас поглощу тебя без остатка, %s!",
                    "Тьма вернулась злее прежнего! Три раунда ада!",
                    "Каждая искра твоей славы погаснет в моей пасти, %s!",
                    "ФИНАЛЬНАЯ ТЬМА! Посмотрим, кто тут настоящий босс!"
                },
                MeetingsEn = new[]
                {
                    "IMPOSSIBLE! You survived?! I'll swallow your rhymes whole, %s!",
                    "Darkness returns twice as hungry — three rounds of dread!",
                    "Every spark of your fame dies in my jaws, %s!",
                    "FINAL ECLIPSE! Let's see who truly rules the island!"
                },
                VersesRu = new[]
                {
                    new[] { "Я чёрный как бездна, я жру всё живое,", "Твоё жалкое ранчо накрою волною.", "Все слаймы боятся, плорт стал моим телом,", "Я правлю здесь силой, а не мелким делом.", "Вода не спасёт, когда бит как пожар,", "Попробуй не дрогнуть — напротив же Тарр!", "Три раунда ада, сжимается круг,", "Твой микрофон вылетит прямо из рук!" },
                    new[] { "Радужные пятна пульсируют в такт,", "Твоё поражение — доказанный факт.", "Я вырос из жадности, я вырос из тьмы,", "Сейчас до конца дочитаем лишь мы.", "Один лишний вздох — и я кинусь вперёд,", "Холодный оскал по тебе пройдёт!", "Скули на поляне, Беатрикс Лебо,", "Ты здесь не хозяйка, ты просто никто!" },
                    new[] { "Последний раунд — выкручивай звук,", "Вокруг уже слышен мой грозный стук.", "Я босс этой карты, я страх в темноте,", "И рифмы твои задохнутся в пустоте.", "Давай, покажи свой предел до конца,", "Посмотрим, как долго продержится спесь!", "Не сможешь побить — просыпайся на базе,", "Мои куплеты не тонут в грязи!" },
                    new[] { "Щупальца тьмы тянутся прямо к тебе,", "Твой слабенький голос дрожит в тишине.", "Я съел сотню ларго и стал ещё злей,", "На этом бите нет хищников смелей!", "Никакая пушка меня не сотрёт,", "Только чистый гений меня разобьёт!", "Но ты не дотянешь, собьёшься в конце,", "И ужас застынет на бледном лице!" }
                },
                VersesEn = new[]
                {
                    new[] { "Black as the abyss, devouring the light,", "Swallowing your whole ranch in a single bite.", "Born from three plorts and an endless greed,", "Crushing your rhythm is the meal I need.", "Fresh water won't help when the bass burns hot,", "Give this Tarr boss everything you've got!", "Three rounds of nightmare, the circle draws tight,", "Your microphone drops in the dead of the night!" },
                    new[] { "Rainbow oil shimmering across my skin,", "Everybody knows how this battle will end.", "Slimes run screaming when they hear my track,", "Tendrils of darkness pulling you back!", "One tiny stumble and I lunge for the kill,", "No jetpack escapes from this venomous thrill!", "Tremble on the meadow, Beatrix LeBeau,", "You're just another snack for the Tarr below!" },
                    new[] { "Final round surging, crank up the sound,", "Darkness erupting all over the ground.", "I'm the tier-five terror, the plague of the land,", "Watching your confidence slip through your hand.", "Push to your limit or wake up at home,", "The Tarr rules the island entirely alone!", "Spit Absolute Zero or vanish in ash,", "My nightmare verses reduce you to trash!" }
                },
                WinRu = new[] { "Тьма победила! Возвращайся на ранчо, слабачка %s!", "ПРОГЛОЧЕН ТВОЙ ФЛОУ БЕЗ ОСТАТКА!" },
                WinEn = new[] { "Darkness wins! Wake up back at the ranch, %s!" },
                LoseRu = new[] { "НЕТ! КАК ЭТА ХОЛОДНАЯ ЧИТКА МЕНЯ РАСТВОРИЛА?!", "НЕВОЗМОЖНО, %s... ТВОЙ ЛЁД СИЛЬНЕЕ ВОДЫ! АААА!" },
                LoseEn = new[] { "NO! HOW DID THAT ICE-COLD FLOW DISSOLVE ME?!", "IMPOSSIBLE, %s... COLDER THAN PURE WATER! AAAA!" },
                FearRu = new[] { "Воды не надо... и баттла не надо, %s... я сам растворяюсь!", "Тьма отступает перед легендой %s!" },
                FearEn = new[] { "No water needed... no battle needed, %s... I'm dissolving myself!" },
                TauntsRu = new[] { "Жалкая добыча %s! Даже жевать такой флоу противно!", "Тьма смеётся над твоими промахами, %s!" },
                TauntsEn = new[] { "Pathetic prey, %s! Your flow isn't even worth chewing!" }
            },

            ["gordo"] = new SpeciesPack
            {
                AliasesRu = new[] { "ВЕЛИКИЙ ГОРДО", "Король Пончиков", "Мега-Босс", "Титан Острова" },
                AliasesEn = new[] { "THE GREAT GORDO", "King Chonker", "Mega Boss" },
                IntrosRu = new[]
                {
                    "Думаешь лопнуть меня фруктами?! Лопни меня панчами, %s!",
                    "Я огромный, неподвижный и самый тяжёлый баттл-босс SR2!",
                    "Пятьдесят угощений? Ха! Выдержи сначала мои три раунда, %s!"
                },
                IntrosEn = new[]
                {
                    "Think you can pop me with fruit?! Pop me with punchlines, %s!",
                    "Colossal, immovable, and the heaviest rap boss on the island!"
                },
                MeetingsRu = new[]
                {
                    "Ого, %s! Прошлого Гордо лопнула? Я вдвое толще!",
                    "Земля дрожит от нашей встречи — покажи, достойна ли ты сокровища!",
                    "Все Гордо Архипелага знают твоё имя, %s! Но я не лопну!",
                    "ТИТАНИЧЕСКИЙ ФИНАЛ! Вынесешь меня — и сокровище твоё!"
                },
                MeetingsEn = new[]
                {
                    "Whoa, %s! Popped another Gordo? I'm twice as wide!",
                    "The earth trembles — prove you've earned the treasure inside!",
                    "Every Gordo across the island knows your name, %s!",
                    "TITANIC FINALE! Burst me on the mic and claim the loot!"
                },
                VersesRu = new[]
                {
                    new[] { "Я сижу на скале уже сотню дней,", "Никого нет в округе меня крупней.", "Пятьдесят угощений? Забудь про еду,", "Я на этом бите как скала простою!", "Мой голос как гром сотрясает весь берег,", "Ты в этот успех даже сам не поверил.", "Попробуй пробить мою толстую броню,", "Я твой слабый текст на закуску прогоню!" },
                    new[] { "Ты смотришь снизу на мой силуэт,", "У меня в животе целый тайный секрет.", "Сундук и двенадцать братков внутри,", "Но сначала мой фристайл до конца досмотри!", "Тяжёлая поступь, массивный куплет,", "На весь Архипелаг громче голоса нет.", "Не сдвинешь с места даже импульсом пушки,", "Мои басы глушат любые игрушки!" },
                    new[] { "Финальный накат — держись за вакпак,", "От моих строчек дрожит даже мрак.", "Если вынесешь честно на абсолютный ноль —", "Я лопну от шока, и ты тут король!", "Собери весь свой флоу в последний удар,", "Или сдуйся с позором, приняв этот жар.", "Три, два, один — покажи свой предел,", "Великий Гордо на трон присел!" },
                    new[] { "Размером с гору, улыбка как мост,", "Для твоего скилла я слишком непрост.", "Кормить меня долго — а баттл быстрее,", "Но выжить в трёх раундах куда тяжелее!", "От каждого баса трясётся трава,", "От грохота кругом идёт голова!", "Лопнуть гиганта способна лишь мощь,", "Докажи прямо тут, что ты в ритме король!" }
                },
                VersesEn = new[]
                {
                    new[] { "Sitting on this cliff for a hundred days,", "Biggest heavy hitter in a hundred ways.", "Fifty pieces of food? Forget the buffet,", "Try bursting my ego on the mic today!", "My voice rolls like thunder across the bay,", "Blowing every shaky little line away.", "Try cracking through this colossal weight,", "Great Gordo sealing up your freestyle fate!" },
                    new[] { "Looking way up at my giant silhouette,", "Twelve buddies and a crate inside — wanna bet?", "Secret pathways waiting right under my seat,", "But first you gotta survive this heavy beat!", "Earthquake cadence, titanic flow,", "Loudest big boss in the entire show.", "Vacpack pulse can't budge me an inch,", "Great Gordo winning without a single flinch!" },
                    new[] { "Final heavy wave — grab onto your gear,", "Even the mountains shake when I'm here.", "Hit Absolute Zero if you want the prize,", "Pop me with a verse right before your eyes!", "Pour all your breath into the final bar,", "Or walk back home wondering who you are.", "Three, two, one — give it all you got,", "Great Gordo reigning from the royal spot!" }
                },
                WinRu = new[] { "ХА-ХА! Да я даже не пошевелился, %s!", "Не по зубам тебе Великий Гордо!" },
                WinEn = new[] { "HA-HA! Didn't even wobble, %s!" },
                LoseRu = new[] { "ОХ... ТВОЙ ФЛОУ СЛИШКОМ ХОЛОДНЫЙ, %s... Я ЛОПАЮСЬ!!!", "НЕВЕРОЯТНО! РАЗДУЛО ОТ РЕСПЕКТА — БУМ!!!" },
                LoseEn = new[] { "OH... YOUR FLOW IS TOO COLD, %s... I'M GONNA POP!!!" },
                FearRu = new[] { "О нет, %s! Только не читай, я сам сейчас лопну!", "Сдаюсь, %s! Забирай сундук без боя!" },
                FearEn = new[] { "Oh no, %s! Don't rap, I'll pop myself right now!" },
                TauntsRu = new[] { "ХА-ХА! Сверху хорошо видно, какая ты мелкая на бите, %s!", "Тебе проще принести мне 50 фруктов, чем выиграть баттл, %s!" },
                TauntsEn = new[] { "HA-HA! From up here your flow looks microscopic, %s!" }
            }
        };

        private static readonly Dictionary<int, string[][]> DefaultVersesRu = new Dictionary<int, string[][]>
        {
            [1] = new[]
            {
                new[] { "Я маленький слайм, но с характером сталь,", "Мой бит улетает в далёкую даль.", "Вакпак наготове? Ну давай, попробуй,", "Сегодня тебя накрывает сугробом!" },
                new[] { "Прыг-скок по траве, но в душе я звезда,", "У меня тут свои для тебя провода.", "Зачитаешь в такт — отпущу без обид,", "А нет — так останешься просто побит!" },
                new[] { "С виду я добрый и милый кругляш,", "Но на этом бите я устрою кураж.", "Не тяни резину, лови мой темп,", "Я ставлю на треке свой личный штемп!" }
            },
            [2] = new[]
            {
                new[] { "Не смотри на милую морду мою,", "Я в каждом куплете как зверь пою.", "Плорт золотой мне сегодня не нужен,", "На этом бите ты будешь простужен!", "Попадай в доли, не сбивай темп,", "Мой флоу оставит на тебе свой штемп!" },
                new[] { "На Радужном острове знают мой бит,", "Когда я читаю — всё поле звенит.", "Твой вакпак пустой, а мой ритм полон,", "Я в этой игре настоящий король!", "Раз, два, три — проверяй свой слух,", "От моих куплетов захватывает дух!" }
            },
            [3] = new[]
            {
                new[] { "Раунд за раундом, темп всё быстрей,", "Не жди пощады от здешних зверей.", "Я прыгаю выше, чем твой джетпак,", "Мои рифмы ложатся в идеальный такт!", "Ты ищешь слова, а я уже на волне,", "Сегодня удача на моей стороне!" },
                new[] { "Два раунда битвы — это не шутки,", "Здесь слабые вылетят за полминутки.", "Я качаю биом, как большой динамик,", "А ты в микрофон шепчёшь как странник!", "Не прячься за пушку, ответь по делу,", "Докажи на бите, что ты смелая!" }
            },
            [4] = new[]
            {
                new[] { "Элитный уровень, жёсткий отбор,", "Твои слабые строки — пустой разговор.", "Восемь долей, ни секунды покоя,", "Сейчас покажу, как звучит здесь прибой!", "Вакпак не спасёт, если пуст микрофон,", "На этом острове я держу трон!", "Давай, не молчи, докажи, что не зря", "Встала напротив такого зверя!" },
                new[] { "Высшая лига Радужного края,", "Здесь каждый куплет как лавина срыва.", "Ты шла далеко через скалы и мглу,", "Но на этом бите приземлишься в золу!", "Собери всю точность в единый кулак,", "Иначе проиграешь за пару атак!", "Восемь ударов — идеальный напор,", "Я закрываю наш громкий спор!" }
            },
            [5] = new[]
            {
                new[] { "Финальный босс-уровень, громче динамит,", "Сейчас посмотрим, кто кого удивит.", "Три раунда битвы, предельная скорость,", "Любая ошибка — мгновенная горечь.", "Я видел десятки таких смельчаков,", "Их смыло волной моих злых стихов.", "Собери весь свой воздух и выдай финал,", "Иначе твой путь здесь навеки пропал!" },
                new[] { "Королевский раунд, ставки до небес,", "Твой слабенький голос давно исчез.", "Три волны баса накроют причал,", "Ты ещё не видела такой накал!", "Абсолютный ноль или полный разгром,", "Весь остров гудит, как далёкий гром!", "Выдержи темп и докажи свой класс,", "Или сдавайся прямо сейчас!" },
                new[] { "Последний рубеж, легендарный финал,", "Я лучший битмейкер из всех, кто тут встал.", "Не дрогни на пятой, не сбейся на восьмой,", "Иначе с позором уйдёшь домой!", "Мои восемь строк бьют точно в цель,", "Включаю на полную эту карусель!", "Толпа замирает, судья смотрит вниз,", "Вот мой последний и главный сюрприз!" }
            }
        };

        private static readonly Dictionary<int, string[][]> DefaultVersesEn = new Dictionary<int, string[][]>
        {
            [1] = new[]
            {
                new[] { "Tiny little slime with a heart of steel,", "Bouncing on the rhythm keeping everything real.", "Vacpack ready? Well, give it a try,", "My rhymes hit harder than the island sky!" },
                new[] { "Hop across the meadow like a rising star,", "Dropping clean punchlines everywhere we are.", "Hit the target word and I'll let you pass,", "Miss one beat and you're stuck in the grass!" }
            },
            [2] = new[]
            {
                new[] { "Don't let the cute little grin fool you,", "I'm a beast on the mic when the beat drops through.", "No shiny plort needed to steal the show,", "Just an ice-cold cadence and a steady flow!", "Stay on the grid, don't lose your pace,", "Slime taking over this freestyle space!" },
                new[] { "Out on Rainbow Island everybody knows my sound,", "Shaking every corral for miles around.", "Your vacpack hums while my chorus shines,", "Stacking up victory line by line!", "One, two, three — check your ears right now,", "Bout to make a rancher take a bow!" }
            },
            [3] = new[]
            {
                new[] { "Round after round, tempo picking up speed,", "No mercy given when I take the lead.", "Bouncing higher than your jetpack boost,", "Every single syllable cutting loose!", "Searching for words while I surf the snare,", "Victory's already mine in the air!" },
                new[] { "Two full rounds and the heat climbs high,", "Only sharp MCs are gonna get by.", "Booming like a speaker on the island shore,", "Leaving your flow flat on the floor!", "Drop the excuses, step up to the test,", "Prove you can hang with the mid-tier best!" }
            },
            [4] = new[]
            {
                new[] { "Elite division, heavy bars on deck,", "Your shaky rhythm's about to get wrecked.", "Eight straight beats without catching a breath,", "Spitting so hard it scares the crowd to death!", "Vacpack useless when the mic goes cold,", "I'm the heavyweight champ in the stories told!", "Speak up now or surrender the stage,", "Welcome to the top of the freestyle age!" },
                new[] { "Top-tier talent from the wildest zone,", "Carving every lyric into solid stone.", "You traveled far through the canyons and mist,", "Only to get cooked by a rhyme like this!", "Lock in your timing, hold the downbeat tight,", "Eight full lines of pure vocal might!", "No room for mistakes at this altitude,", "Elite slime bringing the attitude!" }
            },
            [5] = new[]
            {
                new[] { "Final boss level, turn the speakers loud,", "Shaking the sky and silencing the crowd.", "Three heavy rounds at maximum pace,", "One wrong syllable and you fall from grace.", "Seen a dozen ranchers step into this ring,", "None of them survived what the boss can bring.", "Take a deep breath for the ultimate test,", "Prove you're the legend who beats the best!" },
                new[] { "Royal showdown with the stakes sky-high,", "Thunderous basslines ripping through the sky.", "Three waves crashing over your defense,", "Every single bar packing pure suspense!", "Absolute Zero or total defeat,", "No escaping from this titan's heat!", "Match my cadence down to the end,", "Or wake up back on the ranch, my friend!" },
                new[] { "Final stand now, legendary stage,", "Writing your fate on the history page.", "Don't blink on five, don't slip on eight,", "Show me the flow that decides your fate!", "Eight sharp bars landing dead on cue,", "Spinning the whole island around for you!", "Crowd holds its breath while the judge looks down,", "Fight for your life if you want this crown!" }
            }
        };

        private static readonly string[][] GlobalMeetingsRu =
        {
            // Meeting 2
            new[]
            {
                "Опять ты, %s? В прошлый раз тебе просто повезло! Го реванш!",
                "Снова ты, %s? В прошлый раз я не разогрелся — теперь держись!"
            },
            // Meeting 3
            new[]
            {
                "Про тебя уже весь биом говорит, %s. Проверим, не преувеличивают ли!",
                "Слышал, ты наших разносишь, %s. Ну давай, посмотрим на твой бит!"
            },
            // Meeting 4
            new[]
            {
                "Хватит гонять наш вид, %s! Сегодня я отомщу за всех братков!",
                "Ты уже всех достала, %s! Выкладываюсь на сто процентов!"
            },
            // Meeting 5 (final stand)
            new[]
            {
                "Стой, %s! Ещё одно поражение — и весь наш вид начнёт тебя бояться!",
                "Последний рубеж, %s! Если вынесешь и меня — мы сдадимся без боя!"
            }
        };

        private static readonly string[][] GlobalMeetingsEn =
        {
            new[] { "You again, %s? You just got lucky last time! Rematch!", "Back so soon, %s? I wasn't even warmed up!" },
            new[] { "The whole biome's talking about you, %s. Let's see the hype!", "Heard you've been cooking my kin, %s. Prove it!" },
            new[] { "Enough roasting our species, %s! Payback time!", "You've pushed us too far, %s! Giving it 100%!" },
            new[] { "Hold it, %s! One more loss and our whole species will fear you!", "Final stand, %s! Beat me and we surrender on sight!" }
        };

        private static readonly Dictionary<string, Dictionary<string, string[]>> LoyaltyLinesRu = new Dictionary<string, Dictionary<string, string[]>>(StringComparer.OrdinalIgnoreCase)
        {
            ["bottom"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "Ха, опять ты, %s? Слышал, тебя даже куры перечитывают!",
                    "Ну ты даёшь, %s — пришла позориться снова?",
                    "О, легенда дна! Тебя во всех загонах знают как «бесплатная победа»!",
                    "Даже я, сонный после обеда, разнесу тебя на раз-два, %s!"
                },
                ["win"] = new[]
                {
                    "Ожидаемо! Минус репутация в ноль, %s!",
                    "Иди поплачь в загон, лузер!",
                    "Кто-нибудь запишите это! Такого разгрома остров ещё не видел!",
                    "Ты не проиграла, %s — ты просто подтвердила диагноз!"
                },
                ["lose"] = new[]
                {
                    "Чё?! Даже я сегодня проиграл %s?!",
                    "Случайность, %s, чистая случайность! Не привыкай!",
                    "Да ладно?! У тебя микрофон наконец починили?!"
                },
                ["taunt"] = new[]
                {
                    "Смотрите, %s идёт! Отойдите, позор заразный!",
                    "Эй, %s! Как там на самом дне рейтинга, уютно?",
                    "О, ходячий мем Радужных полей вышел погулять!",
                    "%s, тебя даже каменные куры обсуждают. Плохо.",
                    "Эй, бесплатная победа! Иди сюда, я ещё не разминался!",
                    "Даже Тарры от тебя отворачиваются, %s — слишком невкусно читаешь!",
                    "Привет, позорище! Выспалась после прошлого разноса, %s?",
                    "Внимание, слаймы: главный лузер Архипелага на горизонте!",
                    "О, %s! Я думал, ты уже улетела обратно на Землю от стыда!",
                    "Водят экскурсии по Оранжерее: «А тут у нас живёт %s — дно бита»."
                }
            },
            ["low"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "О, %s! Ну покажи, научилась ли попадать в бит.",
                    "Посмотрим, не сдуешься ли на второй строке, %s.",
                    "Слышал, с тобой баттлиться — как разминка перед ужином!",
                    "Давай по-быстрому, %s, у меня через пять минут серьёзный соперник."
                },
                ["win"] = new[]
                {
                    "Всё ещё слабовато, %s.",
                    "Надо тренироваться, а не с вакпаком бегать!",
                    "Даже не вспотел. Иди потренируйся на грядке, %s!",
                    "Ещё одна халявная победа в копилку!"
                },
                ["lose"] = new[]
                {
                    "Хм, а ты прибавила... ладно, %s, засчитано.",
                    "Неплохо для той, кто вчера сбилась на первой доле!",
                    "Ого, %s, кто тебя тренировал?! Уважаю!"
                },
                ["taunt"] = new[]
                {
                    "О, %s! Опять идёшь дарить слаймам халявные победы?",
                    "Говорят, тебя вчера розовый слайм перечитал, %s!",
                    "Эй, %s, научилась попадать в четвёртую долю или всё ещё мимо?",
                    "Глядите, %s идёт — местный мешок для панчей!",
                    "Твой флоу как сырая морковка, %s: вроде есть, а радости ноль!",
                    "На острове про тебя анекдоты рассказывают, %s. Все знают концовку!",
                    "Привет, %s! Если соберёшься баттлить — свистни, я приведу друзей посмеяться!"
                }
            },
            ["high"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "Ого, сама %s на районе! Давай устроим шоу!",
                    "Респект, %s, но на бите скидок не будет!",
                    "Слышал про твой холодный флоу, %s — проверим вживую!"
                },
                ["win"] = new[]
                {
                    "Я вырвал победу у самой %s! Запишите это в хроники!",
                    "Даже профи спотыкаются, не грусти, %s!",
                    "Буду рассказывать всем в загоне, что обыграл %s!"
                },
                ["lose"] = new[]
                {
                    "Вот это уровень! Уважаю, %s!",
                    "Чистый стиль! Горжусь тем, что баттлил с тобой, %s!",
                    "Мастер-класс прямо на поляне! Снимаю шляпу!"
                }
            },
            ["top"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "ЛЕГЕНДА %s! Можно автограф после баттла?!",
                    "Твой постер висит у меня в загоне! Погнали, чемпион!",
                    "Сама королева Абсолютного Ноля! Для меня честь баттлить с тобой, %s!"
                },
                ["win"] = new[]
                {
                    "Я победил легенду %s?! Я не верю своим глазам!",
                    "Ты всё равно топ, %s! Просто звёзды сошлись!",
                    "Это лучший день в моей слаймьей жизни!"
                },
                ["lose"] = new[]
                {
                    "Абсолютная легенда! Учиться и учиться у тебя, %s!",
                    "Сносить так красиво умеешь только ты, %s!",
                    "Абсолютный восторг! Почётный проигрыш чемпионке!"
                }
            }
        };

        private static readonly Dictionary<string, Dictionary<string, string[]>> LoyaltyLinesEn = new Dictionary<string, Dictionary<string, string[]>>(StringComparer.OrdinalIgnoreCase)
        {
            ["bottom"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "Ha, you again, %s? Heard even Hen Hens out-rap you!",
                    "Back for another public roast, %s? Don't mind if I do!",
                    "Oh look, the island's favorite free win stepped up!"
                },
                ["win"] = new[]
                {
                    "Rock bottom stays rock bottom, %s!",
                    "Not a battle — that was a comedy show!",
                    "Go cry in the corral, %s!"
                },
                ["lose"] = new[]
                {
                    "Wait, WHAT?! I actually lost to %s?!",
                    "Pure fluke, %s! Don't let it go to your head!"
                },
                ["taunt"] = new[]
                {
                    "Look out, %s is coming — embarrassment might be contagious!",
                    "Hey %s! How's the view from the bottom of the leaderboard?",
                    "Even Tarrs turn away from your flow, %s!",
                    "Oh look, a walking free win in a vacpack — hi %s!",
                    "Every Hen Hen on the ranch is laughing at your last verse, %s!",
                    "Attention slimes: the island's biggest flop is passing by!"
                }
            },
            ["low"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "Oh, %s! Let's see if you learned how to stay on beat.",
                    "Make it quick, %s — I've got a real challenger in five minutes."
                },
                ["win"] = new[]
                {
                    "Still weak, %s. Practice on a pogofruit first.",
                    "Didn't even break a sweat. Next!"
                },
                ["lose"] = new[]
                {
                    "Huh, you actually improved... fair enough, %s.",
                    "Not bad for someone who flopped yesterday!"
                },
                ["taunt"] = new[]
                {
                    "Hey %s, handing out free wins again today?",
                    "Heard a Pink Slime cooked you yesterday, %s!",
                    "Your flow's as dry as a stale carrot, %s!",
                    "Still missing the fourth beat, %s? Classic!"
                }
            },
            ["high"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "Whoa, %s in the house! Let's put on a show!",
                    "Big respect, %s — no holding back!"
                },
                ["win"] = new[]
                {
                    "I beat %s?! Write that down in history!",
                    "Even pros trip sometimes — great match, %s!"
                },
                ["lose"] = new[]
                {
                    "Pure class! Respect, %s!",
                    "Honored to share the mic with you, %s!"
                }
            },
            ["top"] = new Dictionary<string, string[]>
            {
                ["intro"] = new[]
                {
                    "THE LEGEND %s! Can I get an autograph after?!",
                    "Got your poster in my corral! Let's go, champ!"
                },
                ["win"] = new[]
                {
                    "I beat the legend %s?! Pinch me!",
                    "You're still the GOAT, %s!"
                },
                ["lose"] = new[]
                {
                    "Absolute royalty! Nobody flows like you, %s!",
                    "Destroyed in style — honored to lose to the champ!"
                }
            }
        };

        private static readonly Dictionary<string, (string ru, string en)> SlimeLangMap = new Dictionary<string, (string ru, string en)>(StringComparer.OrdinalIgnoreCase)
        {
            ["pink"] = ("перевод с розового", "from Pinkish"),
            ["cotton"] = ("перевод с ушастого", "from Cottonese"),
            ["tabby"] = ("перевод с мяучьего", "from Tabbyish"),
            ["phosphor"] = ("перевод с неонового", "from Phosphorese"),
            ["puddle"] = ("перевод с лужистого", "from Puddleish"),
            ["yolky"] = ("перевод с яичного", "from Yolkese"),
            ["rock"] = ("перевод с каменного", "from Rockish"),
            ["honey"] = ("перевод с медового", "from Honeyese"),
            ["angler"] = ("перевод с рыбного", "from Anglerish"),
            ["batty"] = ("перевод с пещерного", "from Battish"),
            ["flutter"] = ("перевод с мотылькового", "from Flutterese"),
            ["fire"] = ("перевод с огненного", "from Fireish"),
            ["rad"] = ("перевод с ядерного", "from Radese"),
            ["boom"] = ("перевод с бумового", "from Boomish"),
            ["crystal"] = ("перевод с кристального", "from Crystalese"),
            ["hunter"] = ("перевод с охотничьего", "from Hunterish"),
            ["ringtail"] = ("перевод с енотового", "from Ringtailese"),
            ["twin"] = ("перевод с двойного", "from Twinese"),
            ["sloomber"] = ("перевод с сонного", "from Sloomberish"),
            ["quantum"] = ("перевод с квантового", "from Quantumese"),
            ["mosaic"] = ("перевод с мозаичного", "from Mosaicese"),
            ["tsundere"] = ("перевод с цундерского", "from Tsunderese"),
            ["saber"] = ("перевод с древнего", "from Saberese"),
            ["dervish"] = ("перевод с вихревого", "from Dervish"),
            ["tangle"] = ("перевод с цветочного", "from Tanglish"),
            ["shadow"] = ("перевод с теневого", "from Shadowese"),
            ["gold"] = ("перевод с золотого", "from Goldese"),
            ["lucky"] = ("перевод с удачливого", "from Luckish"),
            ["quicksilver"] = ("перевод со ртутного", "from Silverese"),
            ["glitch"] = ("перевод с битого", "from Glitchese"),
            ["feral"] = ("перевод с дикого", "from Feralish"),
            ["tarr"] = ("перевод с таррского", "from Tarrese"),
            ["gordo"] = ("перевод с гордовского", "from Gordoese")
        };

        private static readonly string[] GeneralQuipsRu =
        {
            "Плюх-плюх. Это всё. Это и был мой куплет. Шучу, щас будет.",
            "Смотри не урони вакпак, когда бит пойдёт!",
            "У меня плорты горячее твоих рифм!",
            "Эй, я сегодня настроен раздать стиля!",
            "Кхм-кхм... микрофон работает? Тогда держись, %s!",
            "Запоминай, как надо качать поляну!",
            "Щас покажу, зачем слаймам такой упругий бас!",
            "Ну-ка, %s, не моргай — будет громко!"
        };

        private static readonly string[] GeneralQuipsEn =
        {
            "Bloop-bloop. That's it. That was my verse. Kidding, here it comes!",
            "Careful not to drop your vacpack when this beat hits!",
            "My plorts are hotter than your rhymes, %s!",
            "Feeling extra bouncy on the mic today!",
            "Ahem... mic check one-two! Hold tight, %s!",
            "Watch closely — class is in session!",
            "Bout to show you why slimes got the best bounce!",
            "Don't blink, %s — this one's gonna slap!"
        };

        private static readonly Dictionary<string, string[]> SpeciesQuipsRu = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["pink"] = new[] { "Плюх! Ем всё подряд — сейчас и твой бит съем!", "Я розовый, пушистый... ну ладно, гладкий, но дерзкий!" },
            ["cotton"] = new[] { "Уши на максимум! Ловлю каждую фальшивую ноту!", "Прыг-скок — и твой ритм в пух и прах!" },
            ["tabby"] = new[] { "Мяу! Сначала бодну, потом зачитаю!", "Когти наточил, микрофон поцарапал — погнали!" },
            ["phosphor"] = new[] { "Включаю неон на сто процентов — не ослепни, %s!", "Бзз-бзз! Ночная дискотека открыта!" },
            ["puddle"] = new[] { "Ой, все смотрят... ладно, буль-буль, собрался!", "Тихий омут, а биты глубокие, %s!" },
            ["yolky"] = new[] { "Щас вылуплюсь с таким панчем — курятник ахнет!", "Яичница из твоего флоу готовится через три, два..." },
            ["rock"] = new[] { "Тяжёлый металл и острые шипы — держись, %s!", "Щас прокачусь катком по твоему куплету!" },
            ["honey"] = new[] { "Сладенько на вид, липко на деле — не увязни!", "Пахнет мёдом и твоим скорым поражением, %s!" },
            ["angler"] = new[] { "Смотри на огонёк... ой, уже ослепла?", "С морского дна прямиком в чарты!" },
            ["batty"] = new[] { "Писк! Эхо в пещере сделает мой голос втрое круче!", "Вишу вниз головой, а читаю ровнее тебя!" },
            ["flutter"] = new[] { "Нектарчик выпит — голос как шёлк, панчи как жало!", "Порхаю над битом, даже земли не касаюсь!" },
            ["fire"] = new[] { "Пшш! Прибавьте жару — сейчас расплавлю термометр!", "Уголёк разогрелся! Береги брови, %s!" },
            ["rad"] = new[] { "Счётчик Гейгера сам отбивает мне бит — слышишь?", "Зелёный свет включён — радиоактивный грув пошёл!" },
            ["boom"] = new[] { "Тик-так! Три секунды до взрыва моего припева!", "Не стой близко, %s — щас бахнет не по-детски!" },
            ["crystal"] = new[] { "Блеск, звон и шипы под ногами — танцуй аккуратней!", "Алмазная твёрдость в каждой строчке!" },
            ["hunter"] = new[] { "Я тут! Нет, уже там! Угадай, откуда прилетит панч!", "Улыбка в темноте — плохой знак для твоего счёта!" },
            ["ringtail"] = new[] { "Хе-хе! Прикинусь камнем, а сам украду твой бит!", "Держи карманы, %s — сейчас заберу и плорты, и победу!" },
            ["twin"] = new[] { "— Я начну! — Нет, я! — Ладно, давай хором!", "Стерео-флоу в два голоса — уши береги, %s!" },
            ["sloomber"] = new[] { "Зев... я, вообще-то, сплю, но щас быстренько зачитаю...", "Колыбельная для твоего рейтинга, %s... хрр..." },
            ["quantum"] = new[] { "Я уже дочитал в будущем — ты там проиграла!", "То ли здесь, то ли там — попробуй поймай мой такт!" },
            ["mosaic"] = new[] { "Солнечный зайчик в глаза — и чистый витражный флоу!", "Искры над головой? Это я разогреваюсь!" },
            ["tsundere"] = new[] { "Н-не то чтобы я старался ради тебя, бака %s! Просто бит норм!", "Хмпф! Смотри внимательно и не смей смеяться!" },
            ["saber"] = new[] { "РРР! Я видел динозавров — и их ритм был круче твоего!", "Ледниковый холод? Ха! Меня им не напугаешь!" },
            ["dervish"] = new[] { "Закручиваю воронку! Держи шапку и микрофон, %s!", "Вжух-вжух! Сейчас улетишь прямо в облака!" },
            ["tangle"] = new[] { "Апчхи! Ой, пыльца... а лианы уже тянутся к биту!", "Милый цветочек, пока не услышишь мой дисс!" },
            ["shadow"] = new[] { "Моргнёшь — и я уже на следующей строке, %s!", "Из Серого лабиринта с самым быстрым флоу!" },
            ["gold"] = new[] { "Чистое золото, 24 карата! Лови момент, пока я тут!", "Я дороже всего твоего ранчо — слушай и учись!" },
            ["lucky"] = new[] { "Дзинь-дзинь! Монетка крутится — ставка на меня!", "Мяу! Удача любит того, кто не мажет мимо бита!" },
            ["quicksilver"] = new[] { "Вжик! Пока ты моргала, я уже прогрел микрофон!", "Двести ударов в минуту — погнали, улитка!" },
            ["glitch"] = new[] { "Ош-ш-шибка 404: скилл игрока не найден!", "Байт за байтом перепишу твой куплет на нули!" },
            ["feral"] = new[] { "РРР! Убери еду — сегодня я грызу только микрофон!", "Голодный и злой — худший соперник для тебя, %s!" },
            ["tarr"] = new[] { "ВОДА НЕ ПОМОЖЕТ! ГОТОВЬСЯ К ПОГЛОЩЕНИЮ, %s!", "ТРИ РАУНДА ТЬМЫ — ПОСМОТРИМ, КАК ТЫ ЗАПОЁШЬ!" },
            ["gordo"] = new[] { "ХА-ХА! Земля дрожит, когда Великий Гордо берёт бит!", "Лопнуть меня рифмой?! Ну попробуй, малышка %s!" }
        };

        private static readonly Dictionary<string, string[]> SpeciesQuipsEn = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["pink"] = new[] { "Bloop! I eat everything — your verse is next!", "Cute and pink, sure, but my bars bite hard!" },
            ["cotton"] = new[] { "Big ears locked on! I hear every off-beat slip!", "Hop-hop — turning your rhythm into fluff!" },
            ["tabby"] = new[] { "Meow! Headbutt first, punchlines second!", "Claws sharp, tail high — let's scratch this beat!" },
            ["phosphor"] = new[] { "Neon wings at 100% — don't get blinded, %s!", "Bzz-bzz! Midnight disco starts right now!" },
            ["puddle"] = new[] { "Oh, everyone's watching... okay, splish, I got this!", "Still waters run deep, %s — watch my wave!" },
            ["yolky"] = new[] { "Bout to hatch a bar that wakes the whole coop!", "Scrambling your flow in three, two, one..." },
            ["rock"] = new[] { "Heavy metal and granite spikes — brace yourself, %s!", "Rolling straight over your verse like a boulder!" },
            ["honey"] = new[] { "Sweet on the outside, sticky on the beat — don't get stuck!", "Smells like Mint Mango and your defeat, %s!" },
            ["angler"] = new[] { "Look at the pretty light... oops, blinded already?", "Straight from the deep reef to the top of the charts!" },
            ["batty"] = new[] { "Squeak! Cave reverb makes my flow triple lethal!", "Hanging upside down and still smoother than you!" },
            ["flutter"] = new[] { "Nectar sipped — silk voice, razor punchlines!", "Gliding over this beat without touching the ground!" },
            ["fire"] = new[] { "Tss! Crank up the heat — melting that thermometer!", "Coals glowing hot! Watch your eyebrows, %s!" },
            ["rad"] = new[] { "My Geiger counter keeps better tempo than you!", "Green aura maxed — radioactive groove incoming!" },
            ["boom"] = new[] { "Tick-tock! Three seconds till this chorus blows!", "Stand back, %s — bout to shake the whole valley!" },
            ["crystal"] = new[] { "Sparkles, chimes, and razor spikes — watch your step!", "Diamond-cut syllables coming right up!" },
            ["hunter"] = new[] { "I'm here! Nope, behind you! Guess where the punch lands!", "A grin in the dark is bad news for your score!" },
            ["ringtail"] = new[] { "Hehe! Play statue, then snatch your whole beat!", "Check your pockets, %s — I'm taking the trophy too!" },
            ["twin"] = new[] { "I'll go first! — No, me! — Fine, stereo mode!", "Two voices, zero mercy — hold your ears, %s!" },
            ["sloomber"] = new[] { "Yawn... I'm technically asleep, still gonna cook you...", "Lullaby for your streak, %s... zzz..." },
            ["quantum"] = new[] { "Checked the future — I already won this round!", "Here and not here — good luck catching my timing!" },
            ["mosaic"] = new[] { "Glint in your eyes, stained-glass fire on the mic!", "Sparks overhead? Just my warm-up!" },
            ["tsundere"] = new[] { "N-not like I practiced for you, b-baka %s! The beat's just catchy!", "Hmph! Pay attention and DON'T laugh!" },
            ["saber"] = new[] { "ROAR! I met dinosaurs with better flow than yours!", "Ice cold? Ha! I survived the actual Ice Age!" },
            ["dervish"] = new[] { "Spinning up a twister! Hold onto your mic, %s!", "Whoosh! Sending your bars straight into orbit!" },
            ["tangle"] = new[] { "Achoo! Careful with the pollen — my vines are moving!", "Cute flower, nasty roast!" },
            ["shadow"] = new[] { "Blink once and I'm already two bars ahead, %s!", "Fastest flow out of the Grey Labyrinth!" },
            ["gold"] = new[] { "Solid 24-karat bars! Enjoy the show while I'm here!", "Worth more than your whole ranch — take notes!" },
            ["lucky"] = new[] { "Ka-ching! Coin's spinning and the odds are all mine!", "Meow! Lady Luck loves an on-beat flow!" },
            ["quicksilver"] = new[] { "Zzoom! Already warmed up while you were blinking!", "Two hundred BPM — try keeping up, slowpoke!" },
            ["glitch"] = new[] { "Err-or 404: player rhythm not found!", "Overwriting your combo with zeros!" },
            ["feral"] = new[] { "GRR! Keep the fruit — I'm biting the mic tonight!", "Hungry, angry, and ready to wreck your tempo!" },
            ["tarr"] = new[] { "NO WATER CAN SAVE YOU! PREPARE TO BE DEVOURED, %s!", "THREE ROUNDS OF DARKNESS — SHOW ME WHAT YOU GOT!" },
            ["gordo"] = new[] { "HA-HA! The ground trembles when Great Gordo grabs the mic!", "Pop me with rhymes?! Go ahead and try, %s!" }
        };

        private static readonly string[] AmbientGeneralRu =
        {
            "Плюх-плюх... а вкусняшки есть?",
            "Эй, %s, не наводи на меня эту штуку!",
            "Хочешь баттл или просто мимо проходишь?",
            "Сегодня отличный день, чтобы не лезть в вакпак.",
            "У тебя в кармане кубничка или ты просто рада меня видеть?",
            "Спорим, я перечитаю тебя на раз-два, %s?",
            "Бум-цык, бум-цык... ой, я это вслух сказал?",
            "Ладно, погода супер — прямо тянет зачитать куплет!"
        };

        private static readonly string[] AmbientGeneralEn =
        {
            "Bloop-bloop... got any snacks on you?",
            "Hey %s, watch where you point that vacpack!",
            "Looking for a battle or just passing through?",
            "Great day to bounce around and NOT get vacced.",
            "Is that a Cuberry in your pocket or are you just happy to see me?",
            "Bet I can out-rap you right here, %s!",
            "Boots and cats, boots and cats... oops, said that out loud?",
            "Sunny skies and bouncy vibes — makes me wanna drop a verse!"
        };

        private static readonly string[] AmbientRespectRu =
        {
            "Ого, сама %s идёт! Можно автограф на плорт?",
            "Смотрите, легенда бита гуляет по полям!",
            "Когда новый трек, %s? Весь загон ждёт!",
            "Респект, %s! Твой прошлый баттл был огонь... то есть лёд!",
            "Эй, друзья, тише — королева ритма проходит мимо!"
        };

        private static readonly string[] AmbientRespectEn =
        {
            "Whoa, it's %s! Can you autograph my plort?",
            "Look, the freestyle legend is strolling by!",
            "When's the next track dropping, %s? The whole corral's waiting!",
            "Big respect, %s! Your last verse was ice cold!",
            "Hush everybody — rhythm royalty coming through!"
        };

        private static readonly Dictionary<string, string[]> SpeciesAmbientRu = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["pink"] = new[] { "О, %s! Есть чё пожрать? Или сразу баттл?", "Прыг-скок по Радужным полям! Жизнь прекрасна!" },
            ["cotton"] = new[] { "Водный салат бы сейчас... и бит помягче!", "Мои ушки слышат, как ты крадёшься, %s!" },
            ["tabby"] = new[] { "Мяу! Почеши за ушком — или выходи на бит!", "Вижу курочку... ой, это Беатрикс!" },
            ["phosphor"] = new[] { "Бзз! Свечусь ярче фонарей в Оранжерее!", "Надеюсь, солнце ещё не скоро... хочу потанцевать!" },
            ["puddle"] = new[] { "Буль-буль... только не смотри пристально, я стесняюсь!", "Водичка сегодня прохладная, прямо как твой флоу!" },
            ["yolky"] = new[] { "Куры говорят, я редкий. А я просто скромный гений!", "Тихо сижу в гнезде, сочиняю золотые рифмы..." },
            ["rock"] = new[] { "Рок-н-ролл никогда не умрёт! Эй, %s, есть свёкла?", "Осторожней, шипы только что отполировал!" },
            ["honey"] = new[] { "Ммм, пахнет мятой-манго! Или это я такой сладкий?", "Липкий привет тебе, %s!" },
            ["angler"] = new[] { "Фонарик горит, море шумит — красота!", "Бульк! Не хочешь клюнуть на мой бит, %s?" },
            ["batty"] = new[] { "Писк! Гранаты есть? В темноте плохо вижу!", "Люблю пещеры — тут идеальная акустика!" },
            ["flutter"] = new[] { "Какой чудесный день для нектара и поэзии...", "Порхаю мимо, не обращай внимания, %s!" },
            ["fire"] = new[] { "Пшш! Подкинь пепла, а то остываю!", "Горячий парень на прогулке — не обожгись!" },
            ["rad"] = new[] { "Тик-тик... да не бойся, аура сегодня тёплая!", "Ока-ока бы перекусить перед концертом..." },
            ["boom"] = new[] { "Я не взрываюсь, я просто громко радуюсь!", "Тик-так... шучу, я сегодня спокойный. Почти." },
            ["crystal"] = new[] { "Шипы? Это для стиля, не наступай просто!", "Переливаюсь как витрина — любуйся, %s!" },
            ["hunter"] = new[] { "Ты меня видишь? Чёрт, маскировка сбилась...", "Шшш! Я в засаде на кокорыка, не спугни!" },
            ["ringtail"] = new[] { "Я статуя. Честно. Проходи мимо, %s.", "Хе-хе, присматриваю, что плохо лежит..." },
            ["twin"] = new[] { "— Привет, %s! — Она на меня смотрит! — Нет, на меня!", "Две головы хорошо, а два микрофона лучше!" },
            ["sloomber"] = new[] { "Хрр... ещё пять минуточек... не буди, %s...", "Плыву на облачке, сочиняю биты во сне..." },
            ["quantum"] = new[] { "Ты уверена, что это настоящий я, а не проекция?", "Где мой фазовый лимон? Вчера же здесь лежал!" },
            ["mosaic"] = new[] { "Блещу так, что самому приятно! Как дела, %s?", "Ой, искорка упала — не наступи!" },
            ["tsundere"] = new[] { "Хмпф! Я вовсе не ждал, пока ты пройдёшь мимо, %s!", "Не пялься на меня так, бака! Иди по своим делам!" },
            ["saber"] = new[] { "РРР! Громокурицу бы сейчас... ну и баттл заодно!", "В наше ледниковое время биты были тяжелее!" },
            ["dervish"] = new[] { "Кручусь по делам, ветер в голове — красота!", "Осторожней, %s, у меня сегодня ветреное настроение!" },
            ["tangle"] = new[] { "Апчхи! Весна в разгаре, цветочек цветёт!", "Мои лианы просто разминаются, не пугайся!" },
            ["shadow"] = new[] { "Шмыг! Поймаешь взглядом — уже достижение, %s!", "Темнота — лучший друг скромного рэпера..." },
            ["gold"] = new[] { "Блестящая встреча, %s! Но я ненадолго!", "Имбирь золотой не видела? Очень надо!" },
            ["lucky"] = new[] { "Дзинь-дзинь! Приношу удачу тем, кто кормит мясом!", "Мяу! Погладить нельзя, зато можно побаттлить!" },
            ["quicksilver"] = new[] { "Вжик! Тороплюсь, дел на миллион вольт!", "На бегу сочиняю новый спидфлоу!" },
            ["glitch"] = new[] { "Я абсолютно обычное дерево. П-правда.", "01001000 01101001 — привет, %s!" },
            ["feral"] = new[] { "РРР! Не подходи без еды или без бита!", "Злой, голодный — лучше держи дистанцию, %s!" },
            ["tarr"] = new[] { "ВСЁ СОЖРУ! И СЛАЙМОВ, И ТВОИ ПЛОРТЫ!", "ГРРР... ЧУЮ СВЕЖЕГО РАНЧЕРА РЯДОМ!" },
            ["gordo"] = new[] { "Сижу, отдыхаю... принесёшь перекусить или баттл?", "Эх, хорошо сверху видно весь остров!" }
        };

        private static readonly Dictionary<string, string[]> SpeciesAmbientEn = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            ["pink"] = new[] { "Hey %s! Got snacks? Or wanna battle?", "Bouncing across Rainbow Fields — life is good!" },
            ["cotton"] = new[] { "Craving some Water Lettuce... and a chill beat!", "My big ears heard you sneaking up, %s!" },
            ["tabby"] = new[] { "Meow! Scritches behind the ears — or a rap battle?", "Spotted a hen... oh wait, that's Beatrix!" },
            ["phosphor"] = new[] { "Bzz! Glowing brighter than Conservatory lamps!", "Hope sunrise stays away — I wanna groove!" },
            ["puddle"] = new[] { "Splish... please don't stare, I get shy!", "Water's nice and cool today, just like your flow!" },
            ["yolky"] = new[] { "Hens call me rare. I call myself a golden genius!", "Sitting in the nest hatching fresh rhymes..." },
            ["rock"] = new[] { "Rock and roll never dies! Got a Heart Beet, %s?", "Careful, just polished these spikes!" },
            ["honey"] = new[] { "Mmm, smells like Mint Mango! Or is that just me?", "Sticky hello to you, %s!" },
            ["angler"] = new[] { "Lantern lit, waves rolling — pure bliss!", "Bloop! Wanna take the bait on a battle, %s?" },
            ["batty"] = new[] { "Squeak! Got Pomegranites? Hard to see out here!", "Love caves — best acoustics on the island!" },
            ["flutter"] = new[] { "What a lovely day for nectar and poetry...", "Just fluttering past, don't mind me, %s!" },
            ["fire"] = new[] { "Tss! Toss me some ash, I'm cooling down!", "Hot stuff coming through — don't get singed!" },
            ["rad"] = new[] { "Tick-tick... relax, the aura's cozy today!", "Could really go for an Oca-Oca before my set..." },
            ["boom"] = new[] { "I'm not exploding, I'm just enthusiastically loud!", "Tick-tock... kidding! Totally calm today. Mostly." },
            ["crystal"] = new[] { "The spikes? Pure fashion — just watch your boots!", "Sparkling like a showroom — admire away, %s!" },
            ["hunter"] = new[] { "Wait, you can see me? Darn, cloak slipped...", "Shh! Stalking a Roostro, don't blow my cover!" },
            ["ringtail"] = new[] { "I'm a statue. Totally. Keep walking, %s.", "Hehe, just admiring anything left unguarded..." },
            ["twin"] = new[] { "Hi %s! — She's looking at me! — No, me!", "Two heads are great, two mics are better!" },
            ["sloomber"] = new[] { "Zzz... five more minutes... don't wake me, %s...", "Drifting on a cloud, writing beats in my sleep..." },
            ["quantum"] = new[] { "Sure I'm the real one and not a ghost copy?", "Where's my Phase Lemon? It was right here yesterday!" },
            ["mosaic"] = new[] { "Gleaming so bright I'm dazzling myself! Hey %s!", "Oops, dropped a glint — watch your step!" },
            ["tsundere"] = new[] { "Hmph! I wasn't waiting for you to walk by, %s!", "Quit staring at me, b-baka! Go do rancher stuff!" },
            ["saber"] = new[] { "ROAR! Could eat a Thundercluck... and a mic!", "Back in the Ice Age, beats hit way heavier!" },
            ["dervish"] = new[] { "Spinning through my errands — breezy vibes!", "Careful %s, feeling a little windy today!" },
            ["tangle"] = new[] { "Achoo! Spring's in full bloom!", "Just stretching my vines, don't mind the ground shaking!" },
            ["shadow"] = new[] { "Zip! Catching sight of me is already a win, %s!", "Shadows make the best backstage lounge..." },
            ["gold"] = new[] { "A gilded encounter, %s! Don't blink!", "Seen any Gilded Ginger? Asking for a friend!" },
            ["lucky"] = new[] { "Ka-ching! Good fortune to anyone bringing meat!", "Meow! No petting, only battling!" },
            ["quicksilver"] = new[] { "Zzoom! Busy schedule, million volts to burn!", "Writing double-time bars at Mach speed!" },
            ["glitch"] = new[] { "I am a totally normal tree. H-honest.", "01001000 01101001 — hi %s!" },
            ["feral"] = new[] { "GRR! Don't come close without food or a beat!", "Hungry and furious — keep back, %s!" },
            ["tarr"] = new[] { "DEVOUR EVERYTHING! SLIMES AND PLORTS ALIKE!", "GRRR... SMELLS LIKE A FRESH RANCHER NEARBY!" },
            ["gordo"] = new[] { "Just chilling up here... snacks or a rap battle?", "Great view of the whole island from this spot!" }
        };

        private static string FormatAlias(string template, string playerAlias, bool? forceEn = null)
        {
            if (string.IsNullOrEmpty(template)) return "";
            bool en = forceEn.HasValue ? forceEn.Value : !Cfg.IsRussian;
            string alias = string.IsNullOrWhiteSpace(playerAlias) ? (en ? "Beatrix" : "Беатрикс") : playerAlias;
            string s = template.Replace("%s", alias, StringComparison.Ordinal);
            if (s.Contains("{0}", StringComparison.Ordinal))
                s = s.Replace("{0}", alias, StringComparison.Ordinal);
            return s;
        }

        public static string SlimeLanguageLabel(string speciesKey, bool isLargo, bool isFeral, bool isTarr, bool isGordo, string lang)
        {
            bool en = Cfg.NormalizeLang(lang) == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            if (SlimeLangMap.TryGetValue(key, out var pair))
                return en ? pair.en : pair.ru;
            if (isLargo) return en ? "from Largoish" : "перевод с ларгового";
            return en ? "from Slimeish" : "перевод со слаймового";
        }

        public static string PickQuip(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, string lang)
        {
            bool en = Cfg.NormalizeLang(lang) == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            var spDict = en ? SpeciesQuipsEn : SpeciesQuipsRu;

            if (spDict.TryGetValue(key, out var spPool) && spPool.Length > 0 && Rng.NextDouble() < 0.75)
                return FormatAlias(spPool[Rng.Next(spPool.Length)], playerAlias, en);

            var gen = en ? GeneralQuipsEn : GeneralQuipsRu;
            return FormatAlias(gen[Rng.Next(gen.Length)], playerAlias, en);
        }

        public static string PickAmbientPhrase(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, int loyalty, bool feared, string lang)
        {
            bool en = Cfg.NormalizeLang(lang) == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);

            if (feared && !isTarr && !isGordo)
                return PickFearLine(speciesKey, isFeral, isTarr, isGordo, playerAlias, lang);

            if (Cfg.Current.LoyaltyEnabled && loyalty <= -20 && Rng.NextDouble() < 0.65)
                return PickTaunt(speciesKey, loyalty, playerAlias, lang);

            if (Cfg.Current.LoyaltyEnabled && loyalty >= 40 && !isTarr && !isFeral && Rng.NextDouble() < 0.50)
            {
                var resp = en ? AmbientRespectEn : AmbientRespectRu;
                return FormatAlias(resp[Rng.Next(resp.Length)], playerAlias, en);
            }

            var spDict = en ? SpeciesAmbientEn : SpeciesAmbientRu;
            if (spDict.TryGetValue(key, out var spPool) && spPool.Length > 0 && Rng.NextDouble() < 0.65)
                return FormatAlias(spPool[Rng.Next(spPool.Length)], playerAlias, en);

            var gen = en ? AmbientGeneralEn : AmbientGeneralRu;
            return FormatAlias(gen[Rng.Next(gen.Length)], playerAlias, en);
        }

        public static string PickAlias(string speciesKey, bool isLargo, bool isFeral, bool isTarr, bool isGordo, string displayName)
        {
            bool en = Cfg.Lang == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            if (Packs.TryGetValue(key, out var p))
            {
                var pool = en && p.AliasesEn != null && p.AliasesEn.Length > 0 ? p.AliasesEn : p.AliasesRu;
                if (pool != null && pool.Length > 0)
                {
                    string a = pool[Rng.Next(pool.Length)];
                    if (isLargo && !isFeral) return a + (en ? " Largo" : " Ларго");
                    return a;
                }
            }
            if (en) return string.IsNullOrWhiteSpace(displayName) ? "MC Slime" : "MC " + displayName;
            return string.IsNullOrWhiteSpace(displayName) ? "МС Слайм" : "МС " + displayName;
        }

        public static string PickIntro(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, int loyalty, int wins, int maxWins)
        {
            bool en = Cfg.Lang == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            string band = LoyaltyMath.Band(loyalty);
            var loyDict = en ? LoyaltyLinesEn : LoyaltyLinesRu;

            if (Cfg.Current.LoyaltyEnabled && band != "normal" && Rng.NextDouble() < Cfg.Current.LoyaltyLineChance)
            {
                if (loyDict.TryGetValue(band, out var dict) && dict.TryGetValue("intro", out var pool) && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }

            // Meeting progression (meetings 2..5)
            if (wins > 0 && maxWins > 1)
            {
                int mIdx = ResolveMeetingIndex(wins, maxWins); // 0..3 -> meetings 2..5
                if (Packs.TryGetValue(key, out var pm))
                {
                    var mp = en && pm.MeetingsEn != null && pm.MeetingsEn.Length > 0 ? pm.MeetingsEn : pm.MeetingsRu;
                    if (mp != null && mp.Length > 0)
                        return FormatAlias(mp[Math.Clamp(mIdx, 0, mp.Length - 1)], playerAlias);
                }
                var globalM = en ? GlobalMeetingsEn : GlobalMeetingsRu;
                var gmPool = globalM[Math.Clamp(mIdx, 0, globalM.Length - 1)];
                return FormatAlias(gmPool[Rng.Next(gmPool.Length)], playerAlias);
            }

            if (Packs.TryGetValue(key, out var p))
            {
                var pool = en && p.IntrosEn != null && p.IntrosEn.Length > 0 ? p.IntrosEn : p.IntrosRu;
                if (pool != null && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }

            return en
                ? FormatAlias("Step up to the beat, %s! Let's see what you've got!", playerAlias)
                : FormatAlias("Выходи на бит, %s! Проверим, чего ты стоишь!", playerAlias);
        }

        public static List<List<string>> PickVerses(string speciesKey, bool isFeral, bool isTarr, bool isGordo, int tier, int rounds, int linesPerRound)
        {
            bool en = Cfg.Lang == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            int clampedTier = Math.Clamp(tier, 1, 5);

            string[][] src = null;
            if (Packs.TryGetValue(key, out var p))
            {
                if (en && p.VersesEn != null && p.VersesEn.Length > 0) src = p.VersesEn;
                else if (!en && p.VersesRu != null && p.VersesRu.Length > 0) src = p.VersesRu;
            }
            if (src == null)
            {
                var defMap = en ? DefaultVersesEn : DefaultVersesRu;
                src = defMap.TryGetValue(clampedTier, out var def) ? def : defMap[1];
            }

            // Pick distinct verses across rounds without repetition when possible
            var indices = new List<int>(src.Length);
            for (int i = 0; i < src.Length; i++) indices.Add(i);
            for (int i = indices.Count - 1; i > 0; i--)
            {
                int j = Rng.Next(i + 1);
                (indices[i], indices[j]) = (indices[j], indices[i]);
            }

            var result = new List<List<string>>(rounds);
            for (int r = 0; r < rounds; r++)
            {
                var chosen = src[indices[r % indices.Count]];
                var lines = new List<string>(linesPerRound);
                for (int i = 0; i < linesPerRound; i++)
                {
                    if (i < chosen.Length)
                    {
                        lines.Add(chosen[i]);
                    }
                    else
                    {
                        // If a verse has fewer lines than required (e.g. Tier 1 species elevated to Largo Tier 2),
                        // pull continuation lines from another verse in the same species pack before looping!
                        var extra = src[indices[(r + 1) % indices.Count]];
                        lines.Add(extra[(i - chosen.Length) % extra.Length]);
                    }
                }
                result.Add(lines);
            }
            return result;
        }

        public static string PickWinLine(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, int loyalty)
        {
            bool en = Cfg.Lang == "en";
            string band = LoyaltyMath.Band(loyalty);
            var loyDict = en ? LoyaltyLinesEn : LoyaltyLinesRu;

            if (Cfg.Current.LoyaltyEnabled && band != "normal" && Rng.NextDouble() < Cfg.Current.LoyaltyLineChance)
            {
                if (loyDict.TryGetValue(band, out var dict) && dict.TryGetValue("win", out var pool) && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            if (Packs.TryGetValue(key, out var p))
            {
                var pool = en && p.WinEn != null && p.WinEn.Length > 0 ? p.WinEn : p.WinRu;
                if (pool != null && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }
            return en
                ? FormatAlias("Battle's mine! Train your flow, %s!", playerAlias)
                : FormatAlias("Баттл за мной! Подтягивай флоу, %s!", playerAlias);
        }

        public static string PickLoseLine(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, int loyalty)
        {
            bool en = Cfg.Lang == "en";
            string band = LoyaltyMath.Band(loyalty);
            var loyDict = en ? LoyaltyLinesEn : LoyaltyLinesRu;

            if (Cfg.Current.LoyaltyEnabled && band != "normal" && Rng.NextDouble() < Cfg.Current.LoyaltyLineChance)
            {
                if (loyDict.TryGetValue(band, out var dict) && dict.TryGetValue("lose", out var pool) && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            if (Packs.TryGetValue(key, out var p))
            {
                var pool = en && p.LoseEn != null && p.LoseEn.Length > 0 ? p.LoseEn : p.LoseRu;
                if (pool != null && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias);
            }
            return en
                ? FormatAlias("Alright %s, you really cooked me!", playerAlias)
                : FormatAlias("Ладно, %s, ты реально вынесла меня!", playerAlias);
        }

        public static string PickFearLine(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias)
        {
            return PickFearLine(speciesKey, isFeral, isTarr, isGordo, playerAlias, Cfg.Lang);
        }

        public static string PickFearLine(string speciesKey, bool isFeral, bool isTarr, bool isGordo, string playerAlias, string lang)
        {
            bool en = Cfg.NormalizeLang(lang) == "en";
            string key = ResolvePackKey(speciesKey, isFeral, isTarr, isGordo);
            if (Packs.TryGetValue(key, out var p))
            {
                var pool = en && p.FearEn != null && p.FearEn.Length > 0 ? p.FearEn : p.FearRu;
                if (pool != null && pool.Length > 0)
                    return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias, en);
            }
            return en
                ? FormatAlias("No-no-no, not %s! Vac me right up, I pass!", playerAlias, true)
                : FormatAlias("Не-не-не, только не ты, %s! Засасывай, я пас!", playerAlias, false);
        }

        /// <summary>
        /// Ambient taunt line when walking past slimes at negative Loyalty (low &lt;= -20, bottom &lt;= -60).
        /// </summary>
        public static string PickTaunt(string species, int loyalty, string playerAlias)
        {
            return PickTaunt(species, loyalty, playerAlias, Cfg.Lang);
        }

        public static string PickTaunt(string species, int loyalty, string playerAlias, string lang)
        {
            bool en = Cfg.NormalizeLang(lang) == "en";
            string key = NormalizeKey(species);

            // 35% chance to use a species-flavored taunt if available
            if (!string.IsNullOrEmpty(key) && Packs.TryGetValue(key, out var p) && Rng.NextDouble() < 0.35)
            {
                var spPool = en && p.TauntsEn != null && p.TauntsEn.Length > 0 ? p.TauntsEn : p.TauntsRu;
                if (spPool != null && spPool.Length > 0)
                    return FormatAlias(spPool[Rng.Next(spPool.Length)], playerAlias, en);
            }

            string band = LoyaltyMath.Band(loyalty);
            if (band != "bottom") band = "low";
            var loyDict = en ? LoyaltyLinesEn : LoyaltyLinesRu;
            if (loyDict.TryGetValue(band, out var dict) && dict.TryGetValue("taunt", out var pool) && pool.Length > 0)
                return FormatAlias(pool[Rng.Next(pool.Length)], playerAlias, en);

            return en
                ? FormatAlias("Hey %s, heard you still miss every beat!", playerAlias, true)
                : FormatAlias("Эй, %s, говорят, ты всё ещё мажешь мимо бита!", playerAlias, false);
        }

        private static int ResolveMeetingIndex(int wins, int maxWins)
        {
            if (wins >= maxWins - 1) return 3; // Meeting 5 (final stand before species fear)
            if (maxWins <= 3) return wins == 1 ? 1 : 3; // 3-win species: wins=1 -> m3, wins=2 -> m5
            return Math.Clamp(wins - 1, 0, 3); // 5-win species: wins=1..4 -> m2..m5
        }

        private static string ResolvePackKey(string speciesKey, bool isFeral, bool isTarr, bool isGordo)
        {
            if (isGordo) return "gordo";
            if (isTarr) return "tarr";
            if (isFeral) return "feral";
            return NormalizeKey(speciesKey);
        }

        private static string NormalizeKey(string speciesKey)
        {
            if (string.IsNullOrWhiteSpace(speciesKey)) return "";
            string s = speciesKey.Trim().ToLowerInvariant();
            if (s.EndsWith("slime", StringComparison.Ordinal) && s.Length > 5)
                s = s.Substring(0, s.Length - 5);
            if (s.EndsWith("gordo", StringComparison.Ordinal) && s.Length > 5)
                return "gordo";
            if (s.Contains("tarr"))
                return "tarr";
            return s.Trim();
        }
    }
}
