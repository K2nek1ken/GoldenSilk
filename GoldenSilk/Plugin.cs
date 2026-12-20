// GoldenSilk 1.0.1 — BepInEx 5 + HarmonyX plugin for Hollow Knight: Silksong
// Код написан по дизассемблированному Assembly-CSharp.dll; собирается, но в игре проверяется вручную.
using System;
using System.Collections.Generic;
using System.Reflection;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using HarmonyLib;
using HutongGames.PlayMaker;
using UnityEngine;

namespace GoldenSilk
{
    [BepInPlugin(Guid, "GoldenSilk", "1.0.1")]
    public class Plugin : BaseUnityPlugin
    {
        public const string Guid = "local.goldensilk";
        internal static ManualLogSource Log;

        // --- контактный урон ---
        internal static ConfigEntry<bool> ContactRule;
        internal static ConfigEntry<float> MoveSpeed, MoveGrace, FlyerScale;
        internal static ConfigEntry<bool> LogDecisions;
        internal static ConfigEntry<float> AttackSizeRatio;
        internal static ConfigEntry<int> SkillSilkCost;
        internal static ConfigEntry<bool> DumpFsm;
        internal static ConfigEntry<float> JumpQueueSeconds;
        internal static ConfigEntry<int> HealSilkCost;
        internal static ConfigEntry<float> BindDurationMult;
        internal static ConfigEntry<string> BindClipPrefix;
        internal static ConfigEntry<bool> ToolRestore, LogTools;
        internal static ConfigEntry<string> CogflyName;
        internal static ConfigEntry<int> CogflyMax;
        // --- гарпун ---
        internal static ConfigEntry<int> HarpoonEnemyRefund, HarpoonParkourRefund;
        // --- иглончель ---
        internal static ConfigEntry<bool> NeedleEconomy;
        internal static ConfigEntry<float> NeedleTickSeconds, NeedleSpeedMult, NeedleImmunitySeconds, SilkHeartTick;
        internal static ConfigEntry<int> NeedleGainPerTarget, NeedleGainCap;
        internal static ConfigEntry<float> NeedleBreakBonus;
        internal static ConfigEntry<float> NeedleBreakBase, NeedleBreakGrowth, NeedleBreakMax;
        // --- счастливый кубик ---
        internal static ConfigEntry<bool> DiceEnabled;
        internal static ConfigEntry<float> DiceBase, DiceGrowth, DiceMax;
        // --- шёлк за риск ---
        internal static ConfigEntry<bool> SilkBonus;
        internal static ConfigEntry<int> SilkPerExtraDamage;
        // --- прочее ---
        internal static ConfigEntry<float> InvulnMult;
        internal static ConfigEntry<int> LedgeSteps;
        internal static ConfigEntry<bool> CompassBuiltIn, QuillBuiltIn;

        internal static HealthManager CurrentTarget;

        // --- контакт: кулдаун и рывок ---
        internal static ConfigEntry<float> EnemyHitCooldown, DashContactImmunity, FrostMoveMult;
        // --- кресты ---
        internal static ConfigEntry<float> HunterDamage, HunterDamagePerTier, WandererCritMult, ReaperPayoutMult, ReaperDurPerTier, BeastRageDurPerTier;
        internal static ConfigEntry<string> BeastHealCaps;
        internal static ConfigEntry<bool> BeastNoRageExit, BeastBindMask;
        // --- инструменты ---
        internal static ConfigEntry<int> BellDamage;
        internal static ConfigEntry<float> BarbedWireMult, MusicianDrainMult, BellRestoreCooldown, SilkspeedTickMult, MusicianBreakFreeMult;
        internal static ConfigEntry<bool> MagnetPermanent, BellRestore;
        // --- отладка ---
        internal static ConfigEntry<KeyboardShortcut> DebugKey;
        // --- шрифт и прочее ---
        internal static ConfigEntry<string> FontMode, CustomFontFile, WitchHealCaps;
        internal static ConfigEntry<float> LiquidCapacityMult, WitchBindSpeed, HealInvulnSeconds;
        internal static ConfigEntry<bool> WitchFreeMask, CurrencySafeInAcid, HideCompassInShop, RememberSilk;
        internal static float HealInvulnUntil;
        // --- v0.9 ---
        internal static ConfigEntry<bool> MultiHitCast, MultiHitStrike, WraithBreakFree, NeedleNpcGroup, HealInvulnCoversAnim, StunNoContact, PeacefulNoContact, LogPeaceful, ProtoSprint, ShardMagnet, MultiHitInterrupt;
        internal static ConfigEntry<float> MultiHitGrace, WraithImmunity, SilverBellChanceMult, WeaverGateOpenSeconds, ProtoSprintSpeed, ShardMagnetRadius, MultiHitInterruptInvuln;
        internal static ConfigEntry<string> WraithSilk, StunKeywords, PeacefulNames, NeedleIgnoreNames, NeedleNpcNames;
        internal static ConfigEntry<int> ShardCapBase;
        // --- навыки (0.9.2) ---
        internal static ConfigEntry<int> CostSilkspear, CostThreadStorm, CostCrossStitch, CostRuneRage, CostSharpdart, CostPaleNails, FleaCharmDiscount, ParryBonusSilk, SharpdartSilkCap;
        internal static ConfigEntry<bool> ParryRefund, SharpdartSilk, RuneRageHoming, FleaCharmNeedsFullHealth;
        internal static ConfigEntry<float> RuneRageCastSpeed, RuneRageHomingRadius, PaleNailsSpeed;
        // --- QoL (0.9.3) ---
        internal static ConfigEntry<bool> HudEnabled, HudBind, HudSkill, HudHarpoon, HudTools, HudBehindHero;
        internal static ConfigEntry<float> HudScale, HudAlpha, HudOffsetX, HudOffsetY, HudSpacing;
        internal static ConfigEntry<bool> CutsceneHoldSkip, SpeedScriptedScenes, SkipFastTravelRide, SkipSubmarineRide, LogBreakFree;
        internal static ConfigEntry<string> WitchPogo;
        internal static ConfigEntry<bool> FlyersStayOnScreen;
        internal static ConfigEntry<float> NailChargeTimeMult, ChargeSlashMinNailMult;
        internal static ConfigEntry<bool> NailChargeDuringAttack, BrollyDownJump;
        internal static ConfigEntry<float> DeliveryTimeMult, BrollyDownAngle;
        internal static ConfigEntry<string> DeliveryTimeItems;
        internal static ConfigEntry<bool> ShowNotes;
        internal static ConfigEntry<float> MultiHitBreakDelay, WraithBreakDelay;
        internal static ConfigEntry<bool> SeafarerHeal, SeafarerPipsOnePerHit, SeafarerHazardKeepsPips, KeepCrestStateOnBench, LinecasterFree, SeafarerHookInvuln;
        internal static ConfigEntry<float> SeafarerFullHpHealInvuln;
        internal static ConfigEntry<bool> BlockUselessBind;
        internal static ConfigEntry<bool> BellAllowsBind;
        internal static ConfigEntry<float> SeafarerHealSpeed, SeafarerFullHealInvuln, SeafarerSaltMult, SeafarerDownstabMult;
        internal static ConfigEntry<int> SeafarerMaskCost, HunterHitsToBreak, SeafarerFullHealSilk;
        internal static ConfigEntry<bool> SeafarerHarpoonHook, SeafarerHookAnyEnemy;
        internal static ConfigEntry<float> SeafarerHarpoonHold, SeafarerHookInvulnSeconds, SeafarerHookRecoilSeconds, SeafarerHookDashSpeed;
        internal static ConfigEntry<bool> BossToughness;
        internal static ConfigEntry<float> BossDamageMult, BossLateDamageMult, BossLateFraction;
        internal static ConfigEntry<int> BossMinHp;
        internal static ConfigEntry<string> BossExclude;
        internal static ConfigEntry<float> FlyersTopMargin, FlyersMaxAboveHero, FlyersRetreatSpeed;
        internal static ConfigEntry<bool> GrabBreakFree, SkillBreakHover, SkillBreakParry;
        internal static ConfigEntry<float> GrabEscapeDelay, GrabImmunity;
        internal static ConfigEntry<float> CutsceneSpeed, CutsceneSpeedDelay, CutsceneSkipHoldSeconds;
        internal static ConfigEntry<bool> NeedolinCustomTracks;
        internal static ConfigEntry<string> NeedolinTrackMode;
        internal static ConfigEntry<float> NeedolinKeepVanillaChance;
        internal static ConfigEntry<KeyboardShortcut> DumpEnemiesKey;
        internal static ConfigEntry<bool> CaptureTexts;
        internal static string ModDir;

        internal static float DashImmuneUntil;
        internal static bool HeroMoving;
        bool debugOn, wasDashing;
        Vector3 lastHeroPos;

        void Awake()
        {
            Log = Logger;
            ContactRule = Config.Bind("Contact", "Enabled", true, "Урон от ТЕЛА врага (не от атак) только пока враг движется; у летающих - только в центре хитбокса.");
            MoveSpeed = Config.Bind("Contact", "MoveSpeed", 0.75f, "Порог скорости (юнитов/сек), выше которого враг считается движущимся.");
            MoveGrace = Config.Bind("Contact", "MoveGraceSeconds", 0.15f, "Сколько секунд после остановки враг ещё считается движущимся (гистерезис).");
            FlyerScale = Config.Bind("Contact", "FlyerHitboxScale", 0.85f, "Какая доля коллайдера летающего врага бьёт телом (0..1).");
            LogDecisions = Config.Bind("Contact", "LogDecisions", false, "Писать в лог решения по контактному урону (для подгонки порогов).");

            AttackSizeRatio = Config.Bind("Contact", "AttackSizeRatio", 1.15f, "Если площадь коллайдера тела выросла больше чем в это число раз относительно обычной - считаем это атакой и урон проходит.");
            SkillSilkCost = Config.Bind("Silk", "SkillSilkCost", 3, "Цена шёлка для навыков-заклинаний (в игре 4, 0 = не менять).");
            DumpFsm = Config.Bind("Debug", "DumpHeroFsm", false, "Один раз выгрузить все PlayMaker-FSM героя в BepInEx/fsm_dump.txt (спринт, лечение и т.д.).");
            JumpQueueSeconds = Config.Bind("Misc", "JumpQueueSeconds", 0.2f, "Сколько секунд нажатие прыжка помнится для спринта (в игре 0.1). Лечит потерянный прыжок на старте бега.");
            HealSilkCost = Config.Bind("Silk", "HealSilkCost", 7, "Цена шёлка за лечение (в игре 9, 0 = не менять).");
            BindDurationMult = Config.Bind("Silk", "BindDurationMultiplier", 1.15f, "Во сколько раз дольше лечение (1 = как в игре). Замедляет анимации лечения.");
            BindClipPrefix = Config.Bind("Silk", "BindClipPrefix", "Bind", "Анимации героя, имя которых начинается так, замедляются (кроме Cursed).");
            ToolRestore = Config.Bind("Tools", "RestoreRedToolsOnHeal", true, "Лечение восстанавливает полностью израсходованные красные инструменты за осколки (по разу на инструмент до скамейки).");
            LogTools = Config.Bind("Tools", "LogToolNames", true, "Писать в лог имена инструментов с лимитом активных (нужно, чтобы найти имя мухи).");
            CogflyName = Config.Bind("Tools", "CogflyToolName", "Cogwork Flier", "Внутреннее имя инструмента механических мух (смотрите лог при старте).");
            CogflyMax = Config.Bind("Tools", "CogflyMaxActive", 5, "Максимум одновременно активных мух; при максимуме инструмент не используется.");
            HarpoonEnemyRefund = Config.Bind("Harpoon", "RefundOnEnemy", 2, "Сколько шёлка вернуть, если гарпун попал во врага (бросок стоит 1).");
            HarpoonParkourRefund = Config.Bind("Harpoon", "RefundOnParkourObject", 1, "Сколько шёлка вернуть, если гарпун попал в кольцо или бугор (Bounce Pod).");

            NeedleEconomy = Config.Bind("Needolin", "Enabled", true, "Иглончель: тик раз в секунду; без целей тратит шёлк, с целями даёт по шёлку за каждую.");
            NeedleTickSeconds = Config.Bind("Needolin", "TickSeconds", 1f, "Длина тика иглончели в секундах.");
            NeedleGainPerTarget = Config.Bind("Needolin", "GainPerTargetPerTick", 1, "Сколько шёлка за тик даёт каждая цель (потолок - максимум шёлка героя).");
            NeedleGainCap = Config.Bind("Needolin", "GainCapPerTick", 3, "Максимум шёлка за один тик (считается по числу целей, не больше этого значения).");
            NeedleBreakBonus = Config.Bind("Needolin", "BreakFreeBonusPerFail", 0.05f, "Прибавка к шансу вырывания конкретного существа за каждую неудачную попытку; сбрасывается при вырывании.");
            NeedleBreakBase = Config.Bind("Needolin", "BreakFreeBase", 0.25f, "Шанс за тик, что цель вырвется, при одной цели.");
            NeedleBreakGrowth = Config.Bind("Needolin", "BreakFreeGrowth", 1.442f, "Множитель шанса за каждую следующую цель (геометрическая прогрессия; 1.442 = 3^(1/3), при 4 целях ~75%).");
            NeedleBreakMax = Config.Bind("Needolin", "BreakFreeMax", 0.95f, "Максимальный шанс вырывания за тик.");
            NeedleImmunitySeconds = Config.Bind("Needolin", "ImmunitySeconds", 3f, "Сколько секунд вырвавшееся существо невосприимчиво.");
            NeedleSpeedMult = Config.Bind("Needolin", "EffectSpeedMultiplier", 3f, "Во сколько раз быстрее срабатывает реакция существ и появляются мысли.");
            SilkHeartTick = Config.Bind("Silk", "SilkHeartTickSeconds", 0.3f, "Секунд на 1 шёлк при восстановлении шёлковыми сердцами (0 = не менять).");
            DiceEnabled = Config.Bind("LuckyDice", "Enabled", true, "Счастливый кубик: плавающий шанс отменить удар.");
            DiceBase = Config.Bind("LuckyDice", "BaseChance", 0.05f, "Начальный шанс после прока (или с самого начала).");
            DiceGrowth = Config.Bind("LuckyDice", "GrowthPerHit", 1.5f, "Во сколько раз растёт шанс после каждого полученного удара без прока.");
            DiceMax = Config.Bind("LuckyDice", "MaxChance", 0.60f, "Потолок шанса.");
            SilkBonus = Config.Bind("Silk", "BonusEnabled", true, "Доп. шёлк за попадание по врагу, чьё тело бьёт сильнее 1 маски.");
            SilkPerExtraDamage = Config.Bind("Silk", "SilkPerExtraDamagePoint", 1, "Сколько доп. шёлка за каждую маску урона врага сверх первой.");

            InvulnMult = Config.Bind("Misc", "InvulnerabilityMultiplier", 1.25f, "Множитель i-frames после удара (1 = как в игре).");
            LedgeSteps = Config.Bind("Misc", "CoyoteSteps", 7, "Шагов физики, когда ещё можно прыгнуть после схода с края (в игре 4).");
            CompassBuiltIn = Config.Bind("Misc", "CompassBuiltIn", true, "Компас всегда активен и не занимает слот.");
            QuillBuiltIn = Config.Bind("Misc", "QuillBuiltIn", true, "Перо выдаётся автоматически (карты остаются платными).");

            EnemyHitCooldown = Config.Bind("Contact", "EnemyHitCooldownSeconds", 0.5f, "После удара телом враг не бьёт телом столько секунд.");
            DashContactImmunity = Config.Bind("Contact", "DashContactImmunitySeconds", 0.25f, "Неуязвимость к контактному урону от начала рывка.");
            FrostMoveMult = Config.Bind("Frost", "MovingFrostMultiplier", 0.5f, "Множитель скорости набора холода во время движения.");

            NailChargeTimeMult = Config.Bind("NailArt", "ChargeTimeMultiplier", 0.6f, "Время накопления сфокусированного удара (1 - как в игре, 0.6 - на 40% быстрее). Действует и вместе с инструментом на быстрый заряд.");
            NailChargeDuringAttack = Config.Bind("NailArt", "ChargeDuringAttack", true, "Заряд копится сразу с нажатия, в том числе пока идёт обычный удар. Сам удар не задерживается.");
            ChargeSlashMinNailMult = Config.Bind("NailArt", "DamageMinNailMultiplier", 1.5f, "Каждое попадание сфокусированного удара наносит не меньше стольких уронов иглы (1.5 = в полтора раза больше обычного удара). 0 - как в игре.");
            BrollyDownJump = Config.Bind("Movement", "BrollyOnDownJump", true, "Прыжок с зажатым вниз в воздухе сразу раскрывает плащ (если он есть), без обязательного двойного прыжка.");
            BrollyDownAngle = Config.Bind("Movement", "BrollyDownMaxAngle", 25f, "Насколько (в градусах) стик может отклоняться от строго вниз, чтобы прыжок раскрыл плащ. Диагонали (45) не считаются.");
            HunterDamage = Config.Bind("Crests", "HunterDamageMult", 1.15f, "Множитель урона комбо Охотницы.");
            HunterDamagePerTier = Config.Bind("Crests", "HunterDamageAddPerTier", 0.05f, "Прибавка к множителю за каждое улучшение знака.");
            WandererCritMult = Config.Bind("Crests", "WandererCritChanceMult", 0.8f, "Множитель шанса крита Странницы (ниже 1 = слабее).");
            ReaperPayoutMult = Config.Bind("Crests", "ReaperSilkPayoutMult", 0.72f, "Множитель шёлка, выбиваемого Жнецом.");
            ReaperDurPerTier = Config.Bind("Crests", "ReaperModeDurationAddPerTier", 0.15f, "Прибавка к длительности режима Жнеца за улучшение.");
            BeastRageDurPerTier = Config.Bind("Crests", "BeastRageDurationAddPerTier", 0.25f, "Прибавка к длительности ярости Зверя за улучшение знака.");
            BeastHealCaps = Config.Bind("Crests", "BeastRageHealCaps", "4,5,6", "Максимум масок за ярость: до улучшения, после первого, после второго.");
            BeastNoRageExit = Config.Bind("Crests", "BeastNoRageExitOnDamage", true, "Урон не выбивает из ярости.");
            BeastBindMask = Config.Bind("Crests", "BeastFreeMaskOnBind", true, "Лечение на Звере даёт ещё одну маску.");

            BarbedWireMult = Config.Bind("Tools", "BarbedWireDamageDealtMult", 3f, "Во сколько раз увеличить урон колючего провода (Barbed Wire).");
            MusicianDrainMult = Config.Bind("Tools", "MusicianCharmDrainTimeMult", 1f, "Множитель параметра Musician's Charm SilkDrainTime (в коде игры не используется, оставлено 1).");
            SilkspeedTickMult = Config.Bind("Tools", "SilkspeedAnkletsTickMult", 2f, "Во сколько раз реже сгорает шёлк у Silkspeed Anklets (в игре раз в 6 секунд).");
            MusicianBreakFreeMult = Config.Bind("Tools", "MusicianCharmBreakFreeMult", 0.85f, "Множитель шанса вырывания существ из иглончели, когда надет Musician's Charm.");
            MagnetPermanent = Config.Bind("Tools", "MagnetsAlwaysOn", true, "Притяжение розариев и осколков всегда активно; надетые инструменты расширяют радиус на весь экран.");
            BellRestore = Config.Bind("Tools", "BellBindRestoresSilk", true, "Колокол при лечении возвращает шёлк, поставленный на лечение.");
            BellDamage = Config.Bind("Tools", "BellBindEnemyDamage", 10, "Урон, который колокол при лечении наносит врагу, ударившему героя (0 = не наносить).");
            BellRestoreCooldown = Config.Bind("Tools", "BellBindRestoreCooldownSeconds", 15f, "Перезарядка возврата шёлка колоколом.");

            DebugKey = Config.Bind("Debug", "ToggleOverlay", new KeyboardShortcut(KeyCode.G, KeyCode.LeftControl), "Включить/выключить оверлей отладки.");

            FontMode = Config.Bind("UI", "Font", "default", new ConfigDescription("Шрифт оверлея: default, system (шрифт системы) или custom (файл рядом с DLL мода).", new AcceptableValueList<string>("default", "system", "custom")));
            CustomFontFile = Config.Bind("UI", "CustomFontFile", "font.ttf", "Имя файла шрифта рядом с GoldenSilk.dll для Font = custom (.ttf/.otf).");
            LiquidCapacityMult = Config.Bind("Tools", "LiquidCapacityMultiplier", 2f, "Во сколько раз больше объём сосудов (живокровь, блошиный отвар).");
            WitchFreeMask = Config.Bind("Crests", "WitchFreeMaskOnBind", true, "Лечение на Ведьме даёт ещё одну маску.");
            WitchHealCaps = Config.Bind("Crests", "WitchHealCaps", "3,4,5", "Максимум масок за режим Ведьмы: до улучшения, после первого, после второго.");
            WitchBindSpeed = Config.Bind("Crests", "WitchBindSpeedMult", 1.25f, "Во сколько раз быстрее лечение у Ведьмы.");
            HealInvulnSeconds = Config.Bind("Contact", "HealInvulnerabilitySeconds", 0.3f, "Неуязвимость к врагам после лечения (лава и шипы не считаются).");
            CurrencySafeInAcid = Config.Bind("Misc", "CurrencySafeInAcid", true, "Розарии и осколки панциря не сгорают в кислоте/лаве.");
            HideCompassInShop = Config.Bind("Misc", "HideCompassInShop", true, "Убрать компас из ассортимента (он теперь встроенный).");
            RememberSilk = Config.Bind("Silk", "RememberSilkBetweenSessions", true, "Запоминать шёлк при выходе и возвращать при загрузке сохранения.");
            MultiHitBreakDelay = Config.Bind("MultiHit", "BreakDelaySeconds", 0.2f, "Двухфазные удары: вырваться можно только через столько секунд ПОСЛЕ первого удара (урон уже получен). Нажатия раньше не считаются и не копятся.");
            WraithBreakDelay = Config.Bind("Wraith", "BreakDelaySeconds", 0.4f, "Из хватки Wraith можно вырваться только через столько секунд после захвата (она успевает ударить по тикам).");
            SeafarerHeal = Config.Bind("Seafarer", "TieredHeal", true, "Лечение Мореплавательницы по частям: 1 маска = MaskCost шёлка (одна часть анимации), 2 маски = 2 x MaskCost (две части), 3 маски = HealSilkCost (три части) с бонусом (см. FullHealBonusSilk). При полном здоровье улучшенный знак лечит столько частей, сколько не хватает зарядов (шёлк - как за столько масок), плюс короткая неуязвимость.");
            SeafarerMaskCost = Config.Bind("Seafarer", "MaskCost", 2, "Цена одной маски в лечении Мореплавательницы.");
            SeafarerHealSpeed = Config.Bind("Seafarer", "HealSpeed", 1.5f, "Во сколько раз быстрее каждая часть лечения Мореплавательницы.");
            SeafarerFullHealInvuln = Config.Bind("Seafarer", "FullHealInvulnerabilitySeconds", 2f, "Полное лечение (3 маски за раз), после которого здоровье уже полное: столько секунд неуязвимости.");
            BlockUselessBind = Config.Bind("Bind", "BlockUselessBind", true, "Кнопка лечения ничего не делает, если лечение ничего не даст: полное здоровье, и при этом знак не даёт ничего другого. Зверь и Ведьма - всегда можно (урон); Архитектор - можно, если есть что пополнить из инструментов; Мореплавательница (улучшенная) - если не хватает зарядов. С личинками и проклятием - всегда можно.");
            BellAllowsBind = Config.Bind("Bind", "BellAllowsAnyBind", false, "Если надет колокол (Bell Bind, щит при лечении), ограничение BlockUselessBind не действует: лечиться можно всегда.");
            SeafarerFullHpHealInvuln = Config.Bind("Seafarer", "FullHealthHealInvulnerabilitySeconds", 1f, "Лечение при полном здоровье (части лечения идут на заряды): столько секунд неуязвимости после него.");
            SeafarerFullHealSilk = Config.Bind("Seafarer", "FullHealBonusSilk", 2, "Полное лечение (3 маски за раз), после которого здоровье уже полное: столько шёлка в подарок. Если не хватает ещё маски - вместо этого лечится и она.");
            SeafarerHookRecoilSeconds = Config.Bind("Seafarer", "HarpoonHookRecoilSeconds", 0f, "Зацеп гарпуном: длительность короткого отката от врага перед рывком к нему.");
            SeafarerHookDashSpeed = Config.Bind("Seafarer", "HarpoonHookDashSpeed", 30f, "Зацеп гарпуном: скорость рывка к врагу.");
            SeafarerHookInvulnSeconds = Config.Bind("Seafarer", "HookInvulnerabilitySeconds", 0.6f, "Сколько секунд с начала зацепа Хорнет неуязвима (чтобы враги не сбивали атаку сразу).");
            SeafarerHarpoonHold = Config.Bind("Seafarer", "HarpoonHookHoldSeconds", 1f, "Сколько секунд Хорнет висит на враге после зацепа гарпуном, если ничего не нажимать (штатный зацеп знака - 0.35 с).");
            SeafarerHookAnyEnemy = Config.Bind("Seafarer", "HookAnyEnemy", true, "Обычные удары Мореплавательницы цепляются за любых врагов, в том числе за тех, кому игра это запрещает (летуны и др.). false - как в игре.");
            SeafarerHarpoonHook = Config.Bind("Seafarer", "HarpoonHooksEnemy", true, "ЭКСПЕРИМЕНТ: второй удар гарпуна (рывок к врагу) не отскакивает, а цепляет Хорнет за врага, как зацеп Мореплавательницы.");
            SeafarerPipsOnePerHit = Config.Bind("Seafarer", "ChargesLoseOnePerHit", true, "Заряды улучшенного знака исчезают по одному за полученный удар, а не все разом.");
            SeafarerHazardKeepsPips = Config.Bind("Seafarer", "HazardsDontTakeCharges", true, "Шипы, лава, кислота, ямы и прочие ловушки не снимают заряды.");
            SeafarerSaltMult = Config.Bind("Seafarer", "SaltBuildupMultiplier", 0.5f, "Скорость засаливания на этом знаке (0.5 = вдвое медленнее).");
            SeafarerDownstabMult = Config.Bind("Seafarer", "DownstabDashMultiplier", 1.3f, "Во сколько раз длиннее рывок удара вниз.");
            SeafarerHookInvuln = Config.Bind("Seafarer", "HookInvulnerability", true, "Пока Хорнет зацеплена за врага (и рвёт его), враги не могут её ударить.");
            HunterHitsToBreak = Config.Bind("Crests", "HunterHitsToBreakFocus", 2, "Сколько полученных ударов сбрасывает концентрацию улучшенной Охотницы (в игре 1).");
            KeepCrestStateOnBench = Config.Bind("Crests", "KeepStateOnBench", true, "Скамейка (и полное лечение) не сбрасывает концентрацию Охотницы и заряды Мореплавательницы.");
            LinecasterFree = Config.Bind("Misc", "LinecasterNoSilk", true, "Лескомёт (удочка) не тратит шёлк на заброс.");
            BossToughness = Config.Bind("Bosses", "Enabled", true, "Боссы и полубоссы крепче. Делается через уменьшение входящего урона, а не через хп: пороги смены фаз (обычно доля хп) остаются на своих местах.");
            BossDamageMult = Config.Bind("Bosses", "DamageTakenMultiplier", 0.5f, "Множитель урона по боссу (0.5 = как будто у него вдвое больше хп).");
            BossLateDamageMult = Config.Bind("Bosses", "LateDamageTakenMultiplier", 0.33f, "Множитель урона, когда у босса осталось меньше LateFraction хп: вторая половина боя длится дольше первой.");
            BossLateFraction = Config.Bind("Bosses", "LateFraction", 0.5f, "Доля хп, ниже которой действует LateDamageTakenMultiplier (1 = выключить).");
            BossMinHp = Config.Bind("Bosses", "MinHp", 150, "Враг считается боссом/полубоссом, если его начальное хп не меньше этого. Найденные боссы пишутся в лог.");
            BossExclude = Config.Bind("Bosses", "Exclude", "", "Через запятую: части имён врагов, которых не считать боссами.");
            ShowNotes = Config.Bind("Texts", "ShowNotes", true, "Приписки мода \"GoldenSilk: ...\" в описаниях навыков, инструментов и знаков (из notes.<язык>.txt). false - описания как в игре.");
            CaptureTexts = Config.Bind("Texts", "CaptureTexts", false, "Записывать все показанные игрой тексты (ключи и значения) в texts.seen.txt рядом с DLL - нужно для подмены описаний.");
            HealInvulnCoversAnim = Config.Bind("Contact", "HealInvulnerabilityCoversHealAnimation", true, "Неуязвимость после лечения отсчитывается от КОНЦА лечения (когда Хорнет снова может действовать), а во время самого лечения враги тоже не бьют. false = как в 0.8 (отсчёт от момента, когда маска добавлена).");
            StunNoContact = Config.Bind("Contact", "NoContactDamageWhenStunned", true, "Оглушённый враг/босс (играет анимация стана) не наносит контактный урон телом.");
            StunKeywords = Config.Bind("Contact", "StunAnimationKeywords", "Stun", "Через запятую: если в названии текущей анимации врага есть одно из слов - враг считается оглушённым.");
            PeacefulNoContact = Config.Bind("Peaceful", "Enabled", true, "Мирные существа не наносят контактный урон.");
            PeacefulNames = Config.Bind("Peaceful", "Names", "Pond Skater,Fields Goomba,Fields Flyer,Bone Hopper", "Через запятую: имена записей дневника охотника (внутреннее имя ассета ИЛИ отображаемое имя; регистр, пробелы и знаки не важны). Внутреннее имя показывает оверлей отладки (Ctrl+G) под врагом, полный список - journal_dump.txt (Ctrl+H).");
            LogPeaceful = Config.Bind("Peaceful", "LogRecords", false, "Писать в лог запись дневника каждого врага при первой проверке (чтобы найти нужные имена).");
            NeedleNpcGroup = Config.Bind("Needolin", "NpcAsSeparateGroup", true, "НПС (персонажи с диалогом) - отдельная группа: если слушают только они, шёлк не тратится и не добавляется; за них шёлк не даётся и вырываться они не могут. Враги и существа считаются как раньше.");
            NeedleNpcNames = Config.Bind("Needolin", "ExtraNpcNames", "", "Через запятую: части имён/пути объектов, которые тоже считать НПС (регистр не важен).");
            NeedleIgnoreNames = Config.Bind("Needolin", "IgnoreNames", "Gate", "Чёрный список: части имён/пути объектов, которых иглончель вообще не трогает (не цели, не вырываются, шёлк не дают). Имена целей видны в оверлее отладки (Ctrl+G).");
            DeliveryTimeMult = Config.Bind("Quests", "DeliveryTimeMultiplier", 1.3f, "Во сколько раз больше времени на курьерские доставки с таймером (1 = как в игре).");
            DeliveryTimeItems = Config.Bind("Quests", "DeliveryTimeItems", "мяс,meat,rasher", "Через запятую: части имени груза (внутреннего или отображаемого), к которым применять множитель. Пусто - ко всем доставкам с таймером. Имена грузов пишутся в лог при первом таймере.");
            SilverBellChanceMult = Config.Bind("Quests", "SilverBellChanceMultiplier", 2f, "Во сколько раз чаще выпадает серебряный колокольчик в задании \"Серебряные колокольчики\" (1 = как в игре).");
            WeaverGateOpenSeconds = Config.Bind("Needolin", "WeaverGateOpenSeconds", 1.5f, "Сколько секунд нужно играть на иглончели, чтобы открылись врата в ткачедомы (в игре 3; 0 = как в игре).");
            ShardCapBase = Config.Bind("Tools", "ShellShardStartCap", 600, "Стартовый максимум осколков панциря (0 = как в игре). Улучшения вместимости растут пропорционально.");
            MultiHitInterrupt = Config.Bind("MultiHit", "InterruptWithAttack", true, "Двухфазные удары (враг бьёт двумя тиками по 1 маске): нажатие кнопки удара вырывает героя - второй тик пропускается, атака врага обрывается досрочно.");
            MultiHitCast = Config.Bind("MultiHit", "InterruptWithCast", true, "То же самое по кнопке шёлковых навыков (QuickCast): срабатывает, только если в выбранном направлением слоте навык и на него хватает шёлка; после вырывания навык сразу применяется.");
            MultiHitStrike = Config.Bind("MultiHit", "StrikeWhenBreakingFree", true, "Если вырвались кнопкой удара, герой сразу бьёт (с анимацией удара на земле или в воздухе).");
            MultiHitGrace = Config.Bind("MultiHit", "GraceSecondsBeforeSecondHit", 0.25f, "Запас ПОСЛЕ паузы: второй тик двухфазного удара откладывается на столько секунд, чтобы успеть вырваться (0 = как в игре).");
            MultiHitInterruptInvuln = Config.Bind("MultiHit", "InterruptInvulnerabilitySeconds", 0.5f, "Неуязвимость к урону от врагов после прерывания двухфазного удара (секунды).");
            WraithBreakFree = Config.Bind("Wraith", "BreakFree", true, "Из хватки Wraith (Дух) можно вырваться в любой момент кнопкой удара или шёлкового навыка (настройки кнопок - в разделе MultiHit).");
            WraithSilk = Config.Bind("Wraith", "SilkByHealth", "3,2,1", "Шёлк за вырывание: от самого полного здоровья Wraith до самого низкого (по равным долям здоровья). Пример: 3,2,1.");
            WraithImmunity = Config.Bind("Wraith", "ContactImmunitySeconds", 0.2f, "Неуязвимость к любому урону от врагов после вырывания из хватки Wraith (секунды).");
            ProtoSprint = Config.Bind("Sprint", "PrototypeSprintWithoutDash", true, "Пока не получен Swift Step (рывок): спринт доступен кнопкой рывка на земле, но без самого рывка и медленнее. После получения навыка - как в игре.");
            ProtoSprintSpeed = Config.Bind("Sprint", "PrototypeSprintSpeedMultiplier", 0.75f, "Скорость спринта до получения рывка относительно обычного спринта (0.75 = 75%).");
            ShardMagnet = Config.Bind("Tools", "ShellShardsAttract", true, "Осколки панциря притягиваются к Хорнет (раньше это делал отдельный мод).");
            ShardMagnetRadius = Config.Bind("Tools", "ShellShardAttractRadius", 10f, "Радиус притяжения осколков в игровых единицах (экран примерно 30 x 17).");
            DumpEnemiesKey = Config.Bind("Debug", "DumpEnemiesKey", new KeyboardShortcut(KeyCode.H, KeyCode.LeftControl), "Выгрузить врагов сцены (FSM, анимации, запись дневника) в BepInEx/enemy_dump.txt, объекты рядом с героем в BepInEx/nearby_dump.txt и весь дневник охотника в BepInEx/journal_dump.txt.");
            CostSilkspear = Config.Bind("Skills", "CostSilkspear", 0, "Цена Шёлкового копья (0 = Silk > SkillSilkCost).");
            CostThreadStorm = Config.Bind("Skills", "CostThreadStorm", 0, "Цена Буйства нитей (0 = Silk > SkillSilkCost).");
            CostCrossStitch = Config.Bind("Skills", "CostCrossStitch", 0, "Цена Поперечного стежка (0 = Silk > SkillSilkCost).");
            CostRuneRage = Config.Bind("Skills", "CostRuneRage", 0, "Цена Ярости рун (0 = Silk > SkillSilkCost).");
            // Миграция: до 0.9.17 цена Ярости рун по умолчанию была 4. Если в конфиге осталось именно это старое значение -
            // переводим на общую цену навыков (один раз; если потом поставить 4 руками - так и останется).
            var cfgVer = Config.Bind("Internal", "ConfigVersion", 0, "Служебное: версия конфига для миграций. Не трогать.");
            if (cfgVer.Value < 1)
            {
                if (CostRuneRage.Value == 4) { CostRuneRage.Value = 0; Log.LogInfo("config migration: Skills.CostRuneRage 4 -> 0 (как у остальных навыков)"); }
                cfgVer.Value = 1;
            }
            // 1.0.0: доля хитбокса летунов по умолчанию 0.6 -> 0.85 (если в конфиге осталось старое значение по умолчанию)
            if (cfgVer.Value < 2)
            {
                if (Mathf.Approximately(FlyerScale.Value, 0.6f)) { FlyerScale.Value = 0.85f; Log.LogInfo("config migration: Contact.FlyerHitboxScale 0.6 -> 0.85"); }
                cfgVer.Value = 2;
            }
            CostSharpdart = Config.Bind("Skills", "CostSharpdart", 0, "Цена Острожала (0 = Silk > SkillSilkCost).");
            CostPaleNails = Config.Bind("Skills", "CostPaleNails", 0, "Цена Бледных коготков (0 = Silk > SkillSilkCost).");
            FleaCharmDiscount = Config.Bind("Skills", "FleaCharmDiscount", 1, "На сколько шёлка дешевле каждый навык, пока надето яйцо Блохалии (Блошиный амулет). 0 = без скидки. Цена не опускается ниже 1.");
            FleaCharmNeedsFullHealth = Config.Bind("Skills", "FleaCharmNeedsFullHealth", true, "Скидка яйца Блохалии только при полном здоровье (как в игре). false = всегда, пока оно надето.");
            ParryRefund = Config.Bind("Skills", "CrossStitchParryRefund", true, "Удачное парирование Поперечным стежком возвращает его цену.");
            ParryBonusSilk = Config.Bind("Skills", "CrossStitchParryBonusSilk", 3, "Сколько шёлка сверху даёт удачное парирование.");
            SharpdartSilk = Config.Bind("Skills", "SharpdartSilkOnHit", true, "Острожал даёт шёлк с каждого задетого врага - как один удар иглой.");
            SharpdartSilkCap = Config.Bind("Skills", "SharpdartSilkCap", 4, "Максимум шёлка за один рывок Острожала.");
            RuneRageCastSpeed = Config.Bind("Skills", "RuneRageCastSpeed", 1.5f, "Во сколько раз быстрее замах и восстановление Ярости рун (1 = как в игре).");
            RuneRageHoming = Config.Bind("Skills", "RuneRageHoming", true, "Руны Ярости рун ставятся в хитбоксы врагов: врагов в зоне навыка бьют в центр, лишние руны летят к врагам в радиусе самонаводки.");
            RuneRageHomingRadius = Config.Bind("Skills", "RuneRageHomingRadius", 10f, "Радиус самонаводки рун (игровые единицы; экран примерно 30 x 17).");
            PaleNailsSpeed = Config.Bind("Skills", "PaleNailsSpeed", 1.5f, "ЭКСПЕРИМЕНТ: во сколько раз быстрее призыв Бледных коготков и паузы в их собственной FSM (1 = как в игре).");
            GrabBreakFree = Config.Bind("MultiHit", "GrabBreakFree", true, "Вырываться ударом или навыком из хватки обычных врагов (навозный таракан и др.) - штатным рывком игры.");
            GrabEscapeDelay = Config.Bind("MultiHit", "GrabEscapeDelaySeconds", 0.3f, "Сколько секунд после захвата нельзя вырваться (чтобы не вырываться \"всегда\" простым долблением кнопки).");
            GrabImmunity = Config.Bind("MultiHit", "GrabEscapeInvulnerabilitySeconds", 0.6f, "Неуязвимость к урону от врагов после вырывания из хватки обычного врага.");
            SkillBreakHover = Config.Bind("MultiHit", "SkillBreakHover", true, "Вырвались навыком: героиня зависает на месте, применяет навык и только потом падает.");
            SkillBreakParry = Config.Bind("MultiHit", "SkillBreakCrossStitchParries", true, "Вырвались Поперечным стежком: он срабатывает как удачное парирование (контратака, возврат шёлка и бонус).");
            LogBreakFree = Config.Bind("Debug", "LogBreakFree", true, "Писать в лог каждое вырывание из хватки Wraith и причину, если вырваться не вышло (временно, для отладки).");
            FlyersStayOnScreen = Config.Bind("Misc", "FlyersStayOnScreen", true, "Летающие враги, держащие дистанцию (ракушкомёты, крылатые пилигримы и т.п.), не улетают за верхний край экрана.");
            FlyersTopMargin = Config.Bind("Misc", "FlyersTopMarginUnits", 3f, "Насколько ниже верхнего края экрана (в игровых единицах) летающие враги должны держаться.");
            FlyersMaxAboveHero = Config.Bind("Misc", "FlyersMaxAboveHeroUnits", 5.5f, "Не выше, чем на столько единиц над героиней (чтобы доставать ударом вверх или гарпуном). 0 - не ограничивать.");
            FlyersRetreatSpeed = Config.Bind("Misc", "FlyersRetreatSpeedMultiplier", 0.5f, "Скорость, с которой летуны отлетают от героини, держа дистанцию (1 - как в игре). Приближаются они с обычной скоростью.");
            WitchPogo = Config.Bind("Crests", "WitchPogo", "smart", new ConfigDescription("Удар вниз Ведьмы при попадании. vanilla - как в игре (притягивает к цели); bounce - всегда отскок, без притягивания; smart - притягивает только к живым врагам, от шипов, джамппадов и прочих предметов - отскок.", new AcceptableValueList<string>("smart", "bounce", "vanilla")));
            HudEnabled = Config.Bind("Hud", "Enabled", true, "Значки рядом с Хорнет: хватает шёлка на лечение / навык / гарпун, есть заряды красных инструментов (идея мода CharacterAttachedHud).");
            HudBind = Config.Bind("Hud", "ShowBind", true, "Значок лечения.");
            HudSkill = Config.Bind("Hud", "ShowSkill", true, "Значок навыка (загорается, если хватает шёлка хотя бы на один надетый навык - по его цене).");
            HudHarpoon = Config.Bind("Hud", "ShowHarpoon", true, "Значок гарпуна.");
            HudTools = Config.Bind("Hud", "ShowRedTools", true, "Значок красных инструментов (есть заряды).");
            HudBehindHero = Config.Bind("Hud", "BehindHero", true, "Столбик значков со стороны спины Хорнет (true) или всегда справа (false).");
            HudScale = Config.Bind("Hud", "Scale", 1f, "Размер значков (1 = полединицы, примерно треть роста Хорнет).");
            HudAlpha = Config.Bind("Hud", "Alpha", 0.8f, "Непрозрачность значков (0..1).");
            HudOffsetX = Config.Bind("Hud", "OffsetX", 1f, "Расстояние столбика от центра Хорнет по горизонтали (игровые единицы).");
            HudOffsetY = Config.Bind("Hud", "OffsetY", -1.1f, "Высота нижнего значка относительно центра Хорнет.");
            HudSpacing = Config.Bind("Hud", "Spacing", 0.6f, "Расстояние между значками по вертикали.");
            CutsceneHoldSkip = Config.Bind("Cutscenes", "HoldStartToSkip", true, "Долгое удержание Start (Esc) в катсцене пропускает её - даже если игра считает её непропускаемой.");
            CutsceneSkipHoldSeconds = Config.Bind("Cutscenes", "SkipHoldSeconds", 1.2f, "Сколько секунд держать Start для пропуска.");
            CutsceneSpeed = Config.Bind("Cutscenes", "HoldSpeedMultiplier", 3f, "Во сколько раз ускорять время, пока Start зажат в катсцене (1 = не ускорять). Видеоролики так не ускоряются - их только пропускать.");
            CutsceneSpeedDelay = Config.Bind("Cutscenes", "SpeedHoldDelaySeconds", 0.25f, "Через сколько секунд удержания включается ускорение.");
            SpeedScriptedScenes = Config.Bind("Cutscenes", "SpeedScriptedScenes", true, "Ускорять удержанием Start и постановочные сцены в обычном режиме игры (героиня без управления, игра не на паузе). Их пропустить нельзя - только ускорить.");
            SkipFastTravelRide = Config.Bind("Cutscenes", "SkipFastTravelRide", false, "Сразу пропускать ролик поездки при быстром перемещении на колокольном звере (и других обычных поездках).");
            SkipSubmarineRide = Config.Bind("Cutscenes", "SkipSubmarineRide", false, "Сразу пропускать ролик поездки на подлодке (Sea of Sorrow).");
            NeedolinCustomTracks = Config.Bind("Needolin", "CustomTracks", true, "Играть свои треки из папки needolin рядом с DLL (.ogg, .wav; .mp3 - если получится). Места с особой мелодией игры не трогаются.");
            NeedolinTrackMode = Config.Bind("Needolin", "TrackMode", "random", "random - случайный трек каждый раз; cycle - по кругу; имя файла без расширения - всегда этот трек.");
            NeedolinKeepVanillaChance = Config.Bind("Needolin", "VanillaMelodyChance", 0f, "Шанс (0..1), что вместо своего трека заиграет родная мелодия.");
            ModDir = Path.GetDirectoryName(Info.Location);
            Texts.LoadFiles();
            SilkMemory.Load();

            new Harmony(Guid).PatchAll();
            NeedolinTracks.Load(this);
            Log.LogInfo("GoldenSilk " + Info.Metadata.Version + " loaded; overlay key = " + DebugKey.Value);
        }

        void Update()
        {
            Needle.Tick();

            var hc = HeroController.instance;
            if (hc != null)
            {
                var cs = hc.cState;
                if (cs != null)
                {
                    if (cs.dashing && !wasDashing) DashImmuneUntil = Time.time + DashContactImmunity.Value;
                    wasDashing = cs.dashing;
                }
                var p = hc.transform.position;
                float dt = Time.deltaTime;
                HeroMoving = dt > 0f && (p - lastHeroPos).magnitude / dt > 0.5f;
                lastHeroPos = p;
            }

            HealInvuln.Poll();
            Cutscenes.Poll();
            Skills.Poll();
            MultiHit.Poll();
            Seafarer.Tick();
            if (DumpKeyDown()) { EnemyDump.Run(); NearbyDump.Run(); JournalDump.Run(); Texts.DumpAll(); }

            if (ToggleKeyDown()) debugOn = !debugOn;

            if (!QuillBuiltIn.Value) return;
            var pd = PlayerData.instance;
            if (pd == null) return;
            if (!pd.hasQuill) pd.hasQuill = true;
            if (pd.QuillState < 1) pd.QuillState = 1;
        }

        void LateUpdate()
        {
            try { HeroHud.LateTick(); } catch (Exception e) { Log.LogError("hud failed: " + e); HudEnabled.Value = false; }
        }

        void OnApplicationQuit() { SilkMemory.Remember(); Texts.WriteSeen(); }

        // Клавиша: сначала обычный Input; если игра отключила старый ввод - через Input System (рефлексией).
        static Type kbType; static bool kbTried;
        static bool ToggleKeyDown()
        {
            try { return DebugKey.Value.IsDown(); }
            catch (Exception) { return InputSystemToggle(); }
        }

        static bool InputSystemToggle() { return InputSystemChord("gKey"); }

        static bool DumpKeyDown()
        {
            try { return DumpEnemiesKey.Value.IsDown(); }
            catch (Exception) { return InputSystemChord("hKey"); }
        }

        // Ctrl + буква через Input System (рефлексией), если старый Input отключён.
        static bool InputSystemChord(string keyProp)
        {
            try
            {
                if (!kbTried)
                {
                    kbTried = true;
                    foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { kbType = a.GetType("UnityEngine.InputSystem.Keyboard"); if (kbType != null) break; }
                    Log.LogInfo("legacy Input unavailable; Input System keyboard found = " + (kbType != null) + " (fallback is fixed to Ctrl+G / Ctrl+H)");
                }
                if (kbType == null) return false;
                var kb = kbType.GetProperty("current").GetValue(null, null);
                if (kb == null) return false;
                var ctrl = kbType.GetProperty("ctrlKey").GetValue(kb, null);
                var key = kbType.GetProperty(keyProp).GetValue(kb, null);
                bool ctrlDown = (bool)ctrl.GetType().GetProperty("isPressed").GetValue(ctrl, null);
                bool pressed = (bool)key.GetType().GetProperty("wasPressedThisFrame").GetValue(key, null);
                return ctrlDown && pressed;
            }
            catch { return false; }
        }

        // ---------- шрифт оверлея ----------
        Font cachedFont; string cachedFontMode;
        Font GetFont()
        {
            string mode = (FontMode.Value ?? "default").Trim().ToLowerInvariant() + "|" + CustomFontFile.Value;
            if (mode == cachedFontMode) return cachedFont;
            cachedFontMode = mode; cachedFont = null;
            try
            {
                string m = (FontMode.Value ?? "default").Trim().ToLowerInvariant();
                if (m == "system")
                {
                    var names = Font.GetOSInstalledFontNames();
                    string pick = null;
                    foreach (var want in new[] { "Segoe UI", "Arial", "DejaVu Sans", "Liberation Sans", "Noto Sans" })
                    {
                        foreach (var n in names) if (string.Equals(n, want, StringComparison.OrdinalIgnoreCase)) { pick = n; break; }
                        if (pick != null) break;
                    }
                    if (pick == null && names.Length > 0) pick = names[0];
                    if (pick != null) cachedFont = Font.CreateDynamicFontFromOSFont(pick, 14);
                }
                else if (m == "custom")
                {
                    string dir = Path.GetDirectoryName(Info.Location);
                    string file = Path.Combine(dir, CustomFontFile.Value);
                    if (File.Exists(file)) cachedFont = new Font(file);
                    else Log.LogWarning("custom font not found: " + file);
                }
            }
            catch (Exception e) { Log.LogWarning("font load failed: " + e.Message); }
            return cachedFont;   // null = шрифт по умолчанию
        }

        // ---------- оверлей отладки (Ctrl+G) ----------
        GUIStyle styleC, styleL;
        float lastScan;
        HealthManager[] scan = new HealthManager[0];

        void OnGUI()
        {
            if (!debugOn) return;
            try { DrawDebug(); }
            catch (Exception e) { debugOn = false; Log.LogError("debug overlay failed: " + e); }
        }

        static void Label(GUIStyle st, Rect r, string text)
        {
            var old = GUI.color;
            GUI.color = Color.black; GUI.Label(new Rect(r.x + 1, r.y + 1, r.width, r.height), text, st);
            GUI.color = Color.white; GUI.Label(r, text, st);
            GUI.color = old;
        }

        void DrawDebug()
        {
            if (styleC == null)
            {
                styleC = new GUIStyle(GUI.skin.label) { fontSize = 13, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperCenter };
                styleL = new GUIStyle(GUI.skin.label) { fontSize = 14, fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperLeft };
            }
            var f = GetFont();
            styleC.font = f; styleL.font = f;
            var cam = Camera.main;
            if (cam != null)
            {
                if (Time.unscaledTime - lastScan > 0.5f) { scan = FindObjectsByType<HealthManager>(FindObjectsSortMode.None); lastScan = Time.unscaledTime; }
                foreach (var hm in scan)
                {
                    if (hm == null || !hm.isActiveAndEnabled) continue;
                    var col = hm.GetComponent<Collider2D>();
                    if (col == null) continue;
                    var b = col.bounds;
                    var sp = cam.WorldToScreenPoint(new Vector3(b.center.x, b.min.y, b.center.z));
                    if (sp.z < 0f || sp.x < -50f || sp.x > Screen.width + 50f || sp.y < -50f || sp.y > Screen.height + 50f) continue;
                    Label(styleC, new Rect(sp.x - 200f, Screen.height - sp.y + 2f, 400f, 22f), Gate.Describe(hm.gameObject) + Peaceful.Tag(hm.gameObject));
                }
                foreach (var kv in Needle.DebugTargets())
                {
                    if (kv.Key == null) continue;
                    var sp = cam.WorldToScreenPoint(kv.Key.position);
                    if (sp.z < 0f) continue;
                    Label(styleC, new Rect(sp.x - 200f, Screen.height - sp.y + 20f, 400f, 22f), "break free " + (kv.Value * 100f).ToString("0") + "% | " + kv.Key.name);
                }
                foreach (var tr in Needle.DebugNpcs())
                {
                    var sp = cam.WorldToScreenPoint(tr.position);
                    if (sp.z < 0f) continue;
                    Label(styleC, new Rect(sp.x - 200f, Screen.height - sp.y + 20f, 400f, 22f), "NPC | " + tr.name);
                }
            }
            Label(styleL, new Rect(10f, Screen.height - 86f, 900f, 24f), CrestLine());
            Label(styleL, new Rect(10f, Screen.height - 62f, 700f, 24f), ToolsLine());
            Label(styleL, new Rect(10f, Screen.height - 38f, 700f, 24f), WhereLine());
        }

        static string CrestLine()
        {
            var pd = PlayerData.instance;
            if (pd == null) return "";
            return "crest: " + pd.CurrentCrestID + "  beast=" + Crests.BeastTier() + " witch=" + Crests.WitchTier() + " hunter=" + Crests.HunterTier() + " reaper=" + Crests.ReaperTier() + " wanderer=" + Crests.WandererTier();
        }

        static string ToolsLine()
        {
            var pd = PlayerData.instance;
            var eq = Patch_HealRestoresTools.Equipped();
            if (pd == null || eq == null) return "tools: -";
            var parts = new List<string>();
            int i = 0;
            foreach (var t in eq)
            {
                if (t == null) continue;
                if (t.BaseStorageAmount > 0) parts.Add(((char)('A' + i)).ToString() + " (" + pd.GetToolData(t.name).AmountLeft + ")");
                i++;
            }
            return parts.Count == 0 ? "tools: none" : string.Join(", ", parts.ToArray());
        }

        static string WhereLine()
        {
            var gm = GameManager.instance;
            if (gm == null) return "";
            string zone = gm.GetCurrentMapZoneEnum().ToString().Replace('_', ' ').ToLowerInvariant();
            zone = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(zone);
            return zone + "  [" + gm.sceneName + "]";
        }

        // На Звере и Архитекторе лечение стоит как в игре (9), на остальных знаках - HealSilkCost.
        internal static int EffectiveHealCost()
        {
            if (HealSilkCost.Value <= 0) return 9;
            if (Crests.BeastTier() >= 0 || Crests.TierIn(GlobalSettings.Gameplay.ToolmasterCrest) >= 0) return 9;
            return HealSilkCost.Value;
        }

        internal static int MaxBodyDamage(HealthManager hm)
        {
            int max = 0;
            foreach (var d in hm.GetComponentsInChildren<DamageHero>(true))
                if ((int)d.hazardType == 1 && d.damageDealt > max) max = d.damageDealt; // 1 = HazardType.ENEMY
            return max;
        }
    }

    // Отслеживает движение и форму коллайдера тела врага.
    public class MoveTracker : MonoBehaviour
    {
        Vector3 last;
        float lastMoving;
        float baseArea = -1f, curArea;
        Collider2D col;
        void OnEnable() { last = transform.position; lastMoving = Time.time; col = GetComponent<Collider2D>(); }
        void LateUpdate()
        {
            float dt = Time.deltaTime;
            var p = transform.position;
            if (dt > 0f && (p - last).magnitude / dt >= Plugin.MoveSpeed.Value) lastMoving = Time.time;
            last = p;
            if (col != null)
            {
                var sz = col.bounds.size;
                curArea = sz.x * sz.y;
                if (curArea > 0.0001f && (baseArea < 0f || curArea < baseArea)) baseArea = curArea; // базовый размер = наименьший виденный
            }
        }
        public bool IsMoving { get { return Time.time - lastMoving <= Plugin.MoveGrace.Value; } }
        // Тело "раздулось" - так сделаны атаки, где бьёт сам коллайдер корпуса.
        public bool IsAttackShape { get { return baseArea > 0f && curArea > baseArea * Plugin.AttackSizeRatio.Value; } }
    }

    static class Gate
    {
        // true = урон от тела разрешён
        static bool DecideBodyContact(HeroBox hero, GameObject enemy)
        {
            var rb = enemy.GetComponent<Rigidbody2D>();
            bool flyer = rb != null && rb.gravityScale < 0.01f;
            var tr = enemy.GetComponent<MoveTracker>();
            if (tr == null) tr = enemy.AddComponent<MoveTracker>();

            if (tr.IsAttackShape) { Dbg(enemy, "attack-shape -> hit"); return true; }

            if (flyer)
            {
                var col = enemy.GetComponent<Collider2D>();
                if (col == null) return true;
                var b = col.bounds;
                var ext = b.extents * Plugin.FlyerScale.Value;
                var p = hero.transform.position;
                bool inside = Mathf.Abs(p.x - b.center.x) <= ext.x && Mathf.Abs(p.y - b.center.y) <= ext.y;
                Dbg(enemy, "flyer inside=" + inside);
                return inside;
            }
            bool moving = tr.IsMoving;
            Dbg(enemy, "ground moving=" + moving);
            return moving;
        }
        static readonly Dictionary<int, float> lastBodyHit = new Dictionary<int, float>();

        public static bool AllowBodyContact(HeroBox hero, GameObject enemy)
        {
            float now = Time.time;
            if (now < Plugin.DashImmuneUntil) { Dbg(enemy, "dash-immune"); return false; }
            int id = enemy.GetInstanceID();
            float last;
            if (lastBodyHit.TryGetValue(id, out last) && now - last < Plugin.EnemyHitCooldown.Value) { Dbg(enemy, "cooldown"); return false; }
            bool ok = DecideBodyContact(hero, enemy);
            if (lastBodyHit.Count > 512) lastBodyHit.Clear();
            var hc = HeroController.instance;
            if (ok && hc != null && !hc.cState.invulnerable) lastBodyHit[id] = now;   // удар реально проходит
            return ok;
        }

        // Для оверлея: решение без побочных эффектов (кроме добавления трекера).
        public static string Describe(GameObject enemy)
        {
            float now = Time.time;
            if (now < Plugin.DashImmuneUntil) return "GHOST: dash";
            var why = SuppressReason(enemy);
            if (why != null) return "GHOST: " + why;
            float last;
            if (lastBodyHit.TryGetValue(enemy.GetInstanceID(), out last) && now - last < Plugin.EnemyHitCooldown.Value)
                return "GHOST: cooldown " + (Plugin.EnemyHitCooldown.Value - (now - last)).ToString("0.0");
            var rb = enemy.GetComponent<Rigidbody2D>();
            bool flyer = rb != null && rb.gravityScale < 0.01f;
            var tr = enemy.GetComponent<MoveTracker>();
            if (tr == null) tr = enemy.AddComponent<MoveTracker>();
            if (tr.IsAttackShape) return "SOLID: attack shape";
            if (flyer) return "FLYER: core only";
            return tr.IsMoving ? "SOLID: moving" : "GHOST: idle";
        }

        internal static void Dbg(GameObject go, string msg) { if (Plugin.LogDecisions.Value) Plugin.Log.LogInfo(go.name + " " + msg); }

        // Причина, по которой тело врага вообще не бьёт (не зависит от правила движения); null = бьёт по обычным правилам.
        public static string SuppressReason(GameObject enemy)
        {
            if (Peaceful.Is(enemy)) return "peaceful";
            if (Stun.IsStunned(enemy)) return "stunned";
            return null;
        }
    }

    // 1a) Контактный урон нового типа: компонент DamageHero на теле врага.
    [HarmonyPatch(typeof(HeroBox), "TakeDamageFromDamager")]
    static class Patch_ContactDamage
    {
        static readonly AccessTools.FieldRef<DamageHero, HealthManager> Hm =
            AccessTools.FieldRefAccess<DamageHero, HealthManager>("healthManager");

        static bool Prefix(HeroBox __instance, DamageHero damageHero)
        {
            if (damageHero == null) return true;
            bool enemyHazard = (int)damageHero.hazardType == 1;   // 1 = HazardType.ENEMY
            if (enemyHazard && Time.time < Plugin.HealInvulnUntil) return false;   // после лечения: враги не бьют
            if (!enemyHazard || damageHero.damageDealt <= 0) return true;           // только ENEMY
            var hm = Hm(damageHero);
            if (hm == null || hm.gameObject != damageHero.gameObject) return true;  // не тело -> не трогаем
            var why = Gate.SuppressReason(damageHero.gameObject);
            if (why != null) { Gate.Dbg(damageHero.gameObject, why + " -> no hit"); return false; }
            if (!Plugin.ContactRule.Value) return true;
            return Gate.AllowBodyContact(__instance, damageHero.gameObject);
        }
    }

    // 1b) Старый путь: объект с PlayMaker-FSM "damages_hero" (в обход DamageHero).
    [HarmonyPatch(typeof(HeroBox), "CheckForDamage")]
    static class Patch_LegacyContact
    {
        static bool Prefix(HeroBox __instance, GameObject otherGameObject)
        {
            if (otherGameObject == null) return true;
            if (!FSMUtility.ContainsFSM(otherGameObject, "damages_hero")) return true;
            var fsm = FSMUtility.LocateFSM(otherGameObject, "damages_hero");
            bool enemyHazard = fsm != null && FSMUtility.GetInt(fsm, "hazardType") == 1;
            if (!enemyHazard) return true;
            if (Time.time < Plugin.HealInvulnUntil) return false;                       // после лечения: враги не бьют
            if (otherGameObject.GetComponent<HealthManager>() == null) return true;     // только тело
            var why = Gate.SuppressReason(otherGameObject);
            if (why != null) { Gate.Dbg(otherGameObject, why + " -> no hit"); return false; }
            if (!Plugin.ContactRule.Value) return true;
            return Gate.AllowBodyContact(__instance, otherGameObject);
        }
    }

    // 2) Шёлк за риск: запоминаем, кого бьём, и добавляем шёлк после штатного SilkGain.
    [HarmonyPatch(typeof(HealthManager), "TakeDamage")]
    static class Patch_TrackTarget
    {
        static void Prefix(HealthManager __instance) { Plugin.CurrentTarget = __instance; }
        static void Finalizer() { Plugin.CurrentTarget = null; }
    }

    [HarmonyPatch(typeof(HeroController), "SilkGain", new[] { typeof(HitInstance) })]
    static class Patch_SilkBonus
    {
        static void Postfix(HeroController __instance, HitInstance hitInstance)
        {
            var hm = Plugin.CurrentTarget;
            if (!Plugin.SilkBonus.Value || hm == null) return;
            int sg = (int)hitInstance.SilkGeneration;                 // 0 = всегда, 1 = только первый удар, 2 = нет
            if (sg == 2 || (sg == 1 && !hitInstance.IsFirstHit)) return;
            int extra = Plugin.MaxBodyDamage(hm) - 1;
            if (extra > 0) __instance.AddSilk(extra * Plugin.SilkPerExtraDamage.Value, false);
        }
    }

    // 3) i-frames после урона.
    [HarmonyPatch(typeof(HeroController), "StartInvulnerable")]
    static class Patch_Invuln
    {
        static void Prefix(ref float __0) { __0 *= Plugin.InvulnMult.Value; }
    }

    // 4) Койот-тайм (в игре LEDGE_BUFFER_STEPS = 4, задаётся в конструкторе).
    [HarmonyPatch(typeof(HeroController), "Awake")]
    static class Patch_Coyote
    {
        static readonly AccessTools.FieldRef<HeroController, int> Ledge =
            AccessTools.FieldRefAccess<HeroController, int>("LEDGE_BUFFER_STEPS");
        static void Postfix(HeroController __instance) { Ledge(__instance) = Plugin.LedgeSteps.Value; }
    }

    // 5) Компас встроен: всегда считается экипированным.
    [HarmonyPatch(typeof(ToolItem), "IsEquipped", MethodType.Getter)]
    static class Patch_Compass
    {
        static void Postfix(ToolItem __instance, ref bool __result)
        {
            if (!__result && Plugin.CompassBuiltIn.Value &&
                object.ReferenceEquals(__instance, GlobalSettings.Gameplay.CompassTool))
                __result = true;
        }
    }

    // 6) Цена шёлка для навыков: см. раздел "ШЁЛКОВЫЕ НАВЫКИ" (цена каждого навыка отдельно).

    // 7) Диагностика: выгрузка PlayMaker-FSM героя (спринт, лечение...) для разбора.
    [HarmonyPatch(typeof(HeroController), "Start")]
    static class Patch_DumpFsm
    {
        static void Postfix(HeroController __instance)
        {
            if (!Plugin.DumpFsm.Value) return;
            try
            {
                var sb = new StringBuilder();
                foreach (var f in __instance.GetComponentsInChildren<PlayMakerFSM>(true)) FsmDump.Append(sb, f);
                var path = Path.Combine(Paths.BepInExRootPath, "fsm_dump.txt");
                File.WriteAllText(path, sb.ToString());
                Plugin.Log.LogInfo("FSM dump written: " + path);
            }
            catch (Exception e) { Plugin.Log.LogError("FSM dump failed: " + e); }
        }
    }

    // 8) Спринт-FSM читает прыжок из очереди кнопок; в игре очередь живёт 0.1 с (захардкожено).
    //    Пока герой проходит Dashed -> Try -> Start Sprint -> Start Speed -> Ground Dir, нажатие может протухнуть.
    [HarmonyPatch(typeof(InputHandler), "UpdateButtonQueueing")]
    static class Patch_JumpQueue
    {
        static readonly AccessTools.FieldRef<InputHandler, float[]> Timers =
            AccessTools.FieldRefAccess<InputHandler, float[]>("buttonQueueTimers");

        static void Postfix(InputHandler __instance)
        {
            var t = Timers(__instance);
            if (t == null || t.Length == 0) return;
            // индекс 0 = HeroActionButton.JUMP; ровно 0.1 значит "нажали в этом кадре"
            if (Mathf.Abs(t[0] - 0.1f) < 0.00001f) t[0] = Plugin.JumpQueueSeconds.Value;
        }
    }

    // 9) Цена лечения: в Bind-FSM состояние "Can Bind?" кладёт 9 через ConvertBoolToInt.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.ConvertBoolToInt), "OnEnter")]
    static class Patch_HealCost
    {
        static void Prefix(HutongGames.PlayMaker.Actions.ConvertBoolToInt __instance)
        {
            if (Plugin.HealSilkCost.Value <= 0) return;
            var fsm = __instance.Fsm;
            if (fsm == null || fsm.Name != "Bind" || fsm.ActiveStateName != "Can Bind?") return;
            int cost = Plugin.EffectiveHealCost();
            int sf = Seafarer.PlanHeal(cost);
            if (sf > 0) cost = sf;
            __instance.falseValue.Value = cost;
            __instance.trueValue.Value = cost;
        }
    }

    // 10) Гарпун: возврат шёлка по тому, во что попал бросок (событие FSM в состоянии "Ring Check").
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Fsm), "Event", new[] { typeof(HutongGames.PlayMaker.FsmEvent) })]
    static class Patch_HarpoonRefund
    {
        static void Prefix(HutongGames.PlayMaker.Fsm __instance, HutongGames.PlayMaker.FsmEvent fsmEvent)
        {
            if (fsmEvent == null || __instance.Name != "Harpoon Dash") return;
            var st = __instance.ActiveStateName;
            if (st == null || !st.StartsWith("Ring Check")) return;
            int n = 0;
            switch (fsmEvent.Name)
            {
                case "HIT ENEMY": n = Plugin.HarpoonEnemyRefund.Value; break;
                case "RING":
                case "BOUNCE POD": n = Plugin.HarpoonParkourRefund.Value; break;
            }
            var hc = HeroController.instance;
            if (n > 0 && hc != null) hc.AddSilk(n, false);
        }
    }

    // 11) Иглончель.
    static class Needle
    {
        static float tickTimer;
        static readonly Dictionary<int, float> lastSeen = new Dictionary<int, float>();
        static readonly Dictionary<int, float> immuneUntil = new Dictionary<int, float>();
        static readonly Dictionary<int, float> failBonus = new Dictionary<int, float>();
        static readonly Dictionary<int, Transform> tfs = new Dictionary<int, Transform>();
        static readonly Dictionary<int, float> npcSeen = new Dictionary<int, float>();
        static readonly Dictionary<int, int> kinds = new Dictionary<int, int>();   // 0 = существо/враг, 1 = НПС, 2 = игнор
        static readonly Dictionary<int, string> paths = new Dictionary<int, string>();

        static string PathOf(Transform t)
        {
            int id = t.GetInstanceID();
            string p;
            if (paths.TryGetValue(id, out p)) return p;
            var sb = new StringBuilder();
            for (var c = t; c != null; c = c.parent) { if (sb.Length > 0) sb.Append('/'); sb.Append(c.name); }
            if (paths.Count > 3000) paths.Clear();
            return paths[id] = sb.ToString();
        }

        static bool MatchAny(string path, string src)
        {
            if (string.IsNullOrEmpty(src)) return false;
            foreach (var part in src.Split(','))
            {
                var k = part.Trim();
                if (k.Length > 0 && path.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }

        static int Classify(Transform t)
        {
            string path = PathOf(t);
            if (MatchAny(path, Plugin.NeedleIgnoreNames.Value)) return 2;
            if (t.GetComponentInParent<HealthManager>() != null) return 0;       // существо/враг (важнее НПС-компонента)
            if (t.GetComponentInParent<NPCControlBase>() != null || MatchAny(path, Plugin.NeedleNpcNames.Value))
                return Plugin.NeedleNpcGroup.Value ? 1 : 0;
            // Всё остальное - предметы и механизмы (колокола, врата, механизмы под музыку): не трогаем вовсе.
            // Раньше они считались целями и могли "вырваться" из песни, из-за чего, например, не открывались
            // Великие врата (колокола переставали слышать иглончель и последовательность сбрасывалась).
            if (Plugin.LogBreakFree.Value) Plugin.Log.LogInfo("needolin: ignoring non-creature listener '" + path + "'");
            return 2;
        }

        static bool NpcPresent()
        {
            float fresh = Time.time - 0.35f;
            foreach (var kv in npcSeen) if (kv.Value >= fresh) return true;
            return false;
        }

        public static List<Transform> DebugNpcs()
        {
            var res = new List<Transform>();
            float fresh = Time.time - 0.35f;
            foreach (var kv in npcSeen) { Transform tr; if (kv.Value >= fresh && tfs.TryGetValue(kv.Key, out tr) && tr != null) res.Add(tr); }
            return res;
        }

        public static void SessionStart() { tickTimer = 0f; lastSeen.Clear(); immuneUntil.Clear(); failBonus.Clear(); npcSeen.Clear(); kinds.Clear(); tfs.Clear(); }
        public static void SessionEnd() { tickTimer = 0f; lastSeen.Clear(); failBonus.Clear(); npcSeen.Clear(); }

        static float BreakFreeChance(int n)
        {
            if (n <= 0) return 0f;
            double p = Plugin.NeedleBreakBase.Value * Math.Pow(Plugin.NeedleBreakGrowth.Value, n - 1);
            return (float)Math.Min(p, Plugin.NeedleBreakMax.Value);
        }

        static float CharmMult()
        {
            try
            {
                var tool = GlobalSettings.Gameplay.MusicianCharmTool;
                return (tool != null && tool.IsEquipped) ? Plugin.MusicianBreakFreeMult.Value : 1f;
            }
            catch { return 1f; }
        }

        static List<int> Targets()
        {
            var res = new List<int>();
            float fresh = Time.time - 0.35f;
            foreach (var kv in lastSeen) if (kv.Value >= fresh) res.Add(kv.Key);
            return res;
        }

        public static void Tick()
        {
            if (!Plugin.NeedleEconomy.Value || !HeroPerformanceRegion.IsPerforming) return;
            var hc = HeroController.instance; var pd = PlayerData.instance;
            if (hc == null || pd == null) return;
            tickTimer += Time.deltaTime;
            float len = Mathf.Max(0.1f, Plugin.NeedleTickSeconds.Value);
            if (tickTimer < len) return;
            tickTimer -= len;

            var targets = Targets();
            int n = targets.Count;
            if (n == 0)
            {
                if (!NpcPresent() && pd.silk > 0) hc.TakeSilk(1, SilkSpool.SilkTakeSource.ActiveUse);   // нет целей: тик стоит шёлк (если слушают только НПС - бесплатно)
                return;
            }
            int gain = Mathf.Min(n, Plugin.NeedleGainCap.Value) * Plugin.NeedleGainPerTarget.Value;   // по шёлку за цель, но не больше потолка за тик
            hc.AddSilk(gain, false);

            // Вырывание: шанс цели = (групповой шанс / число целей) + накопленная прибавка за неудачи.
            float perTarget = BreakFreeChance(n) / n;
            foreach (int id in targets)
            {
                float bonus; failBonus.TryGetValue(id, out bonus);
                float chance = Mathf.Min(Plugin.NeedleBreakMax.Value, (perTarget + bonus) * CharmMult());
                if (UnityEngine.Random.value < chance)
                {
                    immuneUntil[id] = Time.time + Plugin.NeedleImmunitySeconds.Value;
                    lastSeen.Remove(id);
                    failBonus.Remove(id);
                }
                else failBonus[id] = bonus + Plugin.NeedleBreakBonus.Value;
            }
        }

        public static List<KeyValuePair<Transform, float>> DebugTargets()
        {
            var res = new List<KeyValuePair<Transform, float>>();
            if (!Plugin.NeedleEconomy.Value) return res;
            var ids = Targets();
            int n = ids.Count;
            if (n == 0) return res;
            float per = BreakFreeChance(n) / n;
            foreach (int id in ids)
            {
                Transform tr;
                if (!tfs.TryGetValue(id, out tr) || tr == null) continue;
                float bonus; failBonus.TryGetValue(id, out bonus);
                res.Add(new KeyValuePair<Transform, float>(tr, Mathf.Min(Plugin.NeedleBreakMax.Value, (per + bonus) * CharmMult())));
            }
            return res;
        }

        public static void OnAffected(Transform t, ref HeroPerformanceRegion.AffectedState state)
        {
            if (!Plugin.NeedleEconomy.Value || t == null || state == HeroPerformanceRegion.AffectedState.None) return;
            int id = t.GetInstanceID();
            int kind;
            if (!kinds.TryGetValue(id, out kind)) { kind = Classify(t); kinds[id] = kind; }
            if (kind == 2) return;                                   // чёрный список: не трогаем
            if (kind == 1) { npcSeen[id] = Time.time; tfs[id] = t; return; }   // НПС: отдельная группа
            float until;
            if (immuneUntil.TryGetValue(id, out until) && Time.time < until) { state = HeroPerformanceRegion.AffectedState.None; return; }
            lastSeen[id] = Time.time;
            tfs[id] = t;
        }
    }

    [HarmonyPatch(typeof(HeroPerformanceRegion), "SetIsPerforming")]
    static class Patch_NeedleSession
    {
        static void Postfix(bool __0) { if (__0) { Needle.SessionStart(); NeedolinTracks.SessionStart(); } else { Needle.SessionEnd(); NeedolinTracks.SessionEnd(); } }
    }

    [HarmonyPatch(typeof(HeroPerformanceRegion), "GetAffectedState")]
    static class Patch_Affected
    {
        static void Postfix(Transform transform, ref HeroPerformanceRegion.AffectedState __result) { Needle.OnAffected(transform, ref __result); }
    }

    [HarmonyPatch(typeof(HeroPerformanceRegion), "GetAffectedStateWithRadius")]
    static class Patch_AffectedRadius
    {
        static void Postfix(Transform transform, ref HeroPerformanceRegion.AffectedState __result) { Needle.OnAffected(transform, ref __result); }
    }

    // Быстрее реакция существ на FSM.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.CheckHeroPerformanceRegion), "NewDelay", MethodType.Getter)]
    static class Patch_DelayV1
    {
        static void Postfix(ref float __result) { if (Plugin.NeedleEconomy.Value) __result /= Mathf.Max(0.1f, Plugin.NeedleSpeedMult.Value); }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.CheckHeroPerformanceRegionV2), "NewDelay", MethodType.Getter)]
    static class Patch_DelayV2
    {
        static void Postfix(ref float __result) { if (Plugin.NeedleEconomy.Value) __result /= Mathf.Max(0.1f, Plugin.NeedleSpeedMult.Value); }
    }

    // Быстрее появляются "мысли" (текст иглончели).
    [HarmonyPatch(typeof(NeedolinAppearTimeline), "StartAppear")]
    static class Patch_ThoughtSpeed
    {
        static readonly AccessTools.FieldRef<NeedolinAppearTimeline, float> Speed =
            AccessTools.FieldRefAccess<NeedolinAppearTimeline, float>("appearSpeed");
        static readonly AccessTools.FieldRef<NeedolinAppearTimeline, float> Accel =
            AccessTools.FieldRefAccess<NeedolinAppearTimeline, float>("appearAcceleration");
        static readonly ConditionalWeakTable<NeedolinAppearTimeline, object> Done = new ConditionalWeakTable<NeedolinAppearTimeline, object>();

        static void Postfix(NeedolinAppearTimeline __instance)
        {
            if (!Plugin.NeedleEconomy.Value) return;
            object o;
            if (Done.TryGetValue(__instance, out o)) return;
            Done.Add(__instance, new object());
            float m = Mathf.Max(0.1f, Plugin.NeedleSpeedMult.Value);
            Speed(__instance) *= m;
            Accel(__instance) *= m;
        }
    }

    // 12) Тик восстановления шёлка шёлковыми сердцами (значения лежат в префабе героя, читаем и пишем через рефлексию).
    [HarmonyPatch(typeof(HeroController), "Awake")]
    static class Patch_SilkHeartTick
    {
        static void Postfix(HeroController __instance)
        {
            foreach (var name in new[] { "SILK_REGEN_DURATION", "FIRST_SILK_REGEN_DURATION", "SILK_REGEN_DELAY", "FIRST_SILK_REGEN_DELAY" })
            {
                var f = AccessTools.Field(typeof(HeroController), name);
                if (f != null && f.FieldType == typeof(float)) Plugin.Log.LogInfo("vanilla " + name + " = " + f.GetValue(__instance));
            }
            float tick = Plugin.SilkHeartTick.Value;
            if (tick <= 0f) return;
            foreach (var name in new[] { "SILK_REGEN_DURATION", "FIRST_SILK_REGEN_DURATION" })
            {
                var f = AccessTools.Field(typeof(HeroController), name);
                if (f != null && f.FieldType == typeof(float)) f.SetValue(__instance, tick);
            }
        }
    }

    // 13) Счастливый кубик: плавающий шанс. Ваниль: порог в процентах по числу полученных ударов без прока
    //     (0,2,4,6,8,10%), бросок Random.Range(1,100) <= порог. Счётчик сам сбрасывается при проке.
    [HarmonyPatch(typeof(HeroController), "GetLuckyDiceShieldThreshold")]
    static class Patch_Dice
    {
        static void Postfix(int __0, ref int __result)
        {
            if (!Plugin.DiceEnabled.Value) return;
            double p = Plugin.DiceBase.Value * Math.Pow(Plugin.DiceGrowth.Value, Math.Max(0, __0));
            p = Math.Min(p, Plugin.DiceMax.Value);
            __result = (int)Math.Round(p * 99.0);   // бросок идёт по 1..99
        }
    }

    // 14) Лечение восстанавливает израсходованные красные инструменты (не на Архитекторе, у него своя механика).
    [HarmonyPatch(typeof(HeroController), "BindCompleted")]
    static class Patch_HealRestoresTools
    {
        internal static readonly HashSet<string> Restored = new HashSet<string>();
        static readonly MethodInfo GetEquipped = AccessTools.Method(typeof(ToolItemManager), "GetCurrentEquippedTools");
        internal static HashSet<ToolItem> Only;
        internal static IEnumerable<ToolItem> Equipped() { return GetEquipped.Invoke(null, null) as IEnumerable<ToolItem>; }

        static void Postfix()
        {
            if (!Plugin.ToolRestore.Value) return;
            try
            {
                var pd = PlayerData.instance;
                if (pd == null || string.Equals(pd.CurrentCrestID, "Toolmaster", StringComparison.OrdinalIgnoreCase)) return;
                var equipped = GetEquipped.Invoke(null, null) as IEnumerable<ToolItem>;   // метод приватный
                if (equipped == null) return;
                var want = new HashSet<ToolItem>();
                foreach (var t in equipped)
                {
                    if (t == null || t.Type != ToolItemType.Red) continue;
                    if (t is ToolItemStatesLiquid) continue;            // живокровь и блошиный отвар - только Архитектор
                    if (t.BaseStorageAmount <= 0) continue;              // инструмент без зарядов
                    if (Restored.Contains(t.name)) continue;            // каждый инструмент один раз
                    if (pd.GetToolData(t.name).AmountLeft > 0) continue; // только полностью израсходованные
                    want.Add(t);
                }
                if (want.Count == 0) return;
                Only = want;
                try { ToolItemManager.TryReplenishTools(true, ToolItemManager.ReplenishMethod.QuickCraft); }
                finally { Only = null; }
                foreach (var t in want)
                    if (pd.GetToolData(t.name).AmountLeft > 0) Restored.Add(t.name);   // не засчитываем, если не хватило осколков
            }
            catch (Exception e) { Plugin.Log.LogError("RestoreRedTools failed: " + e); }
        }
    }

    // Пока идёт наше восстановление, vanilla видит только нужные инструменты.
    [HarmonyPatch(typeof(ToolItemManager), "GetCurrentEquippedTools")]
    static class Patch_ToolFilter
    {
        static void Postfix(ref List<ToolItem> __result)
        {
            var only = Patch_HealRestoresTools.Only;
            if (only == null || __result == null) return;
            var f = new List<ToolItem>();
            foreach (var t in __result) if (only.Contains(t)) f.Add(t);
            __result = f;
        }
    }

    // Скамейка/отдых сбрасывает "по одному разу".
    [HarmonyPatch(typeof(ToolItemManager), "TryReplenishTools")]
    static class Patch_ToolRestoreReset
    {
        static void Postfix(bool doReplenish, ToolItemManager.ReplenishMethod method)
        {
            if (doReplenish && method != ToolItemManager.ReplenishMethod.QuickCraft) Patch_HealRestoresTools.Restored.Clear();
        }
    }

    // 15) Механические мухи: лимит активных (UsageOptions - структура, подменяем результат геттера у каждого переопределения).
    [HarmonyPatch]
    static class Patch_CogflyMax
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            Type[] types;
            try { types = typeof(ToolItem).Assembly.GetTypes(); }
            catch (ReflectionTypeLoadException e) { types = e.Types; }   // иначе исключение роняет весь PatchAll и мод не работает целиком
            foreach (var t in types)
            {
                if (t == null) continue;
                if (!typeof(ToolItem).IsAssignableFrom(t)) continue;
                var m = t.GetMethod("get_Usage", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (m != null && !m.IsAbstract) yield return m;
            }
        }
        static void Postfix(ToolItem __instance, ref ToolItem.UsageOptions __result)
        {
            if (__instance.name != Plugin.CogflyName.Value) return;
            __result.MaxActive = Plugin.CogflyMax.Value;
            if (__result.MaxActiveAlt > 0) __result.MaxActiveAlt = Plugin.CogflyMax.Value;
        }
    }

    // Не тратить инструмент, пока мух максимум.
    [HarmonyPatch]
    static class Patch_CogflyGate
    {
        static MethodBase TargetMethod()
        {
            foreach (var m in typeof(HeroController).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (m.Name == "CanThrowTool" && m.GetParameters().Length == 3) return m;
            return null;
        }
        static void Postfix(ToolItem tool, ref bool __result)
        {
            if (!__result || tool == null || tool.name != Plugin.CogflyName.Value) return;
            if (ActiveCount(tool) >= Plugin.CogflyMax.Value) __result = false;
        }
        static int ActiveCount(ToolItem tool)
        {
            try
            {
                var dict = AccessTools.Field(typeof(ToolItemLimiter), "_lookup").GetValue(null) as System.Collections.IDictionary;
                if (dict == null || !dict.Contains(tool)) return 0;
                var tracker = dict[tool];
                var list = AccessTools.Field(tracker.GetType(), "ActiveLimiters").GetValue(tracker);
                return (int)list.GetType().GetProperty("Count").GetValue(list, null);
            }
            catch { return 0; }
        }
    }

    // 16) Старт: лог имён инструментов с лимитом + растяжка анимаций лечения.
    [HarmonyPatch(typeof(HeroController), "Start")]
    static class Patch_StartExtras
    {
        static bool bindScaled;
        static void Postfix(HeroController __instance)
        {
            try
            {
                if (Plugin.LogTools.Value)
                    foreach (var t in ToolItemManager.GetAllTools())
                        if (t != null && t.Usage.MaxActive > 0) Plugin.Log.LogInfo("tool with limit: '" + t.name + "' MaxActive=" + t.Usage.MaxActive);
            }
            catch (Exception e) { Plugin.Log.LogWarning("tool log failed: " + e.Message); }

            float mult = Plugin.BindDurationMult.Value;
            float witchSpeed = Plugin.WitchBindSpeed.Value;
            float runeSpeed = Plugin.RuneRageCastSpeed.Value, nailSpeed = Plugin.PaleNailsSpeed.Value;
            if (mult <= 0f) mult = 1f;
            if (bindScaled || (Mathf.Abs(mult - 1f) < 0.001f && Mathf.Abs(witchSpeed - 1f) < 0.001f && Mathf.Abs(runeSpeed - 1f) < 0.001f && Mathf.Abs(nailSpeed - 1f) < 0.001f)) return;
            try
            {
                Type animT = null;
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { animT = a.GetType("tk2dSpriteAnimator"); if (animT != null) break; }
                if (animT == null) { Plugin.Log.LogWarning("tk2dSpriteAnimator not found"); return; }
                var anim = __instance.GetComponentInChildren(animT, true);
                if (anim == null) { Plugin.Log.LogWarning("hero animator not found"); return; }
                var lib = animT.GetProperty("Library").GetValue(anim, null);
                var clips = (System.Collections.IEnumerable)lib.GetType().GetField("clips").GetValue(lib);
                string prefix = Plugin.BindClipPrefix.Value;
                foreach (var clip in clips)
                {
                    var ct = clip.GetType();
                    string name = (string)ct.GetField("name").GetValue(clip);
                    if (name == null) continue;
                    bool isBind = name.StartsWith(prefix) && !name.Contains("Cursed");
                    bool isWitchBind = name.Contains("Witch") && name.IndexOf("Bind", StringComparison.Ordinal) >= 0;
                    bool isRune = runeSpeed > 0f && (name.StartsWith("Silk Bomb Antic", StringComparison.Ordinal) || name.StartsWith("Silk Bomb Recover", StringComparison.Ordinal));
                    bool isNails = nailSpeed > 0f && name.StartsWith("Silk Boss Needle", StringComparison.Ordinal);
                    if (!isBind && !isWitchBind && !isRune && !isNails) continue;
                    float factor = (isBind ? 1f / mult : 1f) * (isWitchBind ? witchSpeed : 1f) * (isRune ? runeSpeed : 1f) * (isNails ? nailSpeed : 1f);
                    if (Mathf.Abs(factor - 1f) < 0.001f) continue;
                    var fps = ct.GetField("fps");
                    fps.SetValue(clip, (float)fps.GetValue(clip) * factor);
                    Plugin.Log.LogInfo("clip speed x" + factor.ToString("0.00") + ": " + name);
                }
                bindScaled = true;
            }
            catch (Exception e) { Plugin.Log.LogWarning("bind slowdown failed: " + e.Message); }
        }
    }

    // ================= КРЕСТЫ =================
    static class Crests
    {
        static readonly FieldInfo Up = AccessTools.Field(typeof(ToolCrest), "upgradedVersion");

        static ToolCrest Current()
        {
            var pd = PlayerData.instance;
            return pd == null ? null : ToolItemManager.GetCrestByName(pd.CurrentCrestID);
        }

        // Уровень улучшения текущего знака внутри линейки, начинающейся с baseCrest; -1 если надет другой знак.
        public static int TierIn(ToolCrest baseCrest)
        {
            var cur = Current();
            if (cur == null || baseCrest == null) return -1;
            var c = baseCrest;
            for (int i = 0; i < 4 && c != null; i++)
            {
                if (c == cur || c.name == cur.name) return i;
                c = Up.GetValue(c) as ToolCrest;
            }
            return -1;
        }

        public static int HunterTier()
        {
            var cur = Current();
            if (cur == null) return -1;
            if (cur == GlobalSettings.Gameplay.HunterCrest) return 0;
            if (cur == GlobalSettings.Gameplay.HunterCrest2) return 1;
            if (cur == GlobalSettings.Gameplay.HunterCrest3) return 2;
            return -1;
        }
        public static int BeastTier() { return TierIn(GlobalSettings.Gameplay.WarriorCrest); }
        public static int WitchTier() { return TierIn(GlobalSettings.Gameplay.WitchCrest); }
        public static int ReaperTier() { return TierIn(GlobalSettings.Gameplay.ReaperCrest); }
        public static int WandererTier() { return TierIn(GlobalSettings.Gameplay.WandererCrest); }
    }

    // Числовые параметры из GlobalSettings.Gameplay (все геттеры float).
    [HarmonyPatch]
    static class Patch_GameplayFloats
    {
        static readonly string[] Names =
        {
            "get_HunterComboDamageMult", "get_HunterCombo2DamageMult", "get_HunterCombo2ExtraDamageMult",
            "get_WandererCritChance", "get_WarriorRageDuration", "get_WarriorRageDamagedRemoveTime",
            "get_ReaperModeDuration", "get_BarbedWireDamageDealtMultiplier", "get_MusicianCharmSilkDrainTimeMult"
        };

        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var n in Names)
            {
                var m = typeof(GlobalSettings.Gameplay).GetMethod(n, BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                if (m != null) yield return m;
            }
        }

        static void Postfix(MethodBase __originalMethod, ref float __result)
        {
            switch (__originalMethod.Name)
            {
                case "get_HunterComboDamageMult":
                case "get_HunterCombo2DamageMult":
                case "get_HunterCombo2ExtraDamageMult":
                {
                    int t = Crests.HunterTier();
                    if (t >= 0) __result *= Plugin.HunterDamage.Value + Plugin.HunterDamagePerTier.Value * t;
                    break;
                }
                case "get_WandererCritChance":
                {
                    int t = Crests.WandererTier();
                    if (t >= 0) __result *= Mathf.Min(1f, Plugin.WandererCritMult.Value + 0.05f * t);
                    break;
                }
                case "get_WarriorRageDuration":
                {
                    int t = Crests.BeastTier();
                    if (t >= 0) __result *= 1f + Plugin.BeastRageDurPerTier.Value * t;
                    break;
                }
                case "get_WarriorRageDamagedRemoveTime":
                    if (Plugin.BeastNoRageExit.Value && Crests.BeastTier() >= 0) __result = 0f;
                    break;
                case "get_ReaperModeDuration":
                {
                    int t = Crests.ReaperTier();
                    if (t >= 0) __result *= 1f + Plugin.ReaperDurPerTier.Value * t;
                    break;
                }
                case "get_BarbedWireDamageDealtMultiplier":
                    __result *= Plugin.BarbedWireMult.Value;
                    break;
                case "get_MusicianCharmSilkDrainTimeMult":
                    __result *= Plugin.MusicianDrainMult.Value;
                    break;
            }
        }
    }

    // Жнец: меньше шёлка с выбиваемых клубков (дробная часть - случайным округлением).
    [HarmonyPatch(typeof(HeroController), "GetReaperPayout")]
    static class Patch_ReaperPayout
    {
        static void Postfix(ref int __result)
        {
            if (__result <= 0) return;
            float v = __result * Plugin.ReaperPayoutMult.Value;
            int f = (int)v;
            if (UnityEngine.Random.value < v - f) f++;
            __result = f;
        }
    }

    // Зверь: потолок масок за ярость по уровню знака (сохраняем бонус Multibind: он был +1).
    [HarmonyPatch(typeof(HeroController), "GetRageModeHealCap")]
    static class Patch_BeastHealCap
    {
        static void Postfix(ref int __result)
        {
            int tier = Crests.BeastTier();
            if (tier < 0) return;
            var parts = Plugin.BeastHealCaps.Value.Split(',');
            int idx = Mathf.Min(tier, parts.Length - 1);
            int cap;
            if (idx >= 0 && int.TryParse(parts[idx].Trim(), out cap)) __result = cap + (__result - 3);
        }
    }

    // Зверь: лечение даёт одну маску просто так.
    [HarmonyPatch(typeof(HeroController), "BindCompleted")]
    static class Patch_BeastBindMask
    {
        static void Postfix(HeroController __instance)
        {
            if ((Plugin.BeastBindMask.Value && Crests.BeastTier() >= 0) || (Plugin.WitchFreeMask.Value && Crests.WitchTier() >= 0)) __instance.AddHealth(1);
            HealInvuln.OnBindCompleted();
        }
    }

    // ================= ХОЛОД =================
    [HarmonyPatch(typeof(HeroController), "GetTotalFrostSpeed")]
    static class Patch_FrostMoving
    {
        static void Postfix(ref float __result)
        {
            if (Plugin.HeroMoving && __result > 0f) __result *= Plugin.FrostMoveMult.Value;
        }
    }

    // ================= КОЛОКОЛ ПРИ ЛЕЧЕНИИ =================
    static class BellState { public static bool InTakeDamage; public static float Last = -999f; public static GameObject Damager; }

    [HarmonyPatch(typeof(HeroController), "TakeDamage")]
    static class Patch_BellFlag
    {
        static void Prefix(GameObject go) { BellState.InTakeDamage = true; BellState.Damager = go; }
        static void Finalizer() { BellState.InTakeDamage = false; BellState.Damager = null; }
    }

    [HarmonyPatch(typeof(HeroController), "WillDoBellBindHit", new Type[0])]
    static class Patch_BellRestore
    {
        static void Postfix(HeroController __instance, bool __result)
        {
            if (!Plugin.BellRestore.Value || !__result || !BellState.InTakeDamage) return;

            // колокол всегда бьёт того, кто ударил
            var d = BellState.Damager;
            if (Plugin.BellDamage.Value > 0 && d != null)
            {
                var hm = d.GetComponentInParent<HealthManager>();
                if (hm != null)
                {
                    var hi = new HitInstance();
                    hi.Source = __instance.gameObject;
                    hi.AttackType = AttackTypes.Generic;
                    hi.DamageDealt = Plugin.BellDamage.Value;
                    hi.MagnitudeMultiplier = 1f;
                    hi.Multiplier = 1f;
                    hi.IsHeroDamage = true;
                    hi.SilkGeneration = HitSilkGeneration.None;
                    hm.Hit(hi);
                }
            }

            if (Time.time - BellState.Last < Plugin.BellRestoreCooldown.Value) return;
            BellState.Last = Time.time;
            __instance.AddSilk(Plugin.EffectiveHealCost(), false);
        }
    }

    // ================= МАГНИТЫ (розарии и осколки) =================
    static class Magnet
    {
        static readonly FieldInfo FHas = AccessTools.Field(typeof(CurrencyObjectBase), "hasMagnetTool");
        static readonly FieldInfo FStatus = AccessTools.Field(typeof(CurrencyObjectBase), "magnetToolStatus");
        static readonly FieldInfo FRange = AccessTools.Field(typeof(CurrencyObjectBase), "magnetToolRange");
        static readonly ConditionalWeakTable<AlertRange, float[]> Orig = new ConditionalWeakTable<AlertRange, float[]>();

        public static bool Has(CurrencyObjectBase o) { return (bool)FHas.GetValue(o); }

        static bool RealEquipped(CurrencyObjectBase o)
        {
            var st = FStatus.GetValue(o);
            if (st == null) return false;
            return (bool)st.GetType().GetProperty("IsEquipped").GetValue(st, null);
        }

        public static void Apply(CurrencyObjectBase o)
        {
            if (!Plugin.MagnetPermanent.Value) return;
            try
            {
                var ar = FRange.GetValue(o) as AlertRange;
                if (ar == null) return;
                var col = ar.GetComponent<Collider2D>();
                if (col == null) return;
                float[] orig;
                if (!Orig.TryGetValue(ar, out orig))
                {
                    var sc = ar.transform.localScale;
                    var b = col.bounds;
                    orig = new[] { sc.x, sc.y, sc.z, Mathf.Max(b.extents.x, b.extents.y) };
                    Orig.Add(ar, orig);
                }
                float f = 1f;
                if (RealEquipped(o))
                {
                    var cam = Camera.main;
                    if (cam != null && cam.orthographic && orig[3] > 0.01f)
                    {
                        float h = cam.orthographicSize, w = h * cam.aspect;
                        f = Mathf.Max(1f, Mathf.Sqrt(w * w + h * h) / orig[3]);   // на весь видимый экран
                    }
                }
                ar.transform.localScale = new Vector3(orig[0] * f, orig[1] * f, orig[2]);
            }
            catch (Exception e) { Plugin.Log.LogWarning("magnet range failed: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(CurrencyObjectBase), "MagnetToolIsEquipped")]
    static class Patch_MagnetAlwaysOn
    {
        static void Postfix(CurrencyObjectBase __instance, ref bool __result)
        {
            if (Plugin.MagnetPermanent.Value && Magnet.Has(__instance)) __result = true;
        }
    }

    [HarmonyPatch(typeof(CurrencyObjectBase), "OnToolEquipsUpdated")]
    static class Patch_MagnetEquips { static void Prefix(CurrencyObjectBase __instance) { Magnet.Apply(__instance); } }

    [HarmonyPatch(typeof(CurrencyObjectBase), "OnStartOrEnable")]
    static class Patch_MagnetStart { static void Prefix(CurrencyObjectBase __instance) { Magnet.Apply(__instance); } }

    // ================= SILKSPEED ANKLETS (внутри игры - Sprintmaster) =================
    // FSM "Sprint Silk Usage", состояние "Usage": накопитель сравнивается с 6 (шёлк сгорает раз в 6 с).
    [HarmonyPatch]
    static class Patch_SilkspeedTick
    {
        static readonly ConditionalWeakTable<object, object> Original = new ConditionalWeakTable<object, object>();

        static IEnumerable<MethodBase> TargetMethods()
        {
            var t = AccessTools.TypeByName("HutongGames.PlayMaker.Actions.FloatCompare");
            if (t == null) yield break;
            foreach (var n in new[] { "OnEnter", "OnUpdate" })
            {
                var m = t.GetMethod(n, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (m != null) yield return m;
            }
        }

        static void Prefix(object __instance)
        {
            var action = __instance as FsmStateAction;
            if (action == null) return;
            var fsm = action.Fsm;
            if (fsm == null || fsm.Name != "Sprint Silk Usage" || fsm.ActiveStateName != "Usage") return;
            var f2 = Traverse.Create(__instance).Field("float2").GetValue<FsmFloat>();
            if (f2 == null) return;
            object boxed;
            if (!Original.TryGetValue(__instance, out boxed)) { boxed = f2.Value; Original.Add(__instance, boxed); }
            f2.Value = (float)boxed * Plugin.SilkspeedTickMult.Value;
        }
    }

    // ================= ВЕДЬМА: потолок масок =================
    [HarmonyPatch(typeof(HeroController), "GetWitchHealCap")]
    static class Patch_WitchHealCap
    {
        static void Postfix(ref int __result)
        {
            int tier = Crests.WitchTier();
            if (tier < 0) return;
            var parts = Plugin.WitchHealCaps.Value.Split(',');
            int idx = Mathf.Min(tier, parts.Length - 1);
            int cap;
            if (idx >= 0 && int.TryParse(parts[idx].Trim(), out cap)) __result = cap + (__result - 3);   // бонус Multibind (+1) сохраняется
        }
    }

    // ================= Объём сосудов (живокровь, блошиный отвар) =================
    [HarmonyPatch(typeof(ToolItemStatesLiquid), "RefillsMax", MethodType.Getter)]
    static class Patch_LiquidCapacity
    {
        static void Postfix(ref int __result) { __result = (int)Math.Round(__result * Plugin.LiquidCapacityMult.Value); }
    }

    // Игра пополняет сосуды (RefillRefills) и проверяет "полон ли" (IsRefillsFull) по ПОЛЮ refillsMax (30 / 20), а не по свойству RefillsMax,
    // которое мы умножили. Из-за этого НПС доливали только "ванильную" половину нового максимума. Приводим оба места к свойству.
    static class LiquidData
    {
        public static readonly PropertyInfo PData = AccessTools.Property(typeof(ToolItemStatesLiquid), "LiquidSavedData");

        public static int Left(ToolItemStatesLiquid t)
        {
            object d = PData.GetValue(t, null);
            return (int)d.GetType().GetField("RefillsLeft").GetValue(d);
        }

        public static void SetLeft(ToolItemStatesLiquid t, int value)
        {
            object d = PData.GetValue(t, null);      // боксированная структура: меняем и кладём обратно
            d.GetType().GetField("RefillsLeft").SetValue(d, value);
            PData.SetValue(t, d, null);
        }
    }

    [HarmonyPatch(typeof(ToolItemStatesLiquid), "RefillRefills")]
    static class Patch_LiquidRefill
    {
        static void Postfix(ToolItemStatesLiquid __instance)
        {
            if (Plugin.LiquidCapacityMult.Value == 1f || __instance.HasInfiniteRefills) return;
            try { LiquidData.SetLeft(__instance, __instance.RefillsMax); }
            catch (Exception e) { Plugin.Log.LogWarning("liquid refill patch failed: " + e.Message); }
        }
    }

    [HarmonyPatch(typeof(ToolItemStatesLiquid), "IsRefillsFull", MethodType.Getter)]
    static class Patch_LiquidIsFull
    {
        static void Postfix(ToolItemStatesLiquid __instance, ref bool __result)
        {
            if (Plugin.LiquidCapacityMult.Value == 1f) return;
            try { __result = LiquidData.Left(__instance) >= __instance.RefillsMax; }
            catch { }
        }
    }

    // ================= Розарии и осколки не горят в кислоте/лаве =================
    [HarmonyPatch(typeof(CurrencyObjectBase), "OnTriggerEnter2D")]
    static class Patch_CurrencyAcid
    {
        static bool Prefix(Collider2D __0)
        {
            if (Plugin.CurrencySafeInAcid.Value && __0 != null && __0.CompareTag("Acid")) return false;
            return true;
        }
    }

    // ================= Шакра больше не продаёт компас =================
    [HarmonyPatch(typeof(ShopMenuStock), "EnumerateStock")]
    static class Patch_ShopNoCompass
    {
        static readonly FieldInfo Saved = AccessTools.Field(typeof(ShopItem), "savedItem");

        static void Postfix(ref IEnumerable<ShopItem> __result)
        {
            if (!Plugin.HideCompassInShop.Value || __result == null) return;
            __result = Filter(__result);
        }

        static IEnumerable<ShopItem> Filter(IEnumerable<ShopItem> src)
        {
            object compass = GlobalSettings.Gameplay.CompassTool;
            foreach (var it in src)
            {
                var saved = Saved.GetValue(it);
                if (saved != null && object.ReferenceEquals(saved, compass)) continue;
                yield return it;
            }
        }
    }

    // ================= Запоминание шёлка между сессиями =================
    static class SilkMemory
    {
        static readonly Dictionary<int, int> Slots = new Dictionary<int, int>();
        static string path;

        static string FilePath()
        {
            if (path == null) path = Path.Combine(Paths.ConfigPath, "GoldenSilk.silk.txt");
            return path;
        }

        public static void Load()
        {
            try
            {
                if (!File.Exists(FilePath())) return;
                foreach (var line in File.ReadAllLines(FilePath()))
                {
                    var p = line.Split('=');
                    int slot, v;
                    if (p.Length == 2 && int.TryParse(p[0], out slot) && int.TryParse(p[1], out v)) Slots[slot] = v;
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("silk memory load failed: " + e.Message); }
        }

        public static void Remember()
        {
            try
            {
                if (!Plugin.RememberSilk.Value) return;
                var pd = PlayerData.instance; var gm = GameManager.instance;
                if (pd == null || gm == null) return;
                Slots[gm.profileID] = pd.silk;
                var lines = new List<string>();
                foreach (var kv in Slots) lines.Add(kv.Key + "=" + kv.Value);
                File.WriteAllLines(FilePath(), lines.ToArray());
            }
            catch (Exception e) { Plugin.Log.LogWarning("silk memory save failed: " + e.Message); }
        }

        public static void Restore(int slot)
        {
            if (!Plugin.RememberSilk.Value) return;
            int v;
            var pd = PlayerData.instance;
            if (pd != null && Slots.TryGetValue(slot, out v) && v > 0) pd.silk = v;
        }
    }

    // В ваниле SetLoadedGameData обнуляет шёлк: возвращаем запомненное.
    [HarmonyPatch]
    static class Patch_SilkRestore
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var m in typeof(GameManager).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (m.Name == "SetLoadedGameData") yield return m;
        }
        static void Postfix(int saveSlot) { SilkMemory.Restore(saveSlot); }
    }

    // Сохраняем шёлк при сохранении и выходе в меню.
    [HarmonyPatch]
    static class Patch_SilkRemember
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var m in typeof(GameManager).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (m.Name == "ReturnToMainMenu" || m.Name == "ReturnToMainMenuNoSave" || (m.Name == "SaveGame" && m.GetParameters().Length == 4)) yield return m;
        }
        static void Prefix() { SilkMemory.Remember(); }
    }

    // ================= ПОДМЕНА ТЕКСТОВ (описания предметов и знаков) =================
    // Файлы texts.<язык>.txt рядом с DLL (en, ru, ...). Строка: Лист/Ключ = Текст   (\n = перенос строки, # = комментарий).
    static class Texts
    {
        static readonly Dictionary<string, Dictionary<string, string>> PerLang = new Dictionary<string, Dictionary<string, string>>();
        static readonly Dictionary<string, string> Seen = new Dictionary<string, string>();
        static Dictionary<string, string> active = new Dictionary<string, string>();
        static readonly Dictionary<string, Dictionary<string, string>> Notes = new Dictionary<string, Dictionary<string, string>>();   // приписки "GoldenSilk: ..." по языкам
        static Dictionary<string, string> activeNotes;
        static bool dumping;   // выгрузка текстов (Ctrl+H) должна видеть ванильные тексты без приписок
        static Dictionary<string, string> enNotes;
        static float nextCheck;
        static MethodInfo curLang;

        public static void LoadFiles()
        {
            try
            {
                if (Plugin.ModDir == null || !Directory.Exists(Plugin.ModDir)) return;
                foreach (var file in Directory.GetFiles(Plugin.ModDir, "notes.*.txt"))
                {
                    string nname = Path.GetFileName(file).ToLowerInvariant();   // notes.ru.txt
                    string nlang = nname.Substring(6, nname.Length - 6 - 4);
                    var nd = ReadFile(file);
                    Notes[nlang] = nd;
                    Plugin.Log.LogInfo("notes loaded: " + nlang + " (" + nd.Count + ")");
                }
                Notes.TryGetValue("en", out enNotes);
                foreach (var file in Directory.GetFiles(Plugin.ModDir, "texts.*.txt"))
                {
                    string name = Path.GetFileName(file).ToLowerInvariant();   // texts.ru.txt
                    string lang = name.Substring(6, name.Length - 6 - 4);
                    if (lang == "seen") continue;
                    var d = ReadFile(file);
                    PerLang[lang] = d;
                    Plugin.Log.LogInfo("texts loaded: " + lang + " (" + d.Count + ")");
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("texts load failed: " + e.Message); }
        }

        static Dictionary<string, string> ReadFile(string file)
        {
            var d = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var raw in File.ReadAllLines(file))
            {
                var line = raw.Trim();
                if (line.Length == 0 || line[0] == '#') continue;
                int eq = line.IndexOf('=');
                if (eq <= 0) continue;
                d[line.Substring(0, eq).Trim()] = line.Substring(eq + 1).Trim().Replace("\\n", "\n");
            }
            return d;
        }

        static string CurrentLang()
        {
            try
            {
                if (curLang == null)
                {
                    var t = AccessTools.TypeByName("TeamCherry.Localization.Language");
                    curLang = t == null ? null : t.GetMethod("CurrentLanguage", BindingFlags.Static | BindingFlags.Public);
                }
                return curLang == null ? null : curLang.Invoke(null, null).ToString().ToLowerInvariant();
            }
            catch { return null; }
        }

        public static void Process(string sheet, string key, ref string result)
        {
            if (Plugin.CaptureTexts != null && Plugin.CaptureTexts.Value && !string.IsNullOrEmpty(result))
                Seen[sheet + "/" + key] = result;
            if (dumping || (PerLang.Count == 0 && Notes.Count == 0)) return;
            if (Time.unscaledTime >= nextCheck)
            {
                nextCheck = Time.unscaledTime + 0.5f;
                var l = CurrentLang();
                Dictionary<string, string> d;
                active = (l != null && PerLang.TryGetValue(l, out d)) ? d : new Dictionary<string, string>();
                Dictionary<string, string> nd;
                activeNotes = (l != null && Notes.TryGetValue(l, out nd)) ? nd : null;
            }
            string v;
            string k = sheet + "/" + key;
            if (active.TryGetValue(k, out v)) { result = v; return; }    // полная замена текста (texts.<язык>.txt)
            if (string.IsNullOrEmpty(result)) return;
            // приписка мода к ванильному тексту: на языке игрока, иначе английская
            string note = null;
            if ((activeNotes == null || !activeNotes.TryGetValue(k, out note)) && enNotes != null) enNotes.TryGetValue(k, out note);
            if (!string.IsNullOrEmpty(note) && Plugin.ShowNotes.Value) result = result + "<br><br>GoldenSilk: " + note;
        }

        static readonly string[] DumpSheets = { "Tools", "UI", "Journal", "Quests", "Prompts" };

        // Все тексты основных листов текущего языка -> texts_all_<язык>.txt (формат тот же, что у texts.seen.txt).
        public static void DumpAll()
        {
            try
            {
                var t = AccessTools.TypeByName("TeamCherry.Localization.Language");
                if (t == null || Plugin.ModDir == null) { Plugin.Log.LogWarning("texts dump: Language type not found"); return; }
                MethodInfo getKeys = null, get = null;
                var sigs = new List<string>();
                foreach (var m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    var ps = m.GetParameters();
                    if (m.Name == "GetKeys" || m.Name == "Get") sigs.Add(m.Name + "/" + ps.Length);
                    if (m.Name == "GetKeys" && ps.Length == 1 && ps[0].ParameterType == typeof(string)) getKeys = m;
                    if (m.Name == "Get" && ps.Length == 2 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(string) && m.ReturnType == typeof(string)) get = m;
                }
                if (getKeys == null || get == null)
                {
                    Plugin.Log.LogWarning("texts dump: GetKeys(string)/Get(string,string) not found; available: " + string.Join(", ", sigs.ToArray()));
                    return;
                }
                var lines = new List<string>();
                dumping = true;
                foreach (var sheet in DumpSheets)
                {
                    System.Collections.IEnumerable keys = null;
                    try { keys = getKeys.Invoke(null, new object[] { sheet }) as System.Collections.IEnumerable; } catch { }
                    if (keys == null) continue;
                    foreach (var k in keys)
                    {
                        string key = k as string;
                        if (key == null) continue;
                        string text = null;
                        try { text = (string)get.Invoke(null, new object[] { key, sheet }); } catch { }
                        if (!string.IsNullOrEmpty(text)) lines.Add(sheet + "/" + key + " = " + text.Replace("\r", "").Replace("\n", "\\n"));
                    }
                }
                dumping = false;
                if (lines.Count == 0) { Plugin.Log.LogWarning("texts dump: nothing found"); return; }
                lines.Sort(StringComparer.Ordinal);
                string lang = CurrentLang() ?? "unknown";
                string path = Path.Combine(Plugin.ModDir, "texts_all_" + lang + ".txt");
                File.WriteAllLines(path, lines.ToArray());
                Plugin.Log.LogInfo("texts dump: " + lines.Count + " lines -> " + path);
            }
            catch (Exception e) { dumping = false; Plugin.Log.LogError("texts dump failed: " + e); }
        }

        public static void WriteSeen()
        {
            try
            {
                if (!Plugin.CaptureTexts.Value || Seen.Count == 0 || Plugin.ModDir == null) return;
                var lines = new List<string>();
                foreach (var kv in Seen) lines.Add(kv.Key + " = " + kv.Value.Replace("\r", "").Replace("\n", "\\n"));
                lines.Sort(StringComparer.Ordinal);
                File.WriteAllLines(Path.Combine(Plugin.ModDir, "texts.seen.txt"), lines.ToArray());
            }
            catch (Exception e) { Plugin.Log.LogWarning("texts dump failed: " + e.Message); }
        }
    }

    [HarmonyPatch]
    static class Patch_LanguageGet
    {
        static MethodBase Find()
        {
            var t = AccessTools.TypeByName("TeamCherry.Localization.Language");
            if (t == null) return null;
            foreach (var m in t.GetMethods(BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
            {
                var ps = m.GetParameters();
                if (m.Name == "Get" && ps.Length == 2 && ps[0].ParameterType == typeof(string) && ps[1].ParameterType == typeof(string) && m.ReturnType == typeof(string)) return m;
            }
            return null;
        }
        static bool Prepare() { return Find() != null; }
        static MethodBase TargetMethod() { return Find(); }
        static void Postfix(string __0, string __1, ref string __result) { Texts.Process(__1, __0, ref __result); }
    }

    // ================= НЕУЯЗВИМОСТЬ ПОСЛЕ ЛЕЧЕНИЯ =================
    // BindCompleted вызывается в состоянии "Send Bind Event", дальше ещё идут "Bind Burst" и выход из лечения.
    // Поэтому окно неуязвимости открываем сразу, а отсчёт HealInvulnerabilitySeconds начинаем,
    // когда FSM "Bind" вернулась в Idle (или Cooldown / Regain Control).
    static class HealInvuln
    {
        static bool pending;
        static float since;
        static PlayMakerFSM bindFsm;
        const float MaxWait = 6f;   // страховка, если FSM не вернулась в Idle

        public static void OnBindCompleted()
        {
            if (Plugin.HealInvulnSeconds.Value <= 0f) return;
            if (!Plugin.HealInvulnCoversAnim.Value)
            {
                Plugin.HealInvulnUntil = Time.time + Plugin.HealInvulnSeconds.Value;
                return;
            }
            pending = true;
            since = Time.time;
            Plugin.HealInvulnUntil = float.PositiveInfinity;
        }

        public static void Poll()
        {
            if (!pending) return;
            var hc = HeroController.instance;
            string st = null;
            if (hc != null)
            {
                if (bindFsm == null) bindFsm = FSMUtility.LocateFSM(hc.gameObject, "Bind");
                if (bindFsm != null && bindFsm.Fsm != null) st = bindFsm.Fsm.ActiveStateName;
            }
            bool ended = st == "Idle" || st == "Cooldown" || st == "Regain Control";
            if (ended || hc == null || Time.time - since > MaxWait)
            {
                pending = false;
                Plugin.HealInvulnUntil = Time.time + Plugin.HealInvulnSeconds.Value;
            }
        }
    }

    // ================= МИРНЫЕ СУЩЕСТВА (по записи дневника охотника) =================
    static class Peaceful
    {
        static readonly FieldInfo FRecord = AccessTools.Field(typeof(EnemyDeathEffects), "journalRecord");
        static readonly Dictionary<int, string[]> info = new Dictionary<int, string[]>();   // [имя ассета, отображаемое имя, тип записи] или null
        static readonly Dictionary<int, bool> verdict = new Dictionary<int, bool>();
        static HashSet<string> names;
        static string namesSrc;

        static string Norm(string s)
        {
            if (string.IsNullOrEmpty(s)) return "";
            var sb = new StringBuilder();
            foreach (char c in s) if (char.IsLetterOrDigit(c)) sb.Append(char.ToLowerInvariant(c));
            return sb.ToString();
        }

        static void LoadNames()
        {
            string src = Plugin.PeacefulNames.Value ?? "";
            if (names != null && src == namesSrc) return;
            namesSrc = src;
            names = new HashSet<string>();
            foreach (var part in src.Split(',')) { var n = Norm(part); if (n.Length > 0) names.Add(n); }
            verdict.Clear();
        }

        static string PropText(object o, string prop)
        {
            try
            {
                var pi = o.GetType().GetProperty(prop);
                if (pi == null) return null;
                var v = pi.GetValue(o, null);
                return v == null ? null : v.ToString();
            }
            catch { return null; }
        }

        public static string[] Info(GameObject enemy)
        {
            int id = enemy.GetInstanceID();
            string[] r;
            if (info.TryGetValue(id, out r)) return r;
            r = null;
            try
            {
                if (FRecord != null)
                {
                    var ede = enemy.GetComponent<EnemyDeathEffects>();
                    if (ede == null) ede = enemy.GetComponentInParent<EnemyDeathEffects>();
                    var rec = ede == null ? null : FRecord.GetValue(ede) as UnityEngine.Object;
                    if (rec != null) r = new[] { rec.name, PropText(rec, "DisplayName"), PropText(rec, "RecordType") };
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("journal lookup failed: " + e.Message); }
            if (info.Count > 4000) { info.Clear(); verdict.Clear(); }
            info[id] = r;
            return r;
        }

        public static bool Is(GameObject enemy)
        {
            if (!Plugin.PeacefulNoContact.Value) return false;
            LoadNames();
            int id = enemy.GetInstanceID();
            bool v;
            if (verdict.TryGetValue(id, out v)) return v;
            var inf = Info(enemy);
            v = false;
            if (inf != null)
            {
                if (names.Contains(Norm(inf[0])) || names.Contains(Norm(inf[1]))) v = true;
                if (Plugin.LogPeaceful.Value)
                    Plugin.Log.LogInfo("journal record: asset='" + inf[0] + "' display='" + inf[1] + "' type=" + inf[2] + " peaceful=" + v);
            }
            verdict[id] = v;
            return v;
        }

        // Для оверлея отладки: имя записи дневника рядом с подписью врага.
        public static string Tag(GameObject enemy)
        {
            var inf = Info(enemy);
            return inf == null ? "" : " | " + inf[0] + (inf[2] == null ? "" : " (" + inf[2] + ")");
        }
    }

    // ================= СТАН: оглушённый враг не бьёт телом =================
    static class Stun
    {
        static Type animT;
        static bool tried;
        static PropertyInfo pClip;
        static FieldInfo fClipName;
        static readonly Dictionary<int, Component[]> anims = new Dictionary<int, Component[]>();
        static string[] keys;
        static string keysSrc;
        static readonly FieldInfo FStunFsm = AccessTools.Field(typeof(HealthManager), "stunControlFsm");
        // Состояния FSM "Stun Control", пока враг оглушён (до начала его восстановления).
        static readonly HashSet<string> StunStates = new HashSet<string> { "Stun", "Dazed Effect", "Stunned", "Quick End" };

        static void Init()
        {
            if (tried) return;
            tried = true;
            foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { animT = a.GetType("tk2dSpriteAnimator"); if (animT != null) break; }
            if (animT != null) pClip = animT.GetProperty("CurrentClip");
            if (animT == null || pClip == null) Plugin.Log.LogWarning("tk2dSpriteAnimator.CurrentClip not found: stun detection disabled");
        }

        // Названия анимаций, которые сейчас играют на враге (у боссов аниматоров может быть несколько).
        public static List<string> CurrentClips(GameObject enemy)
        {
            var res = new List<string>();
            Init();
            if (animT == null || pClip == null) return res;
            int id = enemy.GetInstanceID();
            Component[] cs;
            if (!anims.TryGetValue(id, out cs))
            {
                cs = enemy.GetComponentsInChildren(animT, true);
                if (anims.Count > 4000) anims.Clear();
                anims[id] = cs;
            }
            foreach (var c in cs)
            {
                if (c == null) continue;
                try
                {
                    var clip = pClip.GetValue(c, null);
                    if (clip == null) continue;
                    if (fClipName == null) fClipName = clip.GetType().GetField("name");
                    var n = fClipName == null ? null : fClipName.GetValue(clip) as string;
                    if (!string.IsNullOrEmpty(n)) res.Add(n);
                }
                catch { }
            }
            return res;
        }

        public static bool IsStunned(GameObject enemy)
        {
            if (!Plugin.StunNoContact.Value) return false;
            var hm = enemy.GetComponent<HealthManager>();
            if (hm != null && FStunFsm != null)
            {
                var sf = FStunFsm.GetValue(hm) as PlayMakerFSM;
                if (sf != null && sf.Fsm != null && StunStates.Contains(sf.Fsm.ActiveStateName)) return true;
            }
            string src = Plugin.StunKeywords.Value ?? "";
            if (keys == null || src != keysSrc)
            {
                keysSrc = src;
                var l = new List<string>();
                foreach (var part in src.Split(',')) { var t = part.Trim(); if (t.Length > 0) l.Add(t); }
                keys = l.ToArray();
            }
            if (keys.Length == 0) return false;
            foreach (var clip in CurrentClips(enemy))
                foreach (var k in keys)
                    if (clip.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            return false;
        }
    }

    // ================= ПРОТОТИП СПРИНТА (до получения рывка) =================
    // В игре спринт - это FSM "Sprint": её запускает рывок (событие DASHED -> ... -> TRY SPRINT).
    // HeroController.CanSprint() сам по себе наличие рывка не проверяет, поэтому достаточно послать TRY SPRINT по кнопке рывка.
    static class ActionInput
    {
        static readonly FieldInfo FHandler = AccessTools.Field(typeof(HeroController), "inputHandler");
        static readonly FieldInfo FActions = AccessTools.Field(typeof(InputHandler), "inputActions");
        static readonly Dictionary<string, FieldInfo> actionFields = new Dictionary<string, FieldInfo>();
        static PropertyInfo pWas;

        // Кнопка (Dash, Attack, ...) нажата в этом кадре (InControl, рефлексией - чтобы не тянуть InControl.dll в проект).
        public static bool WasPressed(HeroController hc, string action)
        {
            try
            {
                var ih = FHandler.GetValue(hc);
                if (ih == null) return false;
                var actions = FActions.GetValue(ih);
                if (actions == null) return false;
                FieldInfo fa;
                if (!actionFields.TryGetValue(action, out fa)) { fa = actions.GetType().GetField(action); actionFields[action] = fa; }
                var btn = fa == null ? null : fa.GetValue(actions);
                if (btn == null) return false;
                if (pWas == null) pWas = btn.GetType().GetProperty("WasPressed");
                return pWas != null && (bool)pWas.GetValue(btn, null);
            }
            catch { return false; }
        }
    }

    [HarmonyPatch(typeof(HeroController), "Update")]
    static class Patch_ProtoSprintStart
    {
        static readonly FieldInfo FSprint = AccessTools.Field(typeof(HeroController), "sprintFSM");

        static void Postfix(HeroController __instance)
        {
            if (!Plugin.ProtoSprint.Value) return;
            var pd = __instance.playerData;
            if (pd == null || pd.hasDash) return;                     // рывок получен - всё как в игре
            if (__instance.controlReqlinquished) return;
            if (__instance.cState == null || !__instance.cState.onGround || __instance.cState.isBinding) return;
            if (!ActionInput.WasPressed(__instance, "Dash")) return;
            if (!__instance.CanSprint()) return;
            var fsm = FSprint == null ? null : FSprint.GetValue(__instance) as PlayMakerFSM;
            if (fsm == null || fsm.Fsm == null || fsm.Fsm.ActiveStateName != "Idle") return;
            fsm.SendEvent("TRY SPRINT");
        }
    }

    // Скорость спринта: AccelerateToX разгоняет героя до targetSpeed; на время вызова подменяем цель.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.AccelerateToX), "DoAccelerate")]
    static class Patch_ProtoSprintSpeed
    {
        static void Prefix(HutongGames.PlayMaker.Actions.AccelerateToX __instance, out float __state)
        {
            __state = float.NaN;
            if (!Plugin.ProtoSprint.Value) return;
            var fsm = __instance.Fsm;
            if (fsm == null || fsm.Name != "Sprint") return;
            var pd = PlayerData.instance;
            if (pd == null || pd.hasDash) return;
            var t = __instance.targetSpeed;
            if (t == null) return;
            __state = t.Value;
            t.Value = __state * Plugin.ProtoSprintSpeed.Value;
        }

        static void Finalizer(HutongGames.PlayMaker.Actions.AccelerateToX __instance, float __state)
        {
            if (!float.IsNaN(__state) && __instance.targetSpeed != null) __instance.targetSpeed.Value = __state;
        }
    }

    // ================= ОСКОЛКИ ПАНЦИРЯ: притяжение =================
    // У осколка в префабе может не быть магнитного инструмента (hasMagnetTool = false), тогда ванильная
    // корутина притяжения (Getter) не запускается вообще. Запускаем её сами, когда герой в радиусе.
    [HarmonyPatch(typeof(CurrencyObjectBase), "OnFixedUpdate")]
    static class Patch_ShardMagnet
    {
        static readonly FieldInfo FRoutine = AccessTools.Field(typeof(CurrencyObjectBase), "getterRoutine");
        static readonly FieldInfo FActivated = AccessTools.Field(typeof(CurrencyObjectBase), "activated");
        static readonly FieldInfo FDisabling = AccessTools.Field(typeof(CurrencyObjectBase), "isDisabling");
        static readonly FieldInfo FHasTool = AccessTools.Field(typeof(CurrencyObjectBase), "hasMagnetTool");
        static readonly FieldInfo FRange = AccessTools.Field(typeof(CurrencyObjectBase), "magnetToolRange");
        static readonly MethodInfo MGetter = AccessTools.Method(typeof(CurrencyObjectBase), "Getter");
        static bool logged;

        static void Postfix(CurrencyObjectBase __instance)
        {
            if (!Plugin.ShardMagnet.Value || !(__instance is ShellShard)) return;
            if (!__instance.isActiveAndEnabled) return;
            if ((bool)FActivated.GetValue(__instance) || (bool)FDisabling.GetValue(__instance)) return;
            if (FRoutine.GetValue(__instance) != null) return;           // уже притягивается
            var hc = HeroController.instance;
            if (hc == null) return;
            float r = Plugin.ShardMagnetRadius.Value;
            if ((hc.transform.position - __instance.transform.position).sqrMagnitude > r * r) return;
            if (!logged)
            {
                logged = true;
                Plugin.Log.LogInfo("shell shard magnet: hasMagnetTool=" + FHasTool.GetValue(__instance) + " range=" + (FRange.GetValue(__instance) != null));
            }
            FRoutine.SetValue(__instance, __instance.StartCoroutine((System.Collections.IEnumerator)MGetter.Invoke(__instance, null)));
        }
    }

    // ================= ДАМПЫ ДЛЯ РАЗБОРА (Ctrl+H) =================
    static class FsmDump
    {
        static string Fmt(object v)
        {
            var ev = v as FsmEvent;
            if (ev != null) return ev.Name;
            var fc = v as FunctionCall;
            if (fc != null) return "call:" + fc.FunctionName;
            var od = v as FsmOwnerDefault;
            if (od != null)
            {
                if (od.OwnerOption == OwnerDefaultOption.UseOwner) return "<owner>";
                var go = od.GameObject;
                return go == null ? "<none>" : (go.Value != null ? go.Value.name : (string.IsNullOrEmpty(go.Name) ? "<null>" : "var:" + go.Name));
            }
            var et = v as FsmEventTarget;
            if (et != null)
            {
                string t = et.target.ToString();
                if (et.gameObject != null) t += "(" + Fmt(et.gameObject) + ")";
                if (et.fsmName != null && !string.IsNullOrEmpty(et.fsmName.Value)) t += "/" + et.fsmName.Value;
                return t;
            }
            var arr = v as Array;
            if (arr != null)
            {
                var parts = new List<string>();
                foreach (var x in arr) parts.Add(x == null ? "null" : Fmt(x));
                return "[" + string.Join(", ", parts.ToArray()) + "]";
            }
            var fv = v as FsmVar;
            if (fv != null) return fv.variableName + "=" + fv.GetValue();
            var nv = v as NamedVariable;
            if (nv != null && !string.IsNullOrEmpty(nv.Name)) return "{" + nv.Name + "}" + v.ToString();
            return v.ToString();
        }

        public static void Append(StringBuilder sb, PlayMakerFSM f)
        {
            sb.AppendLine("### FSM " + f.gameObject.name + " / " + f.FsmName + "   (active: " + f.Fsm.ActiveStateName + ")");
            var globals = f.Fsm.GlobalTransitions;
            if (globals != null)
                foreach (var t in globals) sb.AppendLine("  GLOBAL on " + t.EventName + " => " + t.ToState);
            foreach (var st in f.Fsm.States)
            {
                sb.AppendLine("  STATE " + st.Name);
                foreach (var a in st.Actions)
                {
                    var line = new StringBuilder("    ACT " + a.GetType().Name);
                    foreach (var fi in a.GetType().GetFields())
                    {
                        try
                        {
                            var v = fi.GetValue(a);
                            if (v == null) continue;
                            var ft = fi.FieldType.IsArray ? fi.FieldType.GetElementType() : fi.FieldType;
                            if (ft.Namespace == "HutongGames.PlayMaker" || ft.IsEnum || ft.IsPrimitive) line.Append(" " + fi.Name + "=" + Fmt(v));
                        }
                        catch { }
                    }
                    sb.AppendLine(line.ToString());
                }
                foreach (var t in st.Transitions) sb.AppendLine("    -> on " + t.EventName + " => " + t.ToState);
            }
        }
    }

    static class EnemyDump
    {
        static readonly HashSet<string> done = new HashSet<string>();
        static bool first = true;

        public static void Run()
        {
            try
            {
                var sb = new StringBuilder();
                int added = 0;
                foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
                {
                    if (hm == null || !hm.isActiveAndEnabled) continue;
                    var go = hm.gameObject;
                    if (!done.Add(go.name)) continue;
                    added++;
                    sb.AppendLine("################ ENEMY " + go.name + "  (scene " + (GameManager.instance != null ? GameManager.instance.sceneName : "?") + ")");
                    var inf = Peaceful.Info(go);
                    sb.AppendLine("journal: " + (inf == null ? "none" : "asset='" + inf[0] + "' display='" + inf[1] + "' type=" + inf[2]));
                    foreach (var d in go.GetComponentsInChildren<DamageHero>(true))
                        sb.AppendLine("damageHero: " + d.gameObject.name + " dmg=" + d.damageDealt + " hazard=" + d.hazardType + " enabled=" + d.isActiveAndEnabled);
                    sb.AppendLine("current clips: " + string.Join(", ", Stun.CurrentClips(go).ToArray()));
                    AppendClipList(sb, go);
                    foreach (var f in go.GetComponentsInChildren<PlayMakerFSM>(true))
                    {
                        try { FsmDump.Append(sb, f); } catch (Exception e) { sb.AppendLine("### FSM dump failed: " + e.Message); }
                    }
                }
                if (added == 0) { Plugin.Log.LogInfo("enemy dump: no new enemies in this scene"); return; }
                var path = Path.Combine(Paths.BepInExRootPath, "enemy_dump.txt");
                if (first) { File.WriteAllText(path, sb.ToString()); first = false; }
                else File.AppendAllText(path, sb.ToString());
                Plugin.Log.LogInfo("enemy dump: +" + added + " enemies -> " + path);
            }
            catch (Exception e) { Plugin.Log.LogError("enemy dump failed: " + e); }
        }

        static void AppendClipList(StringBuilder sb, GameObject go)
        {
            try
            {
                Type animT = null;
                foreach (var a in AppDomain.CurrentDomain.GetAssemblies()) { animT = a.GetType("tk2dSpriteAnimator"); if (animT != null) break; }
                if (animT == null) return;
                foreach (var anim in go.GetComponentsInChildren(animT, true))
                {
                    var lib = animT.GetProperty("Library").GetValue(anim, null);
                    if (lib == null) continue;
                    var clips = (System.Collections.IEnumerable)lib.GetType().GetField("clips").GetValue(lib);
                    var names = new List<string>();
                    foreach (var c in clips) names.Add((string)c.GetType().GetField("name").GetValue(c));
                    sb.AppendLine("all clips (" + anim.gameObject.name + "): " + string.Join(", ", names.ToArray()));
                }
            }
            catch (Exception e) { sb.AppendLine("clip list failed: " + e.Message); }
        }
    }

    static class JournalDump
    {
        static string Prop(object o, string name)
        {
            try { var pi = o.GetType().GetProperty(name); var v = pi == null ? null : pi.GetValue(o, null); return v == null ? "" : v.ToString(); }
            catch { return "?"; }
        }

        public static void Run()
        {
            try
            {
                var mi = AccessTools.Method(typeof(EnemyJournalManager), "GetAllEnemies");
                var list = mi == null ? null : mi.Invoke(null, null) as System.Collections.IEnumerable;
                if (list == null) { Plugin.Log.LogInfo("journal dump: journal manager not ready"); return; }
                var lines = new List<string>();
                foreach (var rec in list)
                {
                    var uo = rec as UnityEngine.Object;
                    lines.Add("asset=" + (uo == null ? "?" : uo.name) + " | display=" + Prop(rec, "DisplayName") + " | type=" + Prop(rec, "RecordType")
                        + " | kills=" + Prop(rec, "KillsRequired") + " | required=" + Prop(rec, "IsRequiredForCompletion") + " | alwaysUnlocked=" + Prop(rec, "IsAlwaysUnlocked"));
                }
                if (lines.Count == 0) { Plugin.Log.LogInfo("journal dump: journal is empty (not loaded yet?)"); return; }
                var path = Path.Combine(Paths.BepInExRootPath, "journal_dump.txt");
                File.WriteAllLines(path, lines.ToArray());
                Plugin.Log.LogInfo("journal dump: " + lines.Count + " records -> " + path);
            }
            catch (Exception e) { Plugin.Log.LogError("journal dump failed: " + e); }
        }
    }

    // ================= ИКОНКИ У ГЕРОИНИ =================
    // Идея мода CharacterAttachedHud (orthwade), написано заново: рядом с Хорнет загораются значки, когда хватает шёлка
    // на лечение / навык / гарпун и когда есть заряды красных инструментов. Цены - те же, что в моде (лечение, навык в слоте).
    // Свои картинки: hud/bind.png, hud/skill.png, hud/harpoon.png, hud/tools.png рядом с DLL (квадратные PNG).
    static class HeroHud
    {
        enum Kind { Bind, Skill, Harpoon, Tools }
        static readonly Kind[] Order = { Kind.Bind, Kind.Skill, Kind.Harpoon, Kind.Tools };

        class Icon { public GameObject go; public SpriteRenderer sr; public float alpha; }
        static readonly Dictionary<Kind, Icon> icons = new Dictionary<Kind, Icon>();
        static GameObject root;
        static bool failed;
        static float nextCheck;
        static readonly Dictionary<Kind, bool> want = new Dictionary<Kind, bool>();

        static bool Enabled(Kind k)
        {
            switch (k)
            {
                case Kind.Bind: return Plugin.HudBind.Value;
                case Kind.Skill: return Plugin.HudSkill.Value;
                case Kind.Harpoon: return Plugin.HudHarpoon.Value;
                default: return Plugin.HudTools.Value;
            }
        }

        // ---------- картинки ----------
        static Sprite MakeSprite(Kind k)
        {
            string file = Plugin.ModDir == null ? null : Path.Combine(Path.Combine(Plugin.ModDir, "hud"), k.ToString().ToLowerInvariant() + ".png");
            Texture2D tex = null;
            if (file != null && File.Exists(file))
            {
                try
                {
                    tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                    if (!ImageConversion.LoadImage(tex, File.ReadAllBytes(file))) tex = null;
                    else Plugin.Log.LogInfo("hud icon loaded: " + file);
                }
                catch (Exception e) { Plugin.Log.LogWarning("hud icon load failed (" + file + "): " + e.Message); tex = null; }
            }
            if (tex == null) tex = DrawIcon(k);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;
            // 0.5 игровой единицы по большей стороне при масштабе 1
            float ppu = Mathf.Max(tex.width, tex.height) / 0.5f;
            return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), ppu);
        }

        // Значки: толстое цветное кольцо и скруглённый знак внутри, без подложки. Форма задаётся расстоянием до края
        // (signed distance), поэтому края сглажены и углы круглые.
        static Texture2D DrawIcon(Kind k)
        {
            const int N = 64;
            const float RingR = 25.5f, RingW = 3.25f;
            Color c;
            switch (k)
            {
                case Kind.Bind: c = new Color(1f, 0.86f, 0.5f); break;
                case Kind.Skill: c = new Color(0.78f, 0.6f, 1f); break;
                case Kind.Harpoon: c = new Color(0.55f, 0.92f, 1f); break;
                default: c = new Color(1f, 0.45f, 0.4f); break;
            }
            var px = new Color32[N * N];
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    float fx = x + 0.5f - N / 2f, fy = y + 0.5f - N / 2f;
                    float r = Mathf.Sqrt(fx * fx + fy * fy);
                    float ring = Mathf.Clamp01(RingW + 0.5f - Mathf.Abs(r - RingR));
                    float glyph = Mathf.Clamp01(0.5f - GlyphDist(k, fx, fy));
                    var col = c;
                    col.a = Mathf.Max(ring, glyph);
                    px[y * N + x] = col;
                }
            var tex = new Texture2D(N, N, TextureFormat.RGBA32, false);
            tex.SetPixels32(px);
            tex.Apply();
            return tex;
        }

        // расстояние до края знака: < 0 внутри
        static float GlyphDist(Kind k, float x, float y)
        {
            switch (k)
            {
                case Kind.Bind:      // плюс
                    return Mathf.Min(RoundBox(x, y, 4.5f, 14f, 3f), RoundBox(x, y, 14f, 4.5f, 3f));
                case Kind.Skill:     // ромб (квадрат под 45°)
                {
                    const float s = 0.70710678f;
                    return RoundBox((x + y) * s, (y - x) * s, 9.5f, 9.5f, 3f);
                }
                case Kind.Harpoon:   // стрелка вверх
                    return Mathf.Min(RoundBox(x, y + 5f, 3f, 9f, 2.5f), Triangle(x, y - 6f, 8f) - 2f);
                default:             // треугольник (красные инструменты)
                    return Triangle(x, y + 1f, 11f) - 3f;
            }
        }

        static float RoundBox(float x, float y, float bx, float by, float r)
        {
            float qx = Mathf.Abs(x) - bx + r, qy = Mathf.Abs(y) - by + r;
            return Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f) + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f)) + Mathf.Min(Mathf.Max(qx, qy), 0f) - r;
        }

        // равносторонний треугольник вершиной вверх (формула Иниго Килеса)
        static float Triangle(float x, float y, float r)
        {
            const float k = 1.7320508f;
            x = Mathf.Abs(x) - r; y = y + r / k;
            if (x + k * y > 0f) { float nx = (x - k * y) / 2f, ny = (-k * x - y) / 2f; x = nx; y = ny; }
            x -= Mathf.Clamp(x, -2f * r, 0f);
            return -Mathf.Sqrt(x * x + y * y) * Mathf.Sign(y);
        }

        static void Build()
        {
            if (root != null || failed) return;
            try
            {
                root = new GameObject("GoldenSilk HUD");
                UnityEngine.Object.DontDestroyOnLoad(root);
                foreach (var k in Order)
                {
                    var go = new GameObject("GoldenSilk HUD " + k);
                    go.transform.SetParent(root.transform, false);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = MakeSprite(k);
                    sr.sortingOrder = 32000;
                    sr.color = new Color(1f, 1f, 1f, 0f);
                    go.SetActive(false);
                    icons[k] = new Icon { go = go, sr = sr };
                }
            }
            catch (Exception e) { failed = true; Plugin.Log.LogError("hud build failed: " + e); }
        }

        // ---------- условия ----------
        // Значки видны, только когда героиня в обычной игре: не пауза, не катсцена, не мертва, управление не отобрано.
        static bool InGameplay(HeroController hc, GameManager gm)
        {
            try
            {
                if (hc.cState == null || hc.cState.dead || hc.cState.hazardDeath) return false;
                if (gm.isPaused || gm.GameState != GlobalEnums.GameState.PLAYING) return false;
                if (hc.IsInputBlocked() || !hc.CanDoFsmMove()) return false;
                if (hc.Config != null && !hc.Config.CanBind) return false;
                return true;
            }
            catch { return false; }
        }

        static IEnumerable<ToolItem> Equipped(PlayerData pd)
        {
            var l = string.IsNullOrEmpty(pd.CurrentCrestID) ? null : ToolItemManager.GetEquippedToolsForCrest(pd.CurrentCrestID);
            return l ?? (IEnumerable<ToolItem>)new ToolItem[0];
        }

        static bool Want(Kind k, PlayerData pd)
        {
            int silk = pd.silk;
            switch (k)
            {
                case Kind.Bind:
                    return !pd.IsAnyCursed && silk >= Seafarer.MinHealCost();   // цена лечения мода, а не 9 из катушки
                case Kind.Skill:
                    foreach (var t in Equipped(pd))
                    {
                        if (t == null || t.Type != ToolItemType.Skill) continue;
                        int cost;
                        Skills.CtxTool = t;                                     // цена именно этого навыка
                        try { cost = pd.SilkSkillCost; } finally { Skills.CtxTool = null; }
                        if (silk >= cost) return true;
                    }
                    return false;
                case Kind.Harpoon:
                    return pd.hasHarpoonDash && silk >= 1;
                default:
                    foreach (var t in Equipped(pd))
                        if (t != null && t.Type == ToolItemType.Red && pd.GetToolData(t.name).AmountLeft > 0) return true;
                    return false;
            }
        }

        // ---------- кадр ----------
        public static void LateTick()
        {
            if (!Plugin.HudEnabled.Value) { if (root != null) root.SetActive(false); return; }
            var hc = HeroController.instance; var gm = GameManager.instance; var pd = PlayerData.instance;
            if (hc == null || gm == null || pd == null) { if (root != null) root.SetActive(false); return; }
            Build();
            if (root == null) return;
            root.SetActive(true);

            bool play = InGameplay(hc, gm);
            if (Time.unscaledTime >= nextCheck)
            {
                nextCheck = Time.unscaledTime + 0.1f;
                foreach (var k in Order)
                {
                    bool w = false;
                    try { w = play && Enabled(k) && Want(k, pd); } catch { }
                    want[k] = w;
                }
            }

            // столбик сбоку от героини, со стороны спины (или с фиксированной стороны)
            Vector3 hp = hc.transform.position;
            float side = Plugin.HudBehindHero.Value ? (hc.cState.facingRight ? -1f : 1f) : 1f;
            float scale = Mathf.Max(0.05f, Plugin.HudScale.Value);
            float maxA = Mathf.Clamp01(Plugin.HudAlpha.Value);
            float step = Time.unscaledDeltaTime / 0.15f;
            int slot = 0;
            foreach (var k in Order)
            {
                var ic = icons[k];
                bool w; want.TryGetValue(k, out w);
                ic.alpha = Mathf.MoveTowards(ic.alpha, w ? 1f : 0f, step);
                bool vis = ic.alpha > 0.001f;
                if (ic.go.activeSelf != vis) ic.go.SetActive(vis);
                if (Enabled(k))
                {
                    if (vis)
                    {
                        ic.go.transform.position = new Vector3(hp.x + side * Plugin.HudOffsetX.Value, hp.y + Plugin.HudOffsetY.Value + slot * Plugin.HudSpacing.Value * scale, hp.z - 0.05f);
                        ic.go.transform.localScale = new Vector3(scale, scale, 1f);
                        ic.sr.color = new Color(1f, 1f, 1f, ic.alpha * maxA);
                    }
                    slot++;                                         // места фиксированы: значки не прыгают
                }
            }
        }
    }

    // ================= КАТСЦЕНЫ =================
    // Удержание Start (Pause; на клавиатуре Esc) во время катсцены: сначала ускорение, при долгом удержании - пропуск.
    // Пропуск работает в состоянии игры CUTSCENE (видео и постановочные сцены, которые игра так помечает): вызывается
    // штатный GameManager.SkipCutscene, даже если сцена помечена как непропускаемая. Сцены, которые идут в обычном
    // режиме игры (героиня просто без управления), можно только ускорить.
    static class Cutscenes
    {
        static float held;
        static bool skipped;
        static bool speeding;
        static float ourScale;

        static bool PauseHeld(GameManager gm)
        {
            try
            {
                var ih = gm.inputHandler;
                return ih != null && ih.inputActions != null && ih.inputActions.Pause.IsPressed;
            }
            catch { return false; }
        }

        static void StopSpeed()
        {
            if (!speeding) return;
            speeding = false;
            if (Mathf.Abs(Time.timeScale - ourScale) < 0.001f) Time.timeScale = 1f;   // если игра сама поменяла - не трогаем
        }

        public static void Poll()
        {
            var gm = GameManager.instance;
            if (gm == null) { StopSpeed(); return; }
            bool cutscene = gm.GameState == GlobalEnums.GameState.CUTSCENE;
            var hc = HeroController.instance;
            bool scripted = !cutscene && gm.GameState == GlobalEnums.GameState.PLAYING && !gm.isPaused && hc != null
                            && !hc.acceptingInput && hc.controlReqlinquished && hc.cState != null && !hc.cState.dead && !hc.cState.transitioning;
            bool held_ = PauseHeld(gm) && (cutscene || (scripted && Plugin.SpeedScriptedScenes.Value));
            if (!held_) { held = 0f; skipped = false; StopSpeed(); return; }

            held += Time.unscaledDeltaTime;
            float mult = Plugin.CutsceneSpeed.Value;
            if (mult > 1.001f && held >= Plugin.CutsceneSpeedDelay.Value && !gm.isPaused)
            {
                if (!speeding || Mathf.Abs(Time.timeScale - ourScale) > 0.001f)
                {
                    if (!speeding && Mathf.Abs(Time.timeScale - 1f) > 0.001f) { /* игра сама замедлила/заморозила время - не вмешиваемся */ }
                    else { Time.timeScale = mult; ourScale = mult; speeding = true; }
                }
            }
            if (cutscene && Plugin.CutsceneHoldSkip.Value && !skipped && held >= Plugin.CutsceneSkipHoldSeconds.Value)
            {
                skipped = true;
                try
                {
                    var ih = gm.inputHandler;
                    if (ih != null && ih.SkipMode == GlobalEnums.SkipPromptMode.NOT_SKIPPABLE_DUE_TO_LOADING) { skipped = false; return; }   // идёт загрузка - попробуем ещё
                    if (ih != null && !ih.skippingCutscene) { ih.skippingCutscene = true; gm.SkipCutscene(); }
                    Plugin.Log.LogInfo("cutscene skip requested (hold Start), skip mode " + (ih == null ? "?" : ih.SkipMode.ToString()));
                }
                catch (Exception e) { Plugin.Log.LogWarning("cutscene skip failed: " + e.Message); }
            }
        }
    }

    // Поездка на колокольном звере (и другие ролики быстрого перемещения): игра сама умеет их пропускать по флагу
    // "SkipCutscene" - ставим его перед стартом ролика.
    // В Sea of Sorrow у ролика есть тип: Normal (колокольный зверь и прочие) или SubmarineTravel (подлодка) -
    // их пропуск настраивается отдельно. Достижение за поездку игра выдаёт и при пропуске.
    [HarmonyPatch(typeof(FastTravelCutscene), "Start")]
    static class Patch_SkipFastTravel
    {
        static readonly FieldInfo FType = AccessTools.Field(typeof(FastTravelCutscene), "cinematicType");

        static void Prefix(FastTravelCutscene __instance)
        {
            bool submarine = false;
            try { var t = FType == null ? null : FType.GetValue(__instance); submarine = t != null && t.ToString() == "SubmarineTravel"; } catch { }
            if (!(submarine ? Plugin.SkipSubmarineRide.Value : Plugin.SkipFastTravelRide.Value)) return;
            try { StaticVariableList.SetValue("SkipCutscene", true); }
            catch (Exception e) { Plugin.Log.LogWarning("fast travel skip failed: " + e.Message); }
        }
    }

    // ================= СВОИ ТРЕКИ ДЛЯ ИГЛОНЧЕЛИ =================
    // Вся музыка иглончели стартует через OverrideNeedolinLoop.StartSyncedAudio(источник, мелодия по умолчанию).
    // Если игра сама подменяет мелодию (сюжетные места, синхронизация с музыкой локации) - IsOverridden, не трогаем.
    // Иначе вместо мелодии по умолчанию играет трек из папки needolin/ рядом с DLL (.ogg / .wav; .mp3 - если Unity осилит).
    static class NeedolinTracks
    {
        static readonly List<AudioClip> clips = new List<AudioClip>();
        static readonly List<string> names = new List<string>();
        static int current = -1;
        static int order;
        static bool started;

        public static void Load(MonoBehaviour host)
        {
            if (started || Plugin.ModDir == null) return;
            started = true;
            string dir = Path.Combine(Plugin.ModDir, "needolin");
            if (!Directory.Exists(dir)) { try { Directory.CreateDirectory(dir); } catch { } return; }
            var files = new List<string>();
            foreach (var f in Directory.GetFiles(dir))
            {
                string ext = Path.GetExtension(f).ToLowerInvariant();
                if (ext == ".ogg" || ext == ".wav" || ext == ".mp3") files.Add(f);
            }
            files.Sort(StringComparer.OrdinalIgnoreCase);
            if (files.Count > 0) host.StartCoroutine(LoadAll(files));
        }

        static System.Collections.IEnumerator LoadAll(List<string> files)
        {
            foreach (var f in files)
            {
                string ext = Path.GetExtension(f).ToLowerInvariant();
                AudioType type = ext == ".ogg" ? AudioType.OGGVORBIS : ext == ".wav" ? AudioType.WAV : AudioType.MPEG;
                var req = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip(new Uri(f).AbsoluteUri, type);
                yield return req.SendWebRequest();
                try
                {
                    if (req.result != UnityEngine.Networking.UnityWebRequest.Result.Success) { Plugin.Log.LogWarning("needolin track failed: " + f + " - " + req.error); continue; }
                    var clip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(req);
                    if (clip == null || clip.length <= 0.1f) { Plugin.Log.LogWarning("needolin track is empty: " + f); continue; }
                    clip.name = Path.GetFileNameWithoutExtension(f);
                    clips.Add(clip);
                    names.Add(clip.name);
                    Plugin.Log.LogInfo("needolin track loaded: " + clip.name + " (" + clip.length.ToString("0.0") + " s)");
                }
                finally { req.Dispose(); }
            }
            Next();
        }

        // Режим: random - случайный трек каждый раз; cycle - по кругу; имя файла - всегда он; vanilla - как в игре.
        static void Next()
        {
            if (clips.Count == 0) { current = -1; return; }
            string mode = (Plugin.NeedolinTrackMode.Value ?? "random").Trim();
            if (mode.Equals("cycle", StringComparison.OrdinalIgnoreCase)) { current = order % clips.Count; order++; return; }
            if (mode.Equals("random", StringComparison.OrdinalIgnoreCase))
            {
                if (clips.Count == 1) { current = 0; return; }
                int n; do n = UnityEngine.Random.Range(0, clips.Count); while (n == current);
                current = n; return;
            }
            current = -1;
            for (int i = 0; i < names.Count; i++)
                if (names[i].Equals(mode, StringComparison.OrdinalIgnoreCase) || (names[i] + ".ogg").Equals(mode, StringComparison.OrdinalIgnoreCase)) { current = i; break; }
        }

        public static void SessionEnd() { Next(); }

        public static AudioClip Pick(AudioClip vanilla)
        {
            if (current < 0 || current >= clips.Count) return vanilla;
            if (!Plugin.NeedolinCustomTracks.Value) return vanilla;
            if (Plugin.NeedolinKeepVanillaChance.Value > 0f && keepVanilla) return vanilla;
            return clips[current];
        }

        // шанс оставить родную мелодию решается один раз на игру на иглончели
        static bool keepVanilla;
        public static void SessionStart() { keepVanilla = UnityEngine.Random.value < Plugin.NeedolinKeepVanillaChance.Value; }
    }

    [HarmonyPatch(typeof(OverrideNeedolinLoop), "StartSyncedAudio")]
    static class Patch_NeedolinTrack
    {
        static readonly FieldInfo FCurrent = AccessTools.Field(typeof(OverrideNeedolinLoop), "_current");
        static object Current() { return FCurrent == null ? null : FCurrent.GetValue(null); }
        static int sceneHandle = -1;
        static bool sceneHasOverride;

        // В сцене есть место с особой мелодией (врата, колокола, синхронные с музыкой)? Там играем только родную мелодию:
        // IsOverridden бывает false, пока источник синхронизации ещё молчит, а сцена всё равно ждёт родной клип.
        static bool SceneHasOverride()
        {
            var sc = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if (sc.handle != sceneHandle)
            {
                sceneHandle = sc.handle;
                sceneHasOverride = UnityEngine.Object.FindObjectsByType<OverrideNeedolinLoop>(FindObjectsInactive.Include, FindObjectsSortMode.None).Length > 0;
                if (sceneHasOverride) Plugin.Log.LogInfo("needolin: scene '" + sc.name + "' has a special melody - custom tracks off here");
            }
            return sceneHasOverride;
        }

        static void Prefix(ref AudioClip defaultClip)
        {
            if (OverrideNeedolinLoop.IsOverridden) return;   // место с особой мелодией - как в игре
            try { var c = Current() as UnityEngine.Object; if (c != null || SceneHasOverride()) return; } catch { }
            defaultClip = NeedolinTracks.Pick(defaultClip);
        }
    }

    // ================= ПОГО ВЕДЬМЫ =================
    // FSM "Crest Attacks", состояние "Witch Downslash": при попадании (ATTACK LANDED / HIT ATTACK TARGET) игра идёт в
    // "Set Rotation Offset" -> "Get Lash Angle" -> "NewLash Grab" и ПРИТЯГИВАЕТ Хорнет к цели. Неуязвимость рывка от
    // шипов не спасает, поэтому на шипастых джамппадах Хорнет тянет прямо в шипы. Вместо притягивания отправляем FSM
    // в штатный отскок "Witch Downslash Bounce" (он же даёт неуязвимость и подброс, как у обычного пого).
    static class WitchPogo
    {
        static float lastLog;

        static GameObject LastTarget(HeroController hc)
        {
            GameObject best = null;
            foreach (var de in hc.GetComponentsInChildren<DamageEnemies>(false))
            {
                if (de == null) continue;
                GameObject t = null;
                try { t = de.GetLastRecordedTarget(); } catch { }
                if (t != null && t.activeInHierarchy) { best = t; break; }
            }
            return best;
        }

        static bool IsHazard(GameObject t)
        {
            if (t.name.IndexOf("spike", StringComparison.OrdinalIgnoreCase) >= 0) return true;
            foreach (var d in t.GetComponentsInChildren<DamageHero>(true))
            {
                int hz = (int)d.hazardType;
                if (d.damageDealt > 0 && hz != 0 && hz != 1) return true;     // не NON_HAZARD и не ENEMY: шипы, кислота, лава...
            }
            return false;
        }

        // true = вместо притягивания делать отскок
        public static bool ShouldBounce()
        {
            string mode = (Plugin.WitchPogo.Value ?? "smart").Trim().ToLowerInvariant();
            if (mode == "vanilla") return false;
            if (mode == "bounce") return true;
            var hc = HeroController.instance;
            if (hc == null) return false;
            var t = LastTarget(hc);
            bool bounce;
            string why;
            if (t == null) { bounce = true; why = "no target"; }
            else
            {
                var hm = t.GetComponentInParent<HealthManager>();
                if (hm == null || hm.isDead || hm.hp <= 0) { bounce = true; why = "not an enemy"; }
                else if (IsHazard(hm.gameObject) || IsHazard(t)) { bounce = true; why = "hazard"; }
                else { bounce = false; why = "enemy"; }
            }
            if (Plugin.LogDecisions.Value && Time.unscaledTime - lastLog > 0.2f)
            {
                lastLog = Time.unscaledTime;
                Plugin.Log.LogInfo("witch downslash hit '" + (t == null ? "-" : t.name) + "' -> " + (bounce ? "bounce" : "lash") + " (" + why + ")");
            }
            return bounce;
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Fsm), "Event", new[] { typeof(HutongGames.PlayMaker.FsmEvent) })]
    static class Patch_WitchPogo
    {
        static bool Prefix(HutongGames.PlayMaker.Fsm __instance, HutongGames.PlayMaker.FsmEvent fsmEvent)
        {
            if (fsmEvent == null || __instance.Name != "Crest Attacks") return true;
            string ev = fsmEvent.Name;
            if (ev != "ATTACK LANDED" && ev != "HIT ATTACK TARGET") return true;
            if (__instance.ActiveStateName != "Witch Downslash" || __instance.GetState("Witch Downslash Bounce") == null) return true;
            try
            {
                if (!WitchPogo.ShouldBounce()) return true;
                __instance.SetState("Witch Downslash Bounce");
                return false;
            }
            catch (Exception e) { Plugin.Log.LogWarning("witch pogo failed: " + e.Message); return true; }
        }
    }

    // ================= ШЁЛКОВЫЕ НАВЫКИ =================
    // Навыки запускает HeroController.ThrowTool: кнопка QuickCast + направление выбирают слот, в слоте лежит ToolItem типа Skill,
    // его Usage.FsmEventName шлётся в FSM "Silk Specials". Цену каждый навык читает сам через PlayerData.SilkSkillCost
    // (GetPlayerDataVariable в своём стартовом состоянии), а проверку "хватает ли шёлка" делает CanThrowTool.
    // Поэтому цена конкретного навыка = геттер SilkSkillCost с контекстом: какой инструмент проверяют / в каком состоянии FSM.
    enum Skill { None, Silkspear, ThreadStorm, CrossStitch, RuneRage, Sharpdart, PaleNails }

    static class Skills
    {
        static readonly FieldInfo FWillThrow = AccessTools.Field(typeof(HeroController), "willThrowTool");
        static readonly MethodInfo MThrowTool = AccessTools.Method(typeof(HeroController), "ThrowTool", new[] { typeof(bool) });
        static readonly FieldInfo FToolQueue = AccessTools.Field(typeof(HeroController), "toolThrowQueueing");
        static readonly FieldInfo FAttackQueue = AccessTools.Field(typeof(HeroController), "attackQueuing");

        internal static ToolItem CtxTool;          // инструмент, который сейчас проверяет CanThrowTool
        internal static int LastParryCost = -1;    // сколько реально взял Поперечный стежок
        static readonly HashSet<string> warned = new HashSet<string>();

        static string Norm(string s) { return (s ?? "").ToUpperInvariant().Replace(" ", "").Replace("_", ""); }

        public static Skill FromTool(ToolItem t)
        {
            if (t == null) return Skill.None;
            string k = Norm(t.Usage.FsmEventName) + "|" + Norm(t.name);
            if (k.Contains("BOSSNEEDLE") || k.Contains("PALENAIL") || k.Contains("FINGER")) return Skill.PaleNails;
            if (k.Contains("THROW") || k.Contains("SPEAR")) return Skill.Silkspear;
            if (k.Contains("SPHERE") || k.Contains("STORM")) return Skill.ThreadStorm;
            if (k.Contains("PARRY") || k.Contains("STITCH")) return Skill.CrossStitch;
            if (k.Contains("BOMB") || k.Contains("RUNE")) return Skill.RuneRage;
            if (k.Contains("CHARGE") || k.Contains("DASH") || k.Contains("DART")) return Skill.Sharpdart;
            if (warned.Add(k)) Plugin.Log.LogWarning("unknown silk skill tool '" + t.name + "' event '" + t.Usage.FsmEventName + "' - uses Silk > SkillSilkCost");
            return Skill.None;
        }

        public static Skill FromState(string st)
        {
            switch (st)
            {
                case "Start Throw": return Skill.Silkspear;
                case "A Sphere Start": case "A Sphere Repeat": case "Can Repeat?": return Skill.ThreadStorm;
                case "Parry Start": return Skill.CrossStitch;
                case "Silk Bomb Start": case "Silk Bomb Restart": return Skill.RuneRage;
                case "Silk Charge Begin": return Skill.Sharpdart;
                case "BossNeedle Cast": return Skill.PaleNails;
            }
            return Skill.None;
        }

        static int Configured(Skill s)
        {
            int v = 0;
            switch (s)
            {
                case Skill.Silkspear: v = Plugin.CostSilkspear.Value; break;
                case Skill.ThreadStorm: v = Plugin.CostThreadStorm.Value; break;
                case Skill.CrossStitch: v = Plugin.CostCrossStitch.Value; break;
                case Skill.RuneRage: v = Plugin.CostRuneRage.Value; break;
                case Skill.Sharpdart: v = Plugin.CostSharpdart.Value; break;
                case Skill.PaleNails: v = Plugin.CostPaleNails.Value; break;
            }
            if (v <= 0) v = Plugin.SkillSilkCost.Value;
            return v;
        }

        // Яйцо Блохалии: в игре навык стоит 3 вместо 4, если оно надето и здоровье полное.
        static bool FleaDiscountActive()
        {
            try
            {
                var tool = GlobalSettings.Gameplay.FleaCharmTool;
                if (tool == null || !tool.IsEquippedHud) return false;
                if (!Plugin.FleaCharmNeedsFullHealth.Value) return true;
                var pd = PlayerData.instance;
                return pd != null && pd.health >= pd.CurrentMaxHealth;
            }
            catch { return false; }
        }

        public static int Cost(Skill s, int vanilla)
        {
            int c = Configured(s);
            if (c <= 0) return vanilla;                                       // всё выключено - как в игре
            if (FleaDiscountActive()) c -= Mathf.Max(0, Plugin.FleaCharmDiscount.Value);
            return Mathf.Max(1, c);
        }

        public static PlayMakerFSM SpecialFsm(HeroController hc) { return hc == null ? null : hc.silkSpecialFSM; }

        public static string SpecialState(HeroController hc)
        {
            var f = SpecialFsm(hc);
            return f == null || f.Fsm == null ? null : f.Fsm.ActiveStateName;
        }

        // Будет ли по QuickCast (с текущим направлением) применён именно навык и хватает ли на него шёлка.
        public static bool WillCastSkill(HeroController hc, out Skill which)
        {
            which = Skill.None;
            try
            {
                bool ok = hc.GetWillThrowTool(false);
                var t = FWillThrow == null ? null : FWillThrow.GetValue(hc) as ToolItem;
                if (t == null || t.Type != ToolItemType.Skill) return false;
                which = FromTool(t);
                return ok;
            }
            catch (Exception e) { Plugin.Log.LogWarning("skill check failed: " + e.Message); return false; }
        }

        // Применить навык из слота прямо сейчас (как по кнопке). true = FSM навыков реально стартовала.
        public static bool TryCastNow(HeroController hc)
        {
            if (MThrowTool == null || hc.controlReqlinquished) return false;
            Skill s;
            if (!WillCastSkill(hc, out s)) return false;
            string before = SpecialState(hc);
            try { MThrowTool.Invoke(hc, new object[] { false }); }
            catch (Exception e) { Plugin.Log.LogWarning("skill cast failed: " + e.Message); return false; }
            bool started = SpecialState(hc) != before;
            if (started)
            {
                // игра могла запомнить нажатие, пока героиня была в захвате, и применить навык/удар второй раз
                try { if (FToolQueue != null) FToolQueue.SetValue(hc, false); if (FAttackQueue != null) FAttackQueue.SetValue(hc, false); } catch { }
            }
            return started;
        }

        // ---------- слежение за FSM навыков (каждый кадр из Plugin.Update) ----------
        static string prevState;
        static readonly HashSet<string> ParrySuccess = new HashSet<string> { "Parry Clash", "Change Facing?", "CrossSlash L", "CrossSlash R", "Parry Cross Slash", "Parry Catch" };
        // Острожал: кого уже задели в этом рывке и сколько шёлка выдали
        static readonly HashSet<int> dartHit = new HashSet<int>();
        static int dartSilk;

        public static bool DartActive(HeroController hc)
        {
            var st = SpecialState(hc);
            return st != null && st.StartsWith("Silk Charge", StringComparison.Ordinal);
        }

        public static void Poll()
        {
            var hc = HeroController.instance;
            string st = SpecialState(hc);
            if (st == prevState) return;
            string prev = prevState;
            prevState = st;
            if (st == null) return;

            // удачное парирование: из стойки в контратаку
            if (ParrySuccess.Contains(st) && (prev == null || !ParrySuccess.Contains(prev)) && Plugin.ParryRefund.Value)
            {
                int paid = LastParryCost > 0 ? LastParryCost : Cost(Skill.CrossStitch, 4);
                int add = paid + Mathf.Max(0, Plugin.ParryBonusSilk.Value);
                if (add > 0) hc.AddSilk(add, false);
                if (Plugin.LogDecisions.Value) Plugin.Log.LogInfo("parry success: silk +" + add + " (refund " + paid + ")");
                LastParryCost = -1;
            }

            // новый рывок Острожала
            bool dartNow = st.StartsWith("Silk Charge", StringComparison.Ordinal);
            bool dartPrev = prev != null && prev.StartsWith("Silk Charge", StringComparison.Ordinal);
            if (dartNow && !dartPrev) { dartHit.Clear(); dartSilk = 0; }
        }

        static readonly FieldInfo FEnemyType = AccessTools.Field(typeof(HealthManager), "enemyType");

        public static void OnEnemyDamaged(HealthManager hm, HitInstance hit, int hpBefore)
        {
            if (!Plugin.SharpdartSilk.Value || hm == null) return;
            var hc = HeroController.instance;
            if (hc == null || !DartActive(hc)) return;
            if (!hit.IsHeroDamage) return;
            if (hit.Source != null && !hit.Source.transform.IsChildOf(hc.transform)) return;   // бьёт сам рывок, а не что-то ещё
            if (hm.hp >= hpBefore && !hm.isDead) return;                                          // урон не прошёл
            if (hm.DoNotGiveSilk) return;
            try
            {
                var et = FEnemyType == null ? null : FEnemyType.GetValue(hm);
                string ets = et == null ? "" : et.ToString();
                if (ets == "Shade" || ets == "Armoured") return;                                  // как у обычного удара иглой
            }
            catch { }
            if (!dartHit.Add(hm.GetInstanceID())) return;                                       // каждого врага - один раз за рывок
            int cap = Mathf.Max(0, Plugin.SharpdartSilkCap.Value);
            int gain = 1;
            if (Plugin.SilkBonus.Value) gain += Mathf.Max(0, Plugin.MaxBodyDamage(hm) - 1) * Plugin.SilkPerExtraDamage.Value;   // как удар иглой с бонусом мода
            gain = Mathf.Min(gain, cap - dartSilk);
            if (gain <= 0) return;
            dartSilk += gain;
            hc.AddSilk(gain, false);
        }
    }

    // Цена навыка по контексту: проверка конкретного инструмента или стартовое состояние навыка в FSM.
    [HarmonyPatch(typeof(PlayerData), "SilkSkillCost", MethodType.Getter)]
    static class Patch_SkillCost
    {
        static void Postfix(ref int __result)
        {
            int vanilla = __result;
            var hc = HeroController.instance;
            Skill s = Skills.CtxTool != null ? Skills.FromTool(Skills.CtxTool) : Skills.FromState(Skills.SpecialState(hc));
            __result = Skills.Cost(s, vanilla);
            if (s == Skill.CrossStitch && Skills.CtxTool == null) Skills.LastParryCost = __result;   // это списание в "Parry Start"
        }
    }

    [HarmonyPatch]
    static class Patch_SkillCostContext
    {
        static MethodBase TargetMethod()
        {
            foreach (var m in typeof(HeroController).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                if (m.Name == "CanThrowTool" && m.GetParameters().Length == 3) return m;
            return null;
        }
        static void Prefix(ToolItem tool) { Skills.CtxTool = tool; }
        static void Finalizer() { Skills.CtxTool = null; }
    }

    // Острожал: шёлк с задетых врагов.
    [HarmonyPatch(typeof(HealthManager), "TakeDamage")]
    static class Patch_SharpdartSilk
    {
        static void Prefix(HealthManager __instance, out int __state) { __state = __instance.hp; }
        static void Postfix(HealthManager __instance, HitInstance hitInstance, int __state)
        {
            try { Skills.OnEnemyDamaged(__instance, hitInstance, __state); }
            catch (Exception e) { Plugin.Log.LogWarning("sharpdart silk failed: " + e.Message); }
        }
    }

    // Ярость рун: руны бьют по хитбоксам врагов. 1) "Blast Enemy" (враги в зоне навыка): ставим кластер в центр хитбокса,
    // а не в точку объекта (у многих врагов она у ног). 2) "Random Blasts" (оставшиеся руны): вместо случайных точек -
    // по врагам в радиусе самонаводки; если врагов нет - как в игре.
    static class RuneHoming
    {
        public static List<HealthManager> Targets(Vector3 from, float radius)
        {
            var res = new List<HealthManager>();
            foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                if (hm == null || !hm.isActiveAndEnabled || hm.isDead || hm.hp <= 0) continue;
                if (Peaceful.Is(hm.gameObject)) continue;
                if ((hm.transform.position - from).sqrMagnitude > radius * radius) continue;
                res.Add(hm);
            }
            res.Sort((a, b) => (a.transform.position - from).sqrMagnitude.CompareTo((b.transform.position - from).sqrMagnitude));
            return res;
        }

        // Тело врага: видимый спрайт (MeshRenderer tk2d на самом объекте), иначе его собственные коллайдеры.
        // Дочерние коллайдеры не берём: среди них огромные триггеры зон (Alert Range, Wake Range и т.п.).
        public static Bounds Body(GameObject enemy)
        {
            var r = enemy.GetComponent<Renderer>();
            if (r != null && r.enabled && r.bounds.size.sqrMagnitude > 0.01f && r.bounds.size.x < 30f) return r.bounds;
            bool has = false; Bounds b = default(Bounds);
            foreach (var c in enemy.GetComponents<Collider2D>())
            {
                if (c == null || !c.enabled) continue;
                if (!has) { b = c.bounds; has = true; } else b.Encapsulate(c.bounds);
            }
            if (has) return b;
            return new Bounds(enemy.transform.position, new Vector3(1.5f, 1.5f, 0f));
        }

        public static Vector3 HitboxPoint(GameObject enemy, float spread)
        {
            var b = Body(enemy);
            Vector2 r = UnityEngine.Random.insideUnitCircle * spread;
            return new Vector3(b.center.x + r.x * b.extents.x, b.center.y + r.y * b.extents.y, enemy.transform.position.z);
        }

        // Точка на кольце вокруг тела врага: руны окружают цель, а не липнут в одну точку.
        public static Vector3 RingPoint(GameObject enemy, float angleDeg)
        {
            var b = Body(enemy);
            float a = angleDeg * Mathf.Deg2Rad;
            float rx = Mathf.Clamp(b.extents.x * 0.9f, 0.6f, 3.5f), ry = Mathf.Clamp(b.extents.y * 0.9f, 0.6f, 3.5f);
            return new Vector3(b.center.x + Mathf.Cos(a) * rx, b.center.y + Mathf.Sin(a) * ry, enemy.transform.position.z);
        }

        public static bool InRuneRage(FsmStateAction a, string state)
        {
            var fsm = a.Fsm;
            return Plugin.RuneRageHoming.Value && fsm != null && fsm.Name == "Silk Specials" && fsm.ActiveStateName == state;
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SpawnObjectFromGlobalPool), "OnEnter")]
    static class Patch_RuneBlastEnemy
    {
        static bool Prefix(HutongGames.PlayMaker.Actions.SpawnObjectFromGlobalPool __instance)
        {
            if (!RuneHoming.InRuneRage(__instance, "Blast Enemy")) return true;
            try
            {
                var prefab = __instance.gameObject == null ? null : __instance.gameObject.Value;
                var enemy = __instance.spawnPoint == null ? null : __instance.spawnPoint.Value;
                if (prefab == null || enemy == null) return true;
                prefab.Spawn(RuneHoming.HitboxPoint(enemy, 0.3f));
                __instance.Finish();
                return false;
            }
            catch (Exception e) { Plugin.Log.LogWarning("rune homing (enemy) failed: " + e.Message); return true; }
        }
    }

    // ================= БЕСПОЛЕЗНОЕ ЛЕЧЕНИЕ =================
    // При полном здоровье "Can Bind?" получает false от CanBind, и кнопка просто не срабатывает.
    [HarmonyPatch(typeof(HeroController), "CanBind")]
    static class Patch_BlockUselessBind
    {
        static void Postfix(HeroController __instance, ref bool __result)
        {
            if (!__result || !Plugin.BlockUselessBind.Value) return;
            try { if (IsUseless(__instance)) __result = false; } catch { }
        }

        static bool IsUseless(HeroController hc)
        {
            var pd = PlayerData.instance;
            if (pd == null || hc == null) return false;
            if (pd.health < pd.CurrentMaxHealth) return false;
            if (pd.IsAnyCursed || hc.cState.isMaggoted) return false;
            if (Plugin.BellAllowsBind.Value)
            {
                var bell = ToolItemManager.GetToolByName("Bell Bind");
                if (bell != null && bell.IsEquipped) return false;
            }
            string id = pd.CurrentCrestID ?? "";
            if (id == "Warrior" || id == "Witch") return false;
            if (id == "Toolmaster") return !ToolItemManager.TryReplenishTools(false, ToolItemManager.ReplenishMethod.QuickCraft);
            var v2 = GlobalSettings.Gameplay.SeafarerV2Crest;
            if (v2 != null && v2.IsEquipped) return hc.SeafarerV2State.PipsLeft >= 3;
            return true;
        }
    }

    // ================= МОРЕПЛАВАТЕЛЬНИЦА (Seafarer, DLC) =================
    static class Seafarer
    {
        public static bool IsOn()
        {
            try
            {
                var a = GlobalSettings.Gameplay.SeafarerV1Crest; var b = GlobalSettings.Gameplay.SeafarerV2Crest;
                return (a != null && a.IsEquipped) || (b != null && b.IsEquipped);
            }
            catch { return false; }
        }

        public static int MinHealCost()
        {
            if (Plugin.SeafarerHeal.Value && IsOn()) return Mathf.Max(1, Plugin.SeafarerMaskCost.Value);
            return Plugin.EffectiveHealCost();
        }

        // ---- план лечения: считается в "Can Bind?" (там же игра кладёт цену) ----
        static int planLoops, healsDone;
        static bool planFull, planActive, planFullHp;

        // Возвращает цену лечения для Мореплавательницы или 0, если план не применяется.
        public static int PlanHeal(int fullCost)
        {
            planActive = false;
            if (!Plugin.SeafarerHeal.Value || !IsOn()) return 0;
            var pd = PlayerData.instance;
            if (pd == null) return 0;
            int mask = Mathf.Max(1, Plugin.SeafarerMaskCost.Value);
            int missing = Mathf.Max(0, pd.CurrentMaxHealth - pd.health);
            // при полном здоровье: улучшенный знак лечит столько "виртуальных масок", сколько не хватает зарядов
            // (каждая часть лечения восстанавливает заряд), и шёлк берётся как за столько же масок; без зарядов - по шёлку
            int want = missing >= 3 || missing == 0 ? 3 : missing;
            planFullHp = missing == 0;
            if (planFullHp)
            {
                try
                {
                    var v2 = GlobalSettings.Gameplay.SeafarerV2Crest;
                    var hc0 = HeroController.instance;
                    if (v2 != null && v2.IsEquipped && hc0 != null) want = Mathf.Clamp(3 - hc0.SeafarerV2State.PipsLeft, 1, 3);  // при полных зарядах сюда не дойдёт (BlockUselessBind)
                }
                catch { }
            }
            int silk = pd.silk;
            int n = want;
            while (n > 1 && silk < CostFor(n, fullCost, mask)) n--;
            planLoops = n;
            planFull = n == 3 && missing >= 3;
            planActive = true;
            healsDone = 0;
            return CostFor(n, fullCost, mask);
        }

        static int CostFor(int n, int fullCost, int mask) { return n >= 3 ? fullCost : n * mask; }

        static PlayMakerFSM bindFsm;
        static bool InBindState(string state)
        {
            var hc = HeroController.instance;
            if (hc == null) return false;
            if (bindFsm == null || bindFsm.gameObject != hc.gameObject) bindFsm = PlayMakerFSM.FindFsmOnGameObject(hc.gameObject, "Bind");
            return bindFsm != null && bindFsm.Fsm != null && bindFsm.Fsm.ActiveStateName == state;
        }

        // "Seafarer Bind": SetIntValue кладёт число частей (3, с Multibind 4), SetFloatValue - время части (0.5).
        public static void OnSetInt(HutongGames.PlayMaker.Actions.SetIntValue a)
        {
            if (!planActive || a.intValue == null || a.intVariable == null) return;
            if (a.intValue.Value >= 3) { a.intVariable.Value = planLoops; healsDone = 0; }
        }

        public static void OnSetFloat(HutongGames.PlayMaker.Actions.SetFloatValue a)
        {
            if (!planActive || a.floatVariable == null) return;
            float sp = Plugin.SeafarerHealSpeed.Value;
            if (sp > 0.01f) a.floatVariable.Value = a.floatVariable.Value / sp;
        }

        public static void OnAddHealth(HeroController hc)
        {
            if (!planActive || !InBindState("Heal")) return;
            healsDone++;
            if (healsDone < planLoops) return;
            if (planFullHp && Plugin.SeafarerFullHpHealInvuln.Value > 0f)
            {
                MultiHit.GrantInvuln(hc, Plugin.SeafarerFullHpHealInvuln.Value);    // компенсация за шёлк, потраченный на заряды
                Plugin.Log.LogInfo("seafarer heal at full health: " + planLoops + " part(s) for charges, invulnerability " + Plugin.SeafarerFullHpHealInvuln.Value + " s");
            }
            if (planFull)
            {
                // вылечили 3 маски за раз: не хватает ещё одной - лечим и её, здоровье уже полное - 2 шёлка и неуязвимость
                var pd = PlayerData.instance;
                if (pd != null && pd.health < pd.CurrentMaxHealth)
                {
                    // через HeroController: PlayerData.AddHealth не шлёт HeroHealed, и маска не появлялась на экране
                    planActive = false;                                              // чтобы наш же патч не посчитал это лечение
                    try { hc.AddHealth(1); } catch { }
                    Plugin.Log.LogInfo("seafarer full heal: +1 extra mask (" + pd.health + "/" + pd.CurrentMaxHealth + ")");
                }
                else
                {
                    hc.AddSilk(Mathf.Max(0, Plugin.SeafarerFullHealSilk.Value), true);
                    MultiHit.GrantInvuln(hc, Plugin.SeafarerFullHealInvuln.Value);
                    Plugin.Log.LogInfo("seafarer full heal at full health: +" + Plugin.SeafarerFullHealSilk.Value + " silk, invulnerability " + Plugin.SeafarerFullHealInvuln.Value + " s");
                }
            }
            planActive = false;
        }

        // ---- неуязвимость в зацепе ----
        static readonly object HookInvulnSource = new object();
        static HeroController hookHero;
        static float hookUntil, hookStartAt;
        static bool wasHooked;
        static readonly HashSet<string> HookStates = new HashSet<string>
        {
            "Hook Start", "Hook To Enemy H", "Hook To Enemy V", "Bump Off Ground", "Bump To Enemy  Y?", "Bump Up", "Bump Up To Corner?",
            "Snap To Box?", "Hooked", "Tear Antic", "Tear Type?", "Tear Regular", "Tear Heavy", "Tear", "Tear End",
            "Tear Shift Vertical", "Tear Shift Horizontal", "Shift L", "Shift R", "Scramble Antic", "Scramble",
        };

        // ---- гарпун цепляет за врага ----
        // Harpoon Dash: ... "Do Enemy Damage" (2-й удар) -> "Enemy Bounce" -> "Bounce Up" (отскок) -> ... -> "Harpoon Dash End" -> Idle.
        // Отскок гасим, ждём, пока FSM гарпуна вернёт управление и уйдёт в Idle, и переводим FSM знака в штатный зацеп
        // ("Snap To Box?" -> "Hooked"), заполнив те же переменные, что заполняют "SF Hook" и "Hook Start".
        static readonly AccessTools.FieldRef<HeroController, bool> StartWithHarpoonBounce = AccessTools.FieldRefAccess<HeroController, bool>("startWithHarpoonBounce");
        static GameObject hookPending;
        static float holdUntil, traceUntil;
        static string traceLast;

        // Штатный зацеп держится всего 0.35 с ("Hooked Timer" > 0.35 -> DROP), успеть нужно ударить (Tear).
        // Для зацепа гарпуном держим таймер ниже порога HarpoonHoldSeconds, но выше 0.2 - удар/прыжок/спрыгивание доступны.
        static void TickHold(HeroController hc)
        {
            var ca = hc.crestAttacksFSM;
            string st = ca == null || ca.Fsm == null ? null : ca.Fsm.ActiveStateName;
            if (Time.time < traceUntil && st != traceLast)
            {
                Plugin.Log.LogInfo("harpoon hook: crest FSM '" + traceLast + "' -> '" + st + "'");
                traceLast = st;
            }
            if (st != "Hooked" || Time.time > holdUntil) return;
            var tm = ca.FsmVariables.GetFsmFloat("Hooked Timer");
            if (tm != null && tm.Value > 0.28f) tm.Value = 0.28f;
        }
        static float hookPendingUntil, injectedAt = -1f;
        static string prevHarpoonState;

        // Фазы после 2-го удара гарпуна (как на схеме Неко): удар -> короткий откат от врага -> короткий рывок к врагу -> зацеп.
        // Анимацию гарпуна не доигрываем: FSM гарпуна сразу уводим в его штатный конец ("Unset Nail Charge" -> снятие блокировок -> Idle).
        static int hookPhase;           // 0 - нет, 1 - откат, 2 - рывок к врагу
        static float phaseUntil, approachUntil;

        static void TickHarpoon(HeroController hc)
        {
            var hf = hc.harpoonDashFSM;
            string hs = hf == null || hf.Fsm == null ? null : hf.Fsm.ActiveStateName;
            if (hs != prevHarpoonState)
            {
                prevHarpoonState = hs;
                // 1-й удар (игла во враге) -> рывок к врагу: уже здесь играем анимацию зацепа и включаем неуязвимость
                if (hs == "Dash To Enemy" && Plugin.SeafarerHarpoonHook.Value && IsOn())
                {
                    var cv = hf.FsmVariables.GetFsmGameObject("Casted Object");
                    var cgo = cv == null ? null : cv.Value;
                    var chm = cgo == null ? null : cgo.GetComponentInParent<HealthManager>();
                    if (chm != null && chm.hp > 0 && cgo.GetComponentInParent<HarpoonHook>() == null)
                    {
                        approachUntil = Time.time + 0.7f;
                        var ca0 = hc.crestAttacksFSM;
                        if (ca0 != null && ca0.Fsm != null && ca0.Fsm.ActiveStateName == "Idle")
                        {
                            SetStr(ca0.FsmVariables, "Hook Anim", "Slash Hook");
                            PlayHookAnim(hc, ca0);
                        }
                    }
                }
                else if (approachUntil > 0f && hs != "Tag Enemy Steal" && hs != "Hit Enemy?" && hs != "Do Enemy Damage" && hs != "Enemy Bounce")
                    approachUntil = 0f;                                                // рывок не попал - обычный гарпун
                if (hs == "Enemy Bounce" && Plugin.SeafarerHarpoonHook.Value && IsOn())
                {
                    var e = hf.FsmVariables.GetFsmGameObject("Enemy");
                    var go = e == null ? null : e.Value;
                    var hm = go == null ? null : go.GetComponentInParent<HealthManager>();
                    if (go != null && go.GetComponentInParent<HarpoonHook>() == null && hm != null && hm.hp > 0)
                    {
                        hookPending = hm.gameObject;
                        hookPendingUntil = Time.time + 1f;
                        hf.Fsm.SetState("Unset Nail Charge");                        // обрываем анимацию гарпуна
                        try { hc.StartHarpoonDashCooldown(); } catch { }
                        hc.RelinquishControl();
                        approachUntil = 0f;
                        float rec = Plugin.SeafarerHookRecoilSeconds.Value;
                        hookPhase = rec > 0f ? 1 : 2;
                        phaseUntil = Time.time + (rec > 0f ? rec : 0.25f);
                    }
                }
            }
            if (hookPending == null) return;
            if (Time.time > hookPendingUntil || hc.cState.dead || !hookPending.activeInHierarchy)
            {
                hookPending = null; hookPhase = 0; Rescue(hc); return;
            }
            StartWithHarpoonBounce(hc) = false;
            hc.AffectedByGravity(false);
            var rb = hc.GetComponent<Rigidbody2D>();
            Vector2 to = (Vector2)(HookPoint(hookPending) - hc.transform.position);
            float dist = to.magnitude;
            Vector2 dir = dist > 0.001f ? to / dist : Vector2.right;
            if (hookPhase == 1)
            {
                if (rb != null) rb.linearVelocity = -dir * 12f;                    // откат от врага
                if (Time.time >= phaseUntil) { hookPhase = 2; phaseUntil = Time.time + 0.25f; }
                return;
            }
            // рывок к врагу, пока не окажемся рядом
            if (dist > 1.3f && Time.time < phaseUntil)
            {
                if (rb != null) rb.linearVelocity = dir * Plugin.SeafarerHookDashSpeed.Value;
                return;
            }
            if (rb != null) rb.linearVelocity = Vector2.zero;
            var target = hookPending; hookPending = null; hookPhase = 0;
            hc.AffectedByGravity(true);
            InjectHook(hc, target);
        }

        static Vector3 HookPoint(GameObject enemy)
        {
            var c = enemy.GetComponent<Collider2D>();
            return c != null && c.enabled ? c.bounds.center : enemy.transform.position;
        }

        static void InjectHook(HeroController hc, GameObject target)
        {
            var ca = hc.crestAttacksFSM;
            var hm = target == null ? null : target.GetComponent<HealthManager>();
            if (ca == null || ca.Fsm == null || hm == null || hm.hp <= 0 || !target.activeInHierarchy) { Rescue(hc); return; }
            if (ca.Fsm.ActiveStateName != "Idle") { Plugin.Log.LogInfo("harpoon hook: crest FSM busy ('" + ca.Fsm.ActiveStateName + "')"); Rescue(hc); return; }
            try
            {
                var v = ca.FsmVariables;
                GameObject hookGo = hm.GetHookTarget() ?? target;                    // как у удара знака: HealthManager.GetHookTarget()
                SetGo(v, "Hooked Target", hookGo); SetGo(v, "Attack Target", target);
                SetStr(v, "Hook Anim", "Slash Hook"); SetStr(v, "Tear Antic Anim", "Slash Tear Antic"); SetStr(v, "Tear Anim", "Slash Tear");
                var slash = hc.transform.Find("Attacks/Seafarer/Slash"); var tear = hc.transform.Find("Attacks/Seafarer/Slash Tear");
                if (slash != null) SetGo(v, "Slash Crt", slash.gameObject);
                if (tear != null) SetGo(v, "Slash Tear Crt", tear.gameObject);
                SetBool(v, "Is Alt", true); SetBool(v, "In Crest Attack", true); SetBool(v, "Disabled Animation", true);
                SetBool(v, "Can Attack", false); SetBool(v, "Can Drop", false); SetBool(v, "Queueing Attack", false); SetBool(v, "Queueing Down", false);
                var hp = v.GetFsmInt("Hooked Target HP"); if (hp != null) hp.Value = 999;
                var tm = v.GetFsmFloat("Hooked Timer"); if (tm != null) tm.Value = 0f;

                hc.RelinquishControl();
                hc.StopAnimationControl();
                hc.ResetAirMoves();
                PlayHookAnim(hc, ca);
                ca.Fsm.SetState("Snap To Box?");
                injectedAt = Time.time;
                holdUntil = Time.time + Mathf.Max(0f, Plugin.SeafarerHarpoonHold.Value);
                traceUntil = Time.time + 4f; traceLast = null;
                Plugin.Log.LogInfo("harpoon hook: hooked to '" + target.name + "', crest FSM now '" + ca.Fsm.ActiveStateName + "'");
            }
            catch (Exception e) { Plugin.Log.LogWarning("harpoon hook failed: " + e.Message); Rescue(hc); }
        }

        // Анимация зацепа - тем же действием, что и в игре: Tk2dPlayAnimation из состояния "Hook Start" (clipName = {Hook Anim}).
        static void PlayHookAnim(HeroController hc, PlayMakerFSM ca)
        {
            bool done = false;
            try
            {
                foreach (var st in ca.Fsm.States)
                {
                    if (st.Name != "Hook Start") continue;
                    foreach (var a in st.Actions)
                        if (a != null && a.GetType().Name == "Tk2dPlayAnimation") { a.OnEnter(); done = true; break; }
                    break;
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("harpoon hook: anim action failed: " + e.Message); }
            string clipName = "?";
            try
            {
                var anim = hc.GetComponent("tk2dSpriteAnimator");
                if (anim != null)
                {
                    var t = anim.GetType();
                    if (!done)
                    {
                        var clip = t.GetMethod("GetClipByName", new[] { typeof(string) })?.Invoke(anim, new object[] { "Slash Hook" });
                        if (clip != null) { t.GetMethod("Play", new[] { clip.GetType() })?.Invoke(anim, new[] { clip }); done = true; }
                    }
                    var cur = t.GetProperty("CurrentClip")?.GetValue(anim, null);
                    var nf = cur == null ? null : cur.GetType().GetField("name");
                    clipName = nf == null ? "none" : (string)nf.GetValue(cur);
                }
            }
            catch { }
            Plugin.Log.LogInfo("harpoon hook: anim played=" + done + ", current clip '" + clipName + "'");
        }

        // Страховка: если зацеп не случился (FSM знака не в состояниях зацепа), возвращаем управление.
        static void CheckHookRescue(HeroController hc)
        {
            if (injectedAt < 0f || Time.time - injectedAt < 0.3f) return;
            var ca = hc.crestAttacksFSM;
            string st = ca == null || ca.Fsm == null ? null : ca.Fsm.ActiveStateName;
            if (st != null && (HookStates.Contains(st) || st.StartsWith("Tear") || st.StartsWith("Drop") || st.StartsWith("Jump") || st.StartsWith("Hook To") || st.StartsWith("SF ") || st.StartsWith("Cancel To") || st == "Lose Enemy" || st == "To Air"))
                { if (Time.time - injectedAt < 8f + Plugin.SeafarerHarpoonHold.Value) return; }
            injectedAt = -1f;
            if (st == "Idle" && hc.controlReqlinquished && !hc.cState.dead)
            {
                Plugin.Log.LogWarning("harpoon hook: control was not returned - rescuing");
                Rescue(hc);
            }
        }

        static void Rescue(HeroController hc)
        {
            try { hc.RegainControl(); hc.StartAnimationControl(); hc.AffectedByGravity(true); } catch { }
        }

        static void SetGo(FsmVariables v, string n, GameObject go) { var x = v.GetFsmGameObject(n); if (x != null) x.Value = go; else Plugin.Log.LogWarning("harpoon hook: no var '" + n + "'"); }
        static void SetStr(FsmVariables v, string n, string val) { var x = v.GetFsmString(n); if (x != null) x.Value = val; }
        static void SetBool(FsmVariables v, string n, bool val) { var x = v.GetFsmBool(n); if (x != null) x.Value = val; }

        public static void Tick()
        {
            var hc = HeroController.instance;
            if (hc != null)
            {
                try { TickHarpoon(hc); TickHold(hc); CheckHookRescue(hc); }
                catch (Exception e) { Plugin.Log.LogWarning("harpoon hook tick failed: " + e.Message); hookPending = null; }
            }
            bool hooked = false;
            if (hc != null && Plugin.SeafarerHookInvuln.Value && IsOn())
            {
                var ca = hc.crestAttacksFSM;
                string st = ca == null || ca.Fsm == null ? null : ca.Fsm.ActiveStateName;
                hooked = st != null && HookStates.Contains(st);
            }
            if (hooked && !wasHooked) hookStartAt = Time.time;
            if (hc == null) return;
            wasHooked = hooked;
            bool approaching = (approachUntil > 0f && Time.time < approachUntil) || hookPending != null;
            if (approaching || (hooked && Time.time - hookStartAt < Plugin.SeafarerHookInvulnSeconds.Value))
            {
                if (hookHero == null) { hc.AddInvulnerabilitySource(HookInvulnSource); hookHero = hc; }
                hookUntil = Time.time + 0.15f;                                       // небольшой хвост
            }
            else if (hookHero != null && Time.time > hookUntil)
            {
                try { hookHero.RemoveInvulnerabilitySource(HookInvulnSource); } catch { }
                hookHero = null;
            }
        }
    }

    // Игра запрещает зацеп ударом за часть врагов (компонент SeafarerHookCondition с IsAllowed = false - летуны и др.),
    // а гарпуном мод цепляет за всех. Чтобы было одинаково - разрешаем и ударам.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.CheckSeafarerHookCondition), "OnEnter")]
    static class Patch_SeafarerHookAnyEnemy
    {
        static readonly HashSet<string> logged = new HashSet<string>();
        static bool Prefix(HutongGames.PlayMaker.Actions.CheckSeafarerHookCondition __instance)
        {
            var f = __instance.Fsm;
            if (!Plugin.SeafarerHookAnyEnemy.Value || f == null || f.Name != "Crest Attacks") return true;
            GameObject go = null;
            try { go = __instance.HookTarget.GetSafe(__instance); } catch { }
            var cond = go == null ? null : go.GetComponent<SeafarerHookCondition>();
            if (cond == null || cond.IsAllowed) return true;                        // игра и так разрешает
            var hm = go.GetComponentInParent<HealthManager>();
            if (hm == null || hm.hp <= 0) return true;
            if (logged.Add(go.name)) Plugin.Log.LogInfo("seafarer hook: allowing hook on '" + go.name + "' (game forbids it)");
            if (__instance.StoreHookAllowed != null) __instance.StoreHookAllowed.Value = true;
            if (__instance.HookAllowed != null) f.Event(__instance.HookAllowed);
            __instance.Finish();
            return false;
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SetIntValue), "OnEnter")]
    static class Patch_SeafarerHealLoops
    {
        static void Postfix(HutongGames.PlayMaker.Actions.SetIntValue __instance)
        {
            var f = __instance.Fsm;
            if (f == null || f.Name != "Bind" || f.ActiveStateName != "Seafarer Bind") return;
            Seafarer.OnSetInt(__instance);
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SetFloatValue), "OnEnter")]
    static class Patch_SeafarerHealTime
    {
        static void Postfix(HutongGames.PlayMaker.Actions.SetFloatValue __instance)
        {
            var f = __instance.Fsm;
            if (f == null || f.Name != "Bind" || f.ActiveStateName != "Seafarer Bind") return;
            Seafarer.OnSetFloat(__instance);
        }
    }

    [HarmonyPatch(typeof(HeroController), "AddHealth")]
    static class Patch_SeafarerHealExtra
    {
        static void Postfix(HeroController __instance) { try { Seafarer.OnAddHealth(__instance); } catch (Exception e) { Plugin.Log.LogWarning("seafarer heal failed: " + e.Message); } }
    }

    // Удар вниз Мореплавательницы ("SF Downstab"): рывок со скоростью -26 на время анимации - делаем быстрее, значит длиннее.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SetVelocity2d), "OnEnter")]
    static class Patch_SeafarerDownstab
    {
        static readonly Dictionary<HutongGames.PlayMaker.Actions.SetVelocity2d, float> orig = new Dictionary<HutongGames.PlayMaker.Actions.SetVelocity2d, float>();
        static void Prefix(HutongGames.PlayMaker.Actions.SetVelocity2d __instance)
        {
            var f = __instance.Fsm;
            if (f == null || f.Name != "Crest Attacks" || f.ActiveStateName != "SF Downstab" || __instance.y == null || __instance.y.UseVariable) return;
            float o;
            if (!orig.TryGetValue(__instance, out o)) orig[__instance] = o = __instance.y.Value;
            __instance.y.Value = o * Mathf.Max(0.1f, Plugin.SeafarerDownstabMult.Value);
        }
    }

    // Соль: на Мореплавательнице засаливание медленнее. Заранее вычитаем часть прироста этого кадра.
    [HarmonyPatch(typeof(HeroController), "TickSaltEffect")]
    static class Patch_SeafarerSalt
    {
        static readonly AccessTools.FieldRef<HeroController, float> Salt = AccessTools.FieldRefAccess<HeroController, float>("saltAmount");
        static void Prefix(HeroController __instance, bool shouldTickInto)
        {
            float m = Plugin.SeafarerSaltMult.Value;
            if (m >= 0.999f || !shouldTickInto || !Seafarer.IsOn()) return;
            try
            {
                float sp1, sp2;
                float speed = DeepSaltRegion.IsInsideAny(__instance.cState.swimming, out sp1) ? sp1 : (SaltWater.IsInside(out sp2) ? sp2 : 0f);
                if (speed <= Mathf.Epsilon) return;
                Salt(__instance) = Mathf.Max(0f, Salt(__instance) - speed / 100f * Time.deltaTime * (1f - Mathf.Max(0f, m)));
            }
            catch { }
        }
    }

    // ================= ЗАРЯДЫ И КОНЦЕНТРАЦИЯ ПРИ УРОНЕ =================
    static class CrestDamage
    {
        public static readonly AccessTools.FieldRef<HeroController, HeroController.HunterUpgCrestStateInfo> Hunter =
            AccessTools.FieldRefAccess<HeroController, HeroController.HunterUpgCrestStateInfo>("hunterUpgState");
        public static int lastHazardFrame = -1;
        public static GlobalEnums.HazardType lastHazard;
        public static int hunterHits;
    }

    [HarmonyPatch(typeof(HeroController), "TakeDamage")]
    static class Patch_RememberHazard
    {
        static void Prefix(GlobalEnums.HazardType hazardType) { CrestDamage.lastHazard = hazardType; CrestDamage.lastHazardFrame = Time.frameCount; }
    }

    [HarmonyPatch(typeof(HeroController), "OnHeroTookDamage")]
    static class Patch_CrestStateOnDamage
    {
        struct Saved { public HeroController.HunterUpgCrestStateInfo hunter; public HeroController.SeafarerV2CrestStateInfo sea; }

        static void Prefix(HeroController __instance, out Saved __state)
        {
            __state = new Saved { hunter = CrestDamage.Hunter(__instance), sea = __instance.SeafarerV2State };
        }

        static void Postfix(HeroController __instance, Saved __state)
        {
            try
            {
                bool hazard = CrestDamage.lastHazardFrame == Time.frameCount && (int)CrestDamage.lastHazard >= (int)GlobalEnums.HazardType.SPIKES;
                // Мореплавательница: по одному заряду за удар, ловушки не снимают
                int pips = __state.sea.PipsLeft;
                if (pips > 0 && (Plugin.SeafarerPipsOnePerHit.Value || Plugin.SeafarerHazardKeepsPips.Value))
                {
                    int left = hazard && Plugin.SeafarerHazardKeepsPips.Value ? pips : (Plugin.SeafarerPipsOnePerHit.Value ? pips - 1 : 0);
                    var st = __instance.SeafarerV2State; st.PipsLeft = Mathf.Max(0, left); __instance.SeafarerV2State = st;
                }
                // Охотница: концентрацию сбивает только N-й удар
                int need = Plugin.HunterHitsToBreak.Value;
                if (__state.hunter.CurrentMeterHits <= 0) CrestDamage.hunterHits = 0;
                else if (need > 1)
                {
                    CrestDamage.hunterHits++;
                    if (CrestDamage.hunterHits < need) CrestDamage.Hunter(__instance) = __state.hunter;
                    else CrestDamage.hunterHits = 0;
                }
            }
            catch (Exception e) { Plugin.Log.LogWarning("crest damage state failed: " + e.Message); }
        }
    }

    // Скамейка: полное лечение (MaxHealth) сбрасывает состояния знаков - сохраняем концентрацию и заряды.
    [HarmonyPatch(typeof(HeroController), "MaxHealth")]
    static class Patch_KeepCrestOnBench
    {
        internal static bool active;
        static void Prefix() { var pd = PlayerData.instance; active = Plugin.KeepCrestStateOnBench.Value && pd != null && pd.health > 0; }
        static void Finalizer() { active = false; }
    }

    [HarmonyPatch(typeof(HeroController), "ResetAllCrestStateMinimal")]
    static class Patch_KeepCrestOnBenchReset
    {
        struct Saved { public bool on; public HeroController.HunterUpgCrestStateInfo hunter; public HeroController.SeafarerV2CrestStateInfo sea; }
        static void Prefix(HeroController __instance, out Saved __state)
        {
            __state = new Saved { on = Patch_KeepCrestOnBench.active };
            if (__state.on) { __state.hunter = CrestDamage.Hunter(__instance); __state.sea = __instance.SeafarerV2State; }
        }
        static void Postfix(HeroController __instance, Saved __state)
        {
            if (!__state.on) return;
            CrestDamage.Hunter(__instance) = __state.hunter;
            __instance.SeafarerV2State = __state.sea;
        }
    }

    // Лескомёт: заброс без траты шёлка.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.TakeSilk), "OnEnter")]
    static class Patch_LinecasterFree
    {
        static bool Prefix(HutongGames.PlayMaker.Actions.TakeSilk __instance)
        {
            var f = __instance.Fsm;
            if (!Plugin.LinecasterFree.Value || f == null || f.Name != "Tool Attacks" || f.ActiveStateName != "Caster Charge Ground") return true;
            __instance.Finish();
            return false;
        }
    }

    // ================= БОССЫ КРЕПЧЕ =================
    // Не трогаем хп (пороги фаз в FSM часто привязаны к хп), а уменьшаем входящий урон с дробным остатком.
    [HarmonyPatch(typeof(HealthManager), "ApplyDamageScaling")]
    static class Patch_BossToughness
    {
        static readonly AccessTools.FieldRef<HealthManager, int> InitHp = AccessTools.FieldRefAccess<HealthManager, int>("initHp");
        static readonly Dictionary<int, float> carry = new Dictionary<int, float>();
        static readonly Dictionary<int, bool> isBoss = new Dictionary<int, bool>();

        static bool IsBoss(HealthManager hm)
        {
            int id = hm.GetInstanceID();
            bool r;
            if (isBoss.TryGetValue(id, out r)) return r;
            int init = 0;
            try { init = InitHp(hm); } catch { }
            r = Mathf.Max(init, hm.hp) >= Plugin.BossMinHp.Value && !Peaceful.Is(hm.gameObject);
            string ex = Plugin.BossExclude.Value;
            if (r && !string.IsNullOrWhiteSpace(ex))
                foreach (var part in ex.Split(','))
                {
                    var k = part.Trim();
                    if (k.Length > 0 && hm.name.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) { r = false; break; }
                }
            isBoss[id] = r;
            if (r) Plugin.Log.LogInfo("boss toughness: '" + hm.name + "' (hp " + Mathf.Max(init, hm.hp) + ")");
            return r;
        }

        static void Postfix(HealthManager __instance, ref HitInstance __result)
        {
            if (!Plugin.BossToughness.Value || __result.DamageDealt <= 0) return;
            try
            {
                if (!IsBoss(__instance)) return;
                int init = Mathf.Max(1, InitHp(__instance));
                float frac = (float)__instance.hp / init;
                float m = frac < Plugin.BossLateFraction.Value ? Plugin.BossLateDamageMult.Value : Plugin.BossDamageMult.Value;
                if (m <= 0f || Mathf.Approximately(m, 1f)) return;
                int id = __instance.GetInstanceID();
                float c; carry.TryGetValue(id, out c);
                float raw = __result.DamageDealt * m + c;
                int dmg = Mathf.FloorToInt(raw);
                carry[id] = raw - dmg;
                __result.DamageDealt = Mathf.Max(1, dmg);                          // удар всегда засчитывается
                if (dmg < 1) carry[id] = raw - 1f;                                   // минимальный урон берём в долг
            }
            catch (Exception e) { Plugin.Log.LogWarning("boss toughness failed: " + e.Message); }
        }
    }

    // ---------- курьерские доставки ----------
    // Время на доставку: totalTimer груза делится на число "кусков" (MaxCount); таймер героя берёт GetChunkDuration.
    [HarmonyPatch(typeof(DeliveryQuestItem), "GetChunkDuration")]
    static class Patch_DeliveryTime
    {
        static readonly FieldInfo FName = AccessTools.Field(typeof(DeliveryQuestItem), "displayName");
        static readonly HashSet<string> logged = new HashSet<string>();

        static void Postfix(DeliveryQuestItem __instance, ref float __result)
        {
            float m = Plugin.DeliveryTimeMult.Value;
            if (__result <= 0f || m <= 0f || Mathf.Approximately(m, 1f)) return;
            string asset = __instance.name ?? "", shown = "";
            try
            {
                var v = FName == null ? null : FName.GetValue(__instance);
                if (v != null)
                {
                    MethodInfo conv = null;
                    foreach (var mi in v.GetType().GetMethods(BindingFlags.Public | BindingFlags.Static))
                        if (mi.Name == "op_Implicit" && mi.ReturnType == typeof(string)) { conv = mi; break; }
                    shown = (conv != null ? conv.Invoke(null, new[] { v }) as string : v.ToString()) ?? "";
                }
            }
            catch { }
            bool match = Matches(asset, shown);
            if (logged.Add(asset)) Plugin.Log.LogInfo("delivery '" + asset + "' ('" + shown + "'): chunk " + __result.ToString("0.0") + " s" + (match ? " -> x" + m : " (not in DeliveryTimeItems)"));
            if (match) __result *= m;
        }

        static bool Matches(string asset, string shown)
        {
            string src = Plugin.DeliveryTimeItems.Value;
            if (string.IsNullOrWhiteSpace(src)) return true;
            foreach (var part in src.Split(','))
            {
                var k = part.Trim();
                if (k.Length == 0) continue;
                if (asset.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0 || shown.IndexOf(k, StringComparison.OrdinalIgnoreCase) >= 0) return true;
            }
            return false;
        }
    }

    // ---------- сфокусированный удар ----------
    [HarmonyPatch]
    static class Patch_NailChargeTime
    {
        static IEnumerable<MethodBase> TargetMethods()
        {
            yield return AccessTools.PropertyGetter(typeof(HeroController), "CurrentNailChargeTime");
            yield return AccessTools.PropertyGetter(typeof(HeroController), "CurrentNailChargeBeginTime");
        }
        static void Postfix(ref float __result)
        {
            float m = Plugin.NailChargeTimeMult.Value;
            if (m > 0f && m != 1f) __result *= m;
        }
    }

    // Заряд копится и во время обычного удара: проверку "!cState.attacking" в CanNailCharge на время вызова отключаем.
    [HarmonyPatch(typeof(HeroController), "CanNailCharge")]
    static class Patch_NailChargeDuringAttack
    {
        static void Prefix(HeroController __instance, out bool __state)
        {
            __state = false;
            if (!Plugin.NailChargeDuringAttack.Value || __instance.cState == null || !__instance.cState.attacking) return;
            __state = true;
            __instance.cState.attacking = false;
        }
        static void Finalizer(HeroController __instance, bool __state)
        {
            if (__state && __instance.cState != null) __instance.cState.attacking = true;
        }
    }

    // Отпустили кнопку с полным зарядом посреди обычного удара: прерываем удар, чтобы сфокусированный не пропал.
    [HarmonyPatch(typeof(HeroController), "CanNailArt")]
    static class Patch_NailArtDuringAttack
    {
        static readonly AccessTools.FieldRef<HeroController, float> Timer = AccessTools.FieldRefAccess<HeroController, float>("nailChargeTimer");
        static readonly MethodInfo ChargeTime = AccessTools.PropertyGetter(typeof(HeroController), "CurrentNailChargeTime");
        static void Prefix(HeroController __instance)
        {
            if (!Plugin.NailChargeDuringAttack.Value || __instance.cState == null || !__instance.cState.attacking) return;
            try
            {
                if (Timer(__instance) >= (float)ChargeTime.Invoke(__instance, null)) __instance.CancelAttack(false);
            }
            catch { }
        }
    }

    // Урон: каждое попадание объекта "Attacks/Charge Slash ..." героини - не меньше N уронов иглы.
    [HarmonyPatch(typeof(DamageEnemies), "DoDamage", new[] { typeof(GameObject), typeof(bool) })]
    static class Patch_ChargeSlashDamage
    {
        static readonly Dictionary<int, bool> cache = new Dictionary<int, bool>();
        static readonly HashSet<string> logged = new HashSet<string>();

        static bool IsChargeSlash(DamageEnemies de)
        {
            int id = de.GetInstanceID();
            bool r;
            if (cache.TryGetValue(id, out r)) return r;
            r = false;
            if (de.GetComponentInParent<HeroController>() != null)
                for (var t = de.transform; t != null && t.GetComponent<HeroController>() == null; t = t.parent)
                    if (t.name.StartsWith("Charge Slash", StringComparison.Ordinal)) { r = true; break; }
            cache[id] = r;
            return r;
        }

        static void Prefix(DamageEnemies __instance, out float __state)
        {
            __state = -1f;
            float min = Plugin.ChargeSlashMinNailMult.Value;
            if (min <= 0f || !__instance.useNailDamage || !IsChargeSlash(__instance)) return;
            if (Plugin.LogBreakFree.Value && logged.Add(__instance.name))
                Plugin.Log.LogInfo("charge slash damager '" + __instance.name + "': vanilla nail multiplier " + __instance.nailDamageMultiplier);
            if (__instance.nailDamageMultiplier >= min) return;
            __state = __instance.nailDamageMultiplier;
            __instance.nailDamageMultiplier = min;
        }
        static void Finalizer(DamageEnemies __instance, float __state)
        {
            if (__state >= 0f) __instance.nailDamageMultiplier = __state;
        }
    }

    // ---------- плащ на прыжок + вниз ----------
    // В воздухе прыжок сначала тратится на двойной прыжок, а плащ раскрывается только после него.
    // С зажатым "вниз" говорим игре, что двойного прыжка нет - и она сама переходит к раскрытию плаща.
    [HarmonyPatch(typeof(HeroController), "CanDoubleJump")]
    static class Patch_BrollyDownJump
    {
        static readonly AccessTools.FieldRef<HeroController, InputHandler> Input = AccessTools.FieldRefAccess<HeroController, InputHandler>("inputHandler");
        static void Postfix(HeroController __instance, ref bool __result)
        {
            if (!__result || !Plugin.BrollyDownJump.Value) return;
            try
            {
                var pd = PlayerData.instance;
                if (pd == null || !pd.hasBrolly) return;
                var ih = Input(__instance);
                if (ih == null || ih.inputActions == null || !ih.inputActions.Down.IsPressed) return;
                // только почти строго вниз: диагонали стика (влево-вниз, вправо-вниз) не считаются
                Vector2 mv = ih.inputActions.MoveVector.Value;
                if (mv.sqrMagnitude < 0.25f) return;                            // стик едва наклонён
                float off = Vector2.Angle(mv, Vector2.down);                    // отклонение от "строго вниз", градусы
                if (off > Plugin.BrollyDownAngle.Value) return;
                __result = false;
            }
            catch { }
        }
    }

    // Летуны "держат дистанцию" действиями DistanceFly*: если героиня внизу экрана, они отлетают вверх на 8+ единиц
    // и пропадают из вида. Ограничиваем только эти действия (бой), скриптовые полёты и прилёты не трогаем.
    [HarmonyPatch]
    static class Patch_FlyersOnScreen
    {
        static readonly AccessTools.FieldRef<HutongGames.PlayMaker.Actions.RigidBody2dActionBase, Rigidbody2D> Rb =
            AccessTools.FieldRefAccess<HutongGames.PlayMaker.Actions.RigidBody2dActionBase, Rigidbody2D>("rb2d");

        static readonly Dictionary<Type, FieldInfo> speedFields = new Dictionary<Type, FieldInfo>();
        static float SpeedMax(object action)
        {
            var t = action.GetType();
            FieldInfo f;
            if (!speedFields.TryGetValue(t, out f)) speedFields[t] = f = AccessTools.Field(t, "speedMax");
            var ff = f == null ? null : f.GetValue(action) as FsmFloat;
            return ff == null ? 0f : ff.Value;
        }

        static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var n in new[] { "DistanceFly", "DistanceFlyV2", "DistanceFlySmooth" })
            {
                var t = AccessTools.TypeByName("HutongGames.PlayMaker.Actions." + n);
                var m = t == null ? null : AccessTools.Method(t, "OnFixedUpdate");
                if (m != null) yield return m;
            }
        }

        static void Postfix(HutongGames.PlayMaker.Actions.RigidBody2dActionBase __instance)
        {
            if (!Plugin.FlyersStayOnScreen.Value) return;
            Rigidbody2D rb;
            try { rb = Rb(__instance); } catch { return; }
            if (rb == null || rb.bodyType != RigidbodyType2D.Dynamic) return;
            var hc = HeroController.instance;
            Vector3 pos = rb.transform.position;
            var v = rb.linearVelocity;
            bool changed = false;

            // 1) отлёт медленнее: скорость "от героини" не больше speedMax * множитель
            float mult = Plugin.FlyersRetreatSpeed.Value;
            if (hc != null && mult < 0.999f)
            {
                Vector2 away = (Vector2)(pos - hc.transform.position);
                if (away.sqrMagnitude > 0.0001f)
                {
                    away.Normalize();
                    float sp = SpeedMax(__instance);
                    float cap = (sp > 0f ? sp : 6f) * Mathf.Max(0f, mult);
                    float a = Vector2.Dot(v, away);
                    if (a > cap) { v -= away * (a - cap); changed = true; }
                }
            }

            // 2) потолок: ниже верхнего края экрана и не слишком высоко над героиней
            float top = float.MaxValue;
            var cam = Camera.main;
            if (cam != null)
            {
                float depth = pos.z - cam.transform.position.z;
                if (cam.orthographic || depth > 0.01f)
                    top = cam.ViewportToWorldPoint(new Vector3(0.5f, 1f, depth)).y - Plugin.FlyersTopMargin.Value;
            }
            if (hc != null && Plugin.FlyersMaxAboveHero.Value > 0f)
                top = Mathf.Min(top, hc.transform.position.y + Plugin.FlyersMaxAboveHero.Value);
            float over = pos.y - top;
            if (over > 0f)
            {
                float push = -Mathf.Min(1f + over * 4f, 8f);      // чем выше потолка, тем сильнее тянем вниз
                if (v.y > push) { v.y = push; changed = true; }
            }
            if (changed) rb.linearVelocity = v;
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SpawnRandomObjectsRadialRandom), "OnEnter")]
    static class Patch_RuneRandomBlasts
    {
        static bool Prefix(HutongGames.PlayMaker.Actions.SpawnRandomObjectsRadialRandom __instance)
        {
            if (!RuneHoming.InRuneRage(__instance, "Random Blasts")) return true;
            try
            {
                var hc = HeroController.instance;
                var prefab = __instance.Prefab == null ? null : __instance.Prefab.Value;
                if (hc == null || prefab == null) return true;
                var targets = RuneHoming.Targets(hc.transform.position, Plugin.RuneRageHomingRadius.Value);
                if (targets.Count == 0) return true;                                   // некого наводить - случайные руны как в игре
                int min = __instance.MinCount == null ? 0 : __instance.MinCount.Value;
                int max = __instance.MaxCount == null ? min : __instance.MaxCount.Value;
                int count = UnityEngine.Random.Range(Mathf.Min(min, max), Mathf.Max(min, max) + 1);
                // раздаём руны целям по кругу, и у каждой цели - равномерно по кольцу вокруг тела со случайным поворотом
                int n = targets.Count;
                var phase = new float[n];
                for (int j = 0; j < n; j++) phase[j] = UnityEngine.Random.Range(0f, 360f);
                for (int i = 0; i < count; i++)
                {
                    int j = i % n;
                    int k = i / n;                                                     // какая по счёту руна у этой цели
                    int perTarget = count / n + (j < count % n ? 1 : 0);
                    float ang = phase[j] + 360f * k / Mathf.Max(1, perTarget) + UnityEngine.Random.Range(-15f, 15f);
                    prefab.Spawn(perTarget <= 1 ? RuneHoming.HitboxPoint(targets[j].gameObject, 0.35f) : RuneHoming.RingPoint(targets[j].gameObject, ang));
                }
                __instance.Finish();
                return false;
            }
            catch (Exception e) { Plugin.Log.LogWarning("rune homing (random) failed: " + e.Message); return true; }
        }
    }

    // Ускорение Wait: Ярость рун (восстановление) и Бледные коготки (FSM самих когтей). Таймер действия просто идёт быстрее,
    // само значение времени (возможно, общая переменная FSM) не трогаем.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.Wait), "OnUpdate")]
    static class Patch_SkillWaitSpeed
    {
        static readonly FieldInfo FTimer = AccessTools.Field(typeof(HutongGames.PlayMaker.Actions.Wait), "timer");
        static bool Prepare() { if (FTimer == null) Plugin.Log.LogWarning("Wait.timer not found: skill speed-ups for Rune Rage recovery / Pale Nails are off"); return FTimer != null; }

        static void Prefix(HutongGames.PlayMaker.Actions.Wait __instance)
        {
            if (__instance.realTime) return;
            var fsm = __instance.Fsm;
            if (fsm == null) return;
            float mult = 1f;
            if (fsm.Name == "Silk Specials" && fsm.ActiveStateName == "Silk Bomb Recover") mult = Plugin.RuneRageCastSpeed.Value;
            else
            {
                string go = fsm.GameObjectName;
                if (go != null && go.StartsWith("Hornet Finger Blade", StringComparison.Ordinal)) mult = Plugin.PaleNailsSpeed.Value;
            }
            if (mult > 1.001f) { try { FTimer.SetValue(__instance, (float)FTimer.GetValue(__instance) + Time.deltaTime * (mult - 1f)); } catch { } }
        }
    }

    // ================= ВЫРЫВАНИЕ ИЗ ЗАХВАТОВ =================
    // 1) Двухфазные удары. Враги шлют герою MULTI WOUND *, и FSM героя "Roar and Wound States" проигрывает два тика:
    //    1-я стадия (TakeQuickDamage) -> пауза 0.2-0.35 с -> 2-я стадия (DamageHeroDirectly). Кнопка удара/навыка в паузе
    //    (и в "запасе" перед 2-й стадией) вырывает героя: 2-я стадия пропускается, атака врага обрывается.
    // 2) Хватка Wraith. Wraith (FSM "Control") в состоянии "Grab" шлёт герою WOUND START -> у героя "Wound Start"
    //    (RelinquishControl, StopAnimationControl, гравитация выключена, isInvincible = true). Дальше Wraith сосёт шёлк
    //    (Any Silk? / Suck / No Silk), уходит в "Strike Away" -> "Hero Facing" -> "Damage Hero" (DamageHeroDirectly).
    //    В ваниле героя отпускает именно этот удар: HeroController.TakeDamage сам вызывает RegainControl + StartAnimationControl,
    //    а событие HERO DAMAGED выводит FSM героя из "Wound Start" через "Cancel Effects" в "Idle".
    //    Ветку "Wound Time Out" (WOUND END) Wraith не использует, поэтому её не трогаем: при вырывании повторяем
    //    ровно то, что делает ванильный удар, только без урона (см. ReleaseHero).
    static class MultiHit
    {
        static PlayMakerFSM woundFsm;
        static bool skipDamage;                       // пропустить следующий DamageHeroDirectly героя ("Roar and Wound States")
        static Fsm skipEnemyFsm;                      // ... или в этом FSM врага (Wraith: "Damage Hero" после "Strike Away")
        static float skipEnemyUntil;
        static float invulnEnd;                       // конец нашей неуязвимости (источник неуязвимости героя, а не PlayerData.isInvincible)
        static readonly object InvulnSource = new object();
        static HeroController invulnHero;
        static float strikeUntil;                     // ждём возможности ударить (DoAttack)
        static HutongGames.PlayMaker.Actions.DamageHeroDirectly pending;   // отложенный 2-й тик
        static float pendingAt;
        static bool bypass;
        static bool lastWasAttack;
        static bool warnedGrab;
        static float checkAt;                         // диагностика: проверить, что управление вернулось после вырывания
        static string checkWhat;
        static readonly MethodInfo MDoAttack = AccessTools.Method(typeof(HeroController), "DoAttack");
        static readonly FieldInfo FInitHp = AccessTools.Field(typeof(HealthManager), "initHp");

        static readonly HashSet<string> Stage2 = new HashSet<string> { "Final Hit", "Final Lag Hit", "Double Strike 2", "Zap Hit 2", "Polen Hit 2", "Multihit No Effect 2" };
        // состояние паузы -> состояние 2-й стадии (в нём же возвращается управление героем)
        static readonly Dictionary<string, string> NextStage = new Dictionary<string, string>
        {
            { "Multihit", "Final Hit" }, { "Multihit Weak", "Final Hit" },
            { "Lag Hit Pause", "Final Lag Hit" }, { "First Lag Hit", "Final Lag Hit" },
            { "Double Strike 1", "Double Strike 2" }, { "Zap Hit 1", "Zap Hit 2" },
            { "Pollen Hit 1", "Polen Hit 2" }, { "Multihit No Effect 1", "Multihit No Effect 2" },
        };
        // Wraith шлёт WOUND START, поэтому герой в хватке всегда в "Wound Start" ("Hero Grab" - это другие хватающие враги).
        const string WraithHeroState = "Wound Start";
        // Wraith в 1.0 хватает через WOUND START ("Wound Start"); на случай, если в обновлении он перешёл на HERO GRAB,
        // поддерживаем и "Hero Grab" - у него есть свой штатный выход HERO GRAB RELEASE.
        static readonly HashSet<string> GrabHeroStates = new HashSet<string> { "Wound Start", "Hero Grab", "Hero Grab Invuln" };
        static float nextGrabLog;
        static float grabEnterAt;
        // FSM врагов, которые держали героиню в момент вырывания: их DamageHeroDirectly пропускаем ещё GrabSkipSeconds
        static readonly Dictionary<Fsm, float> grabberSkip = new Dictionary<Fsm, float>();
        const float GrabSkipSeconds = 2f;

        // Любая хватка через "Hero Grab" (таракан и др.): у героини есть глобальное событие игры HERO GRAB RELEASE FORCED -
        // штатное принудительное вырывание с анимацией рывка ("Grab Escape"), управление FSM вернёт сама.
        static void GenericGrabEscape(HeroController hc, string heroState)
        {
            if (!Plugin.GrabBreakFree.Value) return;
            if (Time.time - grabEnterAt < Plugin.GrabEscapeDelay.Value) { LogGrab(hc, heroState, "too early (GrabEscapeDelay)"); return; }

            // кто держит: враги рядом, у которых в имени текущего состояния есть "grab"
            Vector3 p = hc.transform.position;
            HealthManager grabber = null;
            var sb = new StringBuilder();
            foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                if (hm == null || !hm.gameObject.activeInHierarchy || (hm.transform.position - p).sqrMagnitude > 25f) continue;
                foreach (var f in hm.GetComponentsInChildren<PlayMakerFSM>(false))
                {
                    if (f == null || f.Fsm == null) continue;
                    string n = f.Fsm.ActiveStateName;
                    if (string.IsNullOrEmpty(n) || n.IndexOf("grab", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    if (f.FsmName == "Detect Grab") continue;               // это датчик хватки, а не сама атака
                    grabberSkip[f.Fsm] = Time.time + GrabSkipSeconds;
                    if (grabber == null) grabber = hm;
                    sb.Append(" " + hm.name + "/" + f.FsmName + ":'" + n + "'");
                }
            }

            woundFsm.SendEvent("HERO GRAB RELEASE FORCED");
            GrantInvuln(hc, Plugin.GrabImmunity.Value);
            Strike(hc, grabber == null ? null : grabber.transform);
            if (strikeUntil > 0f) strikeUntil = Time.time + 0.5f;           // "Grab Escape" занимает ~0.2 с
            if (castUntil > 0f) castUntil = Time.time + 0.5f;
            ScheduleCheck("grab");
            if (Plugin.LogBreakFree.Value) Plugin.Log.LogInfo("broke free from grab (" + heroState + "), grabber:" + (sb.Length == 0 ? " not found" : sb.ToString()) + ", hero FSM now '" + woundFsm.Fsm.ActiveStateName + "'");
        }
        static readonly HashSet<string> WraithGrabStates = new HashSet<string> { "Grab", "Any Silk?", "Suck", "No Silk" };

        // Кнопки: удар = Attack, навык = QuickCast (шёлковые навыки, FSM "Silk Specials" слушает именно её).
        // ВНИМАНИЕ: Cast в Silksong - это кнопка ЛЕЧЕНИЯ (FSM "Bind" слушает ListenForCast), её брать нельзя.
        // Буфер ввода для двухфазных ударов: помним, когда последний раз нажимали удар / навык.
        static float lastAttackAt = -999f, lastSkillAt = -999f;

        static void TrackPresses(HeroController hc)
        {
            if (Plugin.MultiHitInterrupt.Value && ActionInput.WasPressed(hc, "Attack")) lastAttackAt = Time.time;
            if (Plugin.MultiHitCast.Value && ActionInput.WasPressed(hc, "QuickCast")) lastSkillAt = Time.time;
        }

        // Нажатие засчитывается, только если оно сделано ПОСЛЕ первого удара (вход в состояние 1-й стадии, где игра сразу
        // снимает маску через TakeQuickDamage). Раньше тут был буфер "до паузы", и если просто долбить атаку, любая
        // комбо-атака обрывалась сама. Нажатие "съедается", чтобы не сработать дважды.
        static float stageEnterAt = float.MaxValue;
        static string prevWoundState;

        static bool PressedBuffered(HeroController hc)
        {
            float from = stageEnterAt + Mathf.Max(0f, Plugin.MultiHitBreakDelay.Value);   // только после удара и паузы
            if (Plugin.MultiHitInterrupt.Value && lastAttackAt >= from) { lastAttackAt = -999f; lastSkillAt = -999f; lastWasAttack = true; return true; }
            if (Plugin.MultiHitCast.Value && lastSkillAt >= from)
            {
                lastAttackAt = -999f; lastSkillAt = -999f;
                if (!SkillReady(hc)) return false;
                lastWasAttack = false; return true;
            }
            return false;
        }

        // Навык вырывает, только если в слоте (по зажатому направлению) навык и на него хватает шёлка - по цене именно этого навыка.
        static bool SkillReady(HeroController hc)
        {
            Skill which;
            bool ok = Skills.WillCastSkill(hc, out which);
            if (!ok && Plugin.LogDecisions.Value) Plugin.Log.LogInfo("break free by skill refused: no skill in slot or not enough silk (" + which + ")");
            return ok;
        }

        static bool Pressed(HeroController hc)
        {
            if (Plugin.MultiHitInterrupt.Value && ActionInput.WasPressed(hc, "Attack")) { lastWasAttack = true; return true; }
            if (Plugin.MultiHitCast.Value && ActionInput.WasPressed(hc, "QuickCast") && SkillReady(hc)) { lastWasAttack = false; return true; }
            return false;
        }

        public static void Poll()
        {
            var hc = HeroController.instance;
            var pd = PlayerData.instance;

            if (invulnEnd > 0f && Time.time >= invulnEnd) EndInvuln();
            if (hc == null || pd == null) return;

            if (checkAt > 0f && Time.time >= checkAt) { checkAt = 0f; CheckControlReturned(hc); }
            TrackPresses(hc);

            // контрудар после вырывания: ждём, пока герой снова сможет бить
            if (strikeUntil > 0f)
            {
                if (Time.time > strikeUntil) strikeUntil = 0f;
                else if (TryStrikeNow(hc)) strikeUntil = 0f;
            }
            if (castUntil > 0f)
            {
                if (Time.time > castUntil) { castUntil = 0f; StopHover(hc); }     // навык так и не начался - просто падаем
                else if (Skills.TryCastNow(hc)) { castUntil = 0f; OnCastStarted(); }
            }
            TickHover(hc);

            if (woundFsm == null) woundFsm = FSMUtility.LocateFSM(hc.gameObject, "Roar and Wound States");
            if (woundFsm == null || woundFsm.Fsm == null) { pending = null; return; }
            string st = woundFsm.Fsm.ActiveStateName;
            if (string.IsNullOrEmpty(st)) { pending = null; return; }

            // момент первого удара: вход в 1-ю стадию (из любого состояния, кроме другой 1-й стадии, например Lag Hit Pause -> First Lag Hit)
            if (st != prevWoundState)
            {
                if (GrabHeroStates.Contains(st) && (prevWoundState == null || !GrabHeroStates.Contains(prevWoundState))) grabEnterAt = Time.time;
                if (NextStage.ContainsKey(st) && (prevWoundState == null || !NextStage.ContainsKey(prevWoundState))) stageEnterAt = Time.time;
                else if (st == "Idle") stageEnterAt = float.MaxValue;     // атака закончилась (промежуточные состояния вроде "Multihit Void Strike" окно не сбрасывают)
                prevWoundState = st;
            }

            // запас: 2-й тик отложен на GraceSeconds - можно успеть вырваться (обрабатываем даже если кнопки выключили на ходу)
            if (pending != null)
            {
                if (!Stage2.Contains(st)) pending = null;
                else if (PressedBuffered(hc)) { var a = pending; pending = null; a.Finish(); AfterBreak(hc, true, null); }
                else if (Time.time >= pendingAt) { var a = pending; pending = null; bypass = true; try { a.OnEnter(); } finally { bypass = false; } }
                return;
            }

            if (!Plugin.MultiHitInterrupt.Value && !Plugin.MultiHitCast.Value) return;
            if (NextStage.ContainsKey(st) && PressedBuffered(hc)) { Interrupt(hc, st); return; }
            if (Plugin.WraithBreakFree.Value && GrabHeroStates.Contains(st))
            {
                if (Pressed(hc))
                {
                    HealthManager owner;
                    if (FindWraith(hc, out owner) != null)
                    {
                        if (Time.time - grabEnterAt >= Plugin.WraithBreakDelay.Value) BreakGrab(hc, pd, st);
                        else LogGrab(hc, st, "too early (Wraith BreakDelaySeconds)");
                    }
                    else if (st.StartsWith("Hero Grab", StringComparison.Ordinal)) GenericGrabEscape(hc, st);
                    else LogGrab(hc, st, "no grabbing Wraith found");
                }
                else if (Plugin.LogBreakFree.Value && ActionInput.WasPressed(hc, "QuickCast")) LogGrab(hc, st, "skill button: no skill in the slot or not enough silk");
            }
            else if (Plugin.WraithBreakFree.Value && Plugin.LogBreakFree.Value && ActionInput.WasPressed(hc, "Attack"))
            {
                // героиня не в известном состоянии хватки, но Wraith рядом держит её - значит, в обновлении сменилось состояние FSM
                HealthManager owner;
                if (FindWraith(hc, out owner) != null) LogGrab(hc, st, "Wraith is grabbing, but hero FSM state is unknown");
            }
        }

        // ---------- неуязвимость ----------
        // Раньше здесь ставился PlayerData.isInvincible = true, а потом безусловно false. Это перетирало чужие значения
        // (катсцены, лавки, переходы, состояния самой игры) и к тому же сбрасывалось ванильным DamageHeroDirectly.
        // Источник неуязвимости героя (HeroControllerStates.AddInvulnerabilitySource) ни с кем не конфликтует.
        internal static void GrantInvuln(HeroController hc, float seconds)
        {
            if (seconds <= 0f || hc == null) return;
            if (invulnHero != null && invulnHero != hc) EndInvuln();
            hc.AddInvulnerabilitySource(InvulnSource);
            invulnHero = hc;
            invulnEnd = Mathf.Max(invulnEnd, Time.time + seconds);
        }

        static void EndInvuln()
        {
            invulnEnd = 0f;
            if (invulnHero != null) { try { invulnHero.RemoveInvulnerabilitySource(InvulnSource); } catch { } }
            invulnHero = null;
        }

        // Контрудар: удар героя (DoAttack сам выбирает направление и анимацию: земля / воздух).
        // Бьём в тот же кадр, что и вырывание; если ещё нельзя - ждём совсем недолго, чтобы удар не случился "сам по себе".
        static bool TryStrikeNow(HeroController hc)
        {
            if (MDoAttack == null || hc.controlReqlinquished || !hc.CanAttack()) return false;
            try { MDoAttack.Invoke(hc, null); return true; }
            catch (Exception e) { Plugin.Log.LogWarning("strike failed: " + e.Message); return true; }
        }

        static float castUntil;

        // ---------- зависание на время навыка ----------
        // Вырвались навыком: героиня замирает в воздухе (без гравитации и скорости), применяет навык и только после его
        // окончания (FSM "Silk Specials" вернулась в Idle) снова падает. Поперечный стежок срабатывает как удачное парирование.
        static bool hovering, castStarted, parryPending;
        static float hoverUntil, parryUntil;
        static Skill castSkill;

        static void StartHover(HeroController hc)
        {
            if (!Plugin.SkillBreakHover.Value) return;
            hovering = true; castStarted = false;
            hoverUntil = Time.time + 2f;                              // страховка
            hc.AffectedByGravity(false);
            var rb = hc.GetComponent<Rigidbody2D>();
            if (rb != null) rb.linearVelocity = Vector2.zero;
        }

        static void StopHover(HeroController hc)
        {
            if (!hovering) return;
            hovering = false; castStarted = false;
            if (hc != null && !hc.cState.dead) hc.AffectedByGravity(true);
        }

        static void OnCastStarted()
        {
            castStarted = true;
            if (castSkill == Skill.CrossStitch && Plugin.SkillBreakParry.Value) { parryPending = true; parryUntil = Time.time + 0.6f; }
        }

        static void TickHover(HeroController hc)
        {
            var sf = Skills.SpecialFsm(hc);
            string st = sf == null || sf.Fsm == null ? null : sf.Fsm.ActiveStateName;
            // стежок: как только встал в стойку - "парируем" атаку, от которой вырвались
            if (parryPending)
            {
                if (Time.time > parryUntil) parryPending = false;
                else if (st == "Parry Stance") { parryPending = false; sf.SendEvent("PARRIED"); }
            }
            if (!hovering) return;
            if (Time.time > hoverUntil || (castStarted && (st == null || st == "Idle"))) { StopHover(hc); return; }
            // игра могла снова включить гравитацию (RegainControl в конце штатного вырывания) - держим выключенной
            var body = hc.GetComponent<Rigidbody2D>();
            if (body != null && body.gravityScale > 0.001f) hc.AffectedByGravity(false);
            // пока навык идёт, гравитация выключена; скорость не трогаем - рывковые навыки двигают героиню сами
            if (!castStarted)
            {
                var rb = hc.GetComponent<Rigidbody2D>();
                if (rb != null) rb.linearVelocity = Vector2.zero;
            }
        }

        // После вырывания: кнопкой удара - удар, кнопкой навыка - сразу применяем этот навык (шёлк тратит сам навык).
        static void Strike(HeroController hc, Transform faceTo)
        {
            if (!lastWasAttack)
            {
                if (faceTo != null) { if (faceTo.position.x < hc.transform.position.x) hc.FaceLeft(); else hc.FaceRight(); }
                StartHover(hc);
                Skill which;
                Skills.WillCastSkill(hc, out which);
                castSkill = which;
                if (Skills.TryCastNow(hc)) OnCastStarted(); else castUntil = Time.time + 0.3f;
                return;
            }
            if (!Plugin.MultiHitStrike.Value) return;
            if (faceTo != null)
            {
                if (faceTo.position.x < hc.transform.position.x) hc.FaceLeft(); else hc.FaceRight();
            }
            if (!TryStrikeNow(hc)) strikeUntil = Time.time + 0.3f;
        }

        static void AfterBreak(HeroController hc, bool invuln, Transform faceTo)
        {
            if (invuln) GrantInvuln(hc, Plugin.MultiHitInterruptInvuln.Value);
            EndEnemyMultiHits(hc);
            Strike(hc, faceTo);
            ScheduleCheck("multi-hit");
        }

        static void Interrupt(HeroController hc, string st)
        {
            string next = NextStage[st];
            skipDamage = true;
            try { woundFsm.Fsm.SetState(next); }   // состояние выполнит свои действия (вернёт управление), удар пропустит патч
            finally { skipDamage = false; }
            AfterBreak(hc, true, null);
            if (Plugin.LogDecisions.Value) Plugin.Log.LogInfo("multi-hit interrupted in '" + st + "' -> '" + next + "'");
        }

        // Враги заканчивают двухфазную атаку по событию FINISHED из состояния с "multihit" в названии
        // (дальше у них идёт своя анимация возвращения: Multithit End / Bounce Off / Attack End).
        static void EndEnemyMultiHits(HeroController hc)
        {
            Vector3 p = hc.transform.position;
            foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                if (hm == null || !hm.isActiveAndEnabled) continue;
                if ((hm.transform.position - p).sqrMagnitude > 144f) continue;   // дальше 12 единиц - не наш враг
                foreach (var f in hm.GetComponentsInChildren<PlayMakerFSM>(false))
                {
                    if (f == null || f.Fsm == null || f.FsmName == "hornet_multi_wounder") continue;
                    string n = f.Fsm.ActiveStateName;
                    if (string.IsNullOrEmpty(n)) continue;
                    string norm = n.Replace(" ", "").Replace("_", "");
                    if (norm.IndexOf("multihit", StringComparison.OrdinalIgnoreCase) < 0) continue;
                    f.SendEvent("FINISHED");
                }
            }
        }

        // ---------- Wraith ----------
        static PlayMakerFSM FindWraith(HeroController hc, out HealthManager owner)
        {
            owner = null;
            PlayMakerFSM best = null;
            float bestD = 225f;   // не дальше 15 единиц (в хватке Wraith стоит на героине, но в "Grab" его немного относит)
            Vector3 p = hc.transform.position;
            foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                if (hm == null || !hm.gameObject.activeInHierarchy) continue;   // HealthManager в хватке может быть выключен
                float d = (hm.transform.position - p).sqrMagnitude;
                if (d > bestD) continue;
                foreach (var f in hm.GetComponents<PlayMakerFSM>())
                {
                    if (f == null || f.Fsm == null || f.FsmName != "Control") continue;
                    if (f.Fsm.GetState("Strike Away") == null) continue;
                    if (!WraithGrabStates.Contains(f.Fsm.ActiveStateName)) continue;
                    best = f; owner = hm; bestD = d;   // берём ближайшего, если Wraith несколько
                }
            }
            return best;
        }

        static int WraithReward(HealthManager hm)
        {
            var parts = (Plugin.WraithSilk.Value ?? "").Split(',');
            var tiers = new List<int>();
            foreach (var t in parts) { int v; if (int.TryParse(t.Trim(), out v) && v >= 0) tiers.Add(v); }
            if (tiers.Count == 0) return 0;
            int max = 0;
            try { max = FInitHp == null ? 0 : (int)FInitHp.GetValue(hm); } catch { }
            if (max <= 0) max = Mathf.Max(hm.hp, 1);
            float frac = Mathf.Clamp01((float)hm.hp / max);
            int idx = Mathf.Clamp((int)((1f - frac) * tiers.Count), 0, tiers.Count - 1);
            return tiers[idx];
        }

        static void BreakGrab(HeroController hc, PlayerData pd, string heroState)
        {
            HealthManager owner;
            var wraith = FindWraith(hc, out owner);
            if (wraith == null) { LogGrab(hc, heroState, "no grabbing Wraith found"); return; }
            int reward = WraithReward(owner);
            bool heroGrab = heroState.StartsWith("Hero Grab", StringComparison.Ordinal);

            // 0) Если героиня в "Hero Grab" - сначала штатный выход игры (анимация вырывания, управление вернёт сама FSM).
            //    Делаем это ДО "Strike Away": иначе его HERO GRAB END увёл бы героиню в удар "Multihit Void Strike 2".
            if (heroGrab) woundFsm.SendEvent("HERO GRAB RELEASE");

            // 1) Wraith: штатный выход. "Strike Away" снимает расход шёлка (RemoveUsingSilk), показывает спрайты,
            //    шлёт HERO GRAB END, разворачивает героиню к себе и идёт в "Damage Hero" - этот удар пропустит патч.
            skipEnemyFsm = wraith.Fsm;
            skipEnemyUntil = Time.time + 1.5f;
            wraith.Fsm.SetState("Strike Away");

            // 2) Героиня ("Wound Start"): то же, что делает ванильный удар Wraith, только без урона.
            if (!heroGrab) ReleaseHero(hc, pd);

            if (reward > 0) hc.AddSilk(reward, false);
            GrantInvuln(hc, Plugin.WraithImmunity.Value);
            Strike(hc, owner.transform);
            if (heroGrab && strikeUntil > 0f) strikeUntil = Time.time + 0.5f;   // выход из "Hero Grab" занимает ~0.25 с
            ScheduleCheck("wraith");
            if (Plugin.LogBreakFree.Value) Plugin.Log.LogInfo("broke free from Wraith (" + heroState + "), hp " + owner.hp + ", silk +" + reward + ", hero FSM now '" + woundFsm.Fsm.ActiveStateName + "', Wraith '" + wraith.Fsm.ActiveStateName + "'");
        }

        // Диагностика: почему не получилось вырваться. Пишет состояние героини и всех FSM "Control" врагов рядом.
        static void LogGrab(HeroController hc, string heroState, string why)
        {
            if (!Plugin.LogBreakFree.Value || Time.unscaledTime < nextGrabLog) return;
            nextGrabLog = Time.unscaledTime + 0.5f;
            var sb = new StringBuilder("break free failed: " + why + "; hero '" + heroState + "'; nearby:");
            Vector3 p = hc.transform.position;
            int n = 0;
            foreach (var hm in UnityEngine.Object.FindObjectsByType<HealthManager>(FindObjectsSortMode.None))
            {
                if (hm == null) continue;
                float d = (hm.transform.position - p).magnitude;
                if (d > 20f) continue;
                foreach (var f in hm.GetComponents<PlayMakerFSM>())
                {
                    if (f == null || f.Fsm == null) continue;
                    sb.Append(" [" + hm.name + "/" + f.FsmName + ": '" + f.Fsm.ActiveStateName + "' d=" + d.ToString("0.0") + (hm.isActiveAndEnabled ? "" : " hm-off") + (f.Fsm.GetState("Strike Away") != null ? " wraith" : "") + "]");
                    if (++n >= 12) break;
                }
                if (n >= 12) break;
            }
            if (n == 0) sb.Append(" none within 20");
            Plugin.Log.LogInfo(sb.ToString());
        }

        // Повторяет ванильный выход из хватки (DamageHeroDirectly -> HeroController.TakeDamage -> HERO DAMAGED):
        //  - DamageHeroDirectly: PlayerData.isInvincible = false (его включило "Wound Start");
        //  - TakeDamage: RegainControl() + StartAnimationControl() (+ гравитация внутри RegainControl);
        //  - HERO DAMAGED: "Wound Start" -> "Cancel Effects" -> "Idle".
        // Дополнительно (как в "Wound Time Out") включаем спрайт и коллайдер, если их кто-то выключил.
        static void ReleaseHero(HeroController hc, PlayerData pd)
        {
            if (woundFsm != null && woundFsm.Fsm != null && woundFsm.Fsm.ActiveStateName == WraithHeroState)
            {
                woundFsm.SendEvent("HERO DAMAGED");
                if (woundFsm.Fsm.ActiveStateName == WraithHeroState)   // переход не сработал - уводим вручную
                {
                    if (woundFsm.Fsm.GetState("Cancel Effects") != null) woundFsm.Fsm.SetState("Cancel Effects");
                    else woundFsm.Fsm.SetState("Idle");
                }
            }
            pd.isInvincible = false;
            hc.RegainControl();
            hc.StartAnimationControl();
            hc.AffectedByGravity(true);
            if (!hc.cState.dead)
            {
                var mr = hc.GetComponent<MeshRenderer>();
                if (mr != null && !mr.enabled) mr.enabled = true;
                var col = hc.GetComponent<Collider2D>();
                if (col != null && !col.enabled) { col.enabled = true; Plugin.Log.LogInfo("break free: hero collider was disabled, re-enabled"); }
                // "Wound Time Out" включает обратно HeroBox (коллайдер, по которому героиня получает урон) - делаем так же
                var hb = hc.GetComponentInChildren<HeroBox>(true);
                if (hb != null)
                {
                    var hbc = hb.GetComponent<Collider2D>();
                    if (hbc != null && !hbc.enabled) { hbc.enabled = true; Plugin.Log.LogInfo("break free: HeroBox was disabled, re-enabled"); }
                }
            }
        }

        // ---------- диагностика ----------
        // Через 0.3 с после вырывания проверяем, что героиня снова управляется. Если нет - пишем в лог всё, что может
        // держать управление (это нужно, чтобы прислать лог, а не гадать).
        static void ScheduleCheck(string what) { checkAt = Time.time + 0.3f; checkWhat = what; }

        static void CheckControlReturned(HeroController hc)
        {
            if (!hc.controlReqlinquished) return;
            foreach (var f in hc.GetComponents<PlayMakerFSM>())
            {
                if (f == null || f.Fsm == null) continue;
                string n = f.FsmName, s2 = f.Fsm.ActiveStateName;
                if ((n == "Silk Specials" || n == "Crest Attacks" || n == "Bind" || n == "Harpoon Dash" || n == "Tool Attacks" || n == "Nail Arts")
                    && s2 != "Idle" && s2 != "Inactive") return;      // это её собственное действие после вырывания, не зависание
            }
            try
            {
                var sb = new StringBuilder();
                sb.Append("break free (" + checkWhat + "): hero control is still relinquished 0.3 s later.");
                sb.Append(" lockState=" + hc.HeroLockState);
                sb.Append(" acceptingInput=" + hc.acceptingInput);
                sb.Append(" dead=" + hc.cState.dead + " transitioning=" + hc.cState.transitioning + " recoiling=" + hc.cState.recoiling + " binding=" + hc.cState.isBinding);
                sb.Append(" | hero FSMs:");
                foreach (var f in hc.GetComponents<PlayMakerFSM>())
                    if (f != null && f.Fsm != null) sb.Append(" [" + f.FsmName + ": " + f.Fsm.ActiveStateName + "]");
                Plugin.Log.LogWarning(sb.ToString());
            }
            catch (Exception e) { Plugin.Log.LogWarning("break free check failed: " + e.Message); }
        }

        // ---------- вызывается из патча DamageHeroDirectly ----------
        public static bool ConsumeSkip(Fsm fsm)
        {
            if (fsm == null) return false;
            if (skipDamage && fsm.Name == "Roar and Wound States") { skipDamage = false; return true; }
            float until;
            if (grabberSkip.Count > 0 && grabberSkip.TryGetValue(fsm, out until))
            {
                if (Time.time < until) return true;                    // враг, из хватки которого вырвались, не добивает
                grabberSkip.Remove(fsm);
            }
            if (skipEnemyFsm != null && fsm == skipEnemyFsm)
            {
                bool ok = Time.time < skipEnemyUntil;
                skipEnemyFsm = null;
                return ok;
            }
            return false;
        }

        // false = 2-й тик отложен (выполнится позже или будет отменён вырыванием)
        public static bool AllowNow(HutongGames.PlayMaker.Actions.DamageHeroDirectly a)
        {
            if (bypass) return true;
            float grace = Plugin.MultiHitGrace.Value;
            var fsm = a.Fsm;
            if (grace <= 0f || (!Plugin.MultiHitInterrupt.Value && !Plugin.MultiHitCast.Value) || fsm == null || fsm.Name != "Roar and Wound States") return true;
            if (!Stage2.Contains(fsm.ActiveStateName)) return true;
            pending = a;
            pendingAt = Time.time + grace;
            return false;
        }
    }

    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.DamageHeroDirectly), "OnEnter")]
    static class Patch_MultiHitSkipDamage
    {
        static bool Prefix(HutongGames.PlayMaker.Actions.DamageHeroDirectly __instance)
        {
            if (MultiHit.ConsumeSkip(__instance.Fsm)) { __instance.Finish(); return false; }
            return MultiHit.AllowNow(__instance);
        }
    }

    // ================= МАКСИМУМ ОСКОЛКОВ =================
    // Кап = база * (1 + прирост * число улучшений). Поднимаем базу до ShellShardStartCap, улучшения растут пропорционально.
    [HarmonyPatch(typeof(GlobalSettings.Gameplay), "GetCurrencyCap")]
    static class Patch_ShardCap
    {
        static readonly MethodInfo MGet = AccessTools.Method(typeof(GlobalSettings.Gameplay), "Get");
        static readonly FieldInfo FCaps = AccessTools.Field(typeof(GlobalSettings.Gameplay), "currencyCaps");
        static bool logged;

        static void Postfix(CurrencyType __0, ref int __result)
        {
            int want = Plugin.ShardCapBase.Value;
            if (want <= 0 || __0 != CurrencyType.Shard || __result <= 0 || __result >= 9999999) return;
            try
            {
                var inst = MGet == null ? null : MGet.Invoke(null, null);
                var caps = inst == null || FCaps == null ? null : FCaps.GetValue(inst) as int[];
                int b = caps == null ? 0 : caps[(int)__0];
                if (b <= 0 || b >= want) return;
                int res = (int)Math.Round(__result * (double)want / b);
                if (!logged) { logged = true; Plugin.Log.LogInfo("shell shard cap: base " + b + " -> " + want + ", current " + __result + " -> " + res); }
                __result = res;
            }
            catch { }
        }
    }

    // Объекты рядом с героем (ворота, механизмы, НПС), которых нет в дампе врагов: FSM и компоненты.
    static class NearbyDump
    {
        static readonly HashSet<string> done = new HashSet<string>();
        static bool first = true;

        static string Key(string n) { int i = n.LastIndexOf(" ("); return i > 0 ? n.Substring(0, i) : n; }

        public static void Run()
        {
            try
            {
                var hc = HeroController.instance;
                if (hc == null) return;
                Vector3 p = hc.transform.position;
                var sb = new StringBuilder();
                int added = 0;
                var groups = new Dictionary<GameObject, List<PlayMakerFSM>>();
                foreach (var f in UnityEngine.Object.FindObjectsByType<PlayMakerFSM>(FindObjectsSortMode.None))
                {
                    if (f == null || !f.isActiveAndEnabled) continue;
                    if ((f.transform.position - p).sqrMagnitude > 400f) continue;     // 20 единиц
                    if (f.gameObject == hc.gameObject || f.transform.IsChildOf(hc.transform)) continue;
                    if (f.GetComponentInParent<HealthManager>() != null) continue;     // враги - в enemy_dump
                    List<PlayMakerFSM> l;
                    if (!groups.TryGetValue(f.gameObject, out l)) groups[f.gameObject] = l = new List<PlayMakerFSM>();
                    l.Add(f);
                }
                foreach (var kv in groups)
                {
                    var go = kv.Key;
                    if (!done.Add(Key(go.name))) continue;
                    added++;
                    sb.AppendLine("################ OBJECT " + go.name + "  (scene " + (GameManager.instance != null ? GameManager.instance.sceneName : "?") + ", dist " + (go.transform.position - p).magnitude.ToString("0.0") + ")");
                    var comps = new List<string>();
                    foreach (var c in go.GetComponents<Component>()) if (c != null) comps.Add(c.GetType().Name);
                    sb.AppendLine("components: " + string.Join(", ", comps.ToArray()));
                    foreach (var f in kv.Value)
                    {
                        try { FsmDump.Append(sb, f); } catch (Exception e) { sb.AppendLine("### FSM dump failed: " + e.Message); }
                    }
                }
                if (added == 0) { Plugin.Log.LogInfo("nearby dump: no new objects"); return; }
                var path = Path.Combine(Paths.BepInExRootPath, "nearby_dump.txt");
                if (first) { File.WriteAllText(path, sb.ToString()); first = false; }
                else File.AppendAllText(path, sb.ToString());
                Plugin.Log.LogInfo("nearby dump: +" + added + " objects -> " + path);
            }
            catch (Exception e) { Plugin.Log.LogError("nearby dump failed: " + e); }
        }
    }

    // ================= СЕРЕБРЯНЫЕ КОЛОКОЛЬЧИКИ (задание) =================
    // FSM "Quest Bell Dropper": состояние "Drop Type" бросает SendRandomEventV4 между STANDARD и SILVER.
    // Поднимаем вероятность SILVER в SilverBellChanceMultiplier раз (вероятность, а не вес; потолок 90%).
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.SendRandomEventV4), "OnEnter")]
    static class Patch_QuestBellChance
    {
        static readonly ConditionalWeakTable<HutongGames.PlayMaker.Actions.SendRandomEventV4, object> done = new ConditionalWeakTable<HutongGames.PlayMaker.Actions.SendRandomEventV4, object>();
        static bool logged;

        static void Prefix(HutongGames.PlayMaker.Actions.SendRandomEventV4 __instance)
        {
            float k = Plugin.SilverBellChanceMult.Value;
            if (k == 1f) return;
            var fsm = __instance.Fsm;
            if (fsm == null || fsm.GameObjectName == null || !fsm.GameObjectName.StartsWith("Quest Bell Dropper", StringComparison.OrdinalIgnoreCase)) return;
            var ev = __instance.events;
            var w = __instance.weights;
            if (ev == null || w == null || ev.Length != w.Length) return;
            object mark; if (done.TryGetValue(__instance, out mark)) return; done.Add(__instance, mark = new object());   // каждое действие правим один раз
            int si = -1;
            float others = 0f;
            for (int i = 0; i < ev.Length; i++)
            {
                if (ev[i] != null && ev[i].Name == "SILVER") si = i;
                else if (w[i] != null) others += w[i].Value;
            }
            if (si < 0 || others <= 0f || w[si] == null) return;
            float sv = w[si].Value;
            float p = sv / (sv + others);
            float p2 = Mathf.Min(0.9f, p * k);
            var nw = new FsmFloat[w.Length];
            for (int i = 0; i < w.Length; i++) nw[i] = new FsmFloat { Value = w[i] == null ? 0f : w[i].Value };   // свои копии: общие переменные FSM не трогаем
            nw[si].Value = p2 / (1f - p2) * others;
            __instance.weights = nw;
            if (!logged) { logged = true; Plugin.Log.LogInfo("silver bell chance: " + (p * 100f).ToString("0.0") + "% -> " + (p2 * 100f).ToString("0.0") + "%"); }
        }
    }

    // ================= ВРАТА В ТКАЧЕДОМЫ =================
    // FSM "Control" на Song_Gate_set: состояние "Playing" ждёт 3 секунды (Wait, событие OPEN), пока герой играет на иглончели.
    [HarmonyPatch(typeof(HutongGames.PlayMaker.Actions.Wait), "OnEnter")]
    static class Patch_WeaverGateSpeed
    {
        static void Prefix(HutongGames.PlayMaker.Actions.Wait __instance)
        {
            float sec = Plugin.WeaverGateOpenSeconds.Value;
            if (sec <= 0f || __instance.time == null || __instance.time.Value <= sec) return;
            if (__instance.finishEvent == null || __instance.finishEvent.Name != "OPEN") return;
            var fsm = __instance.Fsm;
            if (fsm == null || fsm.Name != "Control" || fsm.ActiveStateName != "Playing") return;
            if (fsm.GameObjectName == null || !fsm.GameObjectName.StartsWith("Song_Gate_set", StringComparison.OrdinalIgnoreCase)) return;
            Plugin.Log.LogInfo("weaver gate: '" + fsm.GameObjectName + "' open wait " + __instance.time.Value + " -> " + sec + " s");
            __instance.time = new FsmFloat { Value = sec };
        }
    }
}
