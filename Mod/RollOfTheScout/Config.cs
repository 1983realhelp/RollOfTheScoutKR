using System.Collections.Generic;
using BepInEx.Configuration;

namespace RollOfTheScout
{
    
    /// <summary>
    /// 모든 조정 가능한 설정입니다. 호스트(방장)의 설정 파일만 유효하며,
    /// 다른 플레이어는 이 모드를 설치하더라도 설정이 적용되지 않습니다.
    ///
    /// 중영문 병기: 설정 파일은 게임 언어와 관계없이 항상 영어와 중국어를 함께 표시합니다.
    /// Section / Key는 <see cref="ConfigLocalization"/>에서
    /// 「영어 먼저, 중국어 다음」 순서로 생성합니다.
    /// Description은 「영어 한 줄 + 중국어 한 줄」 형식입니다.
    /// Section / Key를 이렇게 표시하는 이유는 PEAKLib.ModConfig가
    /// 게임 내 설정 화면에서 실제로 「Section(분류 탭)」과 「Key(항목 이름)」를 표시하기 때문입니다.
    /// 설정 파일은 플러그인 자체의 <c>com.peakmodding.RollOfTheScout.cfg</c>로 고정됩니다.
    /// PEAKLib.ModConfig는 각 플러그인의 plugin.Config만 읽어 설정 항목을 불러오기 때문에
    /// 반드시 이 방식을 사용해야 합니다.
    /// ⚠ 구조가 변경되면 <c>Plugin.ResetOutdatedConfig</c>가 기존 cfg를 자동으로 백업하고
    /// 새로 생성합니다(ConfigRevision 참고).
    /// </summary>
    public static class ModConfig
    {
        public static GeneralConfig General { get; private set; } = new GeneralConfig();
        public static ExplorerConfig Explorer { get; private set; } = new ExplorerConfig();
        public static LeaderConfig Leader { get; private set; } = new LeaderConfig();
        public static LogisticianConfig Logistician { get; private set; } = new LogisticianConfig();
        public static DoctorConfig Doctor { get; private set; } = new DoctorConfig();
        public static AssassinConfig Assassin { get; private set; } = new AssassinConfig();
        public static PandoraConfig Pandora { get; private set; } = new PandoraConfig();
        public static NecromancerConfig Necromancer { get; private set; } = new NecromancerConfig();
        public static MConfig M { get; private set; } = new MConfig();
        public static SavageConfig Savage { get; private set; } = new SavageConfig();
        public static ScoutConfig Scout { get; private set; } = new ScoutConfig();
        public static StandardBearerConfig StandardBearer { get; private set; } = new StandardBearerConfig();
        public static DancerConfig Dancer { get; private set; } = new DancerConfig();
        public static DaihaoConfig Daihao { get; private set; } = new DaihaoConfig();
        public static SaintConfig Saint { get; private set; } = new SaintConfig();
        public static MageConfig Mage { get; private set; } = new MageConfig();
        public static ChallengerConfig Challenger { get; private set; } = new ChallengerConfig();
        public static MasterChefConfig MasterChef { get; private set; } = new MasterChefConfig();
        public static CookConfig Cook { get; private set; } = new CookConfig();
        public static PacifistConfig Pacifist { get; private set; } = new PacifistConfig();
        public static HamsterConfig Hamster { get; private set; } = new HamsterConfig();
        public static FirefighterConfig Firefighter { get; private set; } = new FirefighterConfig();
        public static NarcissistConfig Narcissist { get; private set; } = new NarcissistConfig();
        public static LoneWolfConfig LoneWolf { get; private set; } = new LoneWolfConfig();
        public static GunnerConfig Gunner { get; private set; } = new GunnerConfig();
        public static BandConfig Band { get; private set; } = new BandConfig();
        public static MilesSoulConfig MilesSoul { get; private set; } = new MilesSoulConfig();
        public static QuConfig Qu { get; private set; } = new QuConfig();
        public static AstronautConfig Astronaut { get; private set; } = new AstronautConfig();
        public static LangwangConfig Langwang { get; private set; } = new LangwangConfig();
        public static ProgrammerConfig Programmer { get; private set; } = new ProgrammerConfig();
        public static ChaosEndermanConfig ChaosEnderman { get; private set; } = new ChaosEndermanConfig();
        public static GargoyleConfig Gargoyle { get; private set; } = new GargoyleConfig();
        public static AlchemistConfig Alchemist { get; private set; } = new AlchemistConfig();
        public static TricksterConfig Trickster { get; private set; } = new TricksterConfig();

        /// <summary>本次实际使用的配置文件（= 插件自身的 Config；PEAKLib.ModConfig 据此枚举配置项）。</summary>
        internal static ConfigFile File { get; private set; }

        /// <summary>各 Section 在绑定时的出现顺序（用于把 BepInEx 排序后的 .cfg 板块顺序修正回业务顺序）。</summary>
        internal static List<string> SectionOrder { get; } = new List<string>();

        public static void Initialize(ConfigFile config)
        {
            File = config;

            // 먼저 게임 언어를 확인하여 Section / Key / Description의 표시 언어를 결정한 뒤 설정을 바인딩합니다.
            // ⚠ 반드시 BepInEx가 전달한 플러그인 설정 파일(plugin.Config) 자체를 사용해야 합니다.
            //   PEAKLib.ModConfig는 Chainloader.PluginInfos에 등록된 각 플러그인의 Instance.Config만
            //   열거하여 게임 내 설정 화면을 생성합니다.
            //   별도로 생성한 ConfigFile은 검색되지 않으므로 설정 항목을 읽어올 수 없습니다.
            //   따라서 이 모드는 com.peakmodding.RollOfTheScout.cfg 설정 파일 하나만 사용하며,
            //   파일에 저장되는 내용의 언어는 게임 언어에 따라 달라집니다.
            ConfigLocalization.DetectLanguage();

            General.Initialize(config);
            Explorer.Initialize(config);
            Leader.Initialize(config);
            Logistician.Initialize(config);
            Doctor.Initialize(config);
            Assassin.Initialize(config);
            Pandora.Initialize(config);
            Necromancer.Initialize(config);
            M.Initialize(config);
            Savage.Initialize(config);
            Scout.Initialize(config);
            StandardBearer.Initialize(config);
            Dancer.Initialize(config);
            Daihao.Initialize(config);
            Saint.Initialize(config);
            Mage.Initialize(config);
            Challenger.Initialize(config);
            MasterChef.Initialize(config);
            Cook.Initialize(config);
            Pacifist.Initialize(config);
            Hamster.Initialize(config);
            Firefighter.Initialize(config);
            Narcissist.Initialize(config);
            LoneWolf.Initialize(config);
            Gunner.Initialize(config);
            Band.Initialize(config);
            MilesSoul.Initialize(config);
            Qu.Initialize(config);
            Astronaut.Initialize(config);
            Langwang.Initialize(config);
            Programmer.Initialize(config);
            ChaosEnderman.Initialize(config);
            Gargoyle.Initialize(config);
            Alchemist.Initialize(config);
            Trickster.Initialize(config);

             // 최초 실행 또는 새 설정 항목이 추가된 경우 즉시 파일에 저장하여
            // {GUID}.cfg 파일이 반드시 생성되도록 합니다. 그래야 ModConfig가 읽을 파일을 찾을 수 있습니다.
            config.Save();

            // BepInEx는 파일을 저장할 때 Section 이름을 기준으로 정렬합니다.
            // 중국어 항목은 유니코드 코드 포인트 순서로 정렬되어 원래의 분류 순서가 바뀔 수 있습니다.
            // 여기서는 바인딩할 때 기록한 순서에 따라 분류 순서를 원래 업무 순서로 복원합니다.
            // (일반 → 개척자 → 리더 → … → 프로그래머)
            ConfigFileOrder.Apply(config, SectionOrder);
        }

        /// <summary>
        /// 현지화된 <c>config.Bind</c> 메서드입니다.
        /// 현재 언어에 맞게 Section / Key / Description을 변환한 뒤 설정을 바인딩합니다.
        /// 중국어 환경에서는 전달받은 중국어 원문을 그대로 사용합니다.
        /// 영어 환경에서는 영어 분류명 / 소문자 연결 형식의 키 / 영어 설명을 사용합니다.
        /// (번역표는 <see cref="ConfigLocalization"/>을 참고하며,
        /// 번역표에 없는 항목은 중국어 원문으로 자동 대체됩니다.)
        /// </summary>
        private static ConfigEntry<T> BindL<T>(ConfigFile config, string zhSection, string zhKey,
            T defaultValue, string zhDescription)
        {
            string section = ConfigLocalization.Section(zhSection);
            if (!SectionOrder.Contains(section)) SectionOrder.Add(section);   // 분류 항목의 원래 순서를 기록합니다.
            return config.Bind(
                section,
                ConfigLocalization.Key(zhSection, zhKey),
                defaultValue,
                ConfigLocalization.Desc(zhSection, zhKey, zhDescription));
        }

        public class GeneralConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<bool> RandomAssign { get; private set; }
            public ConfigEntry<bool> LogisticianCookBond { get; private set; }
            public ConfigEntry<float> LogisticianCookBondBoost { get; private set; }
            public ConfigEntry<float> PollInterval { get; private set; }
            public ConfigEntry<string> ClassListKey { get; private set; }
            public ConfigEntry<string> ClassListMode { get; private set; }
            public ConfigEntry<bool> MageEffectNotify { get; private set; }
            public ConfigEntry<bool> DisplaySync { get; private set; }
            public ConfigEntry<bool> NamePrefix { get; private set; }
            public ConfigEntry<bool> ReclassEnabled { get; private set; }
            public ConfigEntry<string> ReclassItem { get; private set; }
            public ConfigEntry<int> ReclassCount { get; private set; }
            public ConfigEntry<bool> ReclassEmoteEnabled { get; private set; }
            public ConfigEntry<string> ReclassEmoteName { get; private set; }
            public ConfigEntry<bool> NightHeatEnabled { get; private set; }
            public ConfigEntry<float> NightHeatIntervalSeconds { get; private set; }
            public ConfigEntry<float> NightHeatAmount { get; private set; }
            public ConfigEntry<bool> HalloweenPumpkinHat { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "通用", "启用模组", true,
    "모드 전체 사용 여부입니다. 비활성화하면 호스트가 직업을 배정하지 않으며 어떤 직업 효과도 적용하지 않습니다.");

RandomAssign = BindL(config, "通用", "随机分配职业", true,
    "호스트가 직업을 무작위로 배정할지 여부입니다. true = 가중치에 따라 무작위 배정(직업 선택 화면 없음), false = 직업 순서대로 차례로 배정합니다.");

LogisticianCookBond = BindL(config, "通用", "羁绊-后勤炊事员", true,
    "「후방 지원병 + 요리사」 숨겨진 시너지 효과를 활성화할지 여부입니다.\n" +
    "활성화하면 이번 게임에 후방 지원병이 1명 이상 있을 경우, 이후 플레이어가 요리사로 배정될 확률이 증가합니다.\n" +
    "요리사가 1명 이상 있을 경우에는 이후 플레이어가 후방 지원병으로 배정될 확률이 증가합니다.\n" +
    "각 방향의 보너스는 한 번만 적용되며 같은 직업이 늘어나도 중첩되지 않습니다. 게임 시작 후 참가하거나 직업을 변경해도 적용됩니다. 기본값은 활성화입니다.");

LogisticianCookBondBoost = BindL(config, "通用", "羁绊-后勤炊事员-提升", 0.5f,
    "「후방 지원병 + 요리사」 시너지의 직업 배정 가중치 증가 비율입니다. (0.5 = 50% 증가, 가중치 × 1.5) 기본값은 0.5입니다.\n" +
    "「직업 무작위 배정」이 true일 때만 적용됩니다. 0으로 설정하면 보너스가 비활성화됩니다.");

PollInterval = BindL(config, "通用", "状态轮询间隔", 0.5f,
    "호스트가 플레이어 상태를 확인하는 간격(초)입니다. 「식욕 이상 / 고소공포증 / 공감」 상태를 지속적으로 확인하는 데 사용됩니다. 권장값은 0.25~1.0입니다.");

ClassListKey = BindL(config, "通用", "职业显示-按键", "Tab",
    "호스트 화면에 현재 직업 배정 현황을 표시할 때 사용할 키입니다.\n" +
    "Unity KeyCode 이름을 입력하세요. 예: Tab, F1, LeftAlt, BackQuote, Mouse2.\n" +
    "주의: 모드를 설치하지 않은 클라이언트에게는 표시되지 않으며, 방장 본인의 화면에만 표시됩니다.");

ClassListMode = BindL(config, "通用", "职业显示-模式", "1",
    "직업 배정 현황 패널의 표시 방식입니다. (1 / 2 / 3)\n" +
    "1 = 키를 누르고 있는 동안 표시하고, 놓으면 즉시 숨깁니다.\n" +
    "2 = 키를 한 번 누르면 표시되고 5초 후 자동으로 숨깁니다.\n" +
    "3 = 키를 누를 때마다 표시와 숨김을 전환합니다.\n" +
    "기본값은 1입니다. 이전 버전의 설정값도 계속 지원합니다.");
               
MageEffectNotify = BindL(config, "通用", "法师效果提示", true,
    "호스트 화면 왼쪽 상단 알림 영역에 마법사가 효과를 발동할 때마다 어떤 효과가 발동했는지 표시할지 여부입니다.\n" +
    "기본값은 true입니다. 알림은 「마법사: XXX 발동 【강화】」와 같은 형식으로 표시되며, 왼쪽 상단에 약 8초간 표시됩니다.\n" +
    "알림은 호스트(방장) 본인의 화면에만 표시됩니다. 모드를 설치하지 않은 클라이언트에서는 볼 수 없습니다.\n" +
    "클라이언트가 보조 모드 com.peakmodding.RollOfTheScoutClient를 설치했다면 아래의 「직업 표시-네트워크 동기화」 설정을 참고하세요.");

DisplaySync = BindL(config, "通用", "职业显示-网络同步", true,
    "「직업 배정 현황」과 「직업 효과 알림」을 보조 모드 com.peakmodding.RollOfTheScoutClient를 설치한 클라이언트에도 전송할지 여부입니다.\n" +
    "클라이언트는 자신의 화면에서 해당 정보를 확인할 수 있습니다.\n" +
    "작동 방식: 호스트가 Photon 사용자 지정 이벤트(코드 197)를 통해 직업 현황을 주기적으로 전송하고, 알림이 발생할 때마다 해당 알림 문구도 전송합니다.\n" +
    "보조 모드를 설치하지 않은 클라이언트에는 아무런 영향이 없습니다. 수신한 정보는 무시되므로 기존처럼 모드 설치 없이 게임에 참여할 수 있습니다.\n" +
    "기본값은 true입니다. false로 설정하면 네트워크 전송이 완전히 중단되며, 클라이언트에서는 직업 표시를 볼 수 없습니다.");

NamePrefix = BindL(config, "通用", "头顶职业前缀", false,
    "플레이어 머리 위에 표시되는 이름을 「【직업】닉네임」 형식으로 변경할지 여부입니다. 예: 「Rhys」 → 「【개척자】Rhys」.\n" +
    "「【직업】」 부분은 해당 플레이어가 게임에 입장할 때의 캐릭터 색상으로 표시되며, 닉네임은 기존 게임의 색상을 유지합니다.\n" +
    "⚠ 기본값은 비활성화입니다. 이 기능은 「머리 위 이름 갱신 패치」를 통해 매 프레임 모든 플레이어의 이름을 수정합니다. AlwaysDisplayPlayerName과 같은 다른 머리 위 이름 표시 모드도 함께 설치되어 있다면 매 프레임 서로의 텍스트를 덮어써 심각한 프레임 저하가 발생할 수 있습니다.\n" +
    "⚠ 머리 위 이름은 각 클라이언트에 로컬로 표시되는 UI이므로, 이 설정은 본인 화면에 보이는 이름에만 영향을 줍니다.\n" +
    "   · 호스트: 현재 게임의 직업 기록에 저장된 직업을 표시합니다.\n" +
    "   · 본 모드 또는 보조 모드를 설치한 클라이언트: 호스트가 전송한 직업을 표시합니다. 「직업 표시-네트워크 동기화」 설정을 참고하세요.\n" +
    "   · 어떤 모드도 설치하지 않은 클라이언트: 직업 접두사가 표시되지 않고 기존 닉네임만 표시됩니다.\n" +
    "기본값은 false(비활성화)입니다.");

ReclassEnabled = BindL(config, "通用", "转职-启用", true,
    "전직 시스템의 전체 활성화 여부입니다. true이면 플레이어가 아래의 「전직-발동 아이템」을 사용해 직업을 변경할 수 있으며, false이면 전직 기능이 완전히 비활성화됩니다.\n" +
    "전직 시 현재 정원이 가득 차지 않은 다른 직업 중에서 가중치에 따라 무작위로 새 직업이 배정됩니다.\n" +
    "플레이어 한 명이 한 게임에서 전직에 성공할 수 있는 최대 횟수는 아래의 「전직-횟수」 설정으로 결정됩니다.\n" +
    "전직 가능한 직업이 없으면(다른 직업의 정원이 모두 찬 경우) 전직이 발동하지 않으며 횟수도 소모되지 않습니다.");

ReclassItem = BindL(config, "通用", "转职-触发物品", "Mushroom Glow",
    "어떤 아이템을 사용하면 전직이 발동할지 지정합니다. 아이템의 프리팹 이름을 입력하세요. 기본값은 Mushroom Glow(기묘한 버섯)입니다.\n" +
    "잘못된 이름을 입력하거나 비워 두면 전직 기능이 발동하지 않습니다.");

ReclassCount = BindL(config, "通用", "转职-次数", 1,
    "플레이어 한 명이 한 게임에서 전직에 성공할 수 있는 최대 횟수입니다. 기본값은 1입니다.\n" +
    "전직에 성공할 때마다 1회가 소모됩니다. 전직 가능한 직업이 없으면 횟수는 소모되지 않습니다.\n" +
    "0으로 설정하면 전직 기능이 비활성화됩니다. 횟수는 매 게임 시작 시 초기화됩니다.");

ReclassEmoteEnabled = BindL(config, "通用", "转职-表情启用", false,
    "플레이어가 「전직-표정」을 사용해 전직할 수 있도록 허용할지 여부입니다. 기본값은 비활성화입니다.\n" +
    "활성화하면 플레이어 본인이 지정된 표정을 실행하는 즉시 전직에 성공합니다. 효과는 「전직-발동 아이템」을 사용하는 것과 완전히 동일합니다.\n" +
    "아이템을 통한 전직과 표정을 통한 전직은 위의 「전직-횟수」를 공유하며, 전직에 성공할 때마다 1회가 소모됩니다.\n" +
    "플레이어가 살아 있고, 기절하거나 사망한 상태가 아닐 때만 발동합니다. 호스트가 직업 효과로 강제로 재생하는 표정은 전직을 발동시키지 않습니다.\n" +
    "주의: 「안 돼 안 돼」 표정은 자주 사용하는 의사소통 표정이므로, 한 게임에서 단 한 번뿐인 전직 기회를 실수로 소모하지 않도록 기본적으로 비활성화되어 있습니다.");

ReclassEmoteName = BindL(config, "通用", "转职-表情", "A_Scout_Emote_Nono",
    "전직을 발동시킬 표정을 지정합니다. 기본 게임 애니메이션 이름을 입력하세요. 기본값은 A_Scout_Emote_Nono(「안 돼 안 돼」)입니다.\n" +
    "대소문자를 구분하지 않습니다. 비워 두면 표정을 통한 전직이 발동하지 않습니다.\n" +
    "직업 효과와 충돌하지 않도록 춤, 백플립, 죽은 척 등 호스트가 강제로 재생할 수 있는 표정은 지정할 수 없습니다.\n" +
    "(A_Scout_Emote_Dance / Dance1 / Dance2 / BackFlip / PlayDead) 해당 표정을 지정하면 표정 전직 기능이 자동으로 비활성화됩니다.");

NightHeatEnabled = BindL(config, "通用", "夜晚抵消寒冷", true,
    "「천계 5단계 이상 난이도」에서 밤에 발생하는 추위를 상쇄할지 여부입니다. 밤에는 5초마다 추위가 2.5씩 증가합니다.\n" +
    "작동 방식: 해당 추위 효과는 원래 각 플레이어의 클라이언트에서 개별적으로 계산되므로 호스트가 직접 비활성화할 수 없습니다.\n" +
    "따라서 호스트가 살아 있는 모든 플레이어에게 주기적으로 「열기」 효과를 부여합니다. 기본 게임에서는 열기와 추위가 서로 상쇄됩니다.\n" +
    "밤 시간이며, 천계 난이도가 5 이상이거나 사용자 지정 게임에서 추운 밤이 활성화되어 있고, 아직 3개의 체크포인트를 모두 통과하지 않았을 때만 작동합니다. 적용 조건은 기본 게임과 동일합니다.\n" +
    "기본값은 true(활성화)입니다. false로 설정하면 기본 게임의 밤 추위가 다시 적용됩니다.");

NightHeatIntervalSeconds = BindL(config, "通用", "夜晚抵消寒冷-间隔", 5f,
    "「열기」 효과를 몇 초 간격으로 부여할지 설정합니다. 기본값은 5초이며, 기본 게임의 밤 추위 누적 주기에 맞춰져 있습니다.\n" +
    "0 또는 음수로 설정하면 이 효과가 비활성화됩니다.");

NightHeatAmount = BindL(config, "通用", "夜晚抵消寒冷-量", 0.025f,
    "한 번에 부여하는 「열기」 효과의 양입니다. (0.025 = 추위 2.5에 해당하는 양)\n" +
    "기본값은 0.025입니다. 밤에는 기본 게임에서 5초마다 추위가 2.5씩 증가하므로 이 값으로 추위를 완전히 상쇄할 수 있습니다.\n" +
    "다른 추위 효과도 함께 적용되는 경우 값을 적절히 높일 수 있습니다.");

HalloweenPumpkinHat = BindL(config, "通用", "万圣节-南瓜头", false,
    "할로윈 이스터 에그입니다. 활성화하면 공항 대기실, 중간 참가자, 퇴장 후 재접속한 플레이어를 포함해 방 안의 모든 플레이어의 모자가 강제로 호박 모자로 변경됩니다. (모자 번호 27)\n" +
    "비활성화하면 각 플레이어의 원래 모자로 복원됩니다.\n" +
    "활성화와 비활성화 전환에는 60초의 내부 재사용 대기시간이 있습니다. 대기시간 중 변경한 설정은 무시되며 대기시간이 끝난 뒤 자동으로 적용되지 않습니다.\n" +
    "대기시간 중 설정을 변경했다면 대기시간이 끝난 후 다시 전환해야 합니다.\n" +
    "플레이어가 「어깨 으쓱」 표정(A_Scout_Emote_Shrug)을 실행하면 원래 모자와 호박 모자 사이를 전환할 수 있습니다.\n" +
    "각 플레이어의 모자 전환에는 30초의 내부 재사용 대기시간이 적용됩니다. 대기시간 중에는 아무런 검사나 판단도 하지 않으며, 대기시간이 끝난 뒤 자동으로 실행되지 않습니다.\n" +
    "호스트에서만 적용됩니다. 기본값은 false(비활성화)입니다.");

            }
        }

        public class ExplorerConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<int> BackpackItemCount { get; private set; }
            public ConfigEntry<int> RopeSpoolWeight { get; private set; }
            public ConfigEntry<int> ClimbingSpikeWeight { get; private set; }
            public ConfigEntry<int> ScoutCookiesWeight { get; private set; }
            public ConfigEntry<int> ChainShooterWeight { get; private set; }
            public ConfigEntry<int> RescueHookWeight { get; private set; }
            public ConfigEntry<int> AntiZookaWeight { get; private set; }
            public ConfigEntry<float> HungerIntervalSeconds { get; private set; }
            public ConfigEntry<float> HungerPerTick { get; private set; }
            public ConfigEntry<float> SprintIntervalSeconds { get; private set; }
            public ConfigEntry<float> DrowsyClearAmount { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, ConfigLocalization.ExplorerSection, "启用职业", true, "개척자 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, ConfigLocalization.ExplorerSection, "最大人数", 1,
                    "개척자로 배정할 수 있는 최대 플레이어 수입니다. 0으로 설정하면 제한이 없습니다.");
                MinPlayers = BindL(config, ConfigLocalization.ExplorerSection, "最小人数", 0,
                    "개척자로 배정할 최소 플레이어 수입니다. 플레이어 수가 부족하면 이 직업을 우선 배정합니다.");
                Weight = BindL(config, ConfigLocalization.ExplorerSection, "抽取权重", 10, "무작위 직업 배정에서 개척자가 선택될 가중치입니다.");
                BackpackItemCount = BindL(config, ConfigLocalization.ExplorerSection, "背包物品数", 4,
                    "개척: 새 구역에 진입할 때 플레이어에게 직접 장착되는 배낭에 넣을 아이템 수입니다. 배낭 용량은 4개입니다.\n" +
                    "아래 아이템 목록에서 가중치에 따라 각각 독립적으로 무작위 추첨하며, 같은 아이템이 중복될 수 있습니다.");
                RopeSpoolWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-绳索", 10, "아이템 추첨 가중치: 로프(RopeSpool).");
                ClimbingSpikeWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-岩钉", 7, "아이템 추첨 가중치: 등반용 스파이크(ClimbingSpike).");
                ScoutCookiesWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-童军饼干", 2, "아이템 추첨 가중치: 정찰병 쿠키(ScoutCookies).");
                ChainShooterWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-锁链发射器", 2, "아이템 추첨 가중치: 체인 슈터(ChainShooter).");
                RescueHookWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-救援抓钩", 2, "아이템 추첨 가중치: 구조용 갈고리(RescueHook).");
                AntiZookaWeight = BindL(config, ConfigLocalization.ExplorerSection, "物品权重-反重力炮", 1, "아이템 추첨 가중치: 안티 주카(AntiZooka).");
                HungerIntervalSeconds = BindL(config, ConfigLocalization.ExplorerSection, "高代谢-饥饿间隔", 20f,
                    "초고속 대사: 개척자에게 몇 초마다 허기를 부여할지 설정합니다. 기본값은 20초입니다.\n" +
                    "허기는 즉시 적용되며 기본 게임의 허기 누적값을 초기화합니다. 따라서 기본 게임의 자연적인 허기 증가를 덮어씁니다.");
                HungerPerTick = BindL(config, ConfigLocalization.ExplorerSection, "高代谢-每次饥饿", 0.025f,
                    "초고속 대사: 한 번 허기를 부여할 때 증가하는 양입니다. 0.025는 화면에 표시되는 2.5점이며 엔진에서 유효한 최소 단위입니다.");
                SprintIntervalSeconds = BindL(config, ConfigLocalization.ExplorerSection, "高代谢-加速间隔", 40f,
                    "초고속 대사: 개척자에게 몇 초마다 질주 효과를 부여할지 설정합니다. 기본값은 40초입니다.\n" +
                    "질주 효과는 개척자가 에너지 음료를 마시는 방식으로 적용됩니다. 지속 시간은 게임 내 에너지 음료 자체의 효과에 따라 결정되며 약 10초입니다.\n" +
                    "호스트만 모드를 설치한 경우 지속 시간을 변경할 수 없습니다. 실제 값은 로그에 출력됩니다.");
                DrowsyClearAmount = BindL(config, ConfigLocalization.ExplorerSection, "高代谢-加速后清除困倦", 0.25f,
                    "초고속 대사: 질주 효과가 끝날 때 개척자의 졸음을 제거하는 양입니다. 0.25는 25점입니다.\n" +
                    "에너지 음료의 질주 효과가 끝날 때 발생하는 졸음을 상쇄합니다. 0으로 설정하면 비활성화됩니다.");
            }
        }

        public class LeaderConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> InspireIntervalSeconds { get; private set; }
            public ConfigEntry<float> InspireRadius { get; private set; }
            public ConfigEntry<float> InspireExtraStamina { get; private set; }
            public ConfigEntry<float> InspireHungerAmount { get; private set; }
            public ConfigEntry<float> InspireHealAmount { get; private set; }
            public ConfigEntry<float> InspireDrowsyIntervalSeconds { get; private set; }
            public ConfigEntry<float> InspireDrowsyRadius { get; private set; }
            public ConfigEntry<float> InspireDrowsyClearAmount { get; private set; }
            public ConfigEntry<float> InitCurseAmount { get; private set; }
            public ConfigEntry<float> InitPetrifyAmount { get; private set; }
            public ConfigEntry<float> InitExtraStamina { get; private set; }
            public ConfigEntry<float> CursePerDeath { get; private set; }
            public ConfigEntry<float> PetrifyPerDeath { get; private set; }
            public ConfigEntry<float> CurseReducePerAlive { get; private set; }
            public ConfigEntry<bool> CurseReduceIncludeLeader { get; private set; }
            public ConfigEntry<float> MoraleCurseAmount { get; private set; }
            public ConfigEntry<float> MoraleExtraStamina { get; private set; }
            public ConfigEntry<float> MoralePetrifyAmount { get; private set; }
            public ConfigEntry<int> DivineExtraMystical { get; private set; }
            public ConfigEntry<string> DivineItemPool { get; private set; }
            public ConfigEntry<int> RevivePetrifyCap { get; private set; }

            public void Initialize(ConfigFile config)
            {
                
                Enabled = BindL(config, "领袖", "启用职业", true,
                    "지도자 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "领袖", "最大人数", 1,
                    "지도자를 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
                MinPlayers = BindL(config, "领袖", "最小人数", 0,
                    "지도자를 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다. 기본값은 0(강제 배정 안 함)입니다.");
                Weight = BindL(config, "领袖", "抽取权重", 10,
                    "무작위 직업 배정 시 지도자가 선택될 가중치입니다.");
                InspireIntervalSeconds = BindL(config, "领袖", "号召-触发间隔", 180f,
                    "지도자의 사기 진작: 자동 발동 간격(초)입니다. 기본값은 180초(3분)입니다.\n" +
                    "발동할 때마다 범위 안의 모든 플레이어(지도자 본인 포함)에게 추가 체력을 부여하고 허기와 부상을 회복합니다.");
                InspireRadius = BindL(config, "领袖", "号召-作用半径", 30f,
                    "지도자의 사기 진작: 효과가 적용되는 범위(미터)입니다.");
                InspireExtraStamina = BindL(config, "领袖", "号召-额外体力", 0.25f,
                    "지도자의 사기 진작: 추가 체력량입니다. 0.25는 25점을 의미합니다.");
                InspireHungerAmount = BindL(config, "领袖", "号召-恢复饥饿", 0.1f,
                    "지도자의 사기 진작: 회복되는 허기량입니다. 0.1은 10점을 의미합니다.");
                InspireHealAmount = BindL(config, "领袖", "号召-恢复损伤", 0.05f,
                    "지도자의 사기 진작: 발동할 때마다 범위 안의 모든 플레이어(지도자 본인 포함)가 회복하는 부상량입니다. 0.05는 5점을 의미하며, 0으로 설정하면 비활성화됩니다.");
                InspireDrowsyIntervalSeconds = BindL(config, "领袖", "号召-困倦间隔", 60f,
                    "지도자의 사기 진작 - 각성: 별도로 계산되는 졸음 제거 간격(초)입니다. 기본값은 60초(1분)입니다.\n" +
                    "위의 '사기 진작 발동 간격'과 독립적으로 작동합니다. 체력·허기·부상은 3분마다, 졸음은 1분마다 회복됩니다.");
                InspireDrowsyRadius = BindL(config, "领袖", "号召-困倦半径", 20f,
                    "지도자의 사기 진작 - 각성: 효과가 적용되는 범위(미터)입니다. 기본값은 20입니다.");
                InspireDrowsyClearAmount = BindL(config, "领袖", "号召-清除困倦", 0.30f,
                    "지도자의 사기 진작 - 각성: 발동할 때마다 범위 안의 모든 플레이어(지도자 본인 포함)의 졸음을 제거하는 양입니다. 0.30은 30점을 의미합니다.");
                InitCurseAmount = BindL(config, "领袖", "宿命-初始诅咒", 0.20f,
                    "운명: 게임 시작 시 적용되는 초기 저주 수치입니다. 0.20은 20점을 의미합니다.");
                InitPetrifyAmount = BindL(config, "领袖", "宿命-初始石化", 0.20f,
                    "운명: 게임 시작 시 적용되는 초기 석화 수치입니다. 0.20은 20점을 의미합니다.");
                InitExtraStamina = BindL(config, "领袖", "宿命-初始额外体力", 0.30f,
                    "운명: 게임 시작 시 적용되는 초기 추가 체력입니다. 0.30은 30점을 의미합니다.");
                CursePerDeath = BindL(config, "领袖", "圣洁-每死亡者诅咒", 0.05f,
                    "성스러움: 고대 조각상을 사용할 때 사망한 플레이어 1명당 지도자에게 추가되는 저주 수치입니다. 0.05는 5점을 의미합니다.");
                PetrifyPerDeath = BindL(config, "领袖", "圣洁-每死亡者石化", 0.10f,
                    "성스러움: 고대 조각상을 사용할 때 사망한 플레이어 1명당 지도자에게 추가되는 석화 수치입니다. 0.10은 10점을 의미합니다.");
                CurseReducePerAlive = BindL(config, "领袖", "圣洁-每存活者消除诅咒", 0.025f,
                    "성스러움: 고대 조각상을 사용할 때 생존한 플레이어 1명당 지도자의 저주가 감소하는 수치입니다. 0.025는 2.5점을 의미합니다.\n" +
                    "지도자 본인을 생존 인원에 포함할지는 아래 '성스러움-생존 인원에 지도자 포함' 설정으로 결정합니다.\n" +
                    "주의: 게임 상태값의 최소 변화 단위는 0.025(STATUS_INCREMENT)입니다. 이보다 작은 값은 적용되지 않습니다.\n" +
                    "0.025(화면 표시 기준 2.5점)가 엔진에서 허용하는 최소 유효 변화량입니다.");
                CurseReduceIncludeLeader = BindL(config, "领袖", "圣洁-存活计数含领袖", false,
                    "성스러움: 생존 플레이어 수를 계산할 때 지도자 본인도 포함할지 설정합니다.\n" +
                    "false(기본값) = 지도자 본인 제외, true = 지도자 본인 포함(지도자가 생존해 있으면 저주가 한 번 더 감소합니다).");
                MoraleCurseAmount = BindL(config, "领袖", "士气-诅咒", 0.10f,
                    "사기: 지도자가 사망하면 생존한 각 플레이어에게 적용되는 저주 수치입니다. 0.10은 10점을 의미하며, 지도자가 부활하면 같은 양만큼 제거됩니다.");
                MoraleExtraStamina = BindL(config, "领袖", "士气-额外体力", 0.30f,
                    "사기: 지도자가 사망하면 생존한 각 플레이어에게 부여되는 추가 체력입니다. 0.30은 30점을 의미합니다.");
                MoralePetrifyAmount = BindL(config, "领袖", "士气-石化", 0.10f,
                    "사기: 지도자가 사망하면 생존한 각 플레이어에게 적용되는 석화 수치입니다. 0.10은 10점을 의미하며, 지도자가 부활하면 같은 양만큼 제거됩니다.\n" +
                    "또한 지도자가 사망하면 생존한 플레이어들은 약 10초 동안 지속되는 가속 효과(에너지 음료 효과)를 한 번 받습니다.");
                DivineExtraMystical = BindL(config, "领袖", "神启-额外神秘物品", 1,
                    "신의 계시: 모든 플레이어가 생존한 상태에서 고대 조각상을 사용할 경우 지도자에게 추가로 지급되는 신비 아이템의 수량입니다.\n" +
                    "우선 지도자의 인벤토리 3칸 중 빈 슬롯에 직접 지급합니다. 모든 슬롯이 가득 차 있으면 모닥불 근처에 아이템이 생성되며, 굴러 떨어지지 않도록 고정됩니다. 0으로 설정하면 비활성화됩니다.");
                DivineItemPool = BindL(config, "领袖", "神启-物品池",
                    "BookOfBones,PandorasBox,ScoutEffigy,Lantern_Faerie,Bugle_Magic,Cure-All," +
                    "RitualDagger,AntiZooka,Anti-Rope Spool,RopeShooterAnti,AncientIdol,Cursed Skull",
                    "신의 계시: 추가 신비 아이템을 추첨할 수 있는 허용 목록입니다. 영어 쉼표로 구분된 아이템 프리팹 이름을 입력합니다. 목록에서 동일한 확률로 무작위 선택합니다.\n" +
                    "기본 목록에는 실제로 구현된 신비 아이템만 포함되어 있습니다. 비워두면 기본 게임의 Mystical 태그를 기준으로 아이템을 선택합니다.\n" +
                    "이 방식은 ClimbingChalk처럼 아직 구현되지 않은 아이템도 포함할 수 있으므로 비워두지 않는 것을 권장합니다.");
                RevivePetrifyCap = BindL(config, "领袖", "复活继承-石化上限", 90,
                    "지도자가 부활할 때 사망 순간의 석화 수치를 이어받습니다. 단, 설정한 값까지만 이어받습니다(0~100).\n" +
                    "예: 사망 시 석화 100 → 부활 후 석화 90, 사망 시 석화 20 → 부활 후 석화 20.\n" +
                    "석화가 최대치인 상태로 사망한 뒤 부활하자마자 다시 최대치가 되어 무한 사망하는 상황을 방지하기 위한 상한입니다.");

            }
        }

        public class LogisticianConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> AirdropIntervalSeconds { get; private set; }
            public ConfigEntry<int> AirdropCount { get; private set; }
            public ConfigEntry<string> AirdropPool { get; private set; }
            public ConfigEntry<string> AirdropBlacklist { get; private set; }
            public ConfigEntry<int> InitialBackpacks { get; private set; }
            public ConfigEntry<int> BackpackWeight { get; private set; }
            public ConfigEntry<int> JetpackWeight { get; private set; }
            public ConfigEntry<float> InitCurseAmount { get; private set; }
            public ConfigEntry<float> InitPetrifyAmount { get; private set; }
            public ConfigEntry<int> RevivePetrifyFixed { get; private set; }
       
            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "后勤", "启用职业", true,
                    "보급관 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "后勤", "最大人数", 1,
                    "보급관을 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
                MinPlayers = BindL(config, "后勤", "最小人数", 0,
                    "보급관을 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
                Weight = BindL(config, "后勤", "抽取权重", 10,
                    "무작위 직업 배정 시 보급관이 선택될 가중치입니다.");
                AirdropIntervalSeconds = BindL(config, "后勤", "空投-触发间隔", 90f,
                    "긴급 공수: 아이템을 자동 지급하는 간격(초)입니다. 기본값은 90초(1분 30초)입니다.");
                AirdropCount = BindL(config, "后勤", "空投-每次数量", 1,
                    "긴급 공수: 한 번 발동할 때 지급하는 아이템의 수량입니다.");
                AirdropPool = BindL(config, "后勤", "空投-物品池",
                    "RopeSpool,ClimbingSpike,Lantern,Torch,Parasol,Flare,RescueHook,Glider,Parachute,RopeShooter,ChainShooter,PortableStovetopItem,Balloon,BalloonBunch,Antidote,AloeVera,Heat Pack,Sunscreen,Bandages,MedicinalRoot,FirstAidKit," +
                    "ScoutCookies,Energy Drink,Sports Drink,Compass,Pirate Compass,Guidebook,Binoculars,Candle,Frisbee,Stone,ScoutCannonItem,BingBong",
                    "긴급 공수: 지급 가능한 아이템의 프리팹 이름 목록입니다(영문 쉼표로 구분).\n" +
                    "비워두면 금지 목록에 포함되지 않은 모든 아이템을 사용합니다.\n" +
                    "이름에 공백이 포함된 경우 원래 이름을 그대로 유지해야 합니다(예: Energy Drink).");
                AirdropBlacklist = BindL(config, "后勤", "空投-物品黑名单",
                    "Cheat Compass,Cheat Compass 1,Passport,RescueHook_Infinite," +
                    "Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor",
                    "긴급 공수: 지급 대상에서 제외할 아이템 목록입니다(영문 쉼표로 구분). 아이템 목록보다 우선 적용됩니다.\n" +
                    "기본값은 정찰 보석 5종인 끈기, 진취, 환대, 야망, 영광을 제외합니다.");
                InitialBackpacks = BindL(config, "后勤", "备战充分-初始背包数", 1,
                    "철저한 준비: 게임 시작 시 지급할 배낭 계열 아이템의 수량입니다.\n" +
                    "각 아이템은 아래 두 가중치에 따라 배낭 또는 제트팩 중 하나로 결정됩니다.");
                BackpackWeight = BindL(config, "后勤", "备战充分-背包权重", 5,
                    "철저한 준비: 지급 아이템이 일반 배낭(Backpack)으로 결정될 가중치입니다.");
                JetpackWeight = BindL(config, "后勤", "备战充分-喷气背包权重", 5,
                    "철저한 준비: 지급 아이템이 제트팩(Jetpack)으로 결정될 가중치입니다.\n" +
                    "일반 배낭과 제트팩의 기본 가중치는 각각 5로, 두 아이템이 선택될 확률은 각각 50%입니다.");
                InitCurseAmount = BindL(config, "后勤", "积损-初始诅咒", 0.10f,
                    "누적된 부담: 게임 시작 시 적용되는 초기 저주 수치입니다. 0.10은 10점을 의미합니다.");
                InitPetrifyAmount = BindL(config, "后勤", "积损-初始石化", 0.70f,
                    "누적된 부담: 게임 시작 시 적용되는 초기 석화 수치입니다. 0.70은 70점을 의미합니다.");
                RevivePetrifyFixed = BindL(config, "后勤", "复活继承-石化值", 70,
                    "부활 시 석화 고정값: 보급관은 사망 당시의 석화 수치를 이어받지 않고, 부활할 때마다 이 값으로 석화 수치가 설정됩니다(0~100).\n" +
                    "예: 사망 당시 석화 100 → 부활 후 석화 70.\n" +
                    "사망 당시 석화 25 → 부활 후 석화 70.\n" +
                    "사망 당시 석화 수치에 값을 더하는 방식이 아니라 지정한 값으로 설정합니다.");
            }
        }

        public class DoctorConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<int> BackpackItemCount { get; private set; }
            public ConfigEntry<int> BandagesWeight { get; private set; }
            public ConfigEntry<int> MedicinalRootWeight { get; private set; }
            public ConfigEntry<int> FirstAidKitWeight { get; private set; }
            public ConfigEntry<int> CureAllWeight { get; private set; }
            public ConfigEntry<int> HealingPuffShroomWeight { get; private set; }
            public ConfigEntry<float> PoisonReduceInterval { get; private set; }
            public ConfigEntry<float> PoisonReduceRadius { get; private set; }
            public ConfigEntry<float> PoisonReduceAlly { get; private set; }
            public ConfigEntry<float> PoisonReduceSelfMultiplier { get; private set; }
            public ConfigEntry<float> NursingInterval { get; private set; }
            public ConfigEntry<float> NursingRadius { get; private set; }
            public ConfigEntry<float> NursingAlly { get; private set; }
            public ConfigEntry<float> NursingSelfMultiplier { get; private set; }
            public ConfigEntry<float> EmpathyDamage { get; private set; }
            public ConfigEntry<float> EmpathyCooldown { get; private set; }

            
            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "医生", "启用职业", true,
                    "의사 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "医生", "最大人数", 1,
                    "의사를 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
                MinPlayers = BindL(config, "医生", "最小人数", 0,
                    "의사를 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
                Weight = BindL(config, "医生", "抽取权重", 10,
                    "무작위 직업 배정 시 의사가 선택될 가중치입니다.");
                BackpackItemCount = BindL(config, "医生", "背包物品数", 4,
                    "휴대용 의료품: 새로운 지역에 진입할 때마다 의사에게 지급되는 배낭에 넣을 아이템 수량입니다. 배낭 용량은 4칸입니다.\n" +
                    "아래 아이템 목록에서 각 아이템을 가중치에 따라 독립적으로 무작위 추첨합니다. 같은 아이템이 중복으로 선택될 수 있습니다.");
                BandagesWeight = BindL(config, "医生", "物品权重-绷带", 8,
                    "의료품 추첨 가중치: 붕대(Bandages).");
                MedicinalRootWeight = BindL(config, "医生", "物品权重-药用根茎", 6,
                    "의료품 추첨 가중치: 약용 뿌리(MedicinalRoot).");
                FirstAidKitWeight = BindL(config, "医生", "物品权重-医疗箱", 5,
                    "의료품 추첨 가중치: 구급상자(FirstAidKit).");
                CureAllWeight = BindL(config, "医生", "物品权重-万灵药", 1,
                    "의료품 추첨 가중치: 만병통치약(Cure-All).");
                HealingPuffShroomWeight = BindL(config, "医生", "物品权重-灵药菇", 5,
                    "의료품 추첨 가중치: 치유 버섯(HealingPuffShroom).");
                PoisonReduceInterval = BindL(config, "医生", "毒理学-触发间隔", 3f,
                    "독성학: 독과 포자 수치를 감소시키는 효과의 발동 간격(초)입니다.");
                PoisonReduceRadius = BindL(config, "医生", "毒理学-作用半径", 5f,
                    "독성학: 효과가 적용되는 범위(미터)입니다.");
                PoisonReduceAlly = BindL(config, "医生", "毒理学-队友削减量", 0.025f,
                    "독성학: 주변 팀원의 독과 포자 수치를 감소시키는 양입니다. 0.025는 2.5점을 의미합니다.");
                PoisonReduceSelfMultiplier = BindL(config, "医生", "毒理学-自身倍率", 1f,
                    "독성학: 의사 본인에게 적용되는 감소량 배율입니다. 1은 팀원과 동일한 양을 의미합니다.");
                NursingInterval = BindL(config, "医生", "护理学-触发间隔", 8f,
                    "간호: 일정 범위 안의 모든 플레이어에게 부상 치료 효과를 적용하는 간격(초)입니다. 기본값은 8초입니다.");
                NursingRadius = BindL(config, "医生", "护理学-作用半径", 5f,
                    "간호: 부상 치료 효과가 적용되는 범위(미터)입니다. 기본값은 5m입니다.");
                NursingAlly = BindL(config, "医生", "护理学-队友削减量", 0.025f,
                    "간호: 범위 안에 있는 팀원의 부상을 감소시키는 양입니다. 0.025는 2.5점을 의미합니다.");
                NursingSelfMultiplier = BindL(config, "医生", "护理学-自身倍率", 1f,
                    "간호: 의사 본인에게 적용되는 부상 감소량 배율입니다. 1은 팀원과 동일한 양을 의미합니다.");
                EmpathyDamage = BindL(config, "医生", "共情-自身损伤", 0.10f,
                    "공감: 팀원이 완전히 사망했을 때 의사 본인이 입는 부상 수치입니다. 0.10은 10점을 의미합니다.\n" +
                    "주의: 팀원이 기절해 구조를 기다리는 상태에서는 발동하지 않으며, 실제로 사망했을 때만 발동합니다.");
                EmpathyCooldown = BindL(config, "医生", "共情-冷却", 5f,
                    "공감: 공감 효과로 부상을 입은 후 다음 효과가 발동하기까지의 대기시간(초)입니다.\n" +
                    "대기시간 중 다른 팀원이 사망해도 추가 부상을 입지 않습니다.\n" +
                    "여러 팀원이 연달아 사망할 때 의사가 반복해서 부상을 입고 사망하는 상황을 방지합니다. 0으로 설정하면 대기시간이 비활성화됩니다.");
            }
        }

        public class AssassinConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<int> InitDaggerCount { get; private set; }
            public ConfigEntry<int> InitBlowgunCount { get; private set; }
            public ConfigEntry<float> PickupDaggerChance { get; private set; }
            public ConfigEntry<int> PickupDaggerWeight { get; private set; }
            public ConfigEntry<int> PickupBlowgunWeight { get; private set; }
            public ConfigEntry<string> PickupBlacklist { get; private set; }

            // ---- 【계약】/【숨겨진 칼날】(v1.2.0 추가) ----
            public ConfigEntry<float> ContractIntervalSeconds { get; private set; }
            public ConfigEntry<float> ContractRadius { get; private set; }
            public ConfigEntry<float> ContractAssassinStamina { get; private set; }
            public ConfigEntry<float> ContractTargetDebuffReduce { get; private set; }
            public ConfigEntry<float> ContractDeathCurse { get; private set; }
            public ConfigEntry<float> ContractClearStamina { get; private set; }
            public ConfigEntry<float> BladeIntervalSeconds { get; private set; }
            public ConfigEntry<float> BladeSprintClearDrowsy { get; private set; }

           
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "刺客", "启用职业", true, "암살자 직업의 활성화 여부입니다. 기본값은 true입니다.");
    MaxPlayers = BindL(config, "刺客", "最大人数", 1,
        "암살자를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
    MinPlayers = BindL(config, "刺客", "最小人数", 0,
        "암살자를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
    Weight = BindL(config, "刺客", "抽取权重", 5,
        "무작위 직업 배정 시 암살자가 선택될 가중치입니다. 기본값은 5입니다.");

    InitDaggerCount = BindL(config, "刺客", "刺杀-初始匕首数", 1,
        "암살: 게임 시작 시 암살자의 인벤토리에 지급되는 의식용 단검(RitualDagger)의 개수입니다. 기본값은 1입니다.");
    InitBlowgunCount = BindL(config, "刺客", "刺杀-初始吹箭筒数", 1,
        "암살: 게임 시작 시 암살자의 인벤토리에 지급되는 블로우건(HealingDart Variant)의 개수입니다. 기본값은 1입니다.");

    PickupDaggerChance = BindL(config, "刺客", "刺杀-拾取变匕首概率", 0.10f,
        "암살: 암살자가 필드에서 아이템을 획득할 때 해당 아이템이 의식용 단검 또는 블로우건으로 바뀔 확률입니다. (0.10 = 10%)\n" +
        "변환에 성공하면 아래 두 가중치(단검 변환 가중치 / 블로우건 변환 가중치)에 따라 변환할 아이템을 무작위로 결정합니다.\n" +
        "0으로 설정하면 기능이 비활성화되어 획득한 아이템이 원래 상태로 유지됩니다.\n" +
        "방장만 모드를 설치해도 적용되며, 다른 참가자는 모드를 설치할 필요가 없습니다.");

    PickupDaggerWeight = BindL(config, "刺客", "刺杀-变匕首权重", 1,
        "암살: 아이템 변환에 성공했을 때 의식용 단검(RitualDagger)으로 바뀔 가중치입니다. 기본값은 1입니다.");

    PickupBlowgunWeight = BindL(config, "刺客", "刺杀-变吹箭筒权重", 1,
        "암살: 아이템 변환에 성공했을 때 블로우건(HealingDart Variant)으로 바뀔 가중치입니다. 기본값은 1입니다.\n" +
        "두 가중치의 합이 0이면 아이템을 변환하지 않고 원래 상태로 유지합니다.");

    PickupBlacklist = BindL(config, "刺客", "刺杀-拾取变匕首黑名单",
        "HealingDart Variant,Flare,Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor,Mushroom Glow,RitualDagger,Strange Gem",
        "암살: 아이템을 획득해도 의식용 단검이나 블로우건으로 변환되지 않는 아이템 목록입니다. (프리팹 이름을 영문 쉼표로 구분)\n" +
        "기본 제외 항목: 블로우건(HealingDart Variant), 신호탄(Flare), " +
        "끈기 부적(Amulet_Healing), 진취 부적(Amulet_SuperJump), 환대 부적(Amulet_Clone), " +
        "야망 부적(Amulet_InfiniteStamina), 영광 부적(ScoutsHonor), 이상한 버섯(Mushroom Glow), " +
        "의식용 단검(RitualDagger), 이상한 보석(Strange Gem)입니다.\n" +
        "이름에 공백이 포함된 항목은 공백까지 원래대로 유지해야 합니다. (예: HealingDart Variant)\n" +
        "비워 두면 제외 목록을 사용하지 않습니다.");

    // ---------------- [계약] ----------------
    ContractIntervalSeconds = BindL(config, "刺客", "契约-羁绊间隔", 30f,
        "[계약] 암살자와 의뢰인이 일정 거리 안에 있을 때 계약 효과를 적용할 주기입니다. (초) 기본값은 30입니다.");

    ContractRadius = BindL(config, "刺客", "契约-羁绊半径", 15f,
        "[계약] 암살자가 의뢰인으로부터 몇 미터 이내에 있어야 계약 효과가 발동하는지 설정합니다. 기본값은 15입니다.");

    ContractAssassinStamina = BindL(config, "刺客", "契约-刺客额外体力", 0.075f,
        "[계약] 계약 효과가 발동할 때 암살자가 추가로 회복하는 체력입니다. (0.075 = 7.5포인트) 기본값은 0.075입니다.");

    ContractTargetDebuffReduce = BindL(config, "刺客", "契约-委托人减负面", 0.05f,
        "[계약] 계약 효과가 발동할 때 의뢰인의 각종 부정적 상태를 감소시키는 양입니다. (0.05 = 5포인트) 기본값은 0.05입니다.\n" +
        "적용 상태: 부상 / 중독 / 포자 / 추위 / 더위 / 졸음 / 거미줄 / 파리지옥입니다.\n" +
        "허기, 저주, 석화에는 적용되지 않습니다.\n" +
        "가시와 화살 상태는 방장이 다른 플레이어에게 적용할 수 없어 대상에서 제외됩니다.");

    ContractDeathCurse = BindL(config, "刺客", "契约-死亡诅咒", 0.10f,
        "[계약] 의뢰인이 사망할 때마다 암살자에게 추가되는 저주 수치입니다. (0.10 = 10포인트) 기본값은 0.10입니다.\n" +
        "같은 지역 안에서 여러 번 중첩될 수 있습니다.");

    ContractClearStamina = BindL(config, "刺客", "契约-达成额外体力", 1.00f,
        "[계약] 다음 지역으로 이동할 때 이전 지역에서 의뢰인이 한 번도 사망하지 않았다면 암살자가 추가로 얻는 체력입니다. (1.00 = 100포인트)\n" +
        "이 효과가 발동하면 저주와 석화를 제외한 모든 부정적 상태도 제거됩니다. 기본값은 1.00입니다.");

    // ---------------- [숨겨진 칼날] ----------------
    BladeIntervalSeconds = BindL(config, "刺客", "藏刃-检测间隔", 30f,
        "[숨겨진 칼날] 인벤토리 3칸이 모두 무기(의식용 단검 / 블로우건)로 채워져 있는지 확인하는 주기입니다. (초) 기본값은 30입니다.");

    BladeSprintClearDrowsy = BindL(config, "刺客", "藏刃-加速后清除困倦", 0.25f,
        "[숨겨진 칼날] 가속 효과가 끝날 때 감소시키는 졸음 수치입니다. (0.25 = 25포인트)\n" +
        "개척자의 초고속 대사와 동일한 효과입니다. 기본값은 0.25입니다.");
}

        }

        public class PandoraConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> BoxIntervalSeconds { get; private set; }
            public ConfigEntry<float> BoxRadius { get; private set; }
            public ConfigEntry<float> PickupBoxChance { get; private set; }
            public ConfigEntry<bool> PickupBlacklistEnabled { get; private set; }
            public ConfigEntry<string> PickupBlacklist { get; private set; }
            public ConfigEntry<float> CurseIntervalSeconds { get; private set; }
            public ConfigEntry<float> CurseAmount { get; private set; }
            public ConfigEntry<bool> BoxIncludeSelf { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "潘多拉", "启用职业", true,
        "판도라의 자식 직업의 활성화 여부입니다. 기본값은 true입니다.");

    MaxPlayers = BindL(config, "潘多拉", "最大人数", 1,
        "판도라의 자식을 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "潘多拉", "最小人数", 0,
        "판도라의 자식을 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "潘多拉", "抽取权重", 5,
        "무작위 직업 배정 시 판도라의 자식이 선택될 가중치입니다. 기본값은 5입니다.");

    BoxIntervalSeconds = BindL(config, "潘多拉", "潘多拉-触发间隔", 5f,
        "판도라: 몇 초마다 일정 반경 안의 다른 플레이어에게 판도라의 상자를 적용할지 설정합니다. (초) 기본값은 5입니다.\n" +
        "개척자의 초고속 대사와 같은 방식으로 판도라의 상자를 생성한 뒤 대상 플레이어가 해당 아이템을 사용하도록 합니다.");

    BoxRadius = BindL(config, "潘多拉", "潘多拉-作用半径", 5f,
        "판도라: 판도라의 상자가 적용되는 범위입니다. (미터) 기본값은 5입니다.\n" +
        "범위 안에 있는 다른 플레이어에게 효과가 적용되며, 자신은 제외됩니다.");

    PickupBoxChance = BindL(config, "潘多拉", "潘多拉-拾取变魔盒概率", 0.5f,
        "판도라: 이 직업이 필드에서 아이템을 획득할 때 해당 아이템이 판도라의 상자로 바뀔 확률입니다. (0.5 = 50%)\n" +
        "변환에 실패한 나머지 확률만큼 아이템이 사라집니다. 즉, 사라질 확률은 1 - 설정값입니다.\n" +
        "예시: 0.5 = 50% 확률로 상자 변환 / 50% 확률로 아이템 소멸, 0 = 100% 소멸, 1 = 100% 상자 변환입니다.\n" +
        "판도라의 자식 아이템 획득 제외 목록에 포함된 아이템은 영향을 받지 않습니다.\n" +
        "방장만 모드를 설치해도 적용되며, 다른 참가자는 모드를 설치할 필요가 없습니다.");

    PickupBlacklistEnabled = BindL(config, "潘多拉", "潘多拉-拾取黑名单启用", true,
        "판도라: 아이템 획득 제외 목록의 사용 여부를 설정합니다.\n" +
        "활성화하면(기본값) 목록에 포함된 아이템은 판도라의 자식이 획득해도 변환되거나 사라지지 않습니다.\n" +
        "비활성화하면 목록이 적용되지 않으며, 획득한 모든 아이템이 상자 변환 또는 소멸 판정의 대상이 됩니다.");

    PickupBlacklist = BindL(config, "潘多拉", "潘多拉-拾取黑名单",
        "PandorasBox,Flare,Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor,Mushroom Glow,Strange Gem",
        "판도라: 아이템을 획득해도 판도라 효과를 받지 않는 아이템 목록입니다. (프리팹 이름을 영문 쉼표로 구분)\n" +
        "기본 제외 항목: 판도라의 상자(PandorasBox), 신호탄(Flare), " +
        "끈기 부적(Amulet_Healing), 진취 부적(Amulet_SuperJump), 환대 부적(Amulet_Clone), " +
        "야망 부적(Amulet_InfiniteStamina), 영광 부적(ScoutsHonor), 이상한 버섯(Mushroom Glow), " +
        "이상한 보석(Strange Gem)입니다.\n" +
        "이름에 공백이 포함된 항목은 공백까지 원래대로 유지해야 합니다.\n" +
        "비워 두면 제외 목록을 사용하지 않습니다. '아이템 획득 제외 목록 사용'이 true일 때만 적용됩니다.");

    BoxIncludeSelf = BindL(config, "潘多拉", "潘多拉-魔盒含自身", false,
        "판도라: 위의 '일정 시간마다 판도라의 상자 적용' 기능에 판도라의 자식 본인도 포함할지 설정합니다.\n" +
        "false(기본값) = 범위 안의 다른 플레이어에게만 적용하며 자신은 제외합니다.\n" +
        "true = 자신도 적용 대상에 포함합니다.");

    CurseIntervalSeconds = BindL(config, "潘多拉", "潘多拉-诅咒间隔", 30f,
        "판도라: 몇 초마다 판도라의 자식 본인에게 저주를 추가할지 설정합니다. (초) 기본값은 30입니다.");

    CurseAmount = BindL(config, "潘多拉", "潘多拉-诅咒量", 0.05f,
        "판도라: 매번 자신에게 추가되는 저주 수치입니다. (0.05 = 5포인트)\n" +
        "0으로 설정하면 이 기능이 비활성화됩니다.\n" +
        "주의: 상태 수치는 0.025 단위로 적용되므로 이보다 작은 증가는 적용되지 않습니다.");
}

        }

        public class NecromancerConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> InitCurseAmount { get; private set; }
            public ConfigEntry<int> BookCount { get; private set; }
            public ConfigEntry<bool> BoxToBook { get; private set; }
            public ConfigEntry<float> DeathCurseReduce { get; private set; }
            public ConfigEntry<float> DeathExtraStamina { get; private set; }
            public ConfigEntry<float> ReviveHumanCurse { get; private set; }
            public ConfigEntry<float> ReviveSkeletonCurse { get; private set; }
            public ConfigEntry<float> SkeletonStaminaIntervalSeconds { get; private set; }
            public ConfigEntry<float> SkeletonStaminaPer { get; private set; }
            public ConfigEntry<float> SkeletonCurseIntervalSeconds { get; private set; }
            public ConfigEntry<float> SkeletonCursePer { get; private set; }
            public ConfigEntry<float> AuraIntervalSeconds { get; private set; }
            public ConfigEntry<float> AuraRadius { get; private set; }
            public ConfigEntry<float> AuraHumanPoison { get; private set; }
            public ConfigEntry<float> AuraSkeletonStamina { get; private set; }
            public ConfigEntry<float> AuraSkeletonInvincibleIntervalSeconds { get; private set; }
            public ConfigEntry<int> AuraCampfireSafeLevels { get; private set; }
            public ConfigEntry<float> AuraCampfireSafeRadius { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "死灵法师", "启用职业", true,
        "강령술사 직업의 활성화 여부입니다. 기본값은 true입니다.");

    MaxPlayers = BindL(config, "死灵法师", "最大人数", 1,
        "강령술사를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "死灵法师", "最小人数", 0,
        "강령술사를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "死灵法师", "抽取权重", 10,
        "무작위 직업 배정 시 강령술사가 선택될 가중치입니다. 기본값은 10입니다.");

    InitCurseAmount = BindL(config, "死灵法师", "骸骨-初始诅咒", 0.50f,
        "해골: 게임 시작 시 적용되는 초기 저주 수치입니다. (0.50 = 50포인트)");

    BookCount = BindL(config, "死灵法师", "骸骨-每层骸骨之书数", 1,
        "해골: 새로운 지역에 진입할 때마다 지급되는 해골의 서(BookOfBones) 개수입니다.\n" +
        "먼저 플레이어 인벤토리 3칸의 빈 공간에 넣습니다. 인벤토리가 가득 찬 경우 플레이어 발밑에 생성되며, 바닥에 떨어진 뒤 획득할 수 있습니다.\n" +
        "0으로 설정하면 지급 기능이 비활성화됩니다.");

    BoxToBook = BindL(config, "死灵法师", "骸骨-魔盒变骸骨之书", true,
        "해골: 강령술사가 획득한 판도라의 상자(PandorasBox)를 해골의 서(BookOfBones)로 즉시 변환할지 설정합니다.\n" +
        "기본값은 true(활성화)입니다.");

    DeathCurseReduce = BindL(config, "死灵法师", "亡灵-每死亡减诅咒", 0.05f,
        "망령: 플레이어가 1명 사망할 때마다 강령술사의 저주가 감소하는 수치입니다. (0.05 = 5포인트)");

    DeathExtraStamina = BindL(config, "死灵法师", "亡灵-每死亡加体力", 0.20f,
        "망령: 플레이어가 1명 사망할 때마다 강령술사가 추가로 얻는 체력입니다. (0.20 = 20포인트)");

    ReviveHumanCurse = BindL(config, "死灵法师", "亡灵-复活为人类加诅咒", 0.05f,
        "망령: 플레이어가 인간으로 부활할 때마다 강령술사에게 추가되는 저주 수치입니다. (0.05 = 5포인트)\n" +
        "0으로 설정하면 비활성화됩니다.");

    ReviveSkeletonCurse = BindL(config, "死灵法师", "亡灵-复活为骷髅减诅咒", -0.10f,
        "망령: 플레이어가 해골로 부활할 때마다 강령술사의 저주가 감소하는 수치입니다. (-0.10 = 10포인트 감소)\n" +
        "0으로 설정하면 비활성화됩니다.");

    SkeletonStaminaIntervalSeconds = BindL(config, "死灵法师", "亡灵-骷髅体力间隔", 60f,
        "망령: 게임에 해골 상태인 플레이어가 있을 때 강령술사의 추가 체력을 회복시키는 주기입니다. (초) 기본값은 60입니다.");

    SkeletonStaminaPer = BindL(config, "死灵法师", "亡灵-每骷髅加体力", 0.15f,
        "망령: 해골 플레이어 1명당 강령술사가 회복하는 추가 체력입니다. (0.15 = 15포인트)\n" +
        "게임에 있는 해골 플레이어 수에 비례하여 효과가 중첩됩니다.");

    SkeletonCurseIntervalSeconds = BindL(config, "死灵法师", "亡灵-骷髅减诅咒间隔", 180f,
        "망령: 게임에 해골 상태인 플레이어가 있을 때 강령술사의 저주를 감소시키는 주기입니다. (초) 기본값은 180초(3분)입니다.");

    SkeletonCursePer = BindL(config, "死灵法师", "亡灵-每骷髅减诅咒", -0.025f,
        "망령: 해골 플레이어 1명당 강령술사의 저주가 감소하는 수치입니다. (-0.025 = 2.5포인트 감소)\n" +
        "게임에 있는 해골 플레이어 수에 비례하여 효과가 중첩됩니다.\n" +
        "주의: 상태 수치는 0.025 단위로 적용되므로 이보다 작은 증가는 적용되지 않습니다.");

    AuraIntervalSeconds = BindL(config, "死灵法师", "亡灵-光环间隔", 5f,
        "망령: 강령술사가 주변 플레이어에게 오라 효과를 적용하는 주기입니다. (초) 기본값은 5입니다.\n" +
        "0으로 설정하면 비활성화됩니다.");

    AuraRadius = BindL(config, "死灵法师", "亡灵-光环半径", 15f,
        "망령: 강령술사를 중심으로 오라 효과가 적용되는 반경입니다. (미터) 기본값은 15입니다.\n" +
        "강령술사 본인에게는 적용되지 않습니다.");

    AuraHumanPoison = BindL(config, "死灵法师", "亡灵-光环人类中毒", 0.025f,
        "망령: 오라가 발동할 때 범위 안의 인간 플레이어에게 추가되는 중독 수치입니다. (0.025 = 2.5포인트)\n" +
        "0으로 설정하면 비활성화됩니다.");

    AuraSkeletonStamina = BindL(config, "死灵法师", "亡灵-光环骷髅体力", 0.025f,
        "망령: 오라가 발동할 때 범위 안의 해골 플레이어에게 추가되는 체력입니다. (0.025 = 2.5포인트)\n" +
        "0으로 설정하면 비활성화됩니다.");

    AuraSkeletonInvincibleIntervalSeconds = BindL(config, "死灵法师", "亡灵-光环无敌间隔", 10f,
        "망령: 일정 시간마다 오라 범위 안의 해골 플레이어에게 무적 효과(奶白金)를 적용하는 주기입니다.\n" +
        "강령술사 본인에게는 적용되지 않습니다. 기본값은 10초입니다.\n" +
        "0 또는 음수로 설정하면 비활성화됩니다. '망령-오라 간격'과는 별도로 시간을 계산합니다.\n" +
        "오라 반경 설정의 영향을 받으며, 인간 플레이어에게는 적용되지 않습니다.");

    AuraCampfireSafeLevels = BindL(config, "死灵法师", "亡灵-光环篝火豁免关卡数", 4,
        "[망령·오라] 몇 번째 지역까지 모닥불 근처에 있을 때 인간 플레이어의 중독 효과를 면제할지 설정합니다. 기본값은 4입니다.\n" +
        "오라가 인간 플레이어에게 중독을 추가하는 효과에만 적용됩니다. 해골 플레이어의 추가 체력 및 무적 효과에는 영향을 주지 않습니다.\n" +
        "0으로 설정하면 이 면제 기능이 비활성화됩니다.");

    AuraCampfireSafeRadius = BindL(config, "死灵法师", "亡灵-光环篝火豁免半径", 50f,
        "[망령·오라] 모닥불 면제 판정에 사용할 반경입니다. (미터) 기본값은 50입니다.\n" +
        "0으로 설정하면 이 면제 기능이 비활성화됩니다.");
}

        }

        public class MConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> SufferMultiplier { get; private set; }
            public ConfigEntry<float> CleanIntervalSeconds { get; private set; }
            public ConfigEntry<float> CleanDeduct { get; private set; }
            public ConfigEntry<bool> ToleranceEnabled { get; private set; }
            public ConfigEntry<float> ToleranceIntervalSeconds { get; private set; }
            public ConfigEntry<float> ToleranceReduce { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "M", "启用职业", true,
        "마조히스트 직업의 활성화 여부입니다. 기본값은 true입니다.");

    MaxPlayers = BindL(config, "M", "最大人数", 1,
        "마조히스트를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "M", "最小人数", 0,
        "마조히스트를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "M", "抽取权重", 10,
        "무작위 직업 배정 시 마조히스트가 선택될 가중치입니다. 기본값은 10입니다.");

    SufferMultiplier = BindL(config, "M", "享受-倍率", 1f,
        "고통의 즐거움: 마조히스트가 아래의 부정적 상태를 1포인트 받을 때마다 획득하는 추가 체력의 배율입니다. (기본값 1 = 동일한 양)\n" +
        "적용 상태: 부상, 중독, 포자, 가시, 화상, 동상, 거미줄, 화살, 파리지옥입니다.\n" +
        "예시: 1로 설정하면 부상을 5포인트 받을 때 추가 체력 5포인트를 획득합니다. 2로 설정하면 10포인트를 획득합니다.\n" +
        "0으로 설정하면 해당 효과가 비활성화됩니다.");

    CleanIntervalSeconds = BindL(config, "M", "享受-检测间隔", 60f,
        "고통의 즐거움: 마조히스트 자신의 상태를 확인하는 주기입니다. (초) 기본값은 60입니다.\n" +
        "확인 시 아래의 특정 부정적 상태가 하나도 없다면 '고통의 즐거움-상태 없음 체력 차감량'만큼 추가 체력이 감소합니다.\n" +
        "확인 대상: 부상, 중독, 포자, 가시, 화상, 동상, 거미줄, 화살, 파리지옥입니다.\n" +
        "0으로 설정하면 해당 효과가 비활성화됩니다.");

    CleanDeduct = BindL(config, "M", "享受-无状态扣除", 0.20f,
        "고통의 즐거움: 상태 확인 시 특정 부정적 상태가 하나도 없을 때 감소하는 추가 체력입니다. (0.20 = 20포인트)\n" +
        "기본값은 20포인트입니다. 추가 체력은 0 아래로 내려가지 않습니다.\n" +
        "0으로 설정하면 해당 효과가 비활성화됩니다.");

    ToleranceEnabled = BindL(config, "M", "耐受-启用", true,
        "고통 내성: 마조히스트의 내성 효과 활성화 여부입니다. 기본값은 true입니다.");

    ToleranceIntervalSeconds = BindL(config, "M", "耐受-间隔", 10f,
        "고통 내성: 아래의 특정 부정적 상태를 감소시키는 주기입니다. (초) 기본값은 10입니다.");

    ToleranceReduce = BindL(config, "M", "耐受-削减量", 0.05f,
        "고통 내성: 한 번 발동할 때 감소시키는 특정 부정적 상태의 양입니다. (0.05 = 5포인트)\n" +
        "기본값은 5포인트입니다. 0으로 설정하면 비활성화됩니다.\n" +
        "적용 상태: 부상, 중독, 포자, 가시, 화상, 동상입니다.\n" +
        "참고: 가시는 게임 원본의 상태 배열 처리 방식 때문에 예외가 있습니다. 마조히스트가 방장 본인일 때만 실제로 감소합니다.");
}

        }

        public class SavageConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> CleanseIntervalSeconds { get; private set; }
            public ConfigEntry<float> CleansePoison { get; private set; }
            public ConfigEntry<float> CleanseSpores { get; private set; }
            public ConfigEntry<float> EatDamage { get; private set; }
            public ConfigEntry<bool> CookedNaturalFoodTriggers { get; private set; }
            public ConfigEntry<string> EatBlacklist { get; private set; }
            public ConfigEntry<float> BananaIntervalSeconds { get; private set; }
            public ConfigEntry<string> BananaItem { get; private set; }
            public ConfigEntry<int> BananaCount { get; private set; }
            public ConfigEntry<string> PickupTargetItem { get; private set; }
            public ConfigEntry<string> PickupSourceItems { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "野人", "启用职业", true,
        "야만인 직업의 활성화 여부입니다.");

    MaxPlayers = BindL(config, "野人", "最大人数", 1,
        "야만인을 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "野人", "最小人数", 0,
        "야만인을 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "野人", "抽取权重", 10,
        "무작위 직업 배정 시 야만인이 선택될 가중치입니다.");

    CleanseIntervalSeconds = BindL(config, "野人", "自然韧性-触发间隔", 5f,
        "자연 적응력: 야만인의 중독과 포자를 정화하는 주기입니다. (초) 기본값은 5입니다.");

    CleansePoison = BindL(config, "野人", "自然韧性-中毒量", 0.025f,
        "자연 적응력: 한 번 발동할 때 감소시키는 중독 수치입니다. (0.025 = 2.5포인트) 기본값은 2.5포인트입니다. 0으로 설정하면 비활성화됩니다.");

    CleanseSpores = BindL(config, "野人", "自然韧性-孢子量", 0.025f,
        "자연 적응력: 한 번 발동할 때 감소시키는 포자 수치입니다. (0.025 = 2.5포인트) 기본값은 2.5포인트입니다. 0으로 설정하면 비활성화됩니다.");

    EatDamage = BindL(config, "野人", "野性未泯-损伤", 0.05f,
        "야성의 본능: 야만인이 포장 식품이나 구운 음식을 먹으면 받는 피해량입니다. (0.05 = 5포인트)\n" +
        "게임 아이템 태그를 기준으로 판정합니다. 포장 식품은 PackagedFood, 구운 음식은 CookedAmount ≥ 1입니다.\n" +
        "베리, 버섯, 생식 재료 등의 자연 식품은 굽지 않은 상태에서는 발동하지 않습니다. 0으로 설정하면 비활성화됩니다.\n" +
        "이상한 버섯, 에너지 음료, 강화 우유, 막대사탕은 예외입니다.");

    CookedNaturalFoodTriggers = BindL(config, "野人", "野性未泯-烤熟自然食物触发", true,
        "야성의 본능: 자연 식품(베리, 버섯 등)을 구웠을 때도 피해를 받을지 설정합니다.\n" +
        "활성화(기본값): 자연 식품도 한 번 이상 구웠다면 피해를 받습니다.\n" +
        "비활성화: GourmandRequirement 태그가 있는 원래의 음식만 구웠을 때 피해를 받습니다. 자연 식품을 구워도 피해를 받지 않습니다.");

    EatBlacklist = BindL(config, "野人", "野性未泯-黑名单",
        "Mushroom Glow,Energy Drink,FortifiedMilk,Lollipop",
        "야성의 본능: 이 목록에 포함된 음식을 먹어도 피해를 받지 않습니다. 아이템 프리팹 이름을 영문 쉼표로 구분해 입력합니다.\n" +
        "기본값: 이상한 버섯(Mushroom Glow), 에너지 음료(Energy Drink), 강화 우유(FortifiedMilk), 막대사탕(Lollipop).\n" +
        "비워 두면 예외 목록이 적용되지 않습니다.");

    BananaIntervalSeconds = BindL(config, "野人", "不拿拿-触发间隔", 60f,
        "분홍 바나나 지급: 야만인에게 분홍 바나나를 지급하는 주기입니다. (초) 기본값은 60입니다.");

    BananaItem = BindL(config, "野人", "不拿拿-物品", "Berrynana Pink",
        "분홍 바나나 지급: 지급할 아이템의 프리팹 이름입니다. 기본값은 Berrynana Pink(분홍 바나나)입니다. 잘못된 이름이나 빈칸을 입력하면 지급되지 않습니다.");

    BananaCount = BindL(config, "野人", "不拿拿-数量", 1,
        "분홍 바나나 지급: 한 번에 지급할 수량입니다. 먼저 인벤토리의 빈 공간에 넣으며, 공간이 없으면 플레이어 발밑에 생성됩니다. 0으로 설정하면 비활성화됩니다.");

    PickupTargetItem = BindL(config, "野人", "知识污染-目标物品", "FireWood",
        "지식 오염: 지정된 장비를 주웠을 때 대신 지급할 아이템의 프리팹 이름입니다. 기본값은 FireWood(나뭇가지)입니다.");

    PickupSourceItems = BindL(config, "野人", "知识污染-来源物品",
        "ClimbingSpike,RopeShooter,ChainShooter,RescueHook,AntiZooka",
        "지식 오염: 지정된 장비를 주우면 목표 아이템으로 교체됩니다. 아이템 프리팹 이름을 영문 쉼표로 구분해 입력합니다.\n" +
        "기본값: 암벽 등반용 스파이크(ClimbingSpike), 로프 발사기(RopeShooter), 체인 발사기(ChainShooter), 구조용 갈고리(RescueHook), 반중력포(AntiZooka).");
}

        }

        public class ScoutConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 배낭 ----
            public ConfigEntry<bool> LuggageEnabled { get; private set; }
            public ConfigEntry<string> LuggageBackpack { get; private set; }
            public ConfigEntry<int> LuggageItemCount { get; private set; }
            public ConfigEntry<string> LuggageItemPool { get; private set; }

            // ---- 집단 (3단계) ----
            public ConfigEntry<float> GroupRadius { get; private set; }
            public ConfigEntry<float> SoloIntervalSeconds { get; private set; }
            public ConfigEntry<float> SoloInjury { get; private set; }
            public ConfigEntry<float> SoloHunger { get; private set; }
            public ConfigEntry<float> PeerInjuryIntervalSeconds { get; private set; }
            public ConfigEntry<float> PeerInjuryReduce { get; private set; }
            public ConfigEntry<float> PeerHungerIntervalSeconds { get; private set; }
            public ConfigEntry<float> PeerHungerReduce { get; private set; }
            public ConfigEntry<float> AllyInjuryIntervalSeconds { get; private set; }
            public ConfigEntry<float> AllyInjuryReduce { get; private set; }
            public ConfigEntry<float> AllyHungerIntervalSeconds { get; private set; }
            public ConfigEntry<float> AllyHungerReduce { get; private set; }
            public ConfigEntry<float> AllyExtraStamina { get; private set; }

            // ---- 상자 열기 ----
            public ConfigEntry<float> OpenBoxHunger { get; private set; }
            public ConfigEntry<float> OpenBoxInjury { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "童军", "启用职业", true,
        "정찰병 직업의 활성화 여부입니다. 기본값은 true입니다.\n" +
        "정찰병은 시작할 때 장난감 가방(랜덤 아이템 2개 포함)을 지급받습니다. 함께하기 능력은 혼자 있을 때 불이익을 받으며, 주변에 다른 플레이어나 정찰병 또는 리더가 있을 때 이로운 효과를 얻습니다.");

    MaxPlayers = BindL(config, "童军", "最大人数", 4,
        "정찰병을 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다. 기본값은 4입니다.\n" +
        "주의: 함께하기 능력의 2단계와 3단계 효과를 받으려면 범위 안에 다른 플레이어 또는 다른 정찰병이나 리더가 있어야 합니다.");

    MinPlayers = BindL(config, "童军", "最小人数", 0,
        "정찰병을 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다. 기본값은 0(강제 배정 안 함)입니다.");

    Weight = BindL(config, "童军", "抽取权重", 5,
        "무작위 직업 배정 시 정찰병이 선택될 가중치입니다.");

    // ---------------- 【짐꾸리기】 ----------------
    LuggageEnabled = BindL(config, "童军", "行李-启用", true,
        "짐꾸리기 능력의 활성화 여부입니다. 기본값은 true입니다.");

    LuggageBackpack = BindL(config, "童军", "行李-背包", "Fannypack",
        "짐꾸리기: 게임 시작 시 정찰병에게 지급할 가방의 프리팹 이름입니다. 기본값은 Fannypack(장난감 가방)입니다.\n" +
        "잘못된 이름이나 빈칸을 입력하면 기본 가방인 Backpack으로 대체됩니다.");

    LuggageItemCount = BindL(config, "童军", "行李-物品数", 2,
        "짐꾸리기: 가방 안에 넣을 무작위 아이템의 개수입니다. 중복 아이템은 지급되지 않습니다. 기본값은 2입니다. 0으로 설정하면 빈 가방만 지급됩니다.");

    LuggageItemPool = BindL(config, "童军", "行李-物品池",
        "ScoutCookies,Lollipop,Airplane Food,Glizzy,Marshmallow,TrailMix,Granola Bar," +
        "Winterberry Yellow,Apple Berry Red,Berrynana Yellow,NestEgg_Raven,Energy Drink," +
        "Sports Drink,RopeSpool,FortifiedMilk,Bandages,FirstAidKit,Balloon,BalloonBunch," +
        "Glider,Parachute,Parasol,Flare,Lantern,Pirate Compass,Binoculars,Basketball,Compass,Frisbee," +
        "Torch,Stone,Passport,BingBong",
        "짐꾸리기: 가방에 들어갈 무작위 아이템 후보 목록입니다. 프리팹 이름을 영문 쉼표로 구분해 입력합니다. 총 33개입니다.\n" +
        "아이템 목록: 정찰병 쿠키(ScoutCookies), 막대사탕(Lollipop), 기내식(Airplane Food), 핫도그(Glizzy), 마시멜로(Marshmallow), 믹스넛(TrailMix), 그래놀라 바(Granola Bar), 노란 겨울베리(Winterberry Yellow), 빨간 사과베리(Apple Berry Red), 노란 베리나나(Berrynana Yellow), 까마귀 알(NestEgg_Raven), 에너지 음료(Energy Drink), 스포츠 음료(Sports Drink), 밧줄(RopeSpool), 강화 우유(FortifiedMilk), 붕대(Bandages), 구급상자(FirstAidKit), 풍선(Balloon), 풍선 다발(BalloonBunch), 글라이더(Glider), 자동 낙하산(Parachute), 양산(Parasol), 조명탄(Flare), 랜턴(Lantern), 해적 나침반(Pirate Compass), 쌍안경(Binoculars), 농구공(Basketball), 나침반(Compass), 프리스비(Frisbee), 횃불(Torch), 돌(Stone), 여권(Passport), 빙봉(BingBong).\n" +
        "주의: 글라이더와 조명탄의 프리팹 이름은 기존 역컴파일 자료로 확인되지 않아 Glider와 Flare를 임시로 사용합니다. 실제 게임에서 지급되지 않는다면 올바른 프리팹 이름으로 변경해야 합니다.");

    // ---------------- 【함께하기】 ----------------
    GroupRadius = BindL(config, "童军", "集体-半径", 25f,
        "함께하기: 주변에 다른 플레이어, 정찰병 또는 리더가 있는지 판정하는 거리입니다. (미터) 기본값은 25입니다.");

    SoloIntervalSeconds = BindL(config, "童军", "集体-独自间隔", 20f,
        "함께하기·혼자: 주변에 다른 플레이어가 없을 때 정찰병에게 피해와 허기를 누적시키는 주기입니다. (초) 기본값은 20입니다.");

    SoloInjury = BindL(config, "童军", "集体-独自损伤", 0.025f,
        "함께하기·혼자: 한 번 발동할 때 누적되는 피해량입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    SoloHunger = BindL(config, "童军", "集体-独自饥饿", 0.025f,
        "함께하기·혼자: 한 번 발동할 때 누적되는 허기 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    PeerInjuryIntervalSeconds = BindL(config, "童军", "集体-同伴损伤间隔", 20f,
        "함께하기·동료: 주변에 다른 플레이어는 있지만 정찰병이나 리더가 없을 때 피해를 감소시키는 주기입니다. (초) 기본값은 20입니다.");

    PeerInjuryReduce = BindL(config, "童军", "集体-同伴减损伤", 0.025f,
        "함께하기·동료: 한 번 발동할 때 감소하는 피해량입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    PeerHungerIntervalSeconds = BindL(config, "童军", "集体-同伴饥饿间隔", 50f,
        "함께하기·동료: 허기를 감소시키는 주기입니다. (초) 기본값은 50입니다.");

    PeerHungerReduce = BindL(config, "童军", "集体-同伴减饥饿", 0.025f,
        "함께하기·동료: 한 번 발동할 때 감소하는 허기 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    AllyInjuryIntervalSeconds = BindL(config, "童军", "集体-童军损伤间隔", 15f,
        "함께하기·정찰병/리더: 주변에 다른 정찰병이나 리더가 있을 때 피해를 감소시키는 주기입니다. (초) 기본값은 15입니다.");

    AllyInjuryReduce = BindL(config, "童军", "集体-童军减损伤", 0.025f,
        "함께하기·정찰병/리더: 한 번 발동할 때 감소하는 피해량입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    AllyHungerIntervalSeconds = BindL(config, "童军", "集体-童军饥饿间隔", 30f,
        "함께하기·정찰병/리더: 허기를 감소시키는 주기입니다. (초) 기본값은 30입니다.");

    AllyHungerReduce = BindL(config, "童军", "集体-童军减饥饿", 0.025f,
        "함께하기·정찰병/리더: 한 번 발동할 때 감소하는 허기 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    AllyExtraStamina = BindL(config, "童军", "集体-童军额外体力", 0.05f,
        "함께하기·정찰병/리더: 허기가 감소할 때 추가로 회복하는 체력입니다. (0.05 = 5포인트) 기본값은 0.05입니다. 0으로 설정하면 비활성화됩니다.");

    // ---------------- 【상자 열기】 ----------------
    OpenBoxHunger = BindL(config, "童军", "开箱-饥饿", 0.05f,
        "상자 열기: 짐가방(Luggage)을 열 때 감소하는 허기 수치입니다. (0.05 = 5포인트) 기본값은 0.05입니다.\n" +
        "플레이어가 직접 짐가방을 열었을 때만 적용됩니다. 함정 짐가방도 포함되며, 부활 조각상 등 짐가방이 아닌 물체는 적용되지 않습니다. 0으로 설정하면 비활성화됩니다.");

    OpenBoxInjury = BindL(config, "童军", "开箱-损伤", 0.05f,
        "상자 열기: 짐가방(Luggage)을 열 때 감소하는 피해량입니다. (0.05 = 5포인트) 기본값은 0.05입니다. 0으로 설정하면 비활성화됩니다.");
}
        }

        public class StandardBearerConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<int> FlagCount { get; private set; }
            public ConfigEntry<float> EffectDelaySeconds { get; private set; }
            public ConfigEntry<int> EffectCountMin { get; private set; }
            public ConfigEntry<int> EffectCountMax { get; private set; }
            public ConfigEntry<int> StaminaWeight { get; private set; }
            public ConfigEntry<int> SprintWeight { get; private set; }
            public ConfigEntry<int> InvincibleWeight { get; private set; }
            public ConfigEntry<float> SprintDrowsyClearAmount { get; private set; }
            public ConfigEntry<float> StaminaDrowsyClearAmount { get; private set; }
            public ConfigEntry<float> CleanseRadius { get; private set; }
            public ConfigEntry<bool> CleanseIncludeSelf { get; private set; }
            public ConfigEntry<float> CleanseSelfPetrify { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "旗手", "启用职业", true,
        "기수 직업의 활성화 여부입니다.");

    MaxPlayers = BindL(config, "旗手", "最大人数", 1,
        "기수를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "旗手", "最小人数", 0,
        "기수를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "旗手", "抽取权重", 10,
        "무작위 직업 배정 시 기수가 선택될 가중치입니다.");

    FlagCount = BindL(config, "旗手", "执旗-每层旗标数", 1,
        "깃발 세우기: 새로운 구역에 진입할 때마다 지급되는 체크포인트 깃발(Flag_Plantable_Checkpoint)의 개수입니다.\n" +
        "우선 해당 플레이어의 3칸 인벤토리에 빈 공간이 있으면 넣습니다. 인벤토리가 가득 차면 플레이어 발밑에 생성되며, 땅에 떨어진 뒤 주울 수 있습니다. 0으로 설정하면 비활성화됩니다.");

    EffectDelaySeconds = BindL(config, "旗手", "执旗-触发延迟", 3f,
        "깃발 세우기: 깃발을 설치한 뒤 효과가 적용되기까지 기다리는 시간입니다. (초) 기본값은 3입니다.");

    EffectCountMin = BindL(config, "旗手", "执旗-效果数量下限", 1,
        "깃발 세우기: 깃발을 설치할 때 생존한 플레이어 한 명이 받을 무작위 효과의 최소 개수입니다. (1~3) 기본값은 1입니다.");

    EffectCountMax = BindL(config, "旗手", "执旗-效果数量上限", 3,
        "깃발 세우기: 깃발을 설치할 때 생존한 플레이어 한 명이 받을 무작위 효과의 최대 개수입니다. (1~3) 기본값은 3입니다.\n" +
        "세 가지 효과(무한 체력 / 이동 속도 증가 / 무적)는 동시에 적용될 수 있습니다. 최소값이나 최대값을 0으로 설정해도 1~3 범위로 자동 조정됩니다.");

    StaminaWeight = BindL(config, "旗手", "执旗-无限体力权重", 1,
        "깃발 세우기: 무작위 효과 중 '무한 체력(막대사탕 Lollipop)'이 선택될 가중치입니다. 0으로 설정하면 해당 효과는 추첨에서 제외됩니다.\n" +
        "주의: 막대사탕의 무한 체력 효과가 끝난 뒤 원본 게임의 지속적인 졸음 누적 효과가 발생할 수 있습니다. 실제 테스트에서 약 32.5포인트가 누적되며, 클라이언트에서 자연스럽게 사라지지 않는 문제가 있어 호스트가 효과 종료 후 졸음을 제거합니다. 관련 설정은 '깃발 세우기-무한 체력-졸음 제거'를 참고하세요.");

    SprintWeight = BindL(config, "旗手", "执旗-加速权重", 1,
        "깃발 세우기: 무작위 효과 중 '이동 속도 증가(에너지 음료)'가 선택될 가중치입니다. 0으로 설정하면 해당 효과는 추첨에서 제외됩니다.");

    InvincibleWeight = BindL(config, "旗手", "执旗-无敌权重", 1,
        "깃발 세우기: 무작위 효과 중 '무적(강화 우유)'이 선택될 가중치입니다. 0으로 설정하면 해당 효과는 추첨에서 제외됩니다.");

    SprintDrowsyClearAmount = BindL(config, "旗手", "执旗-加速-清除困倦", 0.25f,
        "깃발 세우기: 에너지 음료의 이동 속도 증가 효과가 끝나고 플레이어에게 졸음이 적용된 뒤, 호스트가 제거하도록 전달하는 졸음 수치입니다. (0.25 = 25포인트)\n" +
        "개척자의 '초고속 대사 - 질주 후 졸음 감소량'와 같은 원리입니다. 이동 속도 증가 지속 시간은 에너지 음료 자체가 결정하며(약 10초), 호스트가 변경할 수 없습니다.\n" +
        "0으로 설정하면 졸음 제거 기능이 비활성화됩니다.");

    StaminaDrowsyClearAmount = BindL(config, "旗手", "执旗-无限体力-清除困倦", 0.35f,
        "깃발 세우기: 막대사탕의 무한 체력 효과가 끝나고, 이후 지속적으로 졸음을 누적시키는 효과까지 종료된 뒤 호스트가 제거하도록 전달하는 졸음 수치입니다. (0.35 = 35포인트, 실제 테스트에서 확인된 약 32.5포인트를 제거할 수 있는 값입니다.)\n" +
        "원리: 지속적인 졸음 누적 효과는 클라이언트에서 매 프레임 졸음 수치를 조정하고 LastAddedStatus(Drowsy)를 갱신하기 때문에 졸음이 자연스럽게 사라지지 않습니다. 무한 체력 효과가 끝난 뒤에 졸음이 누적되므로 해당 효과가 종료된 다음 제거해야 합니다.\n" +
        "호스트는 해당 효과(DrowsyOverTime)가 활성 상태에서 비활성 상태로 바뀌는 것을 확인해 제거 시점을 판단합니다. 0으로 설정하면 비활성화됩니다.");

    CleanseRadius = BindL(config, "旗手", "执旗-净化半径", 15f,
        "깃발 세우기: 깃발을 설치하는 즉시 주변 플레이어의 부정적인 상태를 제거하는 범위입니다. (미터) 기본값은 15입니다.\n" +
        "제거 대상: 피해 / 허기 / 추위 / 중독 / 졸음 / 과열 / 포자 / 거미줄 / 파리지옥.\n" +
        "저주와 석화는 제거하지 않습니다. 0으로 설정하면 정화 기능이 비활성화됩니다.\n" +
        "게, 무게 부담, 가시, 화살은 원본 게임에서 치료할 수 없는 상태로 판정되므로 제거되지 않습니다.");

    CleanseIncludeSelf = BindL(config, "旗手", "执旗-净化含自身", true,
        "깃발 세우기: 정화 효과에 깃발을 설치한 기수 본인도 포함할지 설정합니다. 기본값은 true(본인 포함)입니다.");

    CleanseSelfPetrify = BindL(config, "旗手", "执旗-插旗石化", 0.20f,
        "깃발 세우기: 정화 효과가 발동할 때 기수 본인에게 추가로 적용되는 석화 수치입니다. (0.20 = 20포인트) 기본값은 0.20입니다.\n" +
        "석화는 정화 능력의 대가로 적용되는 페널티이며, 같은 정화 효과로 제거되지 않습니다. 정화 능력은 원래 저주와 석화를 제거하지 않습니다. 0으로 설정하면 비활성화됩니다.");
    }
        }

        public class DancerConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> YouthRadius { get; private set; }
            public ConfigEntry<float> YouthStamina { get; private set; }
            public ConfigEntry<float> YouthCooldownSeconds { get; private set; }
            public ConfigEntry<float> CheerRadius { get; private set; }
            public ConfigEntry<float> FrenzyIntervalSeconds { get; private set; }
            public ConfigEntry<string> DanceEmoteNames { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "舞王", "启用职业", true,
                    "댄서 직업의 활성화 여부입니다.");

                MaxPlayers = BindL(config, "舞王", "最大人数", 1,
                    "댄서를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

                MinPlayers = BindL(config, "舞王", "最小人数", 0,
                    "댄서를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

                Weight = BindL(config, "舞王", "抽取权重", 10,
                    "무작위 직업 배정 시 댄서가 선택될 가중치입니다.");

                YouthRadius = BindL(config, "舞王", "舞动青春-半径", 15f,
                    "춤추는 청춘: 댄서 주변에서 다른 플레이어가 춤추는지 판정하는 범위입니다. (미터) 기본값은 15입니다.");

                YouthStamina = BindL(config, "舞王", "舞动青春-额外体力", 0.025f,
                    "춤추는 청춘: 범위 안에서 플레이어 한 명이 춤추면 댄서와 춤추는 플레이어 모두에게 추가로 지급되는 체력입니다. (0.025 = 2.5포인트)\n" +
                    "0으로 설정하면 해당 효과가 비활성화됩니다.");

                YouthCooldownSeconds = BindL(config, "舞王", "舞动青春-检测冷却", 1f,
                    "춤추는 청춘: 한 번 춤을 춘 플레이어가 다시 춤을 춰도 일정 시간 동안 추가 보너스를 받지 않도록 하는 대기 시간입니다. (초) 기본값은 1입니다.");

                CheerRadius = BindL(config, "舞王", "全场欢呼-半径", 15f,
                    "다 함께 환호: 댄서가 춤을 추면 지정된 범위 안에 있는 다른 모든 생존 플레이어도 강제로 춤추게 합니다. (미터) 기본값은 15입니다.");

                FrenzyIntervalSeconds = BindL(config, "舞王", "狂热舞者-间隔", 120f,
                    "광란의 댄서: 일정 시간마다 댄서 본인이 강제로 뒤로 공중제비를 돕니다. (초) 기본값은 120입니다.\n" +
                    "뒤로 공중제비는 원본 게임의 A_Scout_Emote_BackFlip 동작을 사용하며, 동작이 끝나면 약 1초 동안 넘어집니다.\n" +
                    "이 동작은 춤으로 판정되지 않으므로 '춤추는 청춘'과 '다 함께 환호' 효과를 발동시키지 않습니다. 0 또는 음수로 설정하면 비활성화됩니다.");

                DanceEmoteNames = BindL(config, "舞王", "跳舞动作名", "A_Scout_Emote_Dance1,A_Scout_Emote_Dance",
                    "춤 동작의 애니메이션 이름입니다. 여러 개를 입력할 때는 영문 쉼표로 구분합니다. 댄서가 다른 플레이어에게 강제로 춤을 추게 할 때 목록의 첫 번째 동작을 사용합니다.\n" +
                    "기본값은 A_Scout_Emote_Dance1이며 실제 테스트에서 작동이 확인되었습니다. 애니메이션 이름에 dance가 포함되어 있으면 대소문자 구분 없이 춤으로 인식됩니다.\n" +
                    "강제 춤 동작이 보이지 않는다면 게임에서 직접 춤 동작을 한 번 실행한 뒤 로그에서 '舞王·观测到表情'을 검색해 실제 애니메이션 이름을 확인하고, 그 이름을 목록의 첫 번째에 입력하세요.");
            }
        }

        public class DaihaoConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<bool> AvatarEnabled { get; private set; }
            public ConfigEntry<int> AvatarSkin { get; private set; }
            public ConfigEntry<int> AvatarEyes { get; private set; }
            public ConfigEntry<int> AvatarMouth { get; private set; }
            public ConfigEntry<int> AvatarAccessory { get; private set; }
            public ConfigEntry<int> AvatarOutfit { get; private set; }
            public ConfigEntry<int> AvatarHat { get; private set; }
            public ConfigEntry<int> AvatarSash { get; private set; }
            public ConfigEntry<int> AvatarMedal { get; private set; }
            public ConfigEntry<float> AvatarMonitorSeconds { get; private set; }
            public ConfigEntry<float> VoiceIntervalSeconds { get; private set; }
            public ConfigEntry<float> VoiceStamina { get; private set; }
            public ConfigEntry<float> SlipIntervalSeconds { get; private set; }
            public ConfigEntry<string> ProductionItem { get; private set; }
            public ConfigEntry<float> ProductionEggIntervalSeconds { get; private set; }
            public ConfigEntry<float> ProductionStaminaIntervalSeconds { get; private set; }
            public ConfigEntry<float> ProductionStamina { get; private set; }
            public ConfigEntry<bool> MemeEnabled { get; private set; }
            public ConfigEntry<string> MemeItem { get; private set; }
            public ConfigEntry<int> MemeCampfireSafeLevels { get; private set; }
            public ConfigEntry<float> MemeCampfireSafeRadius { get; private set; }
            public ConfigEntry<float> AllSameRadius { get; private set; }
            public ConfigEntry<float> AllSameIntervalSeconds { get; private set; }
            public ConfigEntry<float> AllSameInjuryReduce { get; private set; }

            
            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "待皓", "启用职业", true, "是否启用待皓职业。");
                MaxPlayers = BindL(config, "待皓", "最大人数", 20,
                    "待皓最多分配给几名玩家。设为 0 表示不限制。");
                MinPlayers = BindL(config, "待皓", "最小人数", 0,
                    "待皓最少分配给几名玩家。人数不足时会优先补齐该职业。");
                Weight = BindL(config, "待皓", "抽取权重", 3, "随机分配时待皓被抽中的权重。");

                AvatarEnabled = BindL(config, "待皓", "化身-启用", true,
                    "化身：本局内是否把待皓玩家的装扮替换为下方指定的款式。false=完全不改装扮。\n" +
                    "仅当玩家职业为待皓时套用；玩家不再是待皓（如转职离开）时立即还原其原本装扮。");
                AvatarSkin = BindL(config, "待皓", "化身-皮肤", 0,
                    "化身：皮肤颜色编号。默认 0（待皓套装）。-1 = 保持该玩家原本的皮肤。");
                AvatarEyes = BindL(config, "待皓", "化身-眼睛", 3,
                    "化身：眼睛编号。默认 3（待皓套装）。-1 = 保持该玩家原本的眼睛。");
                AvatarMouth = BindL(config, "待皓", "化身-嘴巴", 6,
                    "化身：嘴巴编号。默认 6（待皓套装）。-1 = 保持该玩家原本的嘴巴。");
                AvatarAccessory = BindL(config, "待皓", "化身-饰品", 8,
                    "化身：饰品编号。默认 8（待皓套装）。-1 = 保持该玩家原本的饰品。");
                AvatarOutfit = BindL(config, "待皓", "化身-服装", 25,
                    "化身：服装编号。默认 25（待皓套装）。-1 = 保持该玩家原本的服装。");
                AvatarHat = BindL(config, "待皓", "化身-帽子", 25,
                    "化身：帽子编号。默认 25（待皓套装）。-1 = 保持该玩家原本的帽子。");
                AvatarSash = BindL(config, "待皓", "化身-腰带", -1,
                    "化身：腰带编号。默认 -1 = 保持该玩家原本的腰带。");
                AvatarMedal = BindL(config, "待皓", "化身-奖章", -1,
                    "化身：奖章编号。默认 -1 = 保持该玩家原本的奖章。");
                AvatarMonitorSeconds = BindL(config, "待皓", "化身-监控时长", 15f,
                    "化身：套用后继续「每秒比对、被覆盖则重发」的自愈监控时长（秒）。默认 15。\n" +
                    "目标玩家自己的客户端会在角色实例化后异步读取 Steam 装扮并再广播一份真实装扮，\n" +
                    "若晚于本效果到达会把化身覆盖回去（表现为「开局不生效、转职出去再转回才生效」）。\n" +
                    "故在玩家被分配为待皓后的一段时间内每秒检测一次并自愈重发；窗口结束后不再检测。\n" +
                    "设为 0 或负数 = 关闭自愈（只套用一次）。");

                VoiceIntervalSeconds = BindL(config, "待皓", "喂喂喂-检测间隔", 60f,
                    "喂喂喂，听得见吗：每隔多少秒检测一次待皓玩家的语音状态（秒）。默认 60。\n" +
                    "检测依据游戏内「真实出声」判定（带噪音门限，仅开麦不出声不算），\n" +
                    "仅在该整点瞬间确实处于讲话状态时才加额外体力。设为 0 或负数关闭。");
                VoiceStamina = BindL(config, "待皓", "喂喂喂-额外体力", 0.1f,
                    "喂喂喂，听得见吗：检测到正在讲话时，为该待皓玩家增加的额外体力（0.1 = 10 点）。\n" +
                    "设为 0 关闭该效果。");
                SlipIntervalSeconds = BindL(config, "待皓", "脚滑-触发间隔", 150f,
                    "脚滑：每隔多少秒强制待皓玩家后空翻一次（秒）。默认 150。\n" +
                    "后空翻为原版表情 A_Scout_Emote_BackFlip，翻完后必定摔倒（倒地约 1 秒）。\n" +
                    "设为 0 或负数关闭。");

                ProductionItem = BindL(config, "待皓", "生产-物品", "NestEgg",
                    "生产：定期发放的物品预制体名。默认 NestEgg（好大蛋，砸开后产出煎蛋 Egg）。");
                ProductionEggIntervalSeconds = BindL(config, "待皓", "生产-发放间隔", 120f,
                    "生产：每隔多少秒为每名待皓玩家发放 1 个「生产-物品」（秒）。默认 120。\n" +
                    "发放优先放入 3 个物品栏空位；三栏全满时在该玩家脚下生成（落地后可拾取）。\n" +
                    "设为 0 或负数关闭发放。");
                ProductionStaminaIntervalSeconds = BindL(config, "待皓", "生产-体力间隔", 60f,
                    "生产：当待皓玩家的 3 个物品栏中任意一格存在「生产-物品」时，" +
                    "每隔多少秒为其增加一次额外体力（秒）。默认 60。设为 0 或负数关闭。");
                ProductionStamina = BindL(config, "待皓", "生产-额外体力", 0.05f,
                    "生产：每次检测到物品栏中有「生产-物品」时增加的额外体力（0.05 = 5 点）。设为 0 关闭。");

                MemeEnabled = BindL(config, "待皓", "模因污染-启用", true,
                    "模因污染：本局存在待皓职业玩家时，其他玩家食用「模因污染-触发物品」会直接转职成待皓。\n" +
                    "默认 true。若要转职，该玩家当前不能已经是待皓。\n" +
                    "注意：该转职会绕过「最大人数」限制（否则待皓已达上限时本效果永远无法触发）。");
                MemeItem = BindL(config, "待皓", "模因污染-触发物品", "Egg",
                    "模因污染：触发转职的物品预制体名（英文逗号分隔，可填多个）。\n" +
                    "默认 Egg（煎蛋，由好大蛋 NestEgg 砸开后产出）。\n" +
                    "注意：好大蛋 NestEgg 本身是可砸开的蛋，不经过食用通道，" +
                    "因此触发物只能是它砸出的煎蛋 Egg。");
                MemeCampfireSafeLevels = BindL(config, "待皓", "模因污染-篝火豁免关卡数", 4,
                    "【模因污染】前多少关内，食用触发物品的玩家处于当前关卡篝火附近时，本次不会转职成待皓。默认 4。\n" +
                    "仅限制「模因污染转职」；食用本身与其它职业效果不受影响。设为 0 关闭该豁免。");
                MemeCampfireSafeRadius = BindL(config, "待皓", "模因污染-篝火豁免半径", 30f,
                    "【模因污染】篝火豁免的判定半径（米）。默认 30。设为 0 关闭该豁免。");

                AllSameRadius = BindL(config, "待皓", "我们全都是-半径", 50f,
                    "我们全都是：统计半径（米）。默认 50。");
                AllSameIntervalSeconds = BindL(config, "待皓", "我们全都是-触发间隔", 30f,
                    "我们全都是：每隔多少秒结算一次（秒）。默认 30。设为 0 或负数关闭该效果。");
                AllSameInjuryReduce = BindL(config, "待皓", "我们全都是-减损伤", 0.025f,
                    "我们全都是：半径内除自己外每有 1 名其他待皓，本次结算削减（治疗）的损伤（0.025 = 2.5 点）。\n" +
                    "默认 0.025，即每 30 秒按「其他待皓数量 × 2.5 点」治疗自己。设为 0 关闭该效果。");
            }

        }

        public class SaintConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }
            public ConfigEntry<float> TeachIntervalSeconds { get; private set; }
            public ConfigEntry<float> TeachRadius { get; private set; }
            public ConfigEntry<float> TeachStamina { get; private set; }
            public ConfigEntry<float> TeachDrowsy { get; private set; }
            public ConfigEntry<float> PerfectionIntervalSeconds { get; private set; }
            public ConfigEntry<float> PerfectionStamina { get; private set; }
            public ConfigEntry<float> PerfectionPickupDisappearChance { get; private set; }
            public ConfigEntry<string> PerfectionPickupBlacklist { get; private set; }
            public ConfigEntry<float> FastingHunger { get; private set; }
            public ConfigEntry<bool> FastingInvincible { get; private set; }
            public ConfigEntry<bool> TranscendentEnabled { get; private set; }
            public ConfigEntry<float> FallIntervalSeconds { get; private set; }
            public ConfigEntry<float> FallInjury { get; private set; }

           
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "圣人", "启用职业", true,
        "성자 직업의 활성화 여부입니다.");

    MaxPlayers = BindL(config, "圣人", "最大人数", 1,
        "성자를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");

    MinPlayers = BindL(config, "圣人", "最小人数", 0,
        "성자를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");

    Weight = BindL(config, "圣人", "抽取权重", 10,
        "무작위 직업 배정 시 성자가 선택될 가중치입니다.");

    TeachIntervalSeconds = BindL(config, "圣人", "教诲-触发间隔", 10f,
        "가르침: 일정 시간마다 범위 안의 다른 플레이어에게 효과를 부여하는 주기입니다. (초) 기본값은 10입니다.");

    TeachRadius = BindL(config, "圣人", "教诲-半径", 10f,
        "가르침: 효과가 적용되는 범위입니다. (미터) 기본값은 10입니다. 성자 본인은 대상에서 제외됩니다.");

    TeachStamina = BindL(config, "圣人", "教诲-额外体力", 0.025f,
        "가르침: 범위 안의 다른 플레이어 한 명에게 지급하는 추가 체력입니다. (0.025 = 2.5포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.");

    TeachDrowsy = BindL(config, "圣人", "教诲-困倦", 0.10f,
        "가르침: 범위 안의 다른 플레이어 한 명에게 부여하는 졸음 수치입니다. (0.10 = 10포인트) 0으로 설정하면 해당 효과가 비활성화됩니다.\n" +
        "주의: 상태 수치는 0.025 단위로 적용됩니다. 이보다 작은 값은 효과가 발생하지 않습니다.");

    PerfectionIntervalSeconds = BindL(config, "圣人", "完美主义-触发间隔", 60f,
        "완벽주의: 일정 시간마다 성자 본인에게 추가 체력을 지급하는 주기입니다. (초) 기본값은 60입니다.");

    PerfectionStamina = BindL(config, "圣人", "完美主义-额外体力", 1f,
        "완벽주의: 발동할 때 성자 본인에게 지급하는 추가 체력입니다. (1 = 100포인트) 0으로 설정하면 비활성화됩니다.");

    PerfectionPickupDisappearChance = BindL(config, "圣人", "完美主义-拾取消失概率", 1f,
        "완벽주의: 성자가 필드에 있는 아이템을 주울 때 해당 아이템이 즉시 사라질 확률입니다. (1 = 100%)\n" +
        "완벽주의 예외 목록에 포함된 아이템은 사라지지 않고 정상적으로 인벤토리에 들어갑니다.\n" +
        "호스트만 모드를 설치해도 적용되며, 다른 플레이어는 모드를 설치할 필요가 없습니다.");

    PerfectionPickupBlacklist = BindL(config, "圣人", "完美主义-拾取黑名单",
        "Mushroom Glow,Flare,Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor,Strange Gem",
        "완벽주의: 아이템을 주워도 사라지지 않도록 예외 처리할 아이템 목록입니다. 프리팹 이름을 영문 쉼표로 구분해 입력합니다.\n" +
        "기본 예외 목록: 이상한 버섯(Mushroom Glow), 신호탄(Flare), 정찰병의 끈기(Amulet_Healing), 정찰병의 진취(Amulet_SuperJump), 정찰병의 호의(Amulet_Clone), 정찰병의 야망(Amulet_InfiniteStamina), 정찰병의 영광(ScoutsHonor), Strange Gem.\n" +
        "이름에 공백이 포함된 경우에도 원래 이름을 그대로 유지해야 합니다. 비워 두면 예외 목록을 사용하지 않습니다.");

    FastingHunger = BindL(config, "圣人", "辟谷养生-饥饿", 1f,
        "단식 수양: 새로운 구역에 진입할 때 성자의 허기를 제거하는 수치입니다. (1 = 100포인트, 즉 허기 완전 제거)\n" +
        "양수로 설정하면 해당 수치만큼 허기를 감소시킵니다. 0으로 설정하면 비활성화됩니다.");

    FastingInvincible = BindL(config, "圣人", "辟谷养生-无敌", true,
        "단식 수양: 새로운 구역에 진입할 때 허기를 제거하는 것 외에 무적 효과(강화 우유 FortifiedMilk)를 추가로 적용할지 설정합니다.\n" +
        "기본값은 true입니다. 단, 단식 수양의 허기 제거 수치가 0보다 커야 효과가 적용됩니다.");

    TranscendentEnabled = BindL(config, "圣人", "超然物外-启用", true,
        "초연함: 다른 직업이 부여하는 다음 부정적 효과에 면역이 될지 설정합니다. 기본값은 true입니다.\n" +
        "면역 대상:\n" +
        "① 판도라의 자식의 판도라: 판도라의 효과 범위 안에 있어도 판도라의 상자가 부여되지 않습니다.\n" +
        "② 강령술사의 언데드 오라: 인간 상태에서는 오라로 인한 피해를 받지 않습니다. 해골 상태의 체력 보너스에는 영향을 주지 않습니다.\n" +
        "③ 댄서의 다 함께 환호: 댄서가 춤을 출 때 강제로 함께 춤추지 않습니다.");

    FallIntervalSeconds = BindL(config, "圣人", "跌落神坛-检测间隔", 1f,
        "타락한 성자: 성자 본인이 피해를 입었는지 확인하는 주기입니다. (초) 기본값은 1입니다.");

    FallInjury = BindL(config, "圣人", "跌落神坛-损伤", 1f,
        "타락한 성자: 검사 주기 동안 성자 본인의 피해 수치가 증가한 것이 확인되면 추가로 부여하는 피해량입니다. (1 = 100포인트)\n" +
        "매우 치명적인 효과이며, 자신에게 추가로 부여된 피해도 다시 판정에 영향을 줄 수 있습니다. 0으로 설정하면 비활성화됩니다.");
         }

        }

        /// <summary>
                /// 마법사(Mage): 마법 두루마리 / 흑마법.
        ///
        /// 【마법 두루마리】「두루마리-지급 간격」초마다 두루마리 1개를 획득합니다.
        /// (인벤토리에 빈칸이 있으면 우선 배치하고, 빈칸이 없으면 발밑에 생성됩니다.)
        ///   · 인간 형태: 두루마리를 열면 즉시 자신에게 「두루마리-인간 석화」만큼 석화가 적용되고,
        ///     「두루마리-지연」초 후 9가지 인간 효과 중 하나가 가중치에 따라 무작위로 발동합니다.
        ///   · 해골 형태(흑마법): 두루마리를 열면 즉시 자신에게 「두루마리-해골 저주」만큼 저주가 적용됩니다.
        ///     이후 8가지 해골 효과가 가중치에 따라 차례로 발동합니다. 첫 효과는 즉시 적용되며,
        ///     이후에는 「두루마리-연쇄 확률」(기본 30%)로 다음 효과의 발동 여부를 판정합니다.
        ///     효과는 「두루마리-연쇄 간격」(기본 1초)마다 적용되며, 한 번 발동한 효과는 같은 연쇄에서 중복되지 않습니다.
        ///
        /// 총 17가지 효과는 각각 독립적인 가중치를 가집니다(기본값은 모두 10).
        /// 가중치가 0인 효과는 추첨 대상에서 제외됩니다.
        /// </summary>
        public class MageConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 두루마리 자체 설정 ----
            public ConfigEntry<float> ScrollIntervalSeconds { get; private set; }
            public ConfigEntry<string> ScrollItem { get; private set; }
            public ConfigEntry<float> HumanDelaySeconds { get; private set; }
            public ConfigEntry<float> HumanPetrify { get; private set; }
            public ConfigEntry<float> SkeletonCurse { get; private set; }
            public ConfigEntry<float> ChainChance { get; private set; }
            public ConfigEntry<float> ChainIntervalSeconds { get; private set; }

            // ---- 인간 효과 수치 ----
            public ConfigEntry<float> BuffRadius { get; private set; }
            public ConfigEntry<float> StaminaRadius { get; private set; }
            public ConfigEntry<float> InvincibleRadius { get; private set; }
            public ConfigEntry<float> EnlightenRadius { get; private set; }
            public ConfigEntry<float> EnlightenStamina { get; private set; }
            public ConfigEntry<float> CleanseRadius { get; private set; }
            public ConfigEntry<float> CleanseDuration { get; private set; }
            public ConfigEntry<float> CleansePerSecond { get; private set; }
            public ConfigEntry<float> HealRadius { get; private set; }
            public ConfigEntry<float> HealDuration { get; private set; }
            public ConfigEntry<float> HealPerSecond { get; private set; }
            public ConfigEntry<float> AntiGravRadius { get; private set; }
            public ConfigEntry<float> AntiGravDuration { get; private set; }
            public ConfigEntry<float> AntiGravInterval { get; private set; }
            public ConfigEntry<string> AntiGravPrefab { get; private set; }
            public ConfigEntry<float> TeleportRadius { get; private set; }
            public ConfigEntry<float> TeleportMinDistance { get; private set; }
            public ConfigEntry<float> ReviveDistance { get; private set; }

            // ---- 해골(흑마법) 효과 수치 ----
            public ConfigEntry<float> BloodRadius { get; private set; }
            public ConfigEntry<float> BloodInjury { get; private set; }
            public ConfigEntry<float> BloodStamina { get; private set; }
            public ConfigEntry<float> BloodSelfCursePerTarget { get; private set; }
            public ConfigEntry<float> BloodSelfStaminaPerTarget { get; private set; }
            public ConfigEntry<float> SacrificeRadius { get; private set; }
            public ConfigEntry<string> SacrificeItem { get; private set; }
            public ConfigEntry<float> SacrificeSelfCurse { get; private set; }
            public ConfigEntry<float> SwapMinDistance { get; private set; }
            public ConfigEntry<float> DisasterLifetime { get; private set; }
            public ConfigEntry<float> PlagueRadius { get; private set; }
            public ConfigEntry<float> PlagueHeight { get; private set; }
            public ConfigEntry<float> CorpseRadius { get; private set; }
            public ConfigEntry<float> CorpseSpores { get; private set; }
            public ConfigEntry<float> CorpseSelfCurse { get; private set; }
            public ConfigEntry<float> CorpseZombieDistance { get; private set; }
            public ConfigEntry<float> RevenantDistance { get; private set; }
            public ConfigEntry<float> RevenantChaseTime { get; private set; }
            public ConfigEntry<float> BacklashRadius { get; private set; }
            public ConfigEntry<float> BacklashCurse { get; private set; }
            public ConfigEntry<float> BacklashPetrify { get; private set; }

            // ---- 17가지 효과의 추첨 가중치 (기본값 모두 10) ----
            public ConfigEntry<int> WeightBuff { get; private set; }
            public ConfigEntry<int> WeightStamina { get; private set; }
            public ConfigEntry<int> WeightInvincible { get; private set; }
            public ConfigEntry<int> WeightEnlighten { get; private set; }
            public ConfigEntry<int> WeightCleanse { get; private set; }
            public ConfigEntry<int> WeightHeal { get; private set; }
            public ConfigEntry<int> WeightAntiGrav { get; private set; }
            public ConfigEntry<int> WeightTeleport { get; private set; }
            public ConfigEntry<int> WeightRevive { get; private set; }
            public ConfigEntry<int> WeightBlood { get; private set; }
            public ConfigEntry<int> WeightSacrifice { get; private set; }
            public ConfigEntry<int> WeightSwap { get; private set; }
            public ConfigEntry<int> WeightDisaster { get; private set; }
            public ConfigEntry<int> WeightPlague { get; private set; }
            public ConfigEntry<int> WeightCorpse { get; private set; }
            public ConfigEntry<int> WeightRevenant { get; private set; }
            public ConfigEntry<int> WeightBacklash { get; private set; }

            
public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "法师", "启用职业", true,
        "마법사 직업의 활성화 여부입니다.");
    MaxPlayers = BindL(config, "法师", "最大人数", 1,
        "마법사를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
    MinPlayers = BindL(config, "法师", "最小人数", 0,
        "마법사를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
    Weight = BindL(config, "法师", "抽取权重", 10,
        "무작위 직업 배정 시 마법사가 선택될 가중치입니다.");

    // ---------------- 마법 두루마리 ----------------
    ScrollIntervalSeconds = BindL(config, "法师", "卷轴-发放间隔", 150f,
        "마법 두루마리: 마법사 한 명당 두루마리 1개를 지급하는 주기입니다. (초) 기본값은 150초(2분 30초)입니다.\n" +
        "빈 인벤토리 슬롯에 우선 지급하며, 인벤토리 3칸이 모두 차 있으면 마법사의 발밑에 생성됩니다.\n" +
        "0 또는 음수로 설정하면 지급이 비활성화됩니다.");

    ScrollItem = BindL(config, "法师", "卷轴-物品", "GuidebookPageScroll Variant",
        "마법 두루마리에 사용할 아이템 프리팹 이름입니다.\n" +
        "기본값은 GuidebookPageScroll Variant이며, 사용하면 안내서 페이지 형태의 두루마리가 됩니다.");

    HumanDelaySeconds = BindL(config, "法师", "卷轴-延迟", 3f,
        "마법 두루마리: 인간 상태에서 두루마리를 사용한 뒤 무작위 효과가 발동하기까지의 대기 시간입니다. (초) 기본값은 3입니다.");

    HumanPetrify = BindL(config, "法师", "卷轴-人类石化", 0.05f,
        "마법 두루마리: 인간 상태에서 두루마리를 사용할 때 마법사 본인에게 추가되는 석화 수치입니다. (0.05 = 5포인트) 0으로 설정하면 비활성화됩니다.");

    SkeletonCurse = BindL(config, "法师", "卷轴-骷髅诅咒", 0.025f,
        "흑마법: 해골 상태에서 두루마리를 사용할 때 마법사 본인에게 추가되는 저주 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 비활성화됩니다.");

    ChainChance = BindL(config, "法师", "卷轴-连锁概率", 0.30f,
        "흑마법: 효과 하나가 발동한 뒤 다음 효과가 연속으로 발동할 확률입니다. (0~1) 기본값은 0.30(30%)입니다.\n" +
        "연속 발동할 때마다 같은 확률로 계속 진행할지 판정합니다. 0으로 설정하면 효과가 한 번만 발동합니다.");

    ChainIntervalSeconds = BindL(config, "法师", "卷轴-连锁间隔", 1f,
        "흑마법: 연속 발동 시 다음 효과가 이전 효과보다 늦게 발동하는 시간입니다. (초) 기본값은 1입니다.\n" +
        "효과가 한꺼번에 발생하는 것을 방지하고 순간적인 성능 저하를 줄입니다. 0으로 설정하면 거의 즉시 연속 발동합니다.");

    // ---------------- 인간 상태 효과 ----------------
    BuffRadius = BindL(config, "法师", "强化-半径", 15f,
        "【강화】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    StaminaRadius = BindL(config, "法师", "激化-半径", 15f,
        "【활력】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    InvincibleRadius = BindL(config, "法师", "固化-半径", 15f,
        "【무적】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    EnlightenRadius = BindL(config, "法师", "点化-半径", 10f,
        "【계몽】효과 적용 범위입니다. (미터) 기본값은 10입니다. 본인은 제외됩니다.");

    EnlightenStamina = BindL(config, "法师", "点化-额外体力", 0.5f,
        "【계몽】범위 안의 플레이어 한 명에게 추가로 지급하는 체력입니다. (0.5 = 50포인트) 0으로 설정하면 비활성화됩니다.");

    CleanseRadius = BindL(config, "法师", "净化-半径", 10f,
        "【정화】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 10입니다.");

    CleanseDuration = BindL(config, "法师", "净化-时长", 5f,
        "【정화】효과 지속 시간입니다. (초) 기본값은 5입니다. 지속 시간 동안 매초 정화 수치만큼 부정적 상태 이상을 제거합니다.");

    CleansePerSecond = BindL(config, "法师", "净化-每秒", 0.025f,
        "【정화】범위 안의 플레이어 한 명에게 매초 제거하는 부정적 상태 이상 수치입니다. (0.025 = 2.5포인트)\n" +
        "치료 가능한 부정적 상태인 부상, 허기, 추위, 중독, 졸음, 과열, 포자, 거미줄, 파리지옥 효과에 적용됩니다. 0으로 설정하면 비활성화됩니다.");

    HealRadius = BindL(config, "法师", "治愈-半径", 15f,
        "【치유】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    HealDuration = BindL(config, "法师", "治愈-时长", 10f,
        "【치유】효과 지속 시간입니다. (초) 기본값은 10입니다. 지속 시간 동안 매초 치유 수치만큼 부상을 제거합니다.");

    HealPerSecond = BindL(config, "法师", "治愈-每秒", 0.025f,
        "【치유】범위 안의 플레이어 한 명에게 매초 제거하는 부상 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 비활성화됩니다.");

    AntiGravRadius = BindL(config, "法师", "反重-半径", 20f,
        "【반중력】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 20입니다.");

    AntiGravDuration = BindL(config, "法师", "反重-时长", 10f,
        "【반중력】효과 지속 시간입니다. (초) 기본값은 10입니다. 지속 시간 동안 설정된 간격마다 각 플레이어의 발밑에 반중력장을 생성합니다.");

    AntiGravInterval = BindL(config, "法师", "反重-间隔", 5f,
        "【반중력】범위 안의 각 플레이어 발밑에 반중력장을 생성하는 간격입니다. (초) 기본값은 5입니다.");

    AntiGravPrefab = BindL(config, "法师", "反重-预制体", "AntiSphere",
        "【반중력】생성할 반중력장의 프리팹 이름입니다.\n" +
        "기본값은 AntiSphere이며, 반중력 대포 발사 시 생성되는 반중력장과 동일한 프리팹입니다. 비워 두면 효과가 작동하지 않습니다.\n" +
        "게임 내 등록 이름을 먼저 검색하며, 찾지 못하면 이 설정에 입력된 이름을 사용합니다.");

    TeleportRadius = BindL(config, "法师", "传送-半径", 10f,
        "【순간이동】순간이동 대상 플레이어를 선택하는 범위입니다. (미터) 본인 포함. 기본값은 10입니다.");

    TeleportMinDistance = BindL(config, "法师", "传送-最小距离", 50f,
        "【순간이동】대상 플레이어와 마법사 사이에 필요한 최소 거리입니다. (미터) 기본값은 50입니다.\n" +
        "즉, 범위 안의 플레이어를 마법사로부터 50미터 이상 떨어진 무작위 플레이어 위치로 이동시킵니다.");

    ReviveDistance = BindL(config, "法师", "复活-距离", 1.5f,
        "【소생】플레이어를 부활시킬 때 마법사를 기준으로 부활 위치를 얼마나 떨어뜨릴지 설정합니다. (미터) 기본값은 1.5입니다. 마법사 바로 옆에서 부활합니다.");

    // ---------------- 해골 상태 효과(흑마법) ----------------
    BloodRadius = BindL(config, "法师", "血祭-半径", 15f,
        "【피의 제물】효과 적용 범위입니다. (미터) 기본값은 15입니다.");

    BloodInjury = BindL(config, "法师", "血祭-人类损伤", 0.10f,
        "【피의 제물】범위 안의 인간 플레이어 한 명에게 추가하는 부상 수치입니다. (0.10 = 10포인트) 0으로 설정하면 비활성화됩니다.");

    BloodStamina = BindL(config, "法师", "血祭-人类体力", 0.20f,
        "【피의 제물】범위 안의 인간 플레이어 한 명에게 추가로 지급하는 체력입니다. (0.20 = 20포인트) 0으로 설정하면 비활성화됩니다.");

    BloodSelfCursePerTarget = BindL(config, "法师", "血祭-自身每人诅咒", 0.025f,
        "【피의 제물】영향을 받은 플레이어가 한 명 늘어날 때마다 마법사 본인에게 추가되는 저주 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 비활성화됩니다.");

    BloodSelfStaminaPerTarget = BindL(config, "法师", "血祭-自身每人体力", 0.25f,
        "【피의 제물】영향을 받은 플레이어가 한 명 늘어날 때마다 마법사 본인에게 추가되는 체력입니다. (0.25 = 25포인트) 0으로 설정하면 비활성화됩니다.");

    SacrificeRadius = BindL(config, "法师", "献祭-半径", 15f,
        "【희생 제물】효과 적용 범위입니다. (미터) 기본값은 15입니다.");

    SacrificeItem = BindL(config, "法师", "献祭-物品", "Cursed Skull",
        "【희생 제물】범위 안에서 무작위 플레이어 한 명에게 사용될 아이템의 프리팹 이름입니다.\n" +
        "기본값은 Cursed Skull(저주받은 해골)입니다. 호스트가 해당 아이템을 생성해 게임의 기본 먹이기 시스템을 통해 대상 플레이어에게 사용합니다.\n" +
        "비워 두면 대상 플레이어에게는 효과를 적용하지 않고 마법사 본인에게만 이로운 효과를 부여합니다.");

    SacrificeSelfCurse = BindL(config, "法师", "献祭-自身诅咒", 0.075f,
        "【희생 제물】마법사 본인에게 추가되는 저주 수치입니다. (0.075 = 7.5포인트) 0으로 설정하면 비활성화됩니다.");

    SwapMinDistance = BindL(config, "法师", "易位-最小距离", 50f,
        "【자리 교환】위치를 서로 바꿀 대상 플레이어와 마법사 사이의 최소 거리입니다. (미터) 기본값은 50입니다.\n" +
        "조건에 맞는 플레이어가 없으면 대신 순간이동 버섯 1개를 획득합니다.");

    DisasterLifetime = BindL(config, "法师", "天灾-存在时长", 5f,
        "【재앙】생성된 토네이도가 유지되는 시간입니다. (초) 시간이 지나면 호스트가 토네이도를 제거합니다. 기본값은 5입니다.");

    PlagueRadius = BindL(config, "法师", "虫灾-半径", 15f,
        "【벌레 재앙】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    PlagueHeight = BindL(config, "法师", "虫灾-生成高度", 2.5f,
        "【벌레 재앙】각 플레이어의 머리 위에 딱정벌레를 생성하는 높이입니다. (미터) 기본값은 2.5입니다.");

    CorpseRadius = BindL(config, "法师", "尸变-半径", 15f,
        "【시체 변이】효과 적용 범위입니다. (미터) 본인은 제외됩니다. 기본값은 15입니다.");

    CorpseSpores = BindL(config, "法师", "尸变-孢子", 1f,
        "【시체 변이】범위 안의 무작위 인간 플레이어 한 명에게 추가하는 포자 수치입니다. (1 = 100포인트) 0으로 설정하면 비활성화됩니다.");

    CorpseSelfCurse = BindL(config, "法师", "尸变-自身诅咒", 0.025f,
        "【시체 변이】마법사 본인에게 추가되는 저주 수치입니다. (0.025 = 2.5포인트) 0으로 설정하면 비활성화됩니다.");

    CorpseZombieDistance = BindL(config, "法师", "尸变-僵尸距离", 3f,
        "【시체 변이】범위 안에 조건을 충족하는 인간 플레이어가 없으면 마법사로부터 설정된 거리만큼 떨어진 곳에 좀비 한 마리를 생성합니다. (미터) 기본값은 3입니다.");

    RevenantDistance = BindL(config, "法师", "还魂-领队距离", 10f,
        "【망령의 귀환】부활시킬 사망 플레이어가 없을 때 마법사 앞쪽 설정된 거리에 정찰대장 한 명을 생성합니다. (미터) 기본값은 10입니다.");

    RevenantChaseTime = BindL(config, "法师", "还魂-追击时间", 15f,
        "【망령의 귀환】정찰대장이 마법사를 강제로 추격하는 시간입니다. (초) 기본값은 15입니다. 시간이 지나면 추격을 멈추고 스스로 떠납니다. 기본 게임의 나팔 효과와 같은 방식입니다.");

    BacklashRadius = BindL(config, "法师", "反噬-半径", 15f,
        "【역효과】효과 적용 범위입니다. (미터) 본인 포함. 기본값은 15입니다.");

    BacklashCurse = BindL(config, "法师", "反噬-诅咒", 0.05f,
        "【역효과】범위 안의 플레이어 한 명에게 추가하는 저주 수치입니다. (0.05 = 5포인트) 0으로 설정하면 비활성화됩니다.");

    BacklashPetrify = BindL(config, "法师", "反噬-石化", 0.10f,
        "【역효과】범위 안의 플레이어 한 명에게 추가하는 석화 수치입니다. (0.10 = 10포인트) 0으로 설정하면 비활성화됩니다.");

    // ---------------- 효과 추첨 가중치(17개, 기본값 10) ----------------
    WeightBuff = BindL(config, "法师", "权重-强化", 10,
        "【강화】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightStamina = BindL(config, "法师", "权重-激化", 10,
        "【활력】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightInvincible = BindL(config, "法师", "权重-固化", 10,
        "【무적】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightEnlighten = BindL(config, "法师", "权重-点化", 10,
        "【계몽】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightCleanse = BindL(config, "法师", "权重-净化", 10,
        "【정화】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightHeal = BindL(config, "法师", "权重-治愈", 10,
        "【치유】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightAntiGrav = BindL(config, "法师", "权重-反重", 10,
        "【반중력】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightTeleport = BindL(config, "法师", "权重-传送", 10,
        "【순간이동】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightRevive = BindL(config, "法师", "权重-苏生", 10,
        "【소생】무작위로 선택될 가중치입니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightBlood = BindL(config, "法师", "权重-血祭", 10,
        "【피의 제물】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightSacrifice = BindL(config, "法师", "权重-献祭", 10,
        "【희생 제물】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightSwap = BindL(config, "法师", "权重-易位", 10,
        "【자리 교환】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightDisaster = BindL(config, "法师", "权重-天灾", 10,
        "【재앙】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightPlague = BindL(config, "法师", "权重-虫灾", 10,
        "【벌레 재앙】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightCorpse = BindL(config, "法师", "权重-尸变", 10,
        "【시체 변이】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightRevenant = BindL(config, "法师", "权重-还魂", 10,
        "【망령의 귀환】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");

    WeightBacklash = BindL(config, "法师", "权重-反噬", 10,
        "【역효과】무작위로 선택될 가중치입니다. 흑마법 효과 목록에서만 적용됩니다. 0으로 설정하면 해당 효과는 선택되지 않습니다.");
}

        }

        /// <summary>
        /// 도전자(Challenger).
        /// 【극한】시작 시 저주와 석화를 보유하며, 사망 후 부활하면 저주와 석화가 지정된 수치로 초기화됩니다.
        /// 【최고의 플레이어】시작 시 황금 갈고리와 글라이더를 보유합니다.
        /// 【얕볼 수 없음】갈고리로 플레이어를 낚아채면 즉시 자신에게 손상이 추가되어,
        /// 갈고리로 다른 플레이어를 낚아채는 방식의 편법을 방지합니다.
        /// </summary>
        public class ChallengerConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 극한 ----
            public ConfigEntry<float> InitCurseAmount { get; private set; }
            public ConfigEntry<float> InitPetrifyAmount { get; private set; }
            public ConfigEntry<float> ReviveCurseFixed { get; private set; }
            public ConfigEntry<float> RevivePetrifyFixed { get; private set; }

            // ---- 최고의 플레이어 ----
            public ConfigEntry<int> GoldenHookCount { get; private set; }
            public ConfigEntry<int> GliderCount { get; private set; }
            public ConfigEntry<bool> TopPlayerPandoraImmune { get; private set; }

            // ---- 얕볼 수 없음 ----
            public ConfigEntry<float> DisdainInjury { get; private set; }
            public ConfigEntry<bool> DisdainBoxDisappear { get; private set; }

            public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "挑战者", "启用职业", true,
        "「도전자」 직업의 활성화 여부.");
    MaxPlayers = BindL(config, "挑战者", "最大人数", 1,
        "이번 원정에서 배정할 수 있는 도전자의 최대 인원수. 0 = 제한 없음. 기본값 1.");
    MinPlayers = BindL(config, "挑战者", "最小人数", 0,
        "무작위 직업 배정 시 우선적으로 충족할 도전자의 최소 인원수. 기본값 0.");
    Weight = BindL(config, "挑战者", "抽取权重", 10,
        "무작위 직업 배정 시 도전자가 뽑힐 확률에 적용되는 가중치. 기본값 10.");

    // ---------------- 극한 ----------------
    InitCurseAmount = BindL(config, "挑战者", "极限-初始诅咒", 0.60f,
        "【극한】게임 시작 시 자동으로 얻는 저주 수치 (0.60 = 60). 기본값 0.60. 0으로 설정하면 비활성화.");
    InitPetrifyAmount = BindL(config, "挑战者", "极限-初始石化", 0.70f,
        "【극한】게임 시작 시 자동으로 얻는 석화 수치 (0.70 = 70). 기본값 0.70. 0으로 설정하면 비활성화.");
    ReviveCurseFixed = BindL(config, "挑战者", "极限-复活诅咒", 0.60f,
        "【극한】사망 후 부활할 때 저주를 이 값으로 고정해 복구한다 (0.60 = 60). 기본값 0.60.\n" +
        "원래 게임에서는 부활 시 저주가 추가로 5 증가한다. 이 설정은 진행자가 부활 후 차이를 계산해 지정한 값으로 맞춘다.\n" +
        "0으로 설정하면 부활 시 저주가 0이 된다.");
    RevivePetrifyFixed = BindL(config, "挑战者", "极限-复活石化", 0.70f,
        "【극한】사망 후 부활할 때 석화를 이 값으로 고정해 복구한다 (0.70 = 70). 기본값 0.70.\n" +
        "원래 게임에서는 부활 시 석화가 75 감소한다. 이 설정은 진행자가 부활 후 값을 반복해서 보정해 지정한 수치로 맞춘다.\n" +
        "0으로 설정하면 부활해도 석화를 복구하지 않는다.");

    // ---------------- 최고의 플레이어 ----------------
    GoldenHookCount = BindL(config, "挑战者", "顶级玩家-黄金抓钩", 1,
        "【최고의 플레이어】게임 시작 시 지급되는 황금 갈고리의 수량 (프리팹 RescueHook_Infinite, 갈고리 모드의 무제한 황금 구조 갈고리).\n" +
        "기본값 1. 0으로 설정하면 지급하지 않는다.");
    GliderCount = BindL(config, "挑战者", "顶级玩家-滑翔翼", 1,
        "【최고의 플레이어】게임 시작 시 지급되는 활공기의 수량 (프리팹 Glider). 기본값 1. 0으로 설정하면 지급하지 않는다.");
    TopPlayerPandoraImmune = BindL(config, "挑战者", "顶级玩家-免疫潘多拉", true,
        "【최고의 플레이어】도전자가 판도라의 자식 직업 효과에 면역이 될지 설정한다. 판도라의 영향 범위 안에 있어도 판도라 상자 효과를 받지 않는다.\n" +
        "기본값 true. 성자의 초월 효과를 참고했지만, 판도라 효과에만 면역이며 강령술사의 오라 피해나 댄서의 강제 춤 효과에는 면역이 아니다.");

    // ---------------- 경멸 ----------------
    DisdainInjury = BindL(config, "挑战者", "不屑-损伤", 0.50f,
        "【경멸】갈고리(황금 갈고리 / 구조 갈고리)로 다른 플레이어를 낚았을 때 자신에게 즉시 추가되는 부상 수치 (0.50 = 50).\n" +
        "0으로 설정하면 비활성화.");
    DisdainBoxDisappear = BindL(config, "挑战者", "不屑-魔盒消失", true,
        "【경멸】도전자가 판도라 상자(프리팹 PandorasBox)를 획득하면 아이템이 인벤토리에 들어가지 않고 즉시 사라지도록 설정한다.\n" +
        "기본값 true. false로 설정하면 판도라 상자를 정상적으로 획득할 수 있다.");
}
        }

        /// <summary>
        /// 특급 요리사(MasterChef): 기본 조리 도구 / 손난로 / 요리 / 가스 중독 / 파괴의 달인.
        /// 「조리 도구」는 휴대용 조리대이며, 프리팹 이름은 PortableStovetopItem입니다.
        /// Silver 모드의 아이템 목록을 확인한 결과, 해당 아이템은 휴대용 화로입니다.
        /// </summary>
        public class MasterChefConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 기본 조리 도구 ----
            public ConfigEntry<int> InitialStoveCount { get; private set; }
            public ConfigEntry<float> StoveIntervalSeconds { get; private set; }
            public ConfigEntry<int> StoveCountPerInterval { get; private set; }

            // ---- 손난로 ----
            public ConfigEntry<float> HandWarmerIntervalSeconds { get; private set; }
            public ConfigEntry<float> HandWarmerHot { get; private set; }

            // ---- 요리 / 가스 중독 ----
            public ConfigEntry<float> CookHungerReduce { get; private set; }
            public ConfigEntry<int> GasPoisonEveryCooks { get; private set; }
            public ConfigEntry<float> GasPoisonAmount { get; private set; }

            // ---- 파괴의 달인 ----
            public ConfigEntry<float> BreakerIntervalSeconds { get; private set; }
            public ConfigEntry<float> BreakerStamina { get; private set; }

            public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "特级厨师", "启用职业", true,
        "「마스터 셰프」 직업의 활성화 여부.");
    MaxPlayers = BindL(config, "特级厨师", "最大人数", 1,
        "이번 원정에서 배정할 수 있는 마스터 셰프의 최대 인원수. 0 = 제한 없음. 기본값 1.");
    MinPlayers = BindL(config, "特级厨师", "最小人数", 0,
        "무작위 직업 배정 시 우선적으로 충족할 마스터 셰프의 최소 인원수. 기본값 0.");
    Weight = BindL(config, "特级厨师", "抽取权重", 10,
        "무작위 직업 배정 시 마스터 셰프가 뽑힐 확률에 적용되는 가중치. 기본값 10.");

    // ---------------- 휴대용 화로 ----------------
    InitialStoveCount = BindL(config, "特级厨师", "自带厨具-初始数量", 1,
        "【휴대용 화로】게임 시작 시 기본 지급되는 휴대용 화로의 수량 (프리팹 PortableStovetopItem).\n" +
        "우선 인벤토리의 빈 슬롯 3개에 넣으며, 슬롯이 모두 차 있으면 발밑에 생성한다. 기본값 1. 0으로 설정하면 지급하지 않는다.");
    StoveIntervalSeconds = BindL(config, "特级厨师", "自带厨具-发放间隔", 300f,
        "【휴대용 화로】몇 초마다 휴대용 화로를 추가로 지급할지 설정한다 (기본값 300초 = 5분).\n" +
        "0 이하로 설정하면 비활성화.");
    StoveCountPerInterval = BindL(config, "特级厨师", "自带厨具-每次数量", 1,
        "【휴대용 화로】지급이 발동될 때마다 추가로 지급하는 휴대용 화로의 수량. 기본값 1.");

    // ---------------- 손난로 ----------------
    HandWarmerIntervalSeconds = BindL(config, "特级厨师", "手暖炉-间隔", 1f,
        "【손난로】휴대용 화로를 손에 들고 있을 때 발생하는 열기 보너스를 몇 초마다 계산할지 설정한다 (기본값 1초).\n" +
        "0 이하로 설정하면 비활성화.");
    HandWarmerHot = BindL(config, "特级厨师", "手暖炉-炎热量", 0.025f,
        "【손난로】계산할 때마다 증가하는 열기 수치 (0.025 = 2.5). 기본값 0.025.");

    // ---------------- 요리 / 가스 중독 ----------------
    CookHungerReduce = BindL(config, "特级厨师", "烹饪-减饥饿", 0.025f,
        "【요리】이번 원정에서 아이템을 한 번 구울 때마다 자신에게 감소하는 허기 수치 (0.025 = 2.5). 기본값 0.025. 0으로 설정하면 비활성화.");
    GasPoisonEveryCooks = BindL(config, "特级厨师", "煤气中毒-每N次", 5,
        "【가스 중독】아이템을 몇 번 구울 때마다 중독 효과가 한 번 발동할지 설정한다. 기본값 5. 0으로 설정하면 비활성화.");
    GasPoisonAmount = BindL(config, "特级厨师", "煤气中毒-中毒量", 0.10f,
        "【가스 중독】효과가 발동할 때마다 증가하는 중독 수치 (0.10 = 10). 기본값 0.10.");

    // ---------------- 철거 전문가 ----------------
    BreakerIntervalSeconds = BindL(config, "特级厨师", "破坏大师-触发间隔", 60f,
        "【철거 전문가】음식이 아닌 아이템을 구울 때 추가 체력을 얻는 효과의 발동 간격을 설정한다 (기본값 60초 = 1분).\n" +
        "즉, 같은 1분 안에 음식이 아닌 아이템을 여러 번 구워도 효과는 한 번만 발동한다. 0 이하로 설정하면 비활성화.");
    BreakerStamina = BindL(config, "特级厨师", "破坏大师-额外体力", 0.10f,
        "【철거 전문가】효과가 발동할 때 추가로 얻는 체력 수치 (0.10 = 10). 기본값 0.10.");
}
        }

        /// <summary>
        /// 요리사(Cook): 물자 지원 / 식량 공급 / 식품 안전 / 외상 후 스트레스.
        /// 「음식」 판정은 게임 기본 구성 요소인 Action_RestoreHunger를 사용합니다.
        /// (기본 게임의 「허기 회복」 판정과 동일합니다.)
        /// </summary>
        public class CookConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 물자 지원 ----
            public ConfigEntry<int> InitialStoveCount { get; private set; }
            public ConfigEntry<float> StoveIntervalSeconds { get; private set; }
            public ConfigEntry<int> StoveCountPerInterval { get; private set; }
            public ConfigEntry<float> SupportRadius { get; private set; }
            public ConfigEntry<float> FoodIntervalSeconds { get; private set; }
            public ConfigEntry<string> FoodPool { get; private set; }

            // ---- 식량 공급 ----
            public ConfigEntry<float> SupplyRadius { get; private set; }
            public ConfigEntry<float> SupplyHungerReduce { get; private set; }
            public ConfigEntry<float> SupplyStamina { get; private set; }

            // ---- 식품 안전 ----
            public ConfigEntry<float> SafetyHungerReduce { get; private set; }
            public ConfigEntry<float> SafetyInjuryReduce { get; private set; }
            public ConfigEntry<float> SafetyStamina { get; private set; }

            // ---- 외상 후 스트레스 ----
            public ConfigEntry<float> StressInjury { get; private set; }
            public ConfigEntry<float> StressPoison { get; private set; }
            public ConfigEntry<float> StressDrowsy { get; private set; }
            public ConfigEntry<float> StressRadius { get; private set; }
            public ConfigEntry<float> StressIntervalSeconds { get; private set; }
            public ConfigEntry<float> StressHungerThreshold { get; private set; }
            public ConfigEntry<float> StressDrowsyPerTick { get; private set; }
            public ConfigEntry<string> StressBlacklist { get; private set; }

            public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "炊事员", "启用职业", true,
        "「요리사」 직업의 활성화 여부.");
    MaxPlayers = BindL(config, "炊事员", "最大人数", 1,
        "이번 원정에서 배정할 수 있는 요리사의 최대 인원수. 0 = 제한 없음. 기본값 1.");
    MinPlayers = BindL(config, "炊事员", "最小人数", 0,
        "무작위 직업 배정 시 우선적으로 충족할 요리사의 최소 인원수. 기본값 0.");
    Weight = BindL(config, "炊事员", "抽取权重", 10,
        "무작위 직업 배정 시 요리사가 뽑힐 확률에 적용되는 가중치. 기본값 10.");

    // ---------------- 보급 지원 ----------------
    InitialStoveCount = BindL(config, "炊事员", "后勤保障-每层数量", 1,
        "【보급 지원】새로운 구역에 진입할 때마다 자동으로 지급되는 휴대용 화로의 수량 (프리팹 PortableStovetopItem).\n" +
        "우선 인벤토리의 빈 슬롯 3개에 넣으며, 슬롯이 모두 차 있으면 발밑에 생성한다. 기본값 1. 0으로 설정하면 지급하지 않는다.");
    StoveIntervalSeconds = BindL(config, "炊事员", "后勤保障-发放间隔", 180f,
        "【보급 지원】몇 초마다 휴대용 화로를 추가로 지급할지 설정한다 (기본값 180초 = 3분).\n" +
        "0 이하로 설정하면 비활성화.");
    StoveCountPerInterval = BindL(config, "炊事员", "后勤保障-每次数量", 1,
        "【보급 지원】지급이 발동될 때마다 추가로 지급하는 휴대용 화로의 수량. 기본값 1.");
    SupportRadius = BindL(config, "炊事员", "后勤保障-后勤半径", 30f,
        "【보급 지원】자신으로부터 몇 미터 이내에 보급관 직업 플레이어가 있어야 아래의 무작위 음식 지급 효과가 발동할지 설정한다.\n" +
        "기본값 30.");
    FoodIntervalSeconds = BindL(config, "炊事员", "后勤保障-食物间隔", 90f,
        "【보급 지원】범위 안에 보급관이 있을 때 몇 초마다 자신의 인벤토리 슬롯 3개에 무작위 음식 1개를 지급할지 설정한다 (기본값 90초).\n" +
        "인벤토리 슬롯 3개가 모두 차 있으면 지급하지 않으며, 주 손에는 절대 넣지 않는다 (보급관의 긴급 공수와 동일한 규칙). 0 이하로 설정하면 비활성화.");
    FoodPool = BindL(config, "炊事员", "后勤保障-食物池",
        // 일반 음식
        "Item_Coconut_half,Item_Coconut,Energy Drink,Sports Drink,Granola Bar,TrailMix," +
        "FortifiedMilk,Lollipop,Marshmallow,Glizzy,Airplane Food,ScoutCookies," +
        "ScoutCookies_Vanilla,Beehive,Item_Honeycomb,NestEgg,NestEgg_Raven,Egg,EggTurkey," +
        "EarlyWorm,FrogLegs,Bugfix," +
        // 베리
        "Apple Berry Green,Apple Berry Yellow,Apple Berry Red,Pepper Berry," +
        "Berrynana Pink,Berrynana Yellow,Berrynana Blue,Berrynana Brown," +
        "Clusterberry Black,Clusterberry Yellow,Clusterberry Red," +
        "Kingberry Green,Kingberry Purple," +
        "Prickleberry_Gold,Prickleberry_Red,Winterberry Orange,Winterberry Yellow,Napberry," +
        // 버섯 (각종 독성 변종 포함)
        "Mushroom Chubby,Mushroom Cluster,Mushroom Cluster Poison," +
        "Mushroom Lace,Mushroom Lace Poison,Mushroom Normie,Mushroom Normie Poison," +
        "Shroomberry_Blue,Shroomberry_Green,Shroomberry_Purple,Shroomberry_Red,Shroomberry_Yellow",
        "【보급 지원】무작위 음식 지급에 사용할 후보 목록 (영문 쉼표로 구분한 아이템 프리팹 이름).\n" +
        "기본 52종: 일반 음식 22종 + 베리 18종 + 버섯 12종 (Mushroom Cluster Poison, Mushroom Lace Poison,\n" +
        "Mushroom Normie Poison 등의 독성 변종 포함).\n" +
        "잘못 입력했거나 게임에 구현되지 않은 이름은 자동으로 건너뛴다. 비워 두면 데이터베이스에서 허기 회복 컴포넌트 Action_RestoreHunger가 있는 모든 아이템을 사용한다.");

    // ---------------- 식량 공급 ----------------
    SupplyRadius = BindL(config, "炊事员", "饮食供给-半径", 15f,
        "【식량 공급】한 번도 굽지 않은 음식을 구웠을 때 효과가 적용되는 범위 (기본값 15미터, 자신 포함).");
    SupplyHungerReduce = BindL(config, "炊事员", "饮食供给-减饥饿", 0.05f,
        "【식량 공급】범위 안에 있는 플레이어 한 명당 감소하는 허기 수치 (0.05 = 5). 기본값 0.05.");
    SupplyStamina = BindL(config, "炊事员", "饮食供给-额外体力", 0.05f,
        "【식량 공급】범위 안에 있는 플레이어 한 명당 추가로 얻는 체력 수치 (0.05 = 5). 기본값 0.05.");

    // ---------------- 식품 안전 ----------------
    SafetyHungerReduce = BindL(config, "炊事员", "食品安全-减饥饿", 0.025f,
        "【식품 안전】구운 음식을 먹은 후 자신에게 감소하는 허기 수치 (0.025 = 2.5). 기본값 0.025.");
    SafetyInjuryReduce = BindL(config, "炊事员", "食品安全-减损伤", 0.025f,
        "【식품 안전】구운 음식을 먹은 후 자신에게 감소하는 부상 수치 (0.025 = 2.5). 기본값 0.025.");
    SafetyStamina = BindL(config, "炊事员", "食品安全-额外体力", 0.10f,
        "【식품 안전】구운 음식을 먹은 후 자신이 추가로 얻는 체력 수치 (0.10 = 10). 기본값 0.10.");

    // ---------------- 외상 후 스트레스 ----------------
    StressInjury = BindL(config, "炊事员", "创伤应激-损伤", 0.10f,
        "【외상 후 스트레스】익히지 않은 음식을 먹은 후 자신에게 증가하는 부상 수치 (0.10 = 10). 기본값 0.10.\n" +
        "(이상한 버섯, 에너지 드링크, FortifiedMilk, Lollipop 제외)");
    StressPoison = BindL(config, "炊事员", "创伤应激-中毒", 0.20f,
        "【외상 후 스트레스】익히지 않은 음식을 먹은 후 자신에게 증가하는 중독 수치 (0.20 = 20). 기본값 0.20.");
    StressDrowsy = BindL(config, "炊事员", "创伤应激-困倦", 0.30f,
        "【외상 후 스트레스】익히지 않은 음식을 먹은 후 자신에게 증가하는 졸음 수치 (0.30 = 30). 기본값 0.30.");
    StressRadius = BindL(config, "炊事员", "创伤应激-光环半径", 15f,
        "【외상 후 스트레스】지속적으로 상태를 확인하는 범위 (기본값 15미터).");
    StressIntervalSeconds = BindL(config, "炊事员", "创伤应激-间隔", 3f,
        "【외상 후 스트레스】범위 안에 허기 수치가 기준값을 초과하는 플레이어가 있을 때 (자신 포함), 몇 초마다 자신에게 졸음 수치를 추가할지 설정한다.\n" +
        "기본값 3초. 0 이하로 설정하면 비활성화.");
    StressHungerThreshold = BindL(config, "炊事员", "创伤应激-饥饿阈值", 0.30f,
        "【외상 후 스트레스】발동 여부를 판단하는 허기 기준값 (0.30 = 30). 범위 안에 이 수치보다 허기가 높은 플레이어가 있으면 발동한다. 기본값 0.30.");
    StressDrowsyPerTick = BindL(config, "炊事员", "创伤应激-困倦量", 0.05f,
        "【외상 후 스트레스】효과가 발동할 때마다 자신에게 추가되는 졸음 수치 (0.05 = 5). 기본값 0.05.");
    StressBlacklist = BindL(config, "炊事员", "创伤应激-黑名单",
        "Mushroom Glow,Energy Drink,FortifiedMilk,Lollipop",
        "【외상 후 스트레스】아래 아이템을 먹었을 때는 부상 / 중독 / 졸음 효과가 **발동하지 않는다** (프리팹 이름, 영문 쉼표로 구분).\n" +
        "기본값: 이상한 버섯 Mushroom Glow (직업 변경 발동 아이템), 에너지 드링크 Energy Drink, FortifiedMilk, Lollipop.\n" +
        "비워 두면 제외 목록을 사용하지 않는다.");
}
        }

        /// <summary>
        /// 평화주의자(Pacifist): 【평화?】시작 시 기본 저주 / 마우스 오른쪽 버튼(기존에는 플레이어를 끌어당기는 동작)을 발차기로 변경 / 발차기 적중 여부에 따른 체력 처리.
        /// 「발차기」는 기본 게임의 <c>CharacterGrabbing</c> 발차기 기능을 재사용합니다.
        /// (<c>RPCA_Kick</c> → 소유자 측 <c>KickCast</c>)
        /// 적중 여부는 기본 게임에서 전송하는 <c>RPCA_KickImpact</c>로 판정합니다.
        /// </summary>
        public class PacifistConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 평화? ----
            public ConfigEntry<float> InitCurseAmount { get; private set; }
            public ConfigEntry<float> HitStamina { get; private set; }
            public ConfigEntry<float> MissStamina { get; private set; }
            public ConfigEntry<float> MissDrowsy { get; private set; }
            public ConfigEntry<float> KickCooldown { get; private set; }
            public ConfigEntry<float> KickDistance { get; private set; }
            public ConfigEntry<float> KickAngle { get; private set; }
            public ConfigEntry<float> KickRagdollSeconds { get; private set; }

            // ---- 평화! ----
            public ConfigEntry<float> DownedHealAmount { get; private set; }
            public ConfigEntry<int> StreakCount { get; private set; }
            public ConfigEntry<float> StreakWindow { get; private set; }
            public ConfigEntry<float> StreakSprintDelay { get; private set; }

            public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "和平主义者", "启用职业", true,
        "「평화주의자」 직업의 활성화 여부.");
    MaxPlayers = BindL(config, "和平主义者", "最大人数", 1,
        "이번 원정에서 배정할 수 있는 평화주의자의 최대 인원수. 0 = 제한 없음. 기본값 1.");
    MinPlayers = BindL(config, "和平主义者", "最小人数", 0,
        "무작위 직업 배정 시 우선적으로 충족할 평화주의자의 최소 인원수. 기본값 0.");
    Weight = BindL(config, "和平主义者", "抽取权重", 10,
        "무작위 직업 배정 시 평화주의자가 뽑힐 확률에 적용되는 가중치. 기본값 10.");

    // ---------------- 평화? ----------------
    InitCurseAmount = BindL(config, "和平主义者", "和平？-初始诅咒", 0.20f,
        "【평화?】게임 시작 시 자동으로 얻는 저주 수치 (0.20 = 20). 기본값 0.20. 0으로 설정하면 비활성화.");
    HitStamina = BindL(config, "和平主义者", "和平？-踢中体力", 0.05f,
        "【평화?】다른 플레이어를 발차기로 맞혔을 때 얻는 추가 체력 수치 (0.05 = 5). 기본값 0.05.");
    MissStamina = BindL(config, "和平主义者", "和平？-未中扣体力", 0.05f,
        "【평화?】발차기가 플레이어에게 맞지 않았을 때 차감되는 추가 체력 수치 (0.05 = 5). 기본값 0.05.");
    MissDrowsy = BindL(config, "和平主义者", "和平？-未中困倦", 0.20f,
        "【평화?】발차기가 플레이어에게 맞지 않았을 때 증가하는 졸음 수치 (0.20 = 20). 기본값 0.20.");
    KickCooldown = BindL(config, "和平主义者", "和平？-踢人冷却", 0.7f,
        "【평화?】오른쪽 클릭으로 발차기를 할 때 적용되는 최소 간격(초). 중복 발동을 방지하기 위한 설정이다.\n" +
        "오른쪽 클릭을 누르고 있으면 원래 게임에서 약 0.2초 동안 '잡기 시작' 신호가 반복 전송된다. 발동 제한이 없으면 한 번의 입력으로 여러 번 발차기가 발생할 수 있다.\n" +
        "기본값 0.7.");
    KickDistance = BindL(config, "和平主义者", "和平？-踢人距离", 1.5f,
        "【평화?】발차기 명중 판정 거리(미터). 이 거리 안에 있고 플레이어 정면의 부채꼴 범위에 있는 대상만 명중으로 판정한다.\n" +
        "기본값 1.5 (원래 게임의 발차기 판정 거리는 약 1미터).");
    KickAngle = BindL(config, "和平主义者", "和平？-踢人角度", 60f,
        "【평화?】발차기 명중 판정 각도(도, 한쪽 기준). 대상과 발차기 사용자의 정면 방향 사이의 각도가 이 값을 초과하면 명중으로 판정하지 않는다.\n" +
        "기본값 60 (원래 게임의 발차기 판정 각도는 약 45도).");
    KickRagdollSeconds = BindL(config, "和平主义者", "和平？-击倒时长", 1f,
        "【평화?】발차기에 맞은 플레이어가 넘어져 래그돌 상태가 유지되는 시간(초). 원래 게임의 발차기 넘어짐 시간과 동일한 방식으로 적용된다.\n" +
        "기본값 1. 0으로 설정하면 상대를 넘어뜨리지 않고 체력 및 효과음만 적용한다.");

    // ---------------- 평화! ----------------
    DownedHealAmount = BindL(config, "和平主义者", "和平-昏迷治疗量", 0.025f,
        "【평화!】의식을 잃고 쓰러진 플레이어를 발로 찼을 때 감소하는 각종 부정적 상태 수치 (0.025 = 2.5). 기본값 0.025.\n" +
        "적용 대상: 부상 / 중독 / 포자 / 추위 / 더위 / 졸음 / 거미줄 / 파리지옥. (허기, 저주, 석화 제외)\n" +
        "가시와 화살은 진행자가 값을 전달할 수 없어 적용 대상에서 제외된다. 이 경우 상대를 다시 넘어뜨리지 않는다.");
    StreakCount = BindL(config, "和平主义者", "和平-连击次数", 3,
        "【평화!】의식을 잃지 않은 동일한 플레이어를 연속으로 몇 번 발로 차야 가속 효과가 발동하는지 설정한다. 기본값 3.");
    StreakWindow = BindL(config, "和平主义者", "和平-连击窗口", 10f,
        "【평화!】두 번의 발차기 명중 사이에 허용되는 최대 시간 간격(초). 이 시간이 초과되거나 중간에 다른 플레이어를 발로 차면 연속 횟수가 초기화된다. 기본값 10.");
    StreakSprintDelay = BindL(config, "和平主义者", "和平-加速延迟", 3f,
        "【평화!】연속 발차기 조건을 달성한 후, 발차기에 맞은 플레이어에게 가속 효과를 부여하기까지 기다리는 시간(초). 기본값 3.");
}
        }

        /// <summary>
        /// 햄스터(Hamster): 【전부 내 거야】시작 시 기본적으로 배낭 하나를 장착합니다.
        /// 자신의 무게가 기준치에 도달하면 일정 시간마다 「가속」 효과를 획득합니다.
        /// (개척자의 【초고속 대사】 가속 구현 방식을 참고합니다.)
        /// </summary>
        public class HamsterConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 전부 내 거야 ----
            public ConfigEntry<int> InitialBackpacks { get; private set; }
            public ConfigEntry<float> WeightThreshold { get; private set; }
            public ConfigEntry<float> SprintIntervalSeconds { get; private set; }
            public ConfigEntry<float> SprintDrowsyClearAmount { get; private set; }
            public ConfigEntry<float> ExtraStaminaIntervalSeconds { get; private set; }
            public ConfigEntry<float> ExtraStamina { get; private set; }

            // ---- 재고 정리 ----
            public ConfigEntry<float> CleanseInjuryThreshold { get; private set; }
            public ConfigEntry<float> CleanseCooldown { get; private set; }
            public ConfigEntry<bool> CleansePreferFood { get; private set; }

            public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "仓鼠", "启用职业", true,
        "「햄스터」 직업의 활성화 여부.");
    MaxPlayers = BindL(config, "仓鼠", "最大人数", 1,
        "이번 원정에서 배정할 수 있는 햄스터의 최대 인원수. 0 = 제한 없음. 기본값 1.");
    MinPlayers = BindL(config, "仓鼠", "最小人数", 0,
        "무작위 직업 배정 시 우선적으로 충족할 햄스터의 최소 인원수. 기본값 0.");
    Weight = BindL(config, "仓鼠", "抽取权重", 10,
        "무작위 직업 배정 시 햄스터가 뽑힐 확률에 적용되는 가중치. 기본값 10.");

    // ---------------- 다 내 거야 ----------------
    InitialBackpacks = BindL(config, "仓鼠", "我全都要-初始背包", 1,
        "【다 내 거야】게임 시작 시 햄스터에게 지급되는 배낭의 수량. 기본값 1 (빈 배낭 1개).\n" +
        "보급관의 「철저한 준비」와 동일한 방식으로 직업 배정 후 매 프레임 지급 여부를 확인한다. 이미 착용한 배낭은 새 배낭으로 교체된다. 0으로 설정하면 비활성화.");
    WeightThreshold = BindL(config, "仓鼠", "我全都要-负重阈值", 0.50f,
        "【다 내 거야】질주 효과를 발동하기 위해 필요한 자신의 최소 무게 수치 (0.50 = 50).\n" +
        "무게는 원래 게임에서 배낭 + 인벤토리 슬롯 3개 + 주 손 아이템 + 업고 있는 팀원을 기준으로 실시간 계산한다. 0.025 단위로 상태 배열의 Weight 항목에 기록되며, 이 모드는 해당 동기화 값을 직접 읽는다. 기본값 0.50.");
    SprintIntervalSeconds = BindL(config, "仓鼠", "我全都要-加速间隔", 10f,
        "【다 내 거야】무게 조건을 충족하면 질주 효과를 유지한다. 질주 효과가 끝나는 즉시 다시 지급하여 무한 질주를 구현한다.\n" +
        "이 값은 질주 효과를 다시 지급할 때 적용되는 최소 간격(초)이다. 기본값 10.\n" +
        "주의: 원래 게임의 에너지 드링크 질주 효과(FasterBoi)는 효과가 이미 적용된 상태에서 다시 마셔도 지속 시간이 연장되지 않는다.\n" +
        "(Affliction_FasterBoi.Stack은 totalTime의 최댓값만 취하고, 누적된 timeElapsed를 초기화하지 않는다.)\n" +
        "따라서 고정 간격으로 무조건 지급하는 대신 효과가 끝난 것을 감지한 뒤 다시 지급하도록 구현했다.\n" +
        "끊김 없는 질주를 유지하려면 이 값은 에너지 드링크의 실제 지속 시간(약 11초)보다 작아야 한다. 0 이하로 설정하면 비활성화.");
    SprintDrowsyClearAmount = BindL(config, "仓鼠", "我全都要-加速清除困倦", 0.25f,
        "【다 내 거야】에너지 드링크의 질주 효과가 끝난 뒤 플레이어에게 졸음이 추가되면, 진행자가 전달하여 상쇄하는 졸음 수치 (0.25 = 25).\n" +
        "개척자의 「초고속 대사 - 질주 후 졸음 제거」와 동일한 방식이다. 0으로 설정하면 졸음 제거를 비활성화한다.");
    ExtraStaminaIntervalSeconds = BindL(config, "仓鼠", "我全都要-额外体力间隔", 20f,
        "【다 내 거야】무게 조건을 충족했을 때 몇 초마다 추가 체력을 얻을지 설정한다. 기본값 20.\n" +
        "「다 내 거야 - 질주 간격」과는 별도로 시간을 계산한다. 0 이하로 설정하면 비활성화.");
    ExtraStamina = BindL(config, "仓鼠", "我全都要-额外体力", 0.05f,
        "【다 내 거야】무게 조건을 충족했을 때 한 번 발동할 때마다 얻는 추가 체력 수치 (0.05 = 5). 기본값 0.05. 0으로 설정하면 비활성화.");

    // ---------------- 손실 방지 ----------------
    CleanseInjuryThreshold = BindL(config, "仓鼠", "清仓-损伤阈值", 0.20f,
        "【손실 방지】한 번에 받은 부상 수치가 얼마 이상일 때 발동할지 설정한다 (0.20 = 20). 기본값 0.20.\n" +
        "상태 확인 주기(기본값 0.5초)를 기준으로 판정한다. 두 번의 확인 사이에 여러 차례 발생한 피해는 하나의 피해로 합산하여 판정한다.");
    CleanseCooldown = BindL(config, "仓鼠", "清仓-冷却", 300f,
        "【손실 방지】효과가 두 번 발동하기까지 필요한 최소 대기 시간(초). 기본값 300. 0으로 설정하면 대기 시간이 없어지지만 권장하지 않는다.");
    CleansePreferFood = BindL(config, "仓鼠", "清仓-优先食物", true,
        "【손실 방지】배낭 속 아이템을 소모할 때 음식 종류를 우선적으로 소모할지 설정한다 (베리 / 버섯 / 포장 음식 / 조리된 음식 / 알로에).\n" +
        "true = 음식 우선. 배낭에 음식이 없으면 비어 있지 않은 첫 번째 슬롯의 아이템을 소모한다. false = 첫 번째 비어 있지 않은 슬롯의 아이템을 바로 소모한다. 기본값 true.");
}
        }

        /// <summary>
        /// 소방관(Firefighter):
        /// 【따뜻한 팔】플레이어를 등에 업으면 일정 주기마다 자신과 업힌 플레이어의 손상을 치료합니다.
        /// 【화재 현장 구조】플레이어가 기절 상태(쓰러짐, 사망 제외)가 되면 생존한 소방관마다 지연 구조를 예약합니다.
        /// 예약 시간이 되면 무적 효과를 한 번 적용하고 해당 기절 플레이어의 위치로 순간이동합니다.
        /// 그 플레이어를 등에 업으면 가속과 추가 체력을 한 번 지급합니다.
        /// 【맡은 바 임무】인간 플레이어가 사망할 때마다 자신의 석화 수치가 설정된 만큼 증가합니다.
        /// (재사용 대기시간이 있으며, 해골 플레이어의 사망은 발동 조건에 포함되지 않습니다.)
        /// </summary>
        public class FirefighterConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 따뜻한 팔 ----
            public ConfigEntry<float> WarmIntervalSeconds { get; private set; }
            public ConfigEntry<float> WarmHealDebuff { get; private set; }

            // ---- 화재 현장 구조 ----
            public ConfigEntry<string> RescueInvincibleItem { get; private set; }
            public ConfigEntry<float> RescueSprintDrowsyClearAmount { get; private set; }
            public ConfigEntry<float> RescueDelaySeconds { get; private set; }
            public ConfigEntry<float> RescueExtraStamina { get; private set; }
            public ConfigEntry<float> RescueCooldownSeconds { get; private set; }
            public ConfigEntry<int> RescuePetrifyReduce { get; private set; }

            // ---- 맡은 바 임무 ----
            public ConfigEntry<float> DutyPetrify { get; private set; }
            public ConfigEntry<float> DutyCooldownSeconds { get; private set; }
            public ConfigEntry<float> DutyDrowsyInstead { get; private set; }
            public ConfigEntry<float> DutyDrowsyPetrifyThreshold { get; private set; }

            // ---- 강인한 신체 ----
            public ConfigEntry<float> SturdyIntervalSeconds { get; private set; }
            public ConfigEntry<float> SturdyDebuffReduce { get; private set; }

            public void Initialize(ConfigFile config)
            {
                // ---------------- 기본 설정 ----------------
                Enabled = BindL(config, "救火队员", "启用职业", true,
                    "「소방관」 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "救火队员", "最大人数", 1,
                    "이번 원정에서 배정할 수 있는 소방관의 최대 인원수. 0 = 제한 없음. 기본값 1.");
                MinPlayers = BindL(config, "救火队员", "最小人数", 0,
                    "무작위 직업 배정 시 우선적으로 충족할 소방관의 최소 인원수. 기본값 0.");
                Weight = BindL(config, "救火队员", "抽取权重", 10,
                    "무작위 직업 배정 시 소방관이 뽑힐 확률에 적용되는 가중치. 기본값 10.");

                // ---------------- 따뜻한 포옹 ----------------
                WarmIntervalSeconds = BindL(config, "救火队员", "温暖臂膀-间隔", 20f,
                    "【따뜻한 포옹】플레이어를 업고 있을 때 몇 초마다 치료 효과를 적용할지 설정한다. 기본값 20초. 0 이하로 설정하면 비활성화.");
                WarmHealDebuff = BindL(config, "救火队员", "温暖臂膀-减负面", 0.025f,
                    "【따뜻한 포옹】플레이어를 업고 있을 때 「따뜻한 포옹-간격」마다 업힌 플레이어의 각종 부정적 상태이상을 감소시키는 수치 (0.025 = 2.5). 기본값 0.025.\n" +
                    "적용 대상: 부상 / 중독 / 포자 / 추위 / 더위 / 졸음 / 거미줄 / 파리지옥 (허기, 저주, 석화 제외).\n" +
                    "가시와 화살은 진행자가 상태를 전달할 수 없으므로 적용 대상에서 제외된다. 업힌 플레이어에게만 적용되며 소방관 자신은 치료하지 않는다.");

                // ---------------- 긴급 구조 ----------------
                RescueInvincibleItem = BindL(config, "救火队员", "火线救援-无敌物品", "FortifiedMilk",
                    "【긴급 구조】플레이어가 기절 상태(사망이 아닌 쓰러짐)에 빠질 때 소방관에게 지급되는 무적 아이템의 프리팹 이름.\n" +
                    "기본값 FortifiedMilk = 강화 우유 (원래 게임의 무적 효과). 빈 인벤토리 슬롯에 우선 지급하며, 세 슬롯이 모두 차 있으면 발밑에 생성한다.");
                RescueSprintDrowsyClearAmount = BindL(config, "救火队员", "火线救援-加速清除困倦", 0.25f,
                    "【긴급 구조】에너지 드링크의 질주 효과가 끝난 뒤 플레이어에게 졸음이 추가되면, 진행자가 전달하여 상쇄하는 졸음 수치 (0.25 = 25).\n" +
                    "개척자의 「초고속 대사 - 질주 후 졸음 제거」와 동일한 방식이다. 0으로 설정하면 졸음 제거를 비활성화한다.");
                RescueDelaySeconds = BindL(config, "救火队员", "火线救援-延迟", 3f,
                    "【긴급 구조】플레이어가 기절한 뒤 소방관이 구조하러 이동하기까지 기다리는 시간(초). 기본값 3.\n" +
                    "대기 시간이 끝났을 때 해당 플레이어가 여전히 기절 상태이고 소방관도 생존해 있다면, 소방관에게 한 번 무적 효과를 적용한 뒤 기절한 플레이어의 위치로 순간이동시켜 구조를 기다린다.");
                RescueExtraStamina = BindL(config, "救火队员", "火线救援-额外体力", 0.70f,
                    "【긴급 구조】구조 대기 중인 기절 플레이어를 소방관이 업었을 때 한 번 지급되는 추가 체력 (0.70 = 70). 기본값 0.70. 0으로 설정하면 비활성화.\n" +
                    "주의: 원래 게임의 추가 체력에는 상한이 있다 (상한 = 1 − 석화×0.01). 상한을 초과한 수치는 그대로 버려진다.");
                RescueCooldownSeconds = BindL(config, "救火队员", "火线救援-冷却", 10f,
                    "【긴급 구조】소방관 한 명의 구조 효과가 두 번 발동하기까지 필요한 최소 대기 시간(초). 기본값 10.\n" +
                    "플레이어가 기절했을 때 소방관에게 구조 임무를 등록하면 발동한 것으로 간주한다. 재사용 대기시간 중에는 새로운 구조 임무를 등록하지 않는다.\n" +
                    "추가로 소방관 자신이 다른 플레이어를 업고 있는 동안에는 이 효과가 발동하지 않는다. 0 이하로 설정하면 재사용 대기시간이 비활성화된다.");
                RescuePetrifyReduce = BindL(config, "救火队员", "火线救援-减石化", 5,
                    "【긴급 구조】구조 대기 중인 기절 플레이어를 업었을 때 소방관 자신의 석화를 즉시 감소시키는 수치 (정수 백분율). 기본값 5 = 5포인트. 0으로 설정하면 비활성화.");

                // ---------------- 책임감 ----------------
                DutyPetrify = BindL(config, "救火队员", "尽职尽责-石化", 0.10f,
                    "【책임감】인간 플레이어가 사망했을 때 (완전한 사망만 해당하며 기절은 제외, 해골 플레이어의 사망도 제외) 모든 소방관이 각각 증가시키는 석화 수치 (0.10 = 10). 기본값 0.10. 0으로 설정하면 비활성화.\n" +
                    "이번 원정에서 각 플레이어의 첫 번째 사망은 이 효과를 발동시키지 않는다 (플레이어별로 최초 1회 면제).");
                DutyCooldownSeconds = BindL(config, "救火队员", "尽职尽责-冷却", 30f,
                    "【책임감】소방관 한 명의 석화 증가가 두 번 적용되기까지 필요한 최소 대기 시간(초). 기본값 30.\n" +
                    "인간 플레이어가 사망할 때마다 발동 조건을 확인하지만, 각 소방관은 한 번의 재사용 대기시간 동안 최대 한 번만 효과를 적용받는다. 0 이하로 설정하면 재사용 대기시간이 비활성화된다.");
                DutyDrowsyInstead = BindL(config, "救火队员", "尽职尽责-高石化改困倦", 0.20f,
                    "【책임감】자신의 석화 수치가 「높은 석화 기준」 이상이면 이번 페널티로 석화를 증가시키는 대신 졸음을 증가시킨다 (0.20 = 20). 기본값 0.20.");
                DutyDrowsyPetrifyThreshold = BindL(config, "救火队员", "尽职尽责-高石化阈值", 0.50f,
                    "【책임감】페널티가 졸음 증가로 전환되기 위해 필요한 자신의 최소 석화 수치 (0.50 = 50). 기본값 0.50.");

                // ---------------- 튼튼함 ----------------
                SturdyIntervalSeconds = BindL(config, "救火队员", "精壮体魄-间隔", 8f,
                    "【튼튼함】몇 초마다 자신의 각종 부정적 상태이상을 감소시킬지 설정한다. 기본값 8초. 0 이하로 설정하면 비활성화.");
                SturdyDebuffReduce = BindL(config, "救火队员", "精壮体魄-减负面", 0.025f,
                    "【튼튼함】한 번 발동할 때마다 자신의 각종 부정적 상태이상을 감소시키는 수치 (0.025 = 2.5). 기본값 0.025.\n" +
                    "적용 대상: 부상 / 중독 / 포자 / 추위 / 더위 / 졸음 / 거미줄 / 파리지옥 (허기, 저주, 석화 제외). 가시와 화살은 진행자가 상태를 전달할 수 없으므로 적용 대상에서 제외된다.");
            }
        }

        /// <summary>
        /// 나르시시스트(Narcissist):
        /// 【화장품 상자】새로운 구역에 진입할 때마다 선크림 스프레이 3개를 획득합니다.
        /// (인벤토리 슬롯 3개를 강제로 덮어씁니다.)
        /// 【세련됨】시작 시 기본 저주를 보유하며, 선크림 스프레이를 1개 사용할 때마다 추가 체력을 얻습니다.
        /// 또한 선크림 효과를 얻을 때마다 추가 체력을 얻습니다.
        /// 【화학 중독】선크림 스프레이를 1개 사용할 때마다 석화가 증가합니다.
        /// </summary>
        public class NarcissistConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 화장품 상자 / 세련됨 / 화학 중독 ----
            public ConfigEntry<int> SunscreenCount { get; private set; }
            public ConfigEntry<string> SunscreenItem { get; private set; }
            public ConfigEntry<float> RefinedInitCurse { get; private set; }
            public ConfigEntry<float> RefinedStamina { get; private set; }
            public ConfigEntry<float> SunscreenStatusStamina { get; private set; }
            public ConfigEntry<float> SunscreenStatusCooldown { get; private set; }
            public ConfigEntry<float> ChemicalPetrify { get; private set; }

            // ---- 세련됨 (중첩 / 온기) / 성형 / 완벽한 화장 (v1.2.0) ----
            public ConfigEntry<int> RefinedStackCap { get; private set; }
            public ConfigEntry<int> RefinedInfiniteEveryBottles { get; private set; }
            public ConfigEntry<string> RefinedWarmItem { get; private set; }
            public ConfigEntry<float> BeautyRootStamina { get; private set; }
            public ConfigEntry<int> BeautyRootPetrify { get; private set; }
            public ConfigEntry<float> BeautyAloeSprintDrowsy { get; private set; }
            public ConfigEntry<string> BeautyCoconutItem { get; private set; }
            public ConfigEntry<float> BeautyCoconutStamina { get; private set; }
            public ConfigEntry<float> BeautyCureAllStamina { get; private set; }
            public ConfigEntry<int> BeautyCureAllPetrify { get; private set; }
            public ConfigEntry<float> BeautyDelaySeconds { get; private set; }
            public ConfigEntry<float> MakeupIntervalSeconds { get; private set; }
            public ConfigEntry<int> MakeupStackThreshold { get; private set; }

            public void Initialize(ConfigFile config)
            {
                // ---------------- 基础 ----------------
                Enabled = BindL(config, "自恋狂", "启用职业", true,
                    "是否启用「自恋狂」职业。");
                MaxPlayers = BindL(config, "自恋狂", "最大人数", 1,
                    "本局最多分配多少名自恋狂。0 = 不限制。默认 1。");
                MinPlayers = BindL(config, "自恋狂", "最小人数", 0,
                    "本局至少分配多少名自恋狂（用于随机分配时优先补齐）。默认 0。");
                Weight = BindL(config, "自恋狂", "抽取权重", 10,
                    "随机分配时「自恋狂」被抽中的权重。默认 10。");

                // ---------------- 化妆盒 / 精致 / 化学中毒 ----------------
                SunscreenCount = BindL(config, "自恋狂", "化妆盒-每层数量", 3,
                    "【化妆盒】每次进入新关卡自动获得的防晒喷雾数量（默认 3）。\n" +
                    "强制覆盖该玩家 3 个物品栏（先清空目标槽位再写入，物品栏已满也能拿到）。设为 0 关闭。");
                SunscreenItem = BindL(config, "自恋狂", "化妆盒-物品", "Sunscreen",
                    "【化妆盒】发放的物品预制体名。默认 Sunscreen = 防晒喷雾。");
                RefinedInitCurse = BindL(config, "自恋狂", "精致-初始诅咒", 0.10f,
                    "【精致】开局初始自带的诅咒值（0.10 = 10 点）。默认 0.10。设为 0 关闭。\n" +
                    "与领袖「宿命」等初始诅咒同套机制（绝对赋值 + 反复校正），中途加入者复活到位后幂等补齐。");
                RefinedStamina = BindL(config, "自恋狂", "精致-额外体力", 0.30f,
                    "【精致】每用完 1 瓶防晒喷雾获得的额外体力（0.30 = 30 点）。默认 0.30。");
                SunscreenStatusStamina = BindL(config, "自恋狂", "精致-状态额外体力", 0.20f,
                    "【精致】自身每次「获得防晒状态」（使用防晒喷雾套上原版 Sunscreen 状态，含刷新）时获得的额外体力（0.20 = 20 点）。默认 0.20。设为 0 关闭。");
                SunscreenStatusCooldown = BindL(config, "自恋狂", "精致-状态额外体力冷却", 5f,
                    "【精致】「每次获得防晒状态 +额外体力」的冷却时间（秒）。默认 5。\n" +
                    "防晒状态在持续期间会被反复刷新（每次刷新都会触发一次「获得」），为防止高频刷额外体力，\n" +
                    "同一玩家在冷却时间内只结算一次。设为 0 或负数关闭冷却（不限频）。");
                ChemicalPetrify = BindL(config, "自恋狂", "化学中毒-石化", 0.10f,
                    "【化学中毒】每用完 1 瓶防晒喷雾增加的石化值（0.10 = 10 点）。默认 0.10。设为 0 关闭。");

                // ---------------- 精致（层数 / 温暖）/ 医美 / 完美妆容（v1.2.0 新增） ----------------
                RefinedStackCap = BindL(config, "自恋狂", "精致-层数上限", 6,
                    "【精致】每用完 1 瓶防晒喷雾使层数 +1，层数上限（默认 6）。整局累计，换关不重置；死亡清零。");
                RefinedInfiniteEveryBottles = BindL(config, "自恋狂", "精致-无限体力瓶数", 3,
                    "【精致】每用完多少瓶防晒喷雾获得一次无限体力。默认 3。\n每关独立计数、每关最多触发一次。");
                RefinedWarmItem = BindL(config, "自恋狂", "精致-温暖物品", "Heat Pack",
                    "【精致】每次获得防晒状态时（与「精致-状态额外体力」同一冷却判定）额外喂给玩家一次的物品，\n用来获得原版的「温暖」效果。默认 Heat Pack = 暖宝宝。留空关闭。");

                BeautyRootStamina = BindL(config, "自恋狂", "医美-根茎额外体力", 0.05f,
                    "【医美】每次食用药用根茎 MedicinalRoot 获得的额外体力（0.05 = 5 点）。默认 0.05。");
                BeautyRootPetrify = BindL(config, "自恋狂", "医美-根茎减石化", 5,
                    "【医美】每次食用药用根茎时降低的石化（整数百分比，默认 5）。");
                BeautyAloeSprintDrowsy = BindL(config, "自恋狂", "医美-芦荟加速清困倦", 0.25f,
                    "【医美】使用芦荟获得的加速结束时会清除的困倦值（0.25 = 25 点）。默认 0.25。");
                BeautyCoconutItem = BindL(config, "自恋狂", "医美-椰子物品", "Item_Coconut_half",
                    "【医美】「半个椰子」的预制体名。默认 Item_Coconut_half（椰子蓄力砸开后得到的半个椰子）。\n若与实际不符请改成正确名字。");
                BeautyCoconutStamina = BindL(config, "自恋狂", "医美-椰子额外体力", 0.075f,
                    "【医美】每次食用半个椰子获得的额外体力（0.075 = 7.5 点）。默认 0.075。");
                BeautyCureAllStamina = BindL(config, "自恋狂", "医美-万灵药额外体力", 0.50f,
                    "【医美】每次食用万灵药获得的额外体力（0.50 = 50 点）。默认 0.50。");
                BeautyCureAllPetrify = BindL(config, "自恋狂", "医美-万灵药减石化", 5,
                    "【医美】每次食用万灵药降低的石化（整数百分比，默认 5）。");
                BeautyDelaySeconds = BindL(config, "自恋狂", "医美-发放延迟", 0.5f,
                    "【医美】检测到食用后延迟多少秒再发放额外体力（秒），用于避开原版「食用熟食的额外体力」同帧结算。默认 0.5。");

                MakeupIntervalSeconds = BindL(config, "自恋狂", "完美妆容-检测间隔", 60f,
                    "【完美妆容】每隔多少秒检测一次【精致】层数是否达标（秒）。默认 60。");
                MakeupStackThreshold = BindL(config, "自恋狂", "完美妆容-层数要求", 6,
                    "【完美妆容】触发所需的【精致】层数（默认 6）。达标时获得一次加速 + 一次无敌。");
            }
        }

        /// <summary>
        /// 외톨이(LoneWolf):
        /// 【고독한 여정】주변에 다른 플레이어가 없으면 30초마다 추가 체력을 얻습니다.
        /// 주변에 플레이어가 있으면 매초 졸음이 증가합니다.
        /// (두 효과는 거리에 따라 서로 배타적으로 적용됩니다.)
        /// </summary>
        public class LoneWolfConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 고독한 여정 ----
            public ConfigEntry<float> SoloIntervalSeconds { get; private set; }
            public ConfigEntry<float> SoloRadius { get; private set; }
            public ConfigEntry<float> SoloExtraStamina { get; private set; }
            public ConfigEntry<float> NearbyRadius { get; private set; }
            public ConfigEntry<float> NearbyDrowsyInterval { get; private set; }
            public ConfigEntry<float> NearbyDrowsy { get; private set; }

            // ---- 중첩 / 모닥불 면제 / 외톨이의 복귀 (v1.2.0) ----
            public ConfigEntry<int> StackCap { get; private set; }
            public ConfigEntry<int> CampfireSafeLevels { get; private set; }
            public ConfigEntry<float> CampfireSafeRadius { get; private set; }
            public ConfigEntry<float> ReturnRadius { get; private set; }
            public ConfigEntry<float> ReturnStaminaPerStack { get; private set; }
            public ConfigEntry<float> ReturnDrowsyReduce { get; private set; }
            public ConfigEntry<int> ReturnSprintStacks { get; private set; }
            public ConfigEntry<float> ReturnCooldownSeconds { get; private set; }
            public ConfigEntry<float> StackHealIntervalSeconds { get; private set; }
            public ConfigEntry<float> StackHealAmount { get; private set; }
            public ConfigEntry<int> StackHealStacks { get; private set; }

                        public void Initialize(ConfigFile config)
            {
                // ---------------- 기본 설정 ----------------
                Enabled = BindL(config, "独狼", "启用职业", true,
                    "「외로운 늑대」 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "独狼", "最大人数", 1,
                    "한 게임에 배정할 수 있는 외로운 늑대의 최대 인원수. 0 = 제한 없음. 기본값 1.");
                MinPlayers = BindL(config, "独狼", "最小人数", 0,
                    "무작위 배정 시 우선 배정할 외로운 늑대의 최소 인원수. 기본값 0.");
                Weight = BindL(config, "独狼", "抽取权重", 10,
                    "무작위 직업 배정 시 외로운 늑대가 선택될 가중치. 기본값 10.");

                // ---------------- 고독한 길 ----------------
                SoloIntervalSeconds = BindL(config, "独狼", "独行-间隔", 30f,
                    "【고독한 길】주변에 다른 플레이어가 없을 때(자신을 중심으로 「고독-판정 반경」 안에 생존한 다른 플레이어가 없을 때) 추가 체력을 얻는 간격(초). 기본값 30. 0으로 설정하면 비활성화.");
                SoloRadius = BindL(config, "独狼", "独行-半径", 50f,
                    "【고독한 길】주변에 다른 플레이어가 없는지 판정하는 거리(미터). 외로운 늑대를 중심으로 이 반경 안에 다른 플레이어가 없으면 고독 상태로 판정한다. 기본값 50.");
                SoloExtraStamina = BindL(config, "独狼", "独行-额外体力", 0.10f,
                    "【고독한 길】고독 상태일 때 한 번의 판정으로 얻는 추가 체력(0.10 = 10). 기본값 0.10. 0으로 설정하면 비활성화.");
                NearbyRadius = BindL(config, "独狼", "同伴-半径", 15f,
                    "【고독한 길】주변에 다른 플레이어가 있는지 판정하는 거리(미터). 외로운 늑대를 중심으로 이 반경 안에 다른 플레이어가 한 명이라도 있으면 졸음 효과가 발동한다. 기본값 15.");
                NearbyDrowsyInterval = BindL(config, "独狼", "同伴-困倦间隔", 3f,
                    "【고독한 길】주변에 다른 플레이어가 있을 때 졸음을 적용하는 간격(초). 기본값 3. 0으로 설정하면 비활성화.");
                NearbyDrowsy = BindL(config, "独狼", "同伴-困倦", 0.025f,
                    "【고독한 길】주변에 다른 플레이어가 있을 때 한 번 적용되는 졸음 수치(0.025 = 2.5). 기본값 0.025. 0으로 설정하면 비활성화.");

                // ---------------- 중첩 / 모닥불 면제 / 재회 ----------------
                StackCap = BindL(config, "独狼", "独行-层数上限", 20,
                    "【고독한 길】30초마다 고독 중첩이 1 증가한다. 중첩 최대치(기본값 20). 「재회-중첩당 추가 체력」이 0.05일 때 20중첩으로 정확히 100의 추가 체력을 제공한다.");
                CampfireSafeLevels = BindL(config, "独狼", "独行-篝火豁免关卡数", 4,
                    "【고독한 길】초반 지정된 지역에서 현재 지역의 모닥불 「고독-모닥불 면제 반경」 안에 있을 경우 고독한 길 효과 전체가 적용되지 않는다(추가 체력 및 중첩을 얻지 않고, 졸음도 증가하지 않는다). 기본값 4.");
                CampfireSafeRadius = BindL(config, "独狼", "独行-篝火豁免半径", 30f,
                    "【고독한 길】모닥불 효과 면제 반경(미터). 기본값 30. 0으로 설정하면 면제 효과가 비활성화된다.");

                ReturnRadius = BindL(config, "独狼", "归队-作用半径", 20f,
                    "【재회】중첩을 소모할 때 효과를 받는 다른 플레이어와의 거리(미터, 자신 제외). 기본값 20.");
                ReturnStaminaPerStack = BindL(config, "独狼", "归队-每层额外体力", 0.05f,
                    "【재회】중첩 1개당 효과를 받는 플레이어 한 명에게 제공하는 추가 체력(0.05 = 5). 기본값 0.05.");
                ReturnDrowsyReduce = BindL(config, "独狼", "归队-减困倦", 0.30f,
                    "【재회】효과를 받는 플레이어 한 명의 졸음을 감소시키는 수치(0.30 = 30). 기본값 0.30.");
                ReturnSprintStacks = BindL(config, "独狼", "归队-加速层数", 6,
                    "【재회】소모한 중첩이 이 수치 이상이면 효과를 받는 플레이어에게 추가로 질주 효과를 부여한다. 기본값 6.");
                ReturnCooldownSeconds = BindL(config, "独狼", "归队-冷却", 90f,
                    "【재회】팀원에게 버프를 제공하는 두 번의 동작 사이에 필요한 최소 간격(초). 기본값 90.\n" +
                    "재사용 대기시간 중에도 중첩은 정상적으로 소모되어 초기화되지만, 주변 플레이어에게 버프를 제공하지 않는다.");
                StackHealIntervalSeconds = BindL(config, "独狼", "层数-减伤间隔", 60f,
                    "【외로운 늑대】중첩이 조건을 충족하는지 확인하는 간격(초). 기본값 60.");
                StackHealAmount = BindL(config, "独狼", "层数-减伤量", 0.025f,
                    "【외로운 늑대】중첩 조건을 충족했을 때 자신의 부상을 감소시키는 수치(0.025 = 2.5). 기본값 0.025.");
                StackHealStacks = BindL(config, "独狼", "层数-减伤层数", 6,
                    "【외로운 늑대】부상 감소 효과를 발동하는 데 필요한 최소 중첩 수. 기본값 6.");
            }
        }

        /// <summary>
        /// 포수(Gunner):
        /// 【포격】새로운 구역에 진입할 때마다 스카우트 대포 1개를 획득하며, 3분마다 1개를 추가로 획득합니다.
        /// 【포신 폭발】손상을 입을 때마다(손상 상태가 증가할 때마다) 폭발물 1개를 획득합니다.
        /// (인벤토리에 우선 넣으며, 인벤토리가 가득 차면 주 손에 넣어 쥡니다.)
        /// 【화력】대포에 발사된 플레이어가 포수의 효과 범위 안에 있으면 즉시 가속 효과를 얻고 풍선에 묶입니다.
        /// </summary>
        public class GunnerConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 포격 ----
            public ConfigEntry<int> LevelCannonCount { get; private set; }
            public ConfigEntry<float> CannonIntervalSeconds { get; private set; }
            public ConfigEntry<int> CannonCount { get; private set; }

            // ---- 포신 폭발 ----
            public ConfigEntry<int> ExplosiveCount { get; private set; }

            // ---- 화력 ----
            public ConfigEntry<float> FireRadius { get; private set; }
            public ConfigEntry<int> FireBalloonCount { get; private set; }
            public ConfigEntry<float> FireBalloonLifetimeSeconds { get; private set; }
            public ConfigEntry<float> FireSprintClearDrowsy { get; private set; }

                        public void Initialize(ConfigFile config)
            {
                // ---------------- 기본 설정 ----------------
                Enabled = BindL(config, "炮手", "启用职业", true,
                    "「포수」 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "炮手", "最大人数", 1,
                    "한 게임에 배정할 수 있는 포수의 최대 인원수. 0 = 제한 없음. 기본값 1.");
                MinPlayers = BindL(config, "炮手", "最小人数", 0,
                    "무작위 배정 시 우선 배정할 포수의 최소 인원수. 기본값 0.");
                Weight = BindL(config, "炮手", "抽取权重", 10,
                    "무작위 직업 배정 시 포수가 선택될 가중치. 기본값 10.");

                // ---------------- 발사! ----------------
                LevelCannonCount = BindL(config, "炮手", "开炮-每层大炮数", 1,
                    "【발사!】새 지역에 진입할 때마다 자동으로 얻는 정찰 대포 ScoutCannonItem의 수량(기본값 1).\n" +
                    "빈 인벤토리 슬롯에 우선 지급한다. 빈 슬롯이 없으면 해당 시점에는 지급하지 않고 다음 프레임에 다시 시도한다. 0으로 설정하면 비활성화.");
                CannonIntervalSeconds = BindL(config, "炮手", "开炮-大炮间隔", 180f,
                    "【발사!】정찰 대포를 추가로 얻는 간격(초). 기본값 180(3분). 0으로 설정하면 비활성화.");
                CannonCount = BindL(config, "炮手", "开炮-大炮数", 1,
                    "【발사!】대포 지급 간격이 돌아올 때 얻는 정찰 대포 ScoutCannonItem의 수량(기본값 1).");
                ExplosiveCount = BindL(config, "炮手", "炸膛-炸药", 1,
                    "【반동】부상을 입을 때(이전 검사보다 부상 상태가 증가했을 때) 얻는 다이너마이트 Dynamite의 수량(기본값 1).\n" +
                    "빈 인벤토리 슬롯에 우선 지급한다. 인벤토리 3칸이 모두 차 있으면 주 손에 넣고 강제로 들게 한다. 0으로 설정하면 비활성화.");

                // ---------------- 화력 지원 ----------------
                FireRadius = BindL(config, "炮手", "火力-半径", 15f,
                    "【화력 지원】정찰 대포에서 발사된 플레이어가 포수 중 한 명으로부터 이 거리(미터) 이내에 있으면 질주 효과와 풍선을 얻는다. 기본값 15.\n" +
                    "판정 기준은 「발사된 플레이어 ↔ 포수」 사이의 거리이며, 「대포 ↔ 포수」 사이의 거리가 아니다. 0으로 설정하면 【화력 지원】이 비활성화된다.");
                FireBalloonCount = BindL(config, "炮手", "火力-气球数", 2,
                    "【화력 지원】효과 발동 시 발사된 플레이어에게 묶어 주는 풍선의 수량(기본값 2). 0으로 설정하면 풍선 없이 질주 효과만 제공한다.");
                FireBalloonLifetimeSeconds = BindL(config, "炮手", "火力-气球清除延迟", 10f,
                    "【화력 지원】풍선을 묶은 뒤 진행자가 강제로 제거하기까지 걸리는 시간(초). 기본값 10.\n" +
                    "기본 게임의 풍선도 10초 후 자동으로 터진다(TiedBalloon.popTime). 이 값을 더 짧게 설정하면 일찍 제거하고, 더 길게 설정하면 자동으로 터지는 시간도 함께 연장된다.\n" +
                    "0으로 설정하면 직접 제거하지 않고 기본 게임의 자동 폭발에 맡긴다.");
                FireSprintClearDrowsy = BindL(config, "炮手", "火力-加速清除困倦", 0.25f,
                    "【화력 지원】질주 효과가 끝난 뒤 감소시키는 졸음 수치(0.25 = 25). 기본값 0.25. 0으로 설정하면 졸음을 감소시키지 않는다.");
            }
        }

        /// <summary>
        /// 밴드(Band):
        /// 【악기】아이템을 획득하면 트럼펫 / 스카우트 대장의 나팔 / 우정의 나팔로 교체됩니다.
        /// 등에 멘 악기의 개수에 따라 30초마다 추가 체력을 정산합니다.
        /// (세 종류를 모두 갖추면 가속 효과도 한 번 추가로 얻습니다.)
        /// 【연주】악기를 불면 효과 범위 안의 플레이어에게 이로운 효과를 줍니다.
        /// 계속해서 악기를 불면 더 강력한 효과가 추가로 발동합니다.
        /// 【밴드】주변에 다른 밴드 직업 플레이어가 있으면 추가 체력을 얻고 졸음이 제거되며,
        /// 【연주】의 효과 범위도 넓어집니다.
        /// 【허약함】시작 시 기본 저주를 보유합니다.
        /// </summary>
        public class BandConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 악기 ----
            public ConfigEntry<int> InstrumentNoChangeWeight { get; private set; }
            public ConfigEntry<int> InstrumentBugleWeight { get; private set; }
            public ConfigEntry<int> InstrumentScoutmasterWeight { get; private set; }
            public ConfigEntry<int> InstrumentMagicWeight { get; private set; }
            public ConfigEntry<string> InstrumentBlacklist { get; private set; }
            public ConfigEntry<float> InstrumentIntervalSeconds { get; private set; }
            public ConfigEntry<float> BugleExtraStamina { get; private set; }
            public ConfigEntry<float> ScoutmasterExtraStamina { get; private set; }
            public ConfigEntry<float> MagicExtraStamina { get; private set; }

            // ---- 연주 ----
            public ConfigEntry<float> BlowRadius { get; private set; }
            public ConfigEntry<float> BlowExtraStamina { get; private set; }
            public ConfigEntry<float> BlowCooldown { get; private set; }
            public ConfigEntry<float> HornSelfExtraStamina { get; private set; }
            public ConfigEntry<int> DrowsyEveryBlows { get; private set; }
            public ConfigEntry<float> DrowsyPerBlows { get; private set; }

            // ---- 밴드 ----
            public ConfigEntry<float> GroupIntervalSeconds { get; private set; }
            public ConfigEntry<float> GroupRadius { get; private set; }
            public ConfigEntry<float> GroupExtraStamina { get; private set; }
            public ConfigEntry<float> GroupClearDrowsy { get; private set; }
            public ConfigEntry<float> GroupRadiusBonus { get; private set; }
            public ConfigEntry<float> GroupRadiusBonusCap { get; private set; }

            // ---- 전직 (추가 효과) ----
            public ConfigEntry<bool> TransferEnabled { get; private set; }
            public ConfigEntry<string> TransferItems { get; private set; }
            public ConfigEntry<float> TransferRadius { get; private set; }
            public ConfigEntry<float> TransferIntervalSeconds { get; private set; }
            public ConfigEntry<int> TransferStreakRequired { get; private set; }
            public ConfigEntry<float> TransferChance { get; private set; }

            // ---- 허약함 ----
            public ConfigEntry<float> FrailInitCurse { get; private set; }

                        public void Initialize(ConfigFile config)
            {
                // ---------------- 기본 설정 ----------------
                Enabled = BindL(config, "乐队成员", "启用职业", true,
                    "「밴드」 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "乐队成员", "最大人数", 5,
                    "한 게임에 배정할 수 있는 밴드의 최대 인원수. 0 = 제한 없음. 기본값 5.");
                MinPlayers = BindL(config, "乐队成员", "最小人数", 0,
                    "무작위 배정 시 우선 배정할 밴드의 최소 인원수. 기본값 0.");
                Weight = BindL(config, "乐队成员", "抽取权重", 5,
                    "무작위 직업 배정 시 밴드가 선택될 가중치. 기본값 5.");

                // ---------------- 악기 ----------------
                InstrumentNoChangeWeight = BindL(config, "乐队成员", "乐器-不变权重", 50,
                    "【악기】아이템을 주웠을 때 원래 아이템을 그대로 유지할 가중치(기본값 50).");
                InstrumentBugleWeight = BindL(config, "乐队成员", "乐器-小号权重", 30,
                    "【악기】아이템을 주웠을 때 트럼펫 Bugle로 바뀔 가중치(기본값 30).");
                InstrumentScoutmasterWeight = BindL(config, "乐队成员", "乐器-号角权重", 10,
                    "【악기】아이템을 주웠을 때 정찰대장의 뿔피리 Bugle_Scoutmaster Variant로 바뀔 가중치(기본값 10).");
                InstrumentMagicWeight = BindL(config, "乐队成员", "乐器-友谊喇叭权重", 10,
                    "【악기】아이템을 주웠을 때 우정의 뿔피리 Bugle_Magic로 바뀔 가중치(기본값 10).");
                InstrumentBlacklist = BindL(config, "乐队成员", "乐器-黑名单",
                    "Mushroom Glow,Bugle,Bugle_Scoutmaster Variant,Bugle_Magic,Flare," +
                    "Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor,Strange Gem",
                    "【악기】아이템 교체 제외 목록(쉼표로 구분한 프리팹 이름). 목록에 포함된 아이템은 악기로 교체되지 않는다.\n" +
                    "기본적으로 수상한 버섯, 세 종류의 악기, 신호탄, 정찰대장의 부적 5종을 제외한다.");
                InstrumentIntervalSeconds = BindL(config, "乐队成员", "乐器-检测间隔", 30f,
                    "【악기】자신의 인벤토리 3칸에 악기를 소지하고 있는지 확인하는 간격(초). 기본값 30. 0으로 설정하면 비활성화.");
                BugleExtraStamina = BindL(config, "乐队成员", "乐器-小号额外体力", 0.025f,
                    "【악기】확인할 때 트럼펫 Bugle을 1개 소지하고 있으면 얻는 추가 체력(0.025 = 2.5). 기본값 0.025.");
                ScoutmasterExtraStamina = BindL(config, "乐队成员", "乐器-号角额外体力", 0.05f,
                    "【악기】확인할 때 정찰대장의 뿔피리 Bugle_Scoutmaster Variant를 1개 소지하고 있으면 얻는 추가 체력(0.05 = 5). 기본값 0.05.");
                MagicExtraStamina = BindL(config, "乐队成员", "乐器-友谊喇叭额外体力", 0.05f,
                    "【악기】확인할 때 우정의 뿔피리 Bugle_Magic를 1개 소지하고 있으면 얻는 추가 체력(0.05 = 5). 기본값 0.05.");

                // ---------------- 공연 ----------------
                BlowRadius = BindL(config, "乐队成员", "演奏-单次半径", 15f,
                    "【공연】악기를 한 번 불었을 때 효과가 적용되는 반경(미터, 자신 제외). 기본값 15.");
                BlowExtraStamina = BindL(config, "乐队成员", "演奏-单次额外体力", 0.025f,
                    "【공연】악기를 한 번 불 때 반경 안의 다른 플레이어에게 제공하는 추가 체력(0.025 = 2.5). 기본값 0.025. 0으로 설정하면 비활성화.");
                BlowCooldown = BindL(config, "乐队成员", "演奏-冷却", 1f,
                    "【공연】트럼펫을 한 번 불었을 때 효과의 재사용 대기시간 및 중복 판정 방지 시간(초). 기본값 1. 0으로 설정하면 중복 판정을 방지하지 않는다.");
                HornSelfExtraStamina = BindL(config, "乐队成员", "演奏-号角自身额外体力", 0.025f,
                    "【공연】정찰대장의 뿔피리 Bugle_Scoutmaster Variant를 불었을 때 자신에게 제공하는 추가 체력(0.025 = 2.5). 기본값 0.025. 0으로 설정하면 비활성화.");
                DrowsyEveryBlows = BindL(config, "乐队成员", "演奏-困倦每当吹响次数", 4,
                    "【공연】트럼펫, 뿔피리, 우정의 뿔피리를 합산해 몇 번 불 때마다 자신에게 졸음을 적용할지 설정한다. 기본값 4. 0으로 설정하면 비활성화.");
                DrowsyPerBlows = BindL(config, "乐队成员", "演奏-困倦量", 0.05f,
                    "【공연】「공연-졸음 적용 횟수」만큼 악기를 불 때마다 자신에게 증가하는 졸음 수치(0.05 = 5). 기본값 0.05.");

                // ---------------- 밴드 ----------------
                GroupIntervalSeconds = BindL(config, "乐队成员", "乐队-间隔", 30f,
                    "【밴드】주변의 다른 밴드 구성원 수에 따라 효과를 계산하는 간격(초). 기본값 30. 0으로 설정하면 비활성화.");
                GroupRadius = BindL(config, "乐队成员", "乐队-半径", 15f,
                    "【밴드】주변의 다른 밴드 구성원을 탐색하는 거리(미터). 기본값 15.");
                GroupExtraStamina = BindL(config, "乐队成员", "乐队-额外体力", 0.05f,
                    "【밴드】주변에 다른 밴드 구성원이 1명 있을 때마다 증가하는 추가 체력(0.05 = 5). 기본값 0.05.");
                GroupClearDrowsy = BindL(config, "乐队成员", "乐队-清除困倦", 0.30f,
                    "【밴드】주변에 다른 밴드 구성원이 1명 있을 때마다 감소하는 졸음 수치(0.30 = 30). 기본값 0.30.");
                GroupRadiusBonus = BindL(config, "乐队成员", "乐队-半径加成", 5f,
                    "【밴드】주변에 다른 밴드 구성원이 1명 있을 때마다 【공연】의 효과 반경에 추가되는 거리(미터). 기본값 5.");
                GroupRadiusBonusCap = BindL(config, "乐队成员", "乐队-半径加成上限", 20f,
                    "【밴드】의 【공연】 효과 반경에 추가할 수 있는 최대 거리(미터). 기본값 20.");

                // ---------------- 밴드 합류(추가 효과) ----------------
                TransferEnabled = BindL(config, "乐队成员", "转职-启用", true,
                    "【밴드】의 추가 효과인 「밴드 구성원 곁에서 악기를 소지하고 오래 머무른 플레이어가 일정 확률로 밴드에 합류하는 기능」의 활성화 여부.");
                TransferItems = BindL(config, "乐队成员", "转职-物品",
                    "Bugle,Bugle_Scoutmaster Variant,Bugle_Magic",
                    "【밴드】합류 판정에 필요한 악기의 프리팹 이름(쉼표로 구분).\n" +
                    "플레이어의 인벤토리 3칸 중 최소 1칸에 목록에 포함된 악기가 있어야 조건을 충족한다.\n" +
                    "기본값은 트럼펫 Bugle, 정찰대장의 뿔피리 Bugle_Scoutmaster Variant, 우정의 뿔피리 Bugle_Magic이다.");
                TransferRadius = BindL(config, "乐队成员", "转职-半径", 5f,
                    "【밴드】주변에 밴드 구성원이 있는지 판정하는 거리(미터). 기본값 5.");
                TransferIntervalSeconds = BindL(config, "乐队成员", "转职-检测间隔", 30f,
                    "【밴드】추가 효과의 조건을 확인하는 간격(초). 기본값 30. 0으로 설정하면 이 효과가 비활성화된다.");
                TransferStreakRequired = BindL(config, "乐队成员", "转职-连续次数", 2,
                    "【밴드】조건을 연속으로 몇 번 충족해야 확률에 따른 합류 판정을 시작할지 설정한다.\n" +
                    "기본값 2(즉, 약 「합류-확인 간격 × 2」초 동안 연속으로 조건을 충족해야 한다). 조건을 연속으로 충족하지 못하면 성능 절약을 위해 합류 판정을 하지 않는다.");
                TransferChance = BindL(config, "乐队成员", "转职-概率", 0.10f,
                    "【밴드】조건을 충족한 뒤 「합류-확인 간격」마다 밴드에 즉시 합류할 확률(0.10 = 10%). 기본값 0.10.\n" +
                    "이 합류는 패시브 효과로 발동하므로 합류 횟수 제한을 소모하거나 영향을 받지 않으며, 최대 인원수 제한도 무시한다.");

                // ---------------- 허약함 ----------------
                FrailInitCurse = BindL(config, "乐队成员", "体弱-初始诅咒", 0.20f,
                    "【허약함】게임 시작 시 보유하는 초기 저주 수치(0.20 = 20). 기본값 0.20. 0으로 설정하면 비활성화.\n" +
                    "리더의 「운명」 등 초기 저주와 동일한 방식으로 적용된다(절대값 지정 후 반복 보정). 게임 도중 참가한 플레이어도 부활이 완료된 뒤 중복 적용 없이 초기 저주를 보정한다.");
            }
        }

        /// <summary>대장·마일스의 잔혼 (저주받은 잔혼 / 망령들의 방해 / 봉인의 힘 / 제0호 규칙 / 봉인 해방).</summary>
        public class MilesSoulConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 저주받은 잔혼 ----
            public ConfigEntry<float> InitCurse { get; private set; }
            public ConfigEntry<bool> CurseProtectEnabled { get; private set; }
            public ConfigEntry<float> CurseCheckInterval { get; private set; }
            public ConfigEntry<bool> PandoraImmune { get; private set; }
            public ConfigEntry<bool> BeachOnly { get; private set; }

            // ---- 망령들의 방해 ----
            public ConfigEntry<float> CursePerLevel { get; private set; }
            public ConfigEntry<int> GemUsesPerScoutmaster { get; private set; }
            public ConfigEntry<float> ScoutmasterSpawnDistance { get; private set; }
            public ConfigEntry<float> ScoutmasterChaseTime { get; private set; }

            // ---- 봉인의 힘 ----
            public ConfigEntry<bool> SealEnabled { get; private set; }
            public ConfigEntry<string> SpecialItems { get; private set; }
            public ConfigEntry<float> RemoteGemPetrifyThreshold { get; private set; }
            public ConfigEntry<float> RemoteGemCheckInterval { get; private set; }
            public ConfigEntry<float> RemoteGemUseCooldown { get; private set; }
            public ConfigEntry<float> HealingPetrify { get; private set; }
            public ConfigEntry<float> HealingHunger { get; private set; }
            public ConfigEntry<float> HealingFirstCurse { get; private set; }
            public ConfigEntry<float> SuperJumpPetrify { get; private set; }
            public ConfigEntry<float> SuperJumpHunger { get; private set; }
            public ConfigEntry<float> SuperJumpExtraStamina { get; private set; }
            public ConfigEntry<float> SuperJumpFirstCurse { get; private set; }
            public ConfigEntry<float> ClonePetrify { get; private set; }
            public ConfigEntry<float> CloneHunger { get; private set; }
            public ConfigEntry<float> CloneExtraStamina { get; private set; }
            public ConfigEntry<float> CloneFirstCurse { get; private set; }
            public ConfigEntry<float> AmbitionPetrify { get; private set; }
            public ConfigEntry<float> AmbitionHunger { get; private set; }
            public ConfigEntry<float> AmbitionExtraStamina { get; private set; }
            public ConfigEntry<float> AmbitionFirstCurse { get; private set; }
            public ConfigEntry<float> PowerCurse { get; private set; }

            // ---- 제0호 규칙 ----
            public ConfigEntry<bool> RuleZeroHealAssist { get; private set; }
            public ConfigEntry<float> RuleZeroHealAssistExtraStamina { get; private set; }
            public ConfigEntry<string> RuleZeroInvincibleItem { get; private set; }
            public ConfigEntry<float> RuleZeroTeleportCooldown { get; private set; }
            public ConfigEntry<float> RuleZeroDeathInjury { get; private set; }
            public ConfigEntry<float> RuleZeroNearbyInterval { get; private set; }
            public ConfigEntry<float> RuleZeroNearbyRadius { get; private set; }
            public ConfigEntry<float> RuleZeroNearbyStamina { get; private set; }

            // ---- 봉인 해방 ----
            public ConfigEntry<bool> SealReleaseEnabled { get; private set; }
            public ConfigEntry<float> SealReleaseExtraStamina { get; private set; }

                        public void Initialize(ConfigFile config)
            {
                // ---------------- 기본 설정 ----------------
                Enabled = BindL(config, "残魂", "启用职业", true,
                    "「정찰대장의 영혼」 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "残魂", "最大人数", 1,
                    "한 게임에 배정할 수 있는 정찰대장의 영혼 최대 인원수. 0 = 제한 없음. 기본값 1.");
                MinPlayers = BindL(config, "残魂", "最小人数", 0,
                    "무작위 배정 시 우선 배정할 정찰대장의 영혼 최소 인원수. 기본값 0.");
                Weight = BindL(config, "残魂", "抽取权重", 5,
                    "무작위 직업 배정 시 정찰대장의 영혼이 선택될 가중치. 기본값 5.");

                // ---------------- 저주받은 영혼 ----------------
                InitCurse = BindL(config, "残魂", "受诅残魂-初始诅咒", 0.15f,
                    "【저주받은 영혼】게임 시작 시 보유하는 초기 저주 수치(0.15 = 15). 기본값 0.15. 0으로 설정하면 비활성화.\n" +
                    "리더의 「운명」 등 초기 저주와 동일한 방식으로 적용된다(절대값 지정 후 반복 보정). 게임 도중 참가한 플레이어도 부활이 완료된 뒤 중복 적용 없이 초기 저주를 보정한다.");
                CurseProtectEnabled = BindL(config, "残魂", "受诅残魂-保护启用", true,
                    "【저주받은 영혼】저주 보호 기능의 활성화 여부. 자신의 직업 효과와 「마법사 - 마법 두루마리 - 정화」를 제외하고,\n" +
                    "어떤 방법으로든 자신의 저주가 감소하면 가장 최근에 기록된 저주 수치로 강제로 복구한다. 기본값 true.");
                CurseCheckInterval = BindL(config, "残魂", "受诅残魂-检测间隔", 1f,
                    "【저주받은 영혼】외부 효과로 자신의 저주가 감소했는지 확인하는 간격(초). 기본값 1.");
                PandoraImmune = BindL(config, "残魂", "受诅残魂-免疫潘多拉", true,
                    "【저주받은 영혼】판도라의 자식의 「판도라」 효과에 면역이 되는지 설정한다(판도라의 상자가 적용되지 않음). 기본값 true.\n" +
                    "성자의 「초연」 효과와 동일한 판도라 적용 방지 기능을 사용한다.");
                BeachOnly = BindL(config, "残魂", "受诅残魂-仅海滩可成为", true,
                    "【저주받은 영혼】첫 번째 지역인 해안(Shore 생물군계)에서만 이 직업을 얻을 수 있도록 제한할지 설정한다.\n" +
                    "해안 모닥불에 불을 붙여 두 번째 지역(열대우림 / 버섯 숲 등)으로 이동한 뒤에는 새로운 중도 참가자와 현재 플레이어의 직업 변경 모두 정찰대장의 영혼으로 변경할 수 없다.\n" +
                    "이미 이 직업으로 배정된 플레이어는 영향을 받지 않으며, 추가 배정만 제한된다. 기본값 true.");

                // ---------------- 영혼의 방해 ----------------
                CursePerLevel = BindL(config, "残魂", "众魂阻挠-每层诅咒", 0.05f,
                    "【영혼의 방해】새 지역에 진입할 때마다 자신에게 추가되는 저주(0.05 = 5). 기본값 0.05.\n" +
                    "정상(Peak 생물군계)과 나디르(Void 생물군계)에 진입할 때는 저주가 추가되지 않는다.");
                GemUsesPerScoutmaster = BindL(config, "残魂", "众魂阻挠-触发次数", 13,
                    "【영혼의 방해】정찰 보석 아이템(끈기 / 진취 / 환대 / 야망)을 누적 몇 회 사용하면 자신의 반경 바깥에 정찰대장 1명이 생성되는지 설정한다.\n" +
                    "기본값 13. 0으로 설정하면 비활성화.");
                ScoutmasterSpawnDistance = BindL(config, "残魂", "众魂阻挠-生成距离", 30f,
                    "【영혼의 방해】정찰대장이 생성되는 거리. 자신을 기준으로 지정된 거리 바깥의 무작위 방향에 생성된다(미터). 기본값 30.");
                ScoutmasterChaseTime = BindL(config, "残魂", "众魂阻挠-追击时间", 30f,
                    "【영혼의 방해】정찰대장이 생성된 뒤 강제로 추격하는 시간(초). 시간이 지나면 기본 AI로 돌아간다. 기본값 30.");

                // ---------------- 봉인의 힘 ----------------
                SealEnabled = BindL(config, "残魂", "封印之力-启用", true,
                    "【봉인의 힘】전체 기능 활성화 여부. 활성화하면 「특수 아이템」을 제외한 모든 아이템은 주울 때 즉시 사라진다. 기본값 true.");
                SpecialItems = BindL(config, "残魂", "封印之力-特殊物品",
                    "Mushroom Glow,Flare,Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor,Strange Gem,Backpack,Fannypack",
                    "【봉인의 힘】특수 아이템 허용 목록(쉼표로 구분한 프리팹 이름). 목록에 포함된 아이템은 정상적으로 획득할 수 있다.\n" +
                    "기본값 = 수상한 버섯, 신호탄, 정찰대장의 끈기 / 진취 / 환대 / 야망 / 명예, 이상한 수정, 배낭, 허리 가방.");
                RemoteGemPetrifyThreshold = BindL(config, "残魂", "封印之力-客机判定阈值", 2.5f,
                    "【봉인의 힘】클라이언트 플레이어가 「정찰 보석 아이템을 사용했다」고 판정하기 위한 기준값(점수).\n" +
                    "정찰 보석의 직접 사용은 사용자의 클라이언트에서만 처리되는 로컬 동작이며 RPC를 전송하지 않으므로 호스트가 직접 감지할 수 없다.\n" +
                    "따라서 클라이언트 플레이어는 정찰 보석을 손에 든 상태(CharacterData.currentItem)에서 석화 수치가 한 번에 이 기준값 이상 증가하면 보석을 사용한 것으로 간주한다. 기본값 2.5.\n" +
                    "용광로 / 안개 늪의 특수 바위는 접촉할 때마다 정확히 2.5 증가하므로 발동하지 않고, 보석 사용 시에는 2.5보다 큰 석화 증가가 발생하므로 발동한다.\n" +
                    "0 또는 음수로 설정하면 클라이언트 판정 기능이 비활성화된다(클라이언트의 보석 사용을 감지하지 못함).");
                RemoteGemCheckInterval = BindL(config, "残魂", "封印之力-客机判定间隔", 0.5f,
                    "【봉인의 힘】클라이언트의 「보석을 손에 든 상태 + 석화 증가」 조건을 확인하는 간격(초). 기본값 0.5.");
                RemoteGemUseCooldown = BindL(config, "残魂", "封印之力-客机判定冷却", 1.5f,
                    "【봉인의 힘】메인 모드 또는 최신 보조 모드가 설치되지 않은 클라이언트에서 네 가지 정찰 보석 효과가 발동하는 재사용 대기시간(초).\n" +
                    "같은 플레이어가 같은 보석을 대기시간 안에 다시 사용하면 석화 감소 등을 포함한 해당 직업 효과가 발동하지 않는다.\n" +
                    "정상적인 RPC, 먹이기, 석화 변화 추정 판정 모두 이 제한을 적용한다. 다른 보석으로 바꾸어 사용하면 영향을 받지 않는다. 기본값 1.5.");

                HealingPetrify = BindL(config, "残魂", "毅力-石化", 0.10f,
                    "【정찰대장의 끈기 Amulet_Healing】사용할 때마다 즉시 감소하는 석화 수치(0.10 = 10). 기본값 0.10.");
                HealingHunger = BindL(config, "残魂", "毅力-饥饿", 0.10f,
                    "【정찰대장의 끈기】사용할 때마다 즉시 감소하는 허기 수치(0.10 = 10). 기본값 0.10.");
                HealingFirstCurse = BindL(config, "残魂", "毅力-首拾诅咒", 0.05f,
                    "【정찰대장의 끈기】이번 게임에서 처음 획득했을 때 감소하는 저주 수치(0.05 = 5). 기본값 0.05.");

                SuperJumpPetrify = BindL(config, "残魂", "进取-石化", 0.05f,
                    "【정찰대장의 진취 Amulet_SuperJump】사용할 때마다 즉시 감소하는 석화 수치(0.05 = 5). 기본값 0.05.");
                SuperJumpHunger = BindL(config, "残魂", "进取-饥饿", 0.05f,
                    "【정찰대장의 진취】사용할 때마다 즉시 감소하는 허기 수치(0.05 = 5). 기본값 0.05.");
                SuperJumpExtraStamina = BindL(config, "残魂", "进取-额外体力", 0.05f,
                    "【정찰대장의 진취】사용할 때마다 즉시 증가하는 추가 체력(0.05 = 5). 기본값 0.05. 0으로 설정하면 비활성화.");
                SuperJumpFirstCurse = BindL(config, "残魂", "进取-首拾诅咒", 0.05f,
                    "【정찰대장의 진취】이번 게임에서 처음 획득했을 때 감소하는 저주 수치(0.05 = 5). 기본값 0.05.");

                ClonePetrify = BindL(config, "残魂", "盛情-石化", 0.20f,
                    "【정찰대장의 환대 Amulet_Clone】사용하여 아이템 복사에 성공했을 때 즉시 감소하는 석화 수치(0.20 = 20). 기본값 0.20.");
                CloneHunger = BindL(config, "残魂", "盛情-饥饿", 0.10f,
                    "【정찰대장의 환대】아이템 복사에 성공했을 때 즉시 감소하는 허기 수치(0.10 = 10). 기본값 0.10.");
                CloneExtraStamina = BindL(config, "残魂", "盛情-额外体力", 0.20f,
                    "【정찰대장의 환대】아이템 복사에 성공했을 때 즉시 증가하는 추가 체력(0.20 = 20). 기본값 0.20. 0으로 설정하면 비활성화.");
                CloneFirstCurse = BindL(config, "残魂", "盛情-首拾诅咒", 0.05f,
                    "【정찰대장의 환대】이번 게임에서 처음 획득했을 때 감소하는 저주 수치(0.05 = 5). 기본값 0.05.");

                AmbitionPetrify = BindL(config, "残魂", "野心-石化", 0.25f,
                    "【정찰대장의 야망 Amulet_InfiniteStamina】사용할 때마다 즉시 감소하는 석화 수치(0.25 = 25). 기본값 0.25.");
                AmbitionHunger = BindL(config, "残魂", "野心-饥饿", 0.10f,
                    "【정찰대장의 야망】사용할 때마다 즉시 감소하는 허기 수치(0.10 = 10). 기본값 0.10.");
                AmbitionExtraStamina = BindL(config, "残魂", "野心-额外体力", 0.25f,
                    "【정찰대장의 야망】사용할 때마다 즉시 증가하는 추가 체력(0.25 = 25). 기본값 0.25.");
                AmbitionFirstCurse = BindL(config, "残魂", "野心-首拾诅咒", 0.05f,
                    "【정찰대장의 야망】이번 게임에서 처음 획득했을 때 감소하는 저주 수치(0.05 = 5). 기본값 0.05.");

                PowerCurse = BindL(config, "残魂", "童军力量-诅咒", 0.10f,
                    "【정찰대장의 힘】네 종류의 정찰 보석 아이템을 모두 획득한 뒤 추가로 감소하는 저주 수치(0.10 = 10).\n" +
                    "저주를 제외한 모든 부정적인 상태이상도 함께 제거한다(석화 포함). 기본값 0.10.");

                // ---------------- 규칙 제로 ----------------
                RuleZeroHealAssist = BindL(config, "残魂", "零号守则-毅力助人", true,
                    "【규칙 제로】정찰대장의 끈기를 「기절 상태(쓰러졌지만 사망하지 않은 상태)」인 다른 플레이어에게 먹였을 때:\n" +
                    "이번 사용으로 자신에게 추가된 석화를 동일한 양만큼 제거하여 석화의 최종 변화량을 0으로 만든다. 또한 이번 사용은 【영혼의 방해】 누적 횟수에 포함되지 않는다.\n" +
                    "세 가지 상황을 구분해야 한다(끈기만 해당): 자신에게 사용 = 봉인의 힘 효과(석화 -10 / 허기 -10);\n" +
                    "기절하지 않은 다른 플레이어에게 먹임 = 직업 효과 없음(기본 게임에서 증가하는 석화가 그대로 적용되며 사용 횟수에도 포함됨); 기절한 플레이어에게 먹임 = 이 설정의 효과. 기본값 true.");
                RuleZeroHealAssistExtraStamina = BindL(config, "残魂", "零号守则-额外体力", 0.30f,
                    "【규칙 제로】정찰대장의 끈기를 「기절 상태(쓰러졌지만 사망하지 않은 상태)」인 플레이어에게 먹였을 때, 이번 사용으로 추가된 석화를 동일한 양만큼 제거하는 것 외에 자신에게 제공하는 추가 체력(0.30 = 30). 기본값 0.30. 0으로 설정하면 비활성화.");
                RuleZeroInvincibleItem = BindL(config, "残魂", "零号守则-无敌物品", "FortifiedMilk",
                    "【규칙 제로】다른 플레이어가 기절 상태에 빠졌을 때 자신에게 적용하는 무적 효과 아이템(기본값 FortifiedMilk).\n" +
                    "비워 두면 무적 효과를 적용하지 않고 순간이동만 수행한다.");
                RuleZeroTeleportCooldown = BindL(config, "残魂", "零号守则-传送冷却", 10f,
                    "【규칙 제로】「플레이어 기절 → 무적 효과 적용 + 기절한 플레이어에게 순간이동」이 발동하는 재사용 대기시간(초). 기본값 10. 0으로 설정하면 대기시간이 비활성화된다.");
                RuleZeroDeathInjury = BindL(config, "残魂", "零号守则-死亡损伤", 0.10f,
                    "【규칙 제로】플레이어가 1명 사망할 때마다 자신에게 증가하는 부상 수치(0.10 = 10). 기본값 0.10.");
                RuleZeroNearbyInterval = BindL(config, "残魂", "零号守则-附近玩家-间隔", 30f,
                    "【규칙 제로】자신을 중심으로 지정된 반경 안에 있는 플레이어 수를 확인하는 간격(초). 기본값 30. 0으로 설정하면 비활성화.");
                RuleZeroNearbyRadius = BindL(config, "残魂", "零号守则-附近玩家-半径", 30f,
                    "【규칙 제로】주변 플레이어 수를 확인하는 반경(미터). 기본값 30.");
                RuleZeroNearbyStamina = BindL(config, "残魂", "零号守则-附近玩家-额外体力", 0.05f,
                    "【규칙 제로】판정 반경 안에 있는 플레이어가 1명 늘어날 때마다 자신에게 증가하는 추가 체력(자신 제외, 0.05 = 5). 기본값 0.05.\n" +
                    "예: 반경 안에 다른 플레이어가 4명 있으면 한 번에 +0.20(20)을 얻는다.");

                // ---------------- 봉인 해제 ----------------
                SealReleaseEnabled = BindL(config, "残魂", "封印解放-启用", true,
                    "【봉인 해제】나디르에서 정찰대장의 영혼을 해방했을 때 현재 게임에 있는 모든 플레이어의 부정적인 상태이상을 제거하고,\n" +
                    "저주와 석화를 포함한 모든 상태이상을 해제한 뒤 추가 체력을 제공하는 기능의 활성화 여부. 기본값 true.");
                SealReleaseExtraStamina = BindL(config, "残魂", "封印解放-额外体力", 1f,
                    "【봉인 해제】해방 시 현재 게임에 있는 각 플레이어에게 제공하는 추가 체력(1 = 100). 기본값 1.");
            }
        }

        /// <summary>
        /// 감염자:【 감염자 】(미끄러운 등반 + 사망 시 벌레 생성) / 【분해자】 / 【블록체인】 / 【수많은 감염자】 / 【감염자 독은 자식을 해치지 않는다】.
        ///
        /// 설명: 이 직업에는 효과음 관련 기능이 없습니다.
        /// (PEAK의 효과음은 완전히 로컬에서 재생되며 네트워크로 오디오가 전송되지 않습니다.
        /// 이 모드는 호스트에만 설치되므로 클라이언트 측에서 효과음을 교체하거나 재생할 수 없어 실익이 적습니다.)
        /// 등반 중 「속도 감소」 효과도 구현할 수 없습니다.
        /// (`climbMod` 배율은 등반하는 플레이어의 클라이언트에서 광선이 충돌한 표면을 기준으로 계산되므로
        /// 호스트가 변경할 수 없습니다.)
        /// 따라서 「주기적으로 등반을 강제로 중단시키기(춤추기 / 손 놓기)」 방식으로
        /// 「체력 소모 증가」 효과를 대신 구현합니다.
        /// </summary>
        public class QuConfig
        {
            // ---- 기본 ----
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---- 【감염자】미끄러운 등반 ----
            public ConfigEntry<bool> ClimbEnabled { get; private set; }
            public ConfigEntry<float> ClimbInterval { get; private set; }
            public ConfigEntry<bool> ClimbIgnoreAids { get; private set; }

            // ---- 【감염자】사망 시 벌레 생성 ----
            public ConfigEntry<bool> DeathWormEnabled { get; private set; }

            // ---- 【분해자】 ----
            public ConfigEntry<bool> DecomposerEnabled { get; private set; }
            public ConfigEntry<float> DecomposerHunger { get; private set; }
            public ConfigEntry<string> DecomposerItems { get; private set; }

            // ---- 【블록체인】 ----
            public ConfigEntry<bool> BlockchainEnabled { get; private set; }
            public ConfigEntry<float> BlockchainInterval { get; private set; }
            public ConfigEntry<float> BlockchainSelfSporeClear { get; private set; }
            public ConfigEntry<float> BlockchainAllySpore { get; private set; }
            public ConfigEntry<float> BlockchainRadius { get; private set; }
            public ConfigEntry<float> BlockchainFeedSpore { get; private set; }
            public ConfigEntry<int> BlockchainCampfireSafeLevels { get; private set; }
            public ConfigEntry<float> BlockchainCampfireSafeRadius { get; private set; }
            public ConfigEntry<bool> BlockchainConvertEnabled { get; private set; }
            public ConfigEntry<float> BlockchainConvertThreshold { get; private set; }
            public ConfigEntry<bool> BlockchainRewardWorm { get; private set; }

            // ---- 【수많은 감염자】 ----
            public ConfigEntry<bool> ManyQuEnabled { get; private set; }
            public ConfigEntry<int> ManyQuTriggerCount { get; private set; }
            public ConfigEntry<float> ManyQuInterval { get; private set; }
            public ConfigEntry<float> ManyQuHunger { get; private set; }
            public ConfigEntry<float> ManyQuStamina { get; private set; }
            public ConfigEntry<float> ManyQuQuRadius { get; private set; }
            public ConfigEntry<float> ManyQuThresholdRadius { get; private set; }
            public ConfigEntry<int> ManyQuMaxStacks { get; private set; }
            public ConfigEntry<int> ManyQuSpeedWormCount { get; private set; }
            public ConfigEntry<int> ManyQuSpeedQuCount { get; private set; }
            public ConfigEntry<int> ManyQuInfiniteQuCount { get; private set; }

            // ---- 【감염자 독은 자식을 해치지 않는다】 ----
            public ConfigEntry<bool> ToxinEnabled { get; private set; }
            public ConfigEntry<float> ToxinCurse { get; private set; }

            
public void Initialize(ConfigFile config)
{
    // ---------------- 기본 설정 ----------------
    Enabled = BindL(config, "区", "启用职业", true,
        "감염자 직업의 활성화 여부.");

    MaxPlayers = BindL(config, "区", "最大人数", 4,
        "이번 게임에서 감염자를 최대 몇 명까지 배정할지 설정합니다. 0 = 제한 없음. 기본값 4.\n" +
        "【감염자의 무리】는 자신의 반경 내 생존한 감염자 수(자신 포함)에 따라 효과가 강화됩니다.\n" +
        "또한 【블록체인】으로 포자가 과도하게 쌓인 플레이어를 감염자로 강제 전환하므로,\n" +
        "주변에 여러 감염자가 모일 수 있도록 기본값을 4명으로 설정합니다.");

    MinPlayers = BindL(config, "区", "最小人数", 0,
        "무작위 직업 배정 시 감염자를 최소 몇 명까지 우선 배정할지 설정합니다. 기본값 0.");

    Weight = BindL(config, "区", "抽取权重", 5,
        "무작위 직업 배정에서 감염자가 선택될 확률 가중치입니다. 기본값 5.");

    // ---------------- 【?! 감염자?!】 등반 방해 ----------------
    ClimbEnabled = BindL(config, "区", "攀爬-启用", true,
        "【?! 감염자?!】 등반 중 항상 비에 젖은 것처럼 미끄러지는 효과를 활성화합니다. 기본값 true.\n" +
        "원래 게임의 등반 속도와 등반 체력 소모 배율은 등반하는 플레이어의 클라이언트에서 계산되므로,\n" +
        "호스트가 직접 변경할 수 없습니다. 따라서 등반 속도 감소 효과는 구현하지 않았습니다.\n" +
        "대신 일정 간격으로 강제로 손을 놓게 하여 다시 벽을 잡고 등반하도록 만드는 방식으로\n" +
        "추가적인 체력 소모 효과를 구현합니다.");

    ClimbInterval = BindL(config, "区", "攀爬-间隔", 0.5f,
        "【?! 감염자?!】 등반 중 몇 초마다 강제로 등반을 중단시킬지 설정합니다. 단위: 초. 기본값 0.5.\n" +
        "0 또는 음수로 설정하면 비활성화됩니다.\n" +
        "발동하면 캐릭터가 손을 놓고 떨어지며, 다시 벽을 잡아야 등반을 이어갈 수 있습니다.\n" +
        "시간은 실제 등반 중일 때만 누적됩니다. 손을 놓으면 시간이 초기화되며,\n" +
        "다시 벽을 잡고 설정된 시간만큼 등반해야 효과가 다시 발동합니다.");

    ClimbIgnoreAids = BindL(config, "区", "攀爬-忽略攀爬物", true,
        "【?! 감염자?!】 설치하거나 매달린 등반 보조물을 이용할 때 강제 손 놓기 효과를 무시할지 설정합니다. 기본값 true.\n" +
        "true = 자연 암벽을 등반할 때만 손을 놓습니다.\n" +
        "      밧줄, 중력 밧줄, 사슬, 덩굴, 피톤 및 곡괭이 등 등반 보조물에서는 발동하지 않습니다.\n" +
        "false = 자연 암벽과 밧줄, 덩굴 등 모든 등반 상황에서 손을 놓습니다.");

    // ---------------- 【?! 감염자?!】 사망 시 벌레 생성 ----------------
    DeathWormEnabled = BindL(config, "区", "死亡生成虫儿-启用", true,
        "【?! 감염자?!】 감염자가 완전히 사망했을 때 시체 위치에 구워진 얼리버드 벌레 1마리를 생성할지 설정합니다. 기본값 true.");

    // ---------------- 【분해자】 ----------------
    DecomposerEnabled = BindL(config, "区", "分解者-启用", true,
        "【분해자】 아래 아이템 목록에 포함된 물건을 주우면 아이템이 사라지고 자신의 허기가 감소하는 효과를 활성화합니다. 기본값 true.");

    DecomposerHunger = BindL(config, "区", "分解者-饥饿", 0.05f,
        "【분해자】 효과가 발동할 때 자신의 허기를 감소시키는 양입니다. 0.05 = 5포인트. 기본값 0.05.");

    DecomposerItems = BindL(config, "区", "分解者-物品池",
        "Berrynana Peel Pink Variant,Berrynana Peel Blue Variant,Berrynana Peel Brown Variant," +
        "Berrynana Peel Yellow,FireWood,Torch,Mushroom Lace Poison,Mushroom Cluster Poison," +
        "Mushroom Normie Poison,BounceShroom,ShelfShroom,CloudFungus,WarpFungus,HealingPuffShroom," +
        "CactusBall,MagicBean,Guidebook,GuidebookPageScroll Variant,GuidebookPage," +
        "BookOfBones",
        "【분해자】 주웠을 때 아이템이 즉시 분해되는 물건 목록입니다. 영문 쉼표로 구분합니다. 기본값은 다음과 같습니다.\n" +
        "바나나 껍질 4종, 장작, 횃불, 독버섯 3종, 탄력 버섯, 선반 버섯, 구름 버섯, 워프 버섯, 치유 버섯,\n" +
        "선인장 열매, 마법 콩, 여행 안내서, 두루마리, 뼈의 서.\n" +
        "⚠ 찢어진 책 페이지(두루마리 사용 후 생성되는 종이 포함)는 이 목록에 별도로 추가할 필요가 없습니다.\n" +
        "해당 아이템의 프리팹 이름은 GuidebookPage로 시작하며, 코드에서 이 접두어를 기준으로 처리합니다.\n" +
        "목록에 잘못된 이름이나 게임에 존재하지 않는 이름을 입력하면 자동으로 건너뜁니다.");

    // ---------------- 【블록체인】 ----------------
    BlockchainEnabled = BindL(config, "区", "区块链-启用", true,
        "【블록체인】 효과의 활성화 여부입니다. 기본값 true.");

    BlockchainInterval = BindL(config, "区", "区块链-间隔", 7f,
        "【블록체인】 자신의 포자 제거, 주변 플레이어의 포자 증가, 감염 판정을 몇 초마다 처리할지 설정합니다. 기본값 7초.");

    BlockchainSelfSporeClear = BindL(config, "区", "区块链-自身清除孢子", 1f,
        "【블록체인】 한 번 처리할 때 자신의 포자를 얼마나 제거할지 설정합니다. 1 = 100포인트. 기본값 1.\n" +
        "0으로 설정하면 비활성화됩니다.");

    BlockchainAllySpore = BindL(config, "区", "区块链-同伴孢子", 0.025f,
        "【블록체인】 효과 범위 안에 있는 감염자가 아닌 다른 모든 플레이어에게 추가할 포자 수치입니다.\n" +
        "0.025 = 2.5포인트. 기본값 0.025.\n" +
        "감염자가 여러 명 있어도 중복 적용되지 않습니다. 반경 10m 안에 생존한 감염자가 한 명이라도 있으면 한 번만 적용됩니다.");

    BlockchainRadius = BindL(config, "区", "区块链-作用半径", 10f,
        "【블록체인】 효과가 적용되는 반경입니다. 단위: 미터.\n" +
        "범위 안의 다른 플레이어는 포자가 증가하며, 포자가 과도하게 쌓인 플레이어는 감염자로 강제 전환됩니다. 기본값 10.");

    BlockchainFeedSpore = BindL(config, "区", "区块链-喂食孢子", 0.15f,
        "【블록체인】 감염자가 다른 플레이어에게 얼리버드 벌레를 먹일 때 대상 플레이어에게 추가되는 포자 수치입니다.\n" +
        "벌레가 구워졌는지 여부와 관계없이 적용됩니다. 0.15 = 15포인트. 기본값 0.15.");

    BlockchainCampfireSafeLevels = BindL(config, "区", "区块链-篝火豁免关卡数", 4,
        "【블록체인】 현재 구역의 모닥불 근처에 있는 감염자가 다른 플레이어에게 포자를 전파하지 않는 구역 수입니다. 기본값 4.\n" +
        "이 설정은 【블록체인-동료 포자】 효과에만 영향을 줍니다.\n" +
        "자신의 포자 제거와 기존 포자에 의한 감염 판정에는 영향을 주지 않습니다.\n" +
        "감염자가 여러 명이면 효과 범위 안에 면제 구역 밖에 있는 감염자가 한 명이라도 있는지 판정합니다.\n" +
        "0으로 설정하면 면제 효과가 비활성화됩니다.");

    BlockchainCampfireSafeRadius = BindL(config, "区", "区块链-篝火豁免半径", 50f,
        "【블록체인】 모닥불 면제 여부를 판정하는 반경입니다. 단위: 미터. 기본값 50.\n" +
        "0으로 설정하면 면제 효과가 비활성화됩니다.");

    BlockchainConvertEnabled = BindL(config, "区", "区块链-传染启用", true,
        "【블록체인】 포자가 기준치 이상인 플레이어가 효과 범위 안에 있을 때 감염자로 강제 전환할지 설정합니다. 기본값 true.");

    BlockchainConvertThreshold = BindL(config, "区", "区块链-传染阈值", 0.5f,
        "【블록체인】 감염에 필요한 포자 기준치입니다. 0.5 = 50포인트. 기본값 0.5.");

    BlockchainRewardWorm = BindL(config, "区", "区块链-奖励虫儿", true,
        "【블록체인】 다른 플레이어를 감염자로 전환하는 데 성공했을 때, 생존한 모든 감염자에게 얼리버드 벌레 1마리씩 지급할지 설정합니다. 기본값 true.");

    // ---------------- 【감염자의 무리】 ----------------
    ManyQuEnabled = BindL(config, "区", "好多区-启用", true,
        "【감염자의 무리】 효과의 활성화 여부입니다. 기본값 true.");

    ManyQuTriggerCount = BindL(config, "区", "好多区-触发次数", 5,
        "【감염자의 무리】 분해자 효과가 몇 번 발동할 때마다 얼리버드 벌레 1마리를 얻을지 설정합니다.\n" +
        "각 플레이어별로 횟수를 따로 계산합니다. 기본값 5. 0으로 설정하면 비활성화됩니다.");

    ManyQuInterval = BindL(config, "区", "好多区-间隔", 60f,
        "【감염자의 무리】 벌레 및 주변 감염자 수에 따른 보너스를 몇 초마다 계산할지 설정합니다. 기본값 60초.");

    ManyQuHunger = BindL(config, "区", "好多区-减饥饿", 0.025f,
        "【감염자의 무리】 벌레 또는 주변 감염자 1명당 자신의 허기를 감소시키는 양입니다.\n" +
        "0.025 = 2.5포인트. 기본값 0.025.");

    ManyQuStamina = BindL(config, "区", "好多区-额外体力", 0.025f,
        "【감염자의 무리】 벌레 또는 주변 감염자 1명당 추가 체력을 증가시키는 양입니다.\n" +
        "0.025 = 2.5포인트. 기본값 0.025.");

    ManyQuQuRadius = BindL(config, "区", "好多区-区半径", 30f,
        "【감염자의 무리】 자신의 반경 몇 미터 안에 있는 감염자를 보너스 계산에 포함할지 설정합니다. 기본값 30m.");

    ManyQuThresholdRadius = BindL(config, "区", "好多区-阈值半径", 20f,
        "【감염자의 무리】 가속 및 무한 체력 효과의 발동 기준을 판정할 때 사용하는 반경입니다.\n" +
        "자신을 포함한 생존 감염자 수를 계산합니다. 단위: 미터. 기본값 20.\n" +
        "위의 【감염자의 무리-감염자 반경】 30m와는 별개의 설정입니다.\n" +
        "앞의 설정은 보너스 중첩 계산에, 이 설정은 가속 및 무한 체력 발동 판정에 사용됩니다.");

    ManyQuMaxStacks = BindL(config, "区", "好多区-最大层数", 4,
        "【감염자의 무리】 보너스가 최대 몇 단계까지 중첩될지 설정합니다. 기본값 4.\n" +
        "중첩 수 = 인벤토리에 있는 얼리버드 벌레 수 + 자신의 반경 안에 있는 감염자 수(자신 제외).\n" +
        "설정한 최대 단계를 초과하면 해당 단계까지만 적용됩니다.\n" +
        "각 단계는 【감염자의 무리-허기 감소】와 【감염자의 무리-추가 체력】 설정값만큼 적용됩니다.\n" +
        "0 또는 음수로 설정하면 중첩 단계 제한이 없어집니다.");

    ManyQuSpeedWormCount = BindL(config, "区", "好多区-加速虫儿数", 3,
        "【감염자의 무리】 인벤토리에 얼리버드 벌레가 설정한 수량 이상 있으면 추가로 가속 효과를 얻습니다. 기본값 3.");

    ManyQuSpeedQuCount = BindL(config, "区", "好多区-加速区数", 3,
        "【감염자의 무리】 자신의 【감염자의 무리-기준 반경】 안에 생존한 감염자 수(자신 포함)가 설정한 수 이상이면 추가로 가속 효과를 얻습니다. 기본값 3.");

    ManyQuInfiniteQuCount = BindL(config, "区", "好多区-无限体力区数", 4,
        "【감염자의 무리】 자신의 【감염자의 무리-기준 반경】 안에 생존한 감염자 수(자신 포함)가 설정한 수 이상이면 추가로 무한 체력 효과를 얻습니다. 기본값 4.");

    // ---------------- 【감염자의 독】 ----------------
    ToxinEnabled = BindL(config, "区", "区毒不食子-启用", true,
        "【감염자의 독】 효과의 활성화 여부입니다. 기본값 true.");

    ToxinCurse = BindL(config, "区", "区毒不食子-诅咒", 0.10f,
        "【감염자의 독】 감염자가 얼리버드 벌레를 1마리 먹을 때마다 자신의 저주 수치가 증가하는 양입니다.\n" +
        "벌레가 구워졌는지 여부와 관계없이 적용됩니다. 0.10 = 10포인트. 기본값 0.10.");
}

        }

        // ===============================================================
        // 우주비행사(Astronaut)
        // ===============================================================
        public class AstronautConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            public ConfigEntry<int> FloatInitialBalloons { get; private set; }
            public ConfigEntry<float> FloatIntervalSeconds { get; private set; }
            public ConfigEntry<int> FloatBalloonsPerTick { get; private set; }
            public ConfigEntry<bool> FloatPickupDisappear { get; private set; }

            public ConfigEntry<bool> FlyEnabled { get; private set; }
            public ConfigEntry<float> FlyRocketpackChance { get; private set; }
            public ConfigEntry<float> FlyJetpackChance { get; private set; }
            public ConfigEntry<bool> FlyIncludeFood { get; private set; }
            public ConfigEntry<string> FlyBlacklist { get; private set; }

            public ConfigEntry<float> FoodSafetyPoison { get; private set; }
            public ConfigEntry<string> FoodSafetyBlacklist { get; private set; }

            public ConfigEntry<float> NasaIntervalSeconds { get; private set; }
            public ConfigEntry<float> NasaHotReduce { get; private set; }
            public ConfigEntry<float> NasaColdReduce { get; private set; }
            public ConfigEntry<float> NasaExtraBonus { get; private set; }
            public ConfigEntry<float> NasaExtraCooldownSeconds { get; private set; }

            
public void Initialize(ConfigFile config)
{
    Enabled = BindL(config, "太空人", "启用职业", true, "우주비행사 직업의 활성화 여부입니다.");
    MaxPlayers = BindL(config, "太空人", "最大人数", 1,
        "우주비행자를 최대 몇 명까지 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다.");
    MinPlayers = BindL(config, "太空人", "最小人数", 0,
        "우주비행자를 최소 몇 명까지 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
    Weight = BindL(config, "太空人", "抽取权重", 10, "무작위 직업 배정에서 우주비행사가 선택될 확률 가중치입니다.");

    // ---------------- 【둥실둥실】 ----------------
    FloatInitialBalloons = BindL(config, "太空人", "轻飘飘-初始气球数", 2,
        "【둥실둥실】게임 시작 시 우주비행자에게 묶어 주는 풍선 개수입니다. 기본값 2. 0으로 설정하면 시작 풍선이 지급되지 않습니다.");

    FloatIntervalSeconds = BindL(config, "太空人", "轻飘飘-间隔", 120f,
        "【둥실둥실】우주비행자에게 풍선을 다시 묶어 주는 간격입니다. 단위: 초. 기본값 120(2분).\n" +
        "0으로 설정하면 주기적으로 풍선을 지급하지 않습니다.");

    FloatBalloonsPerTick = BindL(config, "太空人", "轻飘飘-每次气球数", 2,
        "【둥실둥실】설정한 지급 간격마다 우주비행자에게 묶어 주는 풍선 개수입니다. 기본값 2.");

    FloatPickupDisappear = BindL(config, "太空人", "轻飘飘-拾取气球消失", true,
        "【둥실둥실】우주비행자가 풍선(Balloon) 또는 풍선 다발(BalloonBunch)을 주웠을 때 아이템을 즉시 사라지게 할지 설정합니다.\n" +
        "기본값 true. false로 설정하면 일반 아이템처럼 정상적으로 인벤토리에 들어갑니다.");

    // ---------------- 【날아올라】 ----------------
    FlyEnabled = BindL(config, "太空人", "飞起来-启用", true,
        "【날아올라】효과의 활성화 여부입니다. 기본값 true.");

    FlyRocketpackChance = BindL(config, "太空人", "飞起来-火箭背包概率", 0.20f,
        "【날아올라】아이템을 주웠을 때 로켓팩(Rocketpack)으로 바뀔 확률입니다. 0.20 = 20%.\n" +
        "확률 판정에 성공하면 주운 아이템은 사라지고 발밑에 로켓팩 1개가 생성됩니다. 기본값 0.20. 0으로 설정하면 해당 효과가 비활성화됩니다.");

    FlyJetpackChance = BindL(config, "太空人", "飞起来-喷气背包概率", 0.10f,
        "【날아올라】아이템을 주웠을 때 제트팩(Jetpack)으로 바뀔 확률입니다. 0.10 = 10%.\n" +
        "먼저 로켓팩 확률을 판정하고, 실패하면 이 확률을 판정합니다. 성공하면 주운 아이템은 사라지고 발밑에 제트팩이 생성됩니다.\n" +
        "기본값 0.10. 0으로 설정하면 해당 효과가 비활성화됩니다.");

    FlyIncludeFood = BindL(config, "太空人", "飞起来-对食物物品也生效", false,
        "【날아올라】음식 아이템에도 확률 변환 효과를 적용할지 설정합니다. 기본값 false.\n" +
        "기본 설정에서는 특수 아이템 블랙리스트에 포함되지 않은 비식품 아이템만 로켓팩 또는 제트팩으로 바뀔 확률이 있습니다.\n" +
        "음식 아이템과 특수 아이템 블랙리스트에 포함된 아이템은 변환되지 않으며 확률 판정도 하지 않습니다.\n" +
        "음식 아이템은 Berry(베리), Mushroom(버섯), PackagedFood(포장식품) 태그가 있거나 CookedAmount가 1 이상인(조리된) 아이템입니다.\n" +
        "음식까지 배낭으로 바뀌게 하고 싶을 때만 true로 변경하세요. 이 경우 원래 의도와 달라집니다.");

    FlyBlacklist = BindL(config, "太空人", "飞起来-特殊物品黑名单",
        "Mushroom Glow,Rocketpack,Jetpack,Flare,Strange Gem," +
        "Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor",
        "【날아올라】변환 효과의 영향을 받지 않는 특수 아이템 프리팹 이름입니다. 영문 쉼표로 구분합니다.\n" +
        "기본값: 발광 버섯(Mushroom Glow), 로켓팩(Rocketpack), 제트팩(Jetpack), 신호탄(Flare), 이상한 보석(Strange Gem),\n" +
        "정찰대의 네 가지 부적(치유, 도약, 복제, 무한 체력), 정찰대의 명예(ScoutsHonor).");

    // ---------------- 【우주 식품 안전】 ----------------
    FoodSafetyPoison = BindL(config, "太空人", "太空食品安全-中毒", 0.20f,
        "【우주 식품 안전】조건에 맞지 않는 음식을 먹을 때 증가하는 중독 수치입니다. 0.20 = 20포인트.\n" +
        "조건에 맞는 음식은 포장식품(PackagedFood 태그가 있는 음식) 또는 조리된 음식(CookedAmount가 1 이상인 음식)입니다.\n" +
        "블랙리스트에 포함된 아이템은 중독 효과가 면제됩니다. 발광 버섯과 만능 치료제는 제외됩니다.\n" +
        "기본값 0.20. 0으로 설정하면 비활성화됩니다.");

    FoodSafetyBlacklist = BindL(config, "太空人", "太空食品安全-黑名单", "Mushroom Glow,Cure-All",
        "【우주 식품 안전】이 목록에 포함된 아이템을 먹으면 중독 효과가 발동하지 않습니다.\n" +
        "아이템 프리팹 이름을 영문 쉼표로 구분합니다.\n" +
        "기본값: 발광 버섯(Mushroom Glow), 만능 치료제(Cure-All).\n" +
        "목록을 비워 두면 어떤 아이템도 면제되지 않으며, 발광 버섯과 만능 치료제에도 중독 효과가 적용됩니다.");

    // ---------------- 【미국 NASA 정말 대단하네】 ----------------
    NasaIntervalSeconds = BindL(config, "太空人", "NASA-间隔", 5f,
        "【미국 NASA 정말 대단하네】더위와 추위 수치를 얼마나 자주 감소시킬지 설정합니다. 단위: 초. 기본값 5.");

    NasaHotReduce = BindL(config, "太空人", "NASA-炎热", 0.05f,
        "【NASA】우주비행자의 더위(Hot) 수치를 한 번에 감소시키는 양입니다. 0.05 = 5포인트. 기본값 0.05. 0으로 설정하면 비활성화됩니다.");

    NasaColdReduce = BindL(config, "太空人", "NASA-寒冷", 0.05f,
        "【NASA】우주비행자의 추위(Cold) 수치를 한 번에 감소시키는 양입니다. 0.05 = 5포인트. 기본값 0.05. 0으로 설정하면 비활성화됩니다.");

    NasaExtraBonus = BindL(config, "太空人", "NASA-额外增加", 0.2f,
        "【NASA】우주비행자가 거미줄 또는 파리지옥 상태이상을 얻을 때 추가로 증가시키는 동일한 상태 수치입니다.\n" +
        "0.2 = 20포인트. 저주에는 적용되지 않습니다. 기본값 0.2. 0으로 설정하면 비활성화됩니다.");

    NasaExtraCooldownSeconds = BindL(config, "太空人", "NASA-额外增加-冷却", 1f,
        "【NASA】거미줄 또는 파리지옥 상태이상에 추가 효과를 적용한 뒤, 다시 확인하고 추가 효과를 적용하지 않는 대기 시간입니다. 단위: 초.\n" +
        "호스트가 원격 플레이어의 상태 동기화를 늦게 받아 같은 증가를 반복 감지하면서 상태 수치가 비정상적으로 누적되는 문제를 방지합니다.\n" +
        "기본값 1.0. 0 또는 음수로 설정하면 대기 시간이 비활성화되어 이전 방식으로 동작합니다.");
}

        }

        // ===============================================================
        // 중독왕（Langwang）
        // ===============================================================
        public class LangwangConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            public ConfigEntry<float> BerryIntervalSeconds { get; private set; }
            public ConfigEntry<string> GreenBerryItem { get; private set; }
            public ConfigEntry<int> GreenBerryWeight { get; private set; }
            public ConfigEntry<string> PurpleBerryItem { get; private set; }
            public ConfigEntry<int> PurpleBerryWeight { get; private set; }
            public ConfigEntry<string> BerryItems { get; private set; }

            public ConfigEntry<float> AddictionDrowsyPerEat { get; private set; }
            public ConfigEntry<float> AddictionNoBerryInterval { get; private set; }
            public ConfigEntry<float> AddictionTickInterval { get; private set; }
            public ConfigEntry<float> AddictionDrowsyPerTick { get; private set; }

            public ConfigEntry<float> FibrosisInjuryPerEat { get; private set; }
            public ConfigEntry<string> FibrosisBlacklist { get; private set; }

            public ConfigEntry<bool> ConvertEnabled { get; private set; }
            public ConfigEntry<int> ConvertStreak { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "榔王", "启用职业", true, "중독왕 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "榔王", "最大人数", 10,
                    "중독왕을 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다. 기본값은 10입니다.\n" +
                    "중독왕은 【참을 수 없는 유혹】 효과로 다른 플레이어를 강제로 중독왕으로 전직시킬 수 있는 전염성 직업입니다.\n" +
                    "따라서 다이하오 / 감염자와 마찬가지로 기본 최대 인원이 1명이 아닌 10명으로 설정되어 있습니다.\n" +
                    "참고: 【참을 수 없는 유혹】으로 발생하는 강제 전직은 이 인원 제한의 영향을 받지 않습니다.");
                MinPlayers = BindL(config, "榔王", "最小人数", 0,
                    "중독왕을 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
                Weight = BindL(config, "榔王", "抽取权重", 5,
                    "무작위 직업 배정 시 중독왕이 선택될 확률 가중치입니다. 기본값은 5입니다. 전염성 직업인 다이하오 / 감염자와 같은 수준이며 일반 직업의 10보다 낮습니다.");

                // ---------------- 【최고급 열매】 ----------------
                BerryIntervalSeconds = BindL(config, "榔王", "精品大果-发放间隔", 100f,
                    "【최고급 열매】중독왕에게 열매 1개를 지급하는 간격입니다(초). 기본값은 100입니다.\n" +
                    "인벤토리의 빈 슬롯에 우선 지급하며, 빈 슬롯이 없으면 발밑에 생성됩니다. 0으로 설정하면 지급을 비활성화합니다.");
                GreenBerryItem = BindL(config, "榔王", "精品大果-青荔莓物品", "Kingberry Green",
                    "【최고급 열매】초록 왕베리의 아이템 프리팹 이름입니다. 기본값은 Kingberry Green입니다.\n" +
                    "먹으면 중독왕에게 일시적인 이동 속도 증가 효과를 부여합니다.");
                GreenBerryWeight = BindL(config, "榔王", "精品大果-青荔莓权重", 10,
                    "【최고급 열매】초록 왕베리가 선택될 확률 가중치입니다. 기본값은 10입니다.");
                PurpleBerryItem = BindL(config, "榔王", "精品大果-紫荔莓物品", "Kingberry Purple",
                    "【최고급 열매】보라 왕베리의 아이템 프리팹 이름입니다. 기본값은 Kingberry Purple입니다.\n" +
                    "먹으면 중독왕에게 무한 체력 효과를 부여합니다.");
                PurpleBerryWeight = BindL(config, "榔王", "精品大果-紫荔莓权重", 5,
                    "【최고급 열매】보라 왕베리가 선택될 확률 가중치입니다. 기본값은 5입니다.");
                BerryItems = BindL(config, "榔王", "荔莓物品", "Kingberry Green,Kingberry Purple",
                    "【중독】과 【참을 수 없는 유혹】에서 왕베리로 취급할 아이템의 프리팹 이름입니다. 영문 쉼표로 구분합니다.\n" +
                    "기본값: 초록 왕베리 / 보라 왕베리.\n" +
                    "게임 내 실제 왕베리 아이템 이름과 다르다면 실제 프리팹 이름을 입력하세요.");

                // ---------------- 【중독】 ----------------
                AddictionDrowsyPerEat = BindL(config, "榔王", "上瘾-每次困倦", 0.30f,
                    "【중독】왕베리가 아닌 음식을 먹을 때마다 증가하는 졸음 수치입니다(0.30 = 30포인트). 기본값은 0.30입니다. 0으로 설정하면 비활성화합니다.");
                AddictionNoBerryInterval = BindL(config, "榔王", "上瘾-未食用间隔", 300f,
                    "【중독】마지막으로 왕베리를 먹은 뒤 몇 초가 지나면 졸음 수치가 지속적으로 증가하기 시작하는지 설정합니다. 기본값은 300초입니다.");
                AddictionTickInterval = BindL(config, "榔王", "上瘾-检查间隔", 3f,
                    "【중독】시간 초과 후 졸음 수치를 계산하는 간격입니다(초). 기본값은 3초입니다.");
                AddictionDrowsyPerTick = BindL(config, "榔王", "上瘾-困倦", 0.025f,
                    "【중독】시간 초과 후 한 번 계산할 때마다 증가하는 졸음 수치입니다(0.025 = 2.5포인트). 기본값은 0.025입니다. 0으로 설정하면 비활성화합니다.");

                // ---------------- 【섬유화】 ----------------
                FibrosisInjuryPerEat = BindL(config, "榔王", "纤维化-损伤", 0.05f,
                    "【섬유화】중독왕이 음식을 먹을 때마다 증가하는 부상 수치입니다(0.05 = 5포인트). 기본값은 0.05입니다. 0으로 설정하면 비활성화합니다.\n" +
                    "단, 기이한 버섯, 만병통치약, 에너지 드링크, 강화 우유, 대형 막대사탕은 제외됩니다.");
                FibrosisBlacklist = BindL(config, "榔王", "纤维化-黑名单",
                    "Mushroom Glow,Cure-All,Energy Drink,FortifiedMilk,Lollipop",
                    "【섬유화】다음 아이템을 먹어도 부상 수치가 증가하지 않습니다. 아이템 프리팹 이름을 영문 쉼표로 구분합니다.\n" +
                    "기본값: 기이한 버섯 Mushroom Glow, 만병통치약 Cure-All, 에너지 드링크 Energy Drink, 강화 우유 FortifiedMilk, 대형 막대사탕 Lollipop.\n" +
                    "목록을 비워 두면 예외 없이 적용됩니다.");

                // ---------------- 【참을 수 없는 유혹】 ----------------
                ConvertEnabled = BindL(config, "榔王", "没吃的赶紧戒-启用", true,
                    "【참을 수 없는 유혹】이번 게임에 중독왕이 존재할 때 다른 플레이어가 왕베리를 연속으로 일정 횟수 이상 먹으면 강제로 중독왕으로 전직합니다. 기본값은 true입니다.");
                ConvertStreak = BindL(config, "榔王", "没吃的赶紧戒-连续次数", 3,
                    "【참을 수 없는 유혹】왕베리를 연속으로 먹은 횟수가 이 설정값보다 커지면 강제 전직이 발동합니다. 기본값은 3입니다(즉, 4회 연속 섭취부터 발동).\n" +
                    "연속 섭취 중 왕베리가 아닌 음식을 먹으면 횟수가 초기화됩니다. 플레이어마다 별도로 횟수를 계산합니다. 0 이하로 설정하면 비활성화합니다.");
            }
        }
        // ===============================================================
        // 프로그래머(Programmer): 【버그】/【오버플로】/【밤샘】/【치트】
        // ===============================================================
                public class ProgrammerConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---------------- 【BUG】: N초마다 무작위 곤충 획득 ----------------
            public ConfigEntry<float> BugIntervalSeconds { get; private set; }
            public ConfigEntry<string> BugTickItem { get; private set; }
            public ConfigEntry<int> BugTickWeight { get; private set; }
            public ConfigEntry<string> BugScorpionItem { get; private set; }
            public ConfigEntry<int> BugScorpionWeight { get; private set; }
            public ConfigEntry<string> BugWormItem { get; private set; }
            public ConfigEntry<int> BugWormWeight { get; private set; }
            public ConfigEntry<float> BugTickPoison { get; private set; }
            public ConfigEntry<float> BugScorpionPoison { get; private set; }

            // ---------------- 【초과】: 추가 체력이 한도를 넘으면 나머지 값 적용 ----------------
            public ConfigEntry<bool> OverflowEnabled { get; private set; }
            public ConfigEntry<float> OverflowLimit { get; private set; }

            // ---------------- 【밤샘】: 밤에 일정 간격으로 에너지 드링크 효과 획득 ----------------
            public ConfigEntry<bool> NightOwlEnabled { get; private set; }
            public ConfigEntry<float> NightOwlIntervalSeconds { get; private set; }

            // ---------------- 【치트】: 주변에 팀원이 없을 때 부정적 상태 감소 / 다른 직업 효과 복사 ----------------
            public ConfigEntry<bool> CheatEnabled { get; private set; }
            public ConfigEntry<float> CheatCleanIntervalSeconds { get; private set; }
            public ConfigEntry<float> CheatSoloRadius { get; private set; }
            public ConfigEntry<float> CheatCleanAmount { get; private set; }
            public ConfigEntry<string> CheatCleanTypes { get; private set; }
            public ConfigEntry<bool> CheatCopyEnabled { get; private set; }
            public ConfigEntry<float> CheatCopyIntervalSeconds { get; private set; }
            public ConfigEntry<float> CheatCopyDurationSeconds { get; private set; }
            public ConfigEntry<bool> CheatCopyNotify { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "程序员", "启用职业", true, "프로그래머 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "程序员", "最大人数", 1,
                    "프로그래머를 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다. 기본값은 1입니다.");
                MinPlayers = BindL(config, "程序员", "最小人数", 0,
                    "프로그래머를 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
                Weight = BindL(config, "程序员", "抽取权重", 10,
                    "무작위 직업 배정 시 프로그래머가 선택될 확률 가중치입니다. 기본값은 10입니다.");

                // ---------------- 【BUG】 ----------------
                BugIntervalSeconds = BindL(config, "程序员", "BUG-间隔", 180f,
                    "【BUG】무작위 곤충 아이템을 획득하는 간격입니다(초). 기본값은 180초입니다. 0으로 설정하면 지급을 비활성화합니다.");
                BugTickItem = BindL(config, "程序员", "BUG-蜱虫物品", "Bugfix",
                    "【BUG】진드기 아이템의 프리팹 이름입니다. 기본값은 Bugfix입니다.");
                BugTickWeight = BindL(config, "程序员", "BUG-蜱虫权重", 70,
                    "【BUG】진드기 아이템이 선택될 확률 가중치입니다. 기본값은 70입니다.");
                BugScorpionItem = BindL(config, "程序员", "BUG-蝎子物品", "Scorpion",
                    "【BUG】전갈 아이템의 프리팹 이름입니다. 기본값은 Scorpion입니다.");
                BugScorpionWeight = BindL(config, "程序员", "BUG-蝎子权重", 20,
                    "【BUG】전갈 아이템이 선택될 확률 가중치입니다. 기본값은 20입니다.");
                BugWormItem = BindL(config, "程序员", "BUG-早起虫儿物品", "EarlyWorm",
                    "【BUG】얼리 웜 아이템의 프리팹 이름입니다. 기본값은 EarlyWorm입니다.");
                BugWormWeight = BindL(config, "程序员", "BUG-早起虫儿权重", 10,
                    "【BUG】얼리 웜 아이템이 선택될 확률 가중치입니다. 기본값은 10입니다.");
                BugTickPoison = BindL(config, "程序员", "BUG-蜱虫中毒", 0.10f,
                    "【BUG】진드기 아이템을 획득했을 때 즉시 증가하는 중독 수치입니다(0.10 = 10포인트). 기본값은 0.10입니다. 0으로 설정하면 비활성화합니다.");
                BugScorpionPoison = BindL(config, "程序员", "BUG-蝎子中毒", 0.25f,
                    "【BUG】전갈 아이템을 획득했을 때 즉시 증가하는 중독 수치입니다(0.25 = 25포인트). 기본값은 0.25입니다. 0으로 설정하면 비활성화합니다.");

                // ---------------- 【초과】 ----------------
                OverflowEnabled = BindL(config, "程序员", "溢出-启用", true,
                    "【초과】기능의 활성화 여부입니다. 기본값은 true입니다.");
                OverflowLimit = BindL(config, "程序员", "溢出-上限", 100f,
                    "【초과】추가 체력이 이 값에 도달하면 상한으로 고정하지 않고 나머지 값을 적용합니다(100 = 게임 내 추가 체력의 최대치). 기본값은 100입니다.\n" +
                    "예: 추가 체력이 95일 때 추가 체력 10을 얻으면 (95 + 10) % 100 = 5가 되어 추가 체력이 5가 됩니다.");

                // ---------------- 【밤샘】 ----------------
                NightOwlEnabled = BindL(config, "程序员", "熬夜-启用", true,
                    "【밤샘】기능의 활성화 여부입니다. 기본값은 true입니다.");
                NightOwlIntervalSeconds = BindL(config, "程序员", "熬夜-间隔", 60f,
                    "【밤샘】효과를 확인하는 간격입니다(초). 기본값은 60초입니다.\n" +
                    "확인 시점이 밤(DayNightManager.isDay < 0.5)이면 에너지 드링크 효과를 한 번 얻습니다.\n" +
                    "이동 속도 증가 효과가 끝나도 이로 인해 발생한 졸음은 추가로 제거되지 않습니다. 0으로 설정하면 비활성화합니다.");

                // ---------------- 【치트】 ----------------
                CheatEnabled = BindL(config, "程序员", "开挂-启用", true,
                    "【치트】기능의 활성화 여부입니다. 기본값은 true입니다.");
                CheatCleanIntervalSeconds = BindL(config, "程序员", "开挂-检测间隔", 10f,
                    "【치트·솔로】상태를 확인하는 간격입니다(초). 기본값은 10초입니다.\n" +
                    "확인 시 자신의 '팀원 판정 반경' 안에 다른 플레이어가 없으면 부정적 상태 하나를 무작위로 감소시킵니다. 0으로 설정하면 비활성화합니다.");
                CheatSoloRadius = BindL(config, "程序员", "开挂-无队友半径", 30f,
                    "【치트·솔로】주변에 다른 플레이어가 없는 것으로 판정할 반경입니다(미터). 기본값은 30입니다.");
                CheatCleanAmount = BindL(config, "程序员", "开挂-削减量", 0.025f,
                    "【치트·솔로】매번 무작위로 선택된 부정적 상태 하나를 감소시키는 수치입니다(0.025 = 2.5포인트). 기본값은 0.025입니다. 0으로 설정하면 비활성화합니다.");
                CheatCleanTypes = BindL(config, "程序员", "开挂-负面状态", "Injury,Spores,Poison,Drowsy,Cold,Hot",
                    "【치트·솔로】무작위 감소 대상으로 지정할 부정적 상태입니다. STATUSTYPE 이름을 영문 쉼표로 구분합니다.\n" +
                    "기본값: 부상 / 포자 / 중독 / 졸음 / 추위 / 더위.");
                CheatCopyEnabled = BindL(config, "程序员", "开挂-复制启用", true,
                    "【치트·복사】기능의 활성화 여부입니다. 기본값은 true입니다.");
                CheatCopyIntervalSeconds = BindL(config, "程序员", "开挂-复制间隔", 180f,
                    "【치트·복사】효과를 확인하는 간격입니다(초). 기본값은 180초입니다.\n" +
                    "자신에게 아무런 부정적 상태도 없으면(「치트-부정적 상태」 설정 참조),\n" +
                    "현재 게임에 있는 다른 플레이어 한 명의 직업 효과 중 하나를 무작위로 복사합니다. 복사한 효과는 「치트-복사 지속 시간」 동안 유지됩니다. 0으로 설정하면 비활성화합니다.");
                CheatCopyDurationSeconds = BindL(config, "程序员", "开挂-复制时长", 180f,
                    "【치트·복사】복사한 직업 효과가 유지되는 시간입니다(초). 기본값은 180초입니다(복사 간격과 동일하여 다음 확인 시점까지 유지됩니다).\n" +
                    "이동 속도 증가 / 무한 체력처럼 지속 시간이 있는 효과는 설정된 시간 동안 자동으로 갱신됩니다.\n" +
                    "아이템 지급 / 상태 부여처럼 일회성 효과는 한 번만 발동합니다. 0으로 설정하면 한 번만 발동하고 갱신하지 않습니다.");
                CheatCopyNotify = BindL(config, "程序员", "开挂-复制提示", true,
                    "【치트·복사】효과 복사에 성공했을 때 화면에 알림을 표시할지 설정합니다. 마법사 효과 알림과 같은 토스트 메시지입니다. 기본값은 true입니다.");
            }
        }

        // ===============================================================
        // 혼돈의 엔더맨（Chaos Enderman）
        // ===============================================================
        public class ChaosEndermanConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---------------- 【혼돈의 순간이동】: 부정적 상태를 주기적으로 확인 → 순간이동 / 곡천 버섯 획득 ----------------
            public ConfigEntry<float> TeleportIntervalSeconds { get; private set; }
            public ConfigEntry<float> TeleportRotateSeconds { get; private set; }
            public ConfigEntry<string> TeleportStatusPool { get; private set; }
            public ConfigEntry<bool> TeleportGrantFungus { get; private set; }

            // ---------------- 【혼돈】: 아이템을 주울 때 일정 확률로 사라지고 강제로 판도라의 도시락 사용 ----------------
            public ConfigEntry<float> ChaosPickupVanishChance { get; private set; }
            public ConfigEntry<string> ChaosPickupBlacklist { get; private set; }

            // ---------------- 【엔더】: 음료 페널티 / 사망 시 아이템 생성 / 물속 효과 / 곡천 버섯 누적 ----------------
            public ConfigEntry<string> EnderPenaltyDrinks { get; private set; }
            public ConfigEntry<float> EnderDrinkInjury { get; private set; }
            public ConfigEntry<bool> EnderDeathFungus { get; private set; }
            public ConfigEntry<float> EnderWaterIntervalSeconds { get; private set; }
            public ConfigEntry<float> EnderWaterInjury { get; private set; }
            public ConfigEntry<bool> EnderWaterTeleport { get; private set; }
            public ConfigEntry<int> EnderFungusDrowsyThreshold { get; private set; }
            public ConfigEntry<float> EnderFungusDrowsy { get; private set; }

            public ConfigEntry<string> WarpFungusItem { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "混乱末影人", "启用职业", true, "혼돈의 엔더맨 직업의 활성화 여부.");
                MaxPlayers = BindL(config, "混乱末影人", "最大人数", 1,
                    "혼돈의 엔더맨을 최대 몇 명에게 배정할지 설정합니다. 0으로 설정하면 인원 제한이 없습니다. 기본값은 1입니다.");
                MinPlayers = BindL(config, "混乱末影人", "最小人数", 0,
                    "혼돈의 엔더맨을 최소 몇 명에게 배정할지 설정합니다. 인원이 부족하면 해당 직업을 우선 배정합니다.");
                Weight = BindL(config, "混乱末影人", "抽取权重", 5,
                    "무작위 직업 배정 시 혼돈의 엔더맨이 선택될 확률 가중치입니다. 부정적인 페널티가 큰 직업이므로 기본 직업의 10보다 낮은 5입니다.");

                // ---------------- 【혼돈의 순간이동】 ----------------
                TeleportIntervalSeconds = BindL(config, "混乱末影人", "混乱传送-检测间隔", 30f,
                    "【혼돈의 순간이동】자신의 부정적 상태를 확인하는 간격입니다(초). 기본값은 30초입니다. 0으로 설정하면 확인을 비활성화합니다.");
                TeleportRotateSeconds = BindL(config, "混乱末影人", "混乱传送-状态轮换间隔", 150f,
                    "【혼돈의 순간이동】상태 목록에서 확인할 부정적 상태를 무작위로 변경하는 간격입니다(초). 기본값은 150초입니다.");
                TeleportStatusPool = BindL(config, "混乱末影人", "混乱传送-状态池",
                    "Injury,Hot,Cold,Poison,Spores,Thorns,Drowsy,Curse,Petrify,Arrow",
                    "【혼돈의 순간이동】순환 확인 대상인 부정적 상태입니다. STATUSTYPE 이름을 영문 쉼표로 구분합니다.\n" +
                    "기본값: 부상 / 더위 / 추위 / 중독 / 포자 / 가시 / 졸음 / 저주 / 석화 / 화살.\n" +
                    "상태를 변경할 때마다 목록에서 하나를 무작위로 선택하며, 직전 상태가 반복되지 않도록 최대한 피합니다. 인식할 수 없는 이름은 건너뛰며 로그에 한 번 표시됩니다.");
                TeleportGrantFungus = BindL(config, "混乱末影人", "混乱传送-未增加发放曲迁菇", true,
                    "【혼돈의 순간이동】상태를 확인했을 때 해당 상태가 이전 확인 시점보다 증가하지 않았다면 곡천 버섯 1개를 지급할지 설정합니다. 기본값은 true입니다.\n" +
                    "곡천 버섯은 인벤토리의 빈 슬롯에만 지급됩니다. 빈 슬롯이 없으면 지급되지 않습니다.\n" +
                    "최초 확인 시에는 이전 기록이 없으므로 상태가 증가하지 않은 것으로 처리하여 지급을 시도합니다.");

                // ---------------- 【혼돈】 ----------------
                ChaosPickupVanishChance = BindL(config, "混乱末影人", "混乱-拾取消失概率", 0.5f,
                    "【혼돈】아이템을 주울 때 해당 아이템이 즉시 사라질 확률입니다(0.5 = 50%).\n" +
                    "발동하면 아이템이 사라지고 자신에게 판도라의 도시락 효과가 강제로 한 번 사용됩니다. 기본값은 0.50입니다. 0으로 설정하면 비활성화합니다.");
                ChaosPickupBlacklist = BindL(config, "混乱末影人", "混乱-特殊物品黑名单",
                    "Mushroom Glow,WarpFungus,PandorasBox,Flare,Strange Gem," +
                    "Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor",
                    "【혼돈】다음 아이템은 주워도 영향을 받지 않습니다. 아이템이 사라지거나 판도라의 도시락 효과가 발동하지 않습니다. 영문 쉼표로 구분합니다.\n" +
                    "기본값: 기이한 버섯, 곡천 버섯, 판도라의 도시락, 신호탄, 기묘한 수정, 정찰대의 끈기 / 도약 / 분신 / 무한 체력 펜던트, 정찰대의 명예.");

                // ---------------- 【엔더】 ----------------
                EnderPenaltyDrinks = BindL(config, "混乱末影人", "末影-惩罚饮品", "Sports Drink,Cure-All",
                    "【엔더】다음 음료를 마시면 부상 수치가 증가합니다. 아이템 프리팹 이름을 영문 쉼표로 구분합니다.\n" +
                    "기본값: 스포츠 음료 Sports Drink / 만병통치약 Cure-All.");
                EnderDrinkInjury = BindL(config, "混乱末影人", "末影-饮品损伤", 0.2f,
                    "【엔더】지정된 페널티 음료를 마실 때마다 증가하는 부상 수치입니다(0.2 = 20포인트). 기본값은 0.20입니다. 0으로 설정하면 비활성화합니다.");
                EnderDeathFungus = BindL(config, "混乱末影人", "末影-死亡生成曲迁菇", true,
                    "【엔더】사망했을 때 시체가 있는 위치에 곡천 버섯 1개를 생성할지 설정합니다. 기본값은 true입니다.");
                EnderWaterIntervalSeconds = BindL(config, "混乱末影人", "末影-水体检测间隔", 5f,
                    "【엔더】자신이 물속에 있는지, 곡천 버섯을 몇 개 가지고 있는지 확인하는 간격입니다(초). 기본값은 5초입니다.\n" +
                    "물속은 해변 / 버섯 숲 / 안개 늪 등의 실제 수역을 의미합니다. 설산 / 평원산의 온천은 포함되지 않습니다.\n" +
                    "0으로 설정하면 물속 확인과 곡천 버섯 누적 확인을 비활성화합니다.");
                EnderWaterInjury = BindL(config, "混乱末影人", "末影-水中损伤", 0.10f,
                    "【엔더】확인 시 자신이 물속에 있다면 증가하는 부상 수치입니다(0.10 = 10포인트). 기본값은 0.10입니다. 0으로 설정하면 비활성화합니다.");
                EnderWaterTeleport = BindL(config, "混乱末影人", "末影-水中传送", true,
                    "【엔더】확인 시 자신이 물속에 있다면 생존 중인 다른 플레이어 한 명에게 무작위로 순간이동할지 설정합니다. 기본값은 true입니다.");
                EnderFungusDrowsyThreshold = BindL(config, "混乱末影人", "末影-曲迁菇数量阈值", 1,
                    "【엔더】인벤토리와 장착한 배낭에 보유한 곡천 버섯의 총개수가 이 값보다 많으면 졸음 효과가 발동합니다. 기본값은 1입니다(총 2개 이상 보유 시 발동).");
                EnderFungusDrowsy = BindL(config, "混乱末影人", "末影-曲迁菇困倦", 0.20f,
                    "【엔더】곡천 버섯 보유 개수가 설정한 기준을 초과하면 확인할 때마다 증가하는 졸음 수치입니다(0.20 = 20포인트). 기본값은 0.20입니다. 0으로 설정하면 비활성화합니다.");

                WarpFungusItem = BindL(config, "混乱末影人", "曲迁菇物品", "WarpFungus",
                    "곡천 버섯의 아이템 프리팹 이름입니다. 지급, 개수 확인, 사망 시 생성에 사용됩니다. 기본값은 WarpFungus입니다.");
            }
        }
    
        // ===============================================================
        // 가고일(Gargoyle): 【돌의 육체】/【석화】/【껍질 깨기】/【빛 공포】/【수호】
        // ===============================================================
                public class GargoyleConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---------------- 【석상 육체】: 움직이지 않고 석화 축적 / 임계값 도달 시 상태 효과 획득 ----------------
            public ConfigEntry<float> InitialPetrify { get; private set; }
            public ConfigEntry<float> MoveCheckIntervalSeconds { get; private set; }
            public ConfigEntry<float> MoveThresholdMeters { get; private set; }
            public ConfigEntry<int> StationaryPetrifyGain { get; private set; }
            public ConfigEntry<int> PetrifyCap { get; private set; }
            public ConfigEntry<int> MovingPetrifyLoss { get; private set; }
            public ConfigEntry<float> StatusCheckIntervalSeconds { get; private set; }
            public ConfigEntry<float> DrowsyThreshold { get; private set; }
            public ConfigEntry<float> DrowsyReduce { get; private set; }
            public ConfigEntry<float> StaminaThreshold { get; private set; }
            public ConfigEntry<float> StaminaGain { get; private set; }
            public ConfigEntry<float> PoisonReduce { get; private set; }
            public ConfigEntry<float> SporesReduce { get; private set; }
            public ConfigEntry<float> HungerThreshold { get; private set; }
            public ConfigEntry<float> HungerReduce { get; private set; }
            public ConfigEntry<float> ColdReduce { get; private set; }
            public ConfigEntry<float> HotReduce { get; private set; }
            public ConfigEntry<float> InvincibleThreshold { get; private set; }
            public ConfigEntry<bool> InvincibleEnabled { get; private set; }

            // ---------------- 【석화】: 음식을 돌로 변환 / 돌을 주웠을 때 무작위 효과 ----------------
            public ConfigEntry<int> FoodPetrifyThreshold { get; private set; }
            public ConfigEntry<string> FoodToStoneItem { get; private set; }
            public ConfigEntry<string> FoodExemptItems { get; private set; }
            public ConfigEntry<string> StoneItem { get; private set; }
            public ConfigEntry<string> StatueItem { get; private set; }
            public ConfigEntry<float> StoneNoChangeChance { get; private set; }
            public ConfigEntry<float> StonePetrifyStaminaChance { get; private set; }
            public ConfigEntry<int> StonePetrifyGain { get; private set; }
            public ConfigEntry<float> StoneInjuryReduce { get; private set; }
            public ConfigEntry<float> StoneStaminaGain { get; private set; }
            public ConfigEntry<float> StoneHungerSprintChance { get; private set; }
            public ConfigEntry<float> StoneHungerReduce { get; private set; }
            public ConfigEntry<bool> StoneSprintEnabled { get; private set; }
            public ConfigEntry<float> StoneCleanseChance { get; private set; }
            public ConfigEntry<bool> StoneCleanseInvincible { get; private set; }
            public ConfigEntry<float> StoneStatueChance { get; private set; }
            public ConfigEntry<int> StoneStatueLowThreshold { get; private set; }
            public ConfigEntry<int> StoneStatueHighThreshold { get; private set; }
            public ConfigEntry<float> StoneStatueCurse { get; private set; }
            public ConfigEntry<int> StoneStatuePetrifyClear { get; private set; }

            // ---------------- 【껍질 깨기】: 석화 수치가 높을 때 한 번 발동하는 폭발 효과 ----------------
            public ConfigEntry<float> ShellIntervalSeconds { get; private set; }
            public ConfigEntry<float> ShellCooldownSeconds { get; private set; }
            public ConfigEntry<int> ShellPetrifyThreshold { get; private set; }
            public ConfigEntry<int> ShellPetrifyClear { get; private set; }
            public ConfigEntry<float> ShellRadius { get; private set; }
            public ConfigEntry<float> ShellDrowsyReduce { get; private set; }
            public ConfigEntry<float> ShellStaminaGain { get; private set; }
            public ConfigEntry<bool> ShellInvincible { get; private set; }
            public ConfigEntry<bool> ShellSprint { get; private set; }
            public ConfigEntry<bool> ShellInfiniteStamina { get; private set; }

            // ---------------- 【빛 공포증】: 낮 동안 졸음 축적 / 졸음이 높으면 석화 축적 ----------------
            public ConfigEntry<float> LightIntervalSeconds { get; private set; }
            public ConfigEntry<int> LightLowPetrifyThreshold { get; private set; }
            public ConfigEntry<float> LightDayDrowsy { get; private set; }
            public ConfigEntry<float> LightDrowsyThreshold { get; private set; }
            public ConfigEntry<float> LightDrowsyInjury { get; private set; }
            public ConfigEntry<int> LightDrowsyPetrify { get; private set; }

            // ---------------- 【수호】: 석화 수치가 높을 때 주변 플레이어 피해 감소 및 무적 부여 ----------------
            public ConfigEntry<float> GuardIntervalSeconds { get; private set; }
            public ConfigEntry<int> GuardPetrifyThreshold { get; private set; }
            public ConfigEntry<float> GuardRadius { get; private set; }
            public ConfigEntry<float> GuardInjuryReduce { get; private set; }
            public ConfigEntry<bool> GuardInvincible { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "石像鬼", "启用职业", true, "가고일 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "石像鬼", "最大人数", 1,
                    "가고일을 최대 몇 명의 플레이어에게 배정할지 설정합니다. 0으로 설정하면 제한이 없습니다. 기본값 1.");
                MinPlayers = BindL(config, "石像鬼", "最小人数", 0,
                    "가고일을 최소 몇 명의 플레이어에게 배정할지 설정합니다. 인원이 부족하면 이 직업을 우선 배정합니다.");
                Weight = BindL(config, "石像鬼", "抽取权重", 5,
                    "무작위 직업 배정 시 가고일이 선택될 확률 가중치입니다. 기본값 5 (장시간 가만히 있어야 하며 부정적인 대가가 큽니다).");

                // ---------------- 【석상 육체】 ----------------
                InitialPetrify = BindL(config, "石像鬼", "石躯-初始石化", 0.40f,
                    "【석상 육체】게임 시작 시 기본으로 보유하는 석화 수치입니다 (0.40 = 40 포인트). 기본값 0.40.");
                MoveCheckIntervalSeconds = BindL(config, "石像鬼", "石躯-位移检测间隔", 5f,
                    "【석상 육체】몇 초마다 위치를 기록하고 이동 여부를 확인할지 설정합니다 (초). 기본값 5. 0으로 설정하면 이동 감지를 비활성화합니다.");
                MoveThresholdMeters = BindL(config, "石像鬼", "石躯-静止位移阈值", 1.0f,
                    "【석상 육체】두 번의 검사 사이 이동 거리가 이 값(미터)보다 작으면 정지 상태로 판정합니다. 기본값 1.0.");
                StationaryPetrifyGain = BindL(config, "石像鬼", "石躯-静止石化增加", 5,
                    "【석상 육체】정지 상태로 판정될 때마다 증가하는 석화 수치입니다 (정수 퍼센트). 기본값 5.");
                PetrifyCap = BindL(config, "石像鬼", "石躯-石化上限", 80,
                    "【석상 육체】가만히 서 있을 때 증가하는 석화 수치의 상한입니다. 이 값에 도달하면 더 이상 정지 상태로 석화가 증가하지 않습니다. 기본값 80.");
                MovingPetrifyLoss = BindL(config, "石像鬼", "石躯-移动石化减少", 1,
                    "【석상 육체】이동 상태로 판정될 때마다 감소하는 석화 수치입니다 (정수 퍼센트). 기본값 1.");
                StatusCheckIntervalSeconds = BindL(config, "石像鬼", "石躯-状态检测间隔", 10f,
                    "【석상 육체】몇 초마다 석화 수치에 따른 상태 효과를 적용할지 설정합니다 (초). 기본값 10. 0으로 설정하면 비활성화합니다.");
                DrowsyThreshold = BindL(config, "石像鬼", "石躯-困倦阈值", 0.30f,
                    "【석상 육체】석화 수치가 이 값에 도달하면 졸음 수치를 감소시키기 시작합니다 (0.30 = 30 포인트). 기본값 0.30.");
                DrowsyReduce = BindL(config, "石像鬼", "石躯-困倦削减", 0.25f,
                    "【석상 육체】상태 검사 때마다 감소시키는 졸음 수치입니다 (0.25 = 25 포인트). 기본값 0.25.");
                StaminaThreshold = BindL(config, "石像鬼", "石躯-额外体力阈值", 0.50f,
                    "【석상 육체】석화 수치가 이 값에 도달하면 추가 체력을 얻고 중독 및 포자 수치를 감소시킵니다 (0.50 = 50 포인트). 기본값 0.50.");
                StaminaGain = BindL(config, "石像鬼", "石躯-额外体力", 5f,
                    "【석상 육체】상태 검사 때마다 증가하는 추가 체력입니다. 기본값 5.");
                PoisonReduce = BindL(config, "石像鬼", "石躯-中毒削减", 0.30f,
                    "【석상 육체】상태 검사 때마다 감소시키는 중독 수치입니다 (0.30 = 30 포인트). 기본값 0.30.");
                SporesReduce = BindL(config, "石像鬼", "石躯-孢子削减", 0.30f,
                    "【석상 육체】상태 검사 때마다 감소시키는 포자 수치입니다 (0.30 = 30 포인트). 기본값 0.30.");
                HungerThreshold = BindL(config, "石像鬼", "石躯-饥饿阈值", 0.70f,
                    "【석상 육체】석화 수치가 이 값에 도달하면 허기, 추위, 더위 수치를 추가로 감소시킵니다 (0.70 = 70 포인트). 기본값 0.70.");
                HungerReduce = BindL(config, "石像鬼", "石躯-饥饿削减", 0.025f,
                    "【석상 육체】상태 검사 때마다 감소시키는 허기 수치입니다 (0.025 = 2.5 포인트). 기본값 0.025.");
                ColdReduce = BindL(config, "石像鬼", "石躯-寒冷削减", 0.50f,
                    "【석상 육체】상태 검사 때마다 감소시키는 추위 수치입니다 (0.50 = 50 포인트). 기본값 0.50.");
                HotReduce = BindL(config, "石像鬼", "石躯-炎热削减", 0.50f,
                    "【석상 육체】상태 검사 때마다 감소시키는 더위 수치입니다 (0.50 = 50 포인트). 기본값 0.50.");
                InvincibleThreshold = BindL(config, "石像鬼", "石躯-无敌阈值", 0.80f,
                    "【석상 육체】석화 수치가 이 값에 도달하면 상태 검사 때마다 무적 효과를 한 번 얻습니다 (0.80 = 80 포인트). 기본값 0.80.");
                InvincibleEnabled = BindL(config, "石像鬼", "石躯-无敌启用", true,
                    "【석상 육체】석화 수치가 임계값 이상일 때 무적 효과를 얻는 기능을 활성화할지 설정합니다. 기본값 true.");

                // ---------------- 【석화】 ----------------
                FoodPetrifyThreshold = BindL(config, "石像鬼", "石化-食物石化阈值", 30,
                    "【석화】자신의 석화 수치가 이 값에 도달하면 식용 아이템을 주울 때 돌로 변환됩니다 (정수 퍼센트). 기본값 30.");
                FoodToStoneItem = BindL(config, "石像鬼", "石化-食物变石物品", "Stone",
                    "【석화】식용 아이템을 변환할 때 사용하는 아이템 프리팹 이름입니다. 기본값 Stone.");
                FoodExemptItems = BindL(config, "石像鬼", "石化-食物豁免物品", "Mushroom Glow,Cure-All,PandorasBox",
                    "【석화】아래 식용 아이템은 임계값에 도달해도 돌로 변하지 않습니다 (영문 쉼표로 구분).\n" +
                    "기본값: 발광 버섯 Mushroom Glow, 만병통치약 Cure-All, 판도라 상자 PandorasBox.");
                StoneItem = BindL(config, "石像鬼", "石化-石头物品", "Stone",
                    "【석화】무작위 판정이 적용되는 '돌' 아이템의 프리팹 이름입니다. 기본값 Stone.");
                StatueItem = BindL(config, "石像鬼", "石化-雕像物品", "ScoutEffigy",
                    "【석화】2.5% 확률 분기에서 돌을 변환하는 아이템 프리팹 이름입니다. 기본값 ScoutEffigy (정찰병 조각상).");
                StoneNoChangeChance = BindL(config, "石像鬼", "石化-石头-无变化概率", 0.30f,
                    "【석화】돌을 주웠을 때 아무 변화도 일어나지 않을 확률입니다. 기본값 0.30.");
                StonePetrifyStaminaChance = BindL(config, "石像鬼", "石化-石头-石化回体概率", 0.30f,
                    "【석화】돌을 주웠을 때 석화 증가, 부상 감소, 추가 체력 획득 효과가 발생할 확률입니다. 기본값 0.30.");
                StonePetrifyGain = BindL(config, "石像鬼", "石化-石头-石化回体-石化", 5,
                    "【석화】해당 효과가 발동하면 증가하는 석화 수치입니다 (정수 퍼센트). 기본값 5.");
                StoneInjuryReduce = BindL(config, "石像鬼", "石化-石头-石化回体-损伤", 0.05f,
                    "【석화】해당 효과가 발동하면 감소하는 부상 수치입니다 (0.05 = 5 포인트). 기본값 0.05.");
                StoneStaminaGain = BindL(config, "石像鬼", "石化-石头-石化回体-体力", 10f,
                    "【석화】해당 효과가 발동하면 증가하는 추가 체력입니다. 기본값 10.");
                StoneHungerSprintChance = BindL(config, "石像鬼", "石化-石头-解饿加速概率", 0.30f,
                    "【석화】돌을 주웠을 때 허기 감소 및 가속 효과를 한 번 얻을 확률입니다. 기본값 0.30.");
                StoneHungerReduce = BindL(config, "石像鬼", "石化-石头-解饿加速-饥饿", 0.10f,
                    "【석화】해당 효과가 발동하면 감소하는 허기 수치입니다 (0.10 = 10 포인트). 기본값 0.10.");
                StoneSprintEnabled = BindL(config, "石像鬼", "石化-石头-解饿加速-加速", true,
                    "【석화】해당 효과가 발동하면 가속 효과를 한 번 부여할지 설정합니다 (효과가 끝나도 졸음은 제거되지 않습니다). 기본값 true.");
                StoneCleanseChance = BindL(config, "石像鬼", "石化-石头-清负概率", 0.075f,
                    "【석화】돌을 주웠을 때 저주와 석화를 제외한 부정적인 상태를 제거하고 무적 효과를 한 번 얻을 확률입니다. 기본값 0.075.");
                StoneCleanseInvincible = BindL(config, "石像鬼", "石化-石头-清负-无敌", true,
                    "【석화】부정적인 상태 제거 효과가 발동할 때 추가로 무적 효과를 부여할지 설정합니다. 기본값 true.");
                StoneStatueChance = BindL(config, "石像鬼", "石化-石头-雕像概率", 0.025f,
                    "【석화】돌을 주웠을 때 정찰병 조각상으로 변하는 특별 판정이 발생할 확률입니다. 기본값 0.025.");
                StoneStatueLowThreshold = BindL(config, "石像鬼", "石化-石头-雕像-低档阈值", 50,
                    "【석화】조각상 판정의 낮은 단계 석화 임계값입니다. 이 값 이상이고 높은 단계 임계값 미만이면 저주가 추가됩니다. 기본값 50.");
                StoneStatueHighThreshold = BindL(config, "石像鬼", "石化-石头-雕像-高档阈值", 70,
                    "【석화】조각상 판정의 높은 단계 석화 임계값입니다. 이 값 이상이면 저주가 추가되지 않습니다. 기본값 70.");
                StoneStatueCurse = BindL(config, "石像鬼", "石化-石头-雕像-诅咒", 0.05f,
                    "【석화】낮은 단계 조각상 효과에서 증가하는 저주 수치입니다 (0.05 = 5 포인트). 기본값 0.05.");
                StoneStatuePetrifyClear = BindL(config, "石像鬼", "石化-石头-雕像-清空石化", 100,
                    "【석화】조각상 효과가 발동하면 제거되는 석화 수치입니다 (100 = 완전히 제거). 기본값 100.");

                // ---------------- 【껍질 깨기】 ----------------
                ShellIntervalSeconds = BindL(config, "石像鬼", "破壳-间隔", 20f,
                    "【껍질 깨기】몇 초마다 조건을 확인할지 설정합니다 (초). 기본값 20. 0으로 설정하면 비활성화합니다.");
                ShellCooldownSeconds = BindL(config, "石像鬼", "破壳-冷却", 180f,
                    "【껍질 깨기】효과가 성공적으로 발동한 뒤 적용되는 재사용 대기시간입니다 (초). 대기시간 동안에는 석화 수치를 확인하지 않으며 다시 발동하지 않습니다. 기본값 180.");
                ShellPetrifyThreshold = BindL(config, "石像鬼", "破壳-石化阈值", 80,
                    "【껍질 깨기】석화 수치가 이 값보다 높아야 발동합니다 (정수 퍼센트). 기본값 80 (즉, 80 초과).");
                ShellPetrifyClear = BindL(config, "石像鬼", "破壳-清空石化", 100,
                    "【껍질 깨기】효과 발동 시 제거되는 석화 수치입니다 (100 = 완전히 제거). 기본값 100.");
                ShellRadius = BindL(config, "石像鬼", "破壳-半径", 15f,
                    "【껍질 깨기】효과 범위입니다 (미터). 자신도 범위에 포함됩니다. 기본값 15.");
                ShellDrowsyReduce = BindL(config, "石像鬼", "破壳-困倦削减", 1.00f,
                    "【껍질 깨기】범위 안의 모든 플레이어에게 감소시키는 졸음 수치입니다 (1.00 = 100 포인트). 기본값 1.00.");
                ShellStaminaGain = BindL(config, "石像鬼", "破壳-额外体力", 20f,
                    "【껍질 깨기】범위 안의 모든 플레이어에게 증가시키는 추가 체력입니다. 기본값 20.");
                ShellInvincible = BindL(config, "石像鬼", "破壳-无敌", true,
                    "【껍질 깨기】효과 발동 시 자신에게 무적 효과를 한 번 부여할지 설정합니다. 기본값 true.");
                ShellSprint = BindL(config, "石像鬼", "破壳-加速", true,
                    "【껍질 깨기】효과 발동 시 자신에게 가속 효과를 한 번 부여할지 설정합니다. 기본값 true.");
                ShellInfiniteStamina = BindL(config, "石像鬼", "破壳-无限体力", true,
                    "【껍질 깨기】효과 발동 시 자신에게 무한 체력 효과를 한 번 부여할지 설정합니다. 기본값 true.");

                // ---------------- 【빛 공포증】 ----------------
                LightIntervalSeconds = BindL(config, "石像鬼", "畏光-间隔", 10f,
                    "【빛 공포증】몇 초마다 낮인지와 졸음 수치를 확인할지 설정합니다 (초). 기본값 10. 0으로 설정하면 비활성화합니다.");
                LightLowPetrifyThreshold = BindL(config, "石像鬼", "畏光-低石化阈值", 30,
                    "【빛 공포증】자신의 석화 수치가 이 값보다 낮을 때만 낮 동안 졸음이 증가합니다 (정수 퍼센트). 기본값 30.");
                LightDayDrowsy = BindL(config, "石像鬼", "畏光-白天困倦", 0.15f,
                    "【빛 공포증】낮이고 석화 수치가 임계값보다 낮을 때 검사할 때마다 증가하는 졸음 수치입니다 (0.15 = 15 포인트). 기본값 0.15.");
                LightDrowsyThreshold = BindL(config, "石像鬼", "畏光-困倦阈值", 0.50f,
                    "【빛 공포증】졸음 수치가 이 값에 도달하면 부상과 석화 수치가 추가로 증가합니다 (0.50 = 50 포인트). 기본값 0.50.");
                LightDrowsyInjury = BindL(config, "石像鬼", "畏光-困倦损伤", 0.025f,
                    "【빛 공포증】졸음이 임계값에 도달했을 때 증가하는 부상 수치입니다 (0.025 = 2.5 포인트). 기본값 0.025.");
                LightDrowsyPetrify = BindL(config, "石像鬼", "畏光-困倦石化", 10,
                    "【빛 공포증】졸음이 임계값에 도달했을 때 증가하는 석화 수치입니다 (정수 퍼센트). 기본값 10.");

                // ---------------- 【수호】 ----------------
                GuardIntervalSeconds = BindL(config, "石像鬼", "守护-间隔", 60f,
                    "【수호】몇 초마다 효과를 확인할지 설정합니다 (초). 기본값 60. 0으로 설정하면 비활성화합니다.");
                GuardPetrifyThreshold = BindL(config, "石像鬼", "守护-石化阈值", 60,
                    "【수호】자신의 석화 수치가 이 값에 도달하면 발동합니다 (정수 퍼센트). 기본값 60.");
                GuardRadius = BindL(config, "石像鬼", "守护-半径", 20f,
                    "【수호】효과가 적용되는 범위입니다 (미터). 자신은 포함되지 않습니다. 기본값 20.");
                GuardInjuryReduce = BindL(config, "石像鬼", "守护-损伤削减", 0.05f,
                    "【수호】범위 안의 다른 플레이어에게 감소시키는 부상 수치입니다 (0.05 = 5 포인트). 기본값 0.05.");
                GuardInvincible = BindL(config, "石像鬼", "守护-无敌", true,
                    "【수호】범위 안의 다른 플레이어에게 각각 무적 효과를 한 번 부여할지 설정합니다. 기본값 true.");
            }
        }

        // ===============================================================
        // 연금술사(Alchemist): 【등가 교환】/【에너지 흡수】/【현자의 돌】/【금단의 연성】
        // ===============================================================
                public class AlchemistConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---------------- 【등가교환】: 도구 획득 → 무작위 부정 효과 + 무작위 변환 ----------------
            public ConfigEntry<float> EquivCooldownSeconds { get; private set; }
            public ConfigEntry<string> EquivToolItems { get; private set; }
            public ConfigEntry<string> EquivStatusPool { get; private set; }
            public ConfigEntry<float> EquivStatusAmount { get; private set; }

            public ConfigEntry<float> ConvertStoneStickChance { get; private set; }
            public ConfigEntry<string> ConvertStoneStickItems { get; private set; }
            public ConfigEntry<float> ConvertRootBeanChance { get; private set; }
            public ConfigEntry<string> ConvertRootBeanItems { get; private set; }
            public ConfigEntry<float> ConvertRopeDrinkChance { get; private set; }
            public ConfigEntry<string> ConvertRopeDrinkItems { get; private set; }
            public ConfigEntry<float> ConvertClimbToolChance { get; private set; }
            public ConfigEntry<string> ConvertClimbToolItems { get; private set; }
            public ConfigEntry<float> ConvertBalloonChance { get; private set; }
            public ConfigEntry<string> ConvertBalloonItems { get; private set; }
            public ConfigEntry<float> ConvertAntiGravityChance { get; private set; }
            public ConfigEntry<string> ConvertAntiGravityItems { get; private set; }
            public ConfigEntry<float> ConvertPandoraChance { get; private set; }
            public ConfigEntry<string> ConvertPandoraItems { get; private set; }
            public ConfigEntry<float> ConvertExplosiveChance { get; private set; }
            public ConfigEntry<string> ConvertExplosiveItems { get; private set; }
            public ConfigEntry<float> ConvertStatueChance { get; private set; }
            public ConfigEntry<string> ConvertStatueItems { get; private set; }
            public ConfigEntry<float> ConvertDollChance { get; private set; }
            public ConfigEntry<string> ConvertDollItems { get; private set; }

            // ---------------- 【에너지 흡수】: 식용 아이템 파괴 → 부정 효과 감소 + 추가 체력 / 일정 횟수마다 추가 보상 ----------------
            public ConfigEntry<string> DrainExemptItems { get; private set; }
            public ConfigEntry<string> DrainExtraEdibleItems { get; private set; }
            public ConfigEntry<float> DrainCooldownSeconds { get; private set; }
            public ConfigEntry<float> DrainStatusReduce { get; private set; }
            public ConfigEntry<int> DrainPetrifyReduce { get; private set; }
            public ConfigEntry<float> DrainStamina { get; private set; }
            public ConfigEntry<int> DrainRewardEvery { get; private set; }
            public ConfigEntry<float> DrainPandoraChance { get; private set; }
            public ConfigEntry<string> DrainPandoraItem { get; private set; }
            public ConfigEntry<float> DrainCureAllChance { get; private set; }
            public ConfigEntry<string> DrainCureAllItem { get; private set; }
            public ConfigEntry<float> DrainDynamiteChance { get; private set; }
            public ConfigEntry<string> DrainDynamiteItem { get; private set; }

            // ---------------- 【현자의 돌】: 돌을 N개 모을 때마다 특별한 연성 발동 ----------------
            public ConfigEntry<int> SageThreshold { get; private set; }
            public ConfigEntry<float> SageStatueChance { get; private set; }
            public ConfigEntry<string> SageStatueItem { get; private set; }
            public ConfigEntry<float> SageDollChance { get; private set; }
            public ConfigEntry<string> SageDollItem { get; private set; }
            public ConfigEntry<float> SageGemChance { get; private set; }
            public ConfigEntry<string> SageGemItems { get; private set; }
            public ConfigEntry<bool> SageCleanseEnabled { get; private set; }
            public ConfigEntry<float> SageCleanseStamina { get; private set; }
            public ConfigEntry<bool> SageCleanseInvincible { get; private set; }

            // ---------------- 【금단의 연성】: 플레이어를 등에 업었을 때 발생하는 두 가지 연성 결과 ----------------
            public ConfigEntry<float> ForbiddenIntervalSeconds { get; private set; }
            public ConfigEntry<float> ForbiddenSkeletonChance { get; private set; }
            public ConfigEntry<float> ForbiddenSelfCurse { get; private set; }
            public ConfigEntry<string> ForbiddenSkullItem { get; private set; }
            public ConfigEntry<string> ForbiddenZombieItem { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "炼金术士", "启用职业", true, "연금술사 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "炼金术士", "最大人数", 1,
                    "연금술사를 최대 몇 명의 플레이어에게 배정할지 설정합니다. 0으로 설정하면 제한이 없습니다. 기본값 1.");
                MinPlayers = BindL(config, "炼金术士", "最小人数", 0,
                    "연금술사를 최소 몇 명의 플레이어에게 배정할지 설정합니다. 인원이 부족하면 이 직업을 우선 배정합니다.");
                Weight = BindL(config, "炼金术士", "抽取权重", 10,
                    "무작위 직업 배정 시 연금술사가 선택될 확률 가중치입니다. 기본값 10.");

                // ---------------- 【등가교환】 ----------------
                EquivCooldownSeconds = BindL(config, "炼金术士", "等价交换-冷却", 5f,
                    "【등가교환】효과가 두 번 발동하는 사이의 대기시간입니다 (초). 기본값 5. 0으로 설정하면 대기시간이 사라집니다.");
                EquivToolItems = BindL(config, "炼金术士", "等价交换-工具物品池",
                    "RopeSpool,ClimbingSpike,RopeShooter,ChainShooter,RescueHook," +
                    "Anti-Rope Spool,RopeShooterAnti,Bandages,FirstAidKit," +
                    "Antidote,Balloon,Dynamite,Lantern,Candle,MagicBean,ScoutCannonItem,PortableStovetopItem," +
                    "Heat Pack,Sunscreen,Parasol,Glider,Parachute,Binoculars,Compass,Pirate Compass," +
                    "Bugle,RitualDagger",
                    "【등가교환】이 목록에 포함된 '도구 아이템'을 직접 주웠을 때만 발동합니다 (영문 쉼표로 구분된 프리팹 이름).\n" +
                    "가방이나 우스꽝스러운 가방에서 아이템을 꺼내는 동작은 발동하지 않습니다 (직접 줍는 동작만 인식).\n" +
                    "기본값: 밧줄 / 등반용 말뚝 / 밧줄 발사기 / 사슬 발사기 / 구조용 갈고리 / 반중력 밧줄 / 반중력 밧줄 발사기 /\n" +
                    "붕대 / 구급상자 / 해독제 / 풍선 / 다이너마이트 / 랜턴 / 양초 / 마법콩 / 정찰병 대포 / 휴대용 조리기구 /\n" +
                    "핫팩 / 자외선 차단제 / 양산 / 글라이더 / 낙하산 / 쌍안경 / 나침반 / 해적 나침반 / 나팔 / 의식용 단검.");
                EquivStatusPool = BindL(config, "炼金术士", "等价交换-负面状态池",
                    "Injury,Hunger,Poison,Spores,Hot,Cold,Web,Curse,Petrify",
                    "【등가교환】효과가 발동할 때마다 상태 목록에서 무작위 부정 상태 1개를 선택해 증가시킵니다 (STATUSTYPE 이름, 영문 쉼표로 구분).\n" +
                    "기본값: 부상 / 허기 / 중독 / 포자 / 더위 / 추위 / 거미줄 / 저주 / 석화.\n" +
                    "인식할 수 없는 이름은 건너뜁니다 (로그에 한 번 안내됩니다).");
                EquivStatusAmount = BindL(config, "炼金术士", "等价交换-负面增加", 0.10f,
                    "【등가교환】효과가 발동할 때마다 증가하는 부정 상태 수치입니다 (0.10 = 10 포인트). 기본값 0.10.\n" +
                    "석화는 정수 퍼센트로 계산하며, 10 포인트는 석화 +10을 의미합니다.");

                ConvertStoneStickChance = BindL(config, "炼金术士", "等价交换-转换-石头木棍概率", 0.30f,
                    "【등가교환】도구가 '돌'로 변환될 확률입니다 (이 그룹의 기본 아이템 목록에는 Stone만 포함됩니다). 기본값 0.30.");
                ConvertStoneStickItems = BindL(config, "炼金术士", "等价交换-转换-石头木棍物品", "Stone",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다 (영문 쉼표로 구분). 기본값 Stone (돌).");
                ConvertRootBeanChance = BindL(config, "炼金术士", "等价交换-转换-药材魔豆概率", 0.25f,
                    "【등가교환】도구가 '약용 뿌리 / 마법콩'으로 변환될 확률입니다. 기본값 0.25.");
                ConvertRootBeanItems = BindL(config, "炼金术士", "等价交换-转换-药材魔豆物品", "MedicinalRoot,MagicBean",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다. 기본값 MedicinalRoot,MagicBean.");
                ConvertRopeDrinkChance = BindL(config, "炼金术士", "等价交换-转换-绳索饮料概率", 0.15f,
                    "【등가교환】도구가 '밧줄 / 에너지 음료 / 스포츠 음료'로 변환될 확률입니다. 기본값 0.15.");
                ConvertRopeDrinkItems = BindL(config, "炼金术士", "等价交换-转换-绳索饮料物品",
                    "RopeSpool,Energy Drink,Sports Drink",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다. 기본값 RopeSpool,Energy Drink,Sports Drink.");
                ConvertClimbToolChance = BindL(config, "炼金术士", "等价交换-转换-攀爬道具概率", 0.10f,
                    "【등가교환】도구가 '등반용 말뚝 / 밧줄 발사기 / 사슬 발사기 / 정찰병 대포 / 구조용 갈고리'로 변환될 확률입니다. 기본값 0.10.");
                ConvertClimbToolItems = BindL(config, "炼金术士", "等价交换-转换-攀爬道具物品",
                    "ClimbingSpike,RopeShooter,ChainShooter,ScoutCannonItem,RescueHook",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다.");
                ConvertBalloonChance = BindL(config, "炼金术士", "等价交换-转换-气球概率", 0.075f,
                    "【등가교환】도구가 '풍선 / 풍선 다발'로 변환될 확률입니다. 기본값 0.075.");
                ConvertBalloonItems = BindL(config, "炼金术士", "等价交换-转换-气球物品", "Balloon,BalloonBunch",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다.");
                ConvertAntiGravityChance = BindL(config, "炼金术士", "等价交换-转换-反重道具概率", 0.05f,
                    "【등가교환】도구가 '반중력 밧줄 / 반중력 밧줄 발사기 / 반중력 대포 / 맨드레이크'로 변환될 확률입니다. 기본값 0.05.");
                ConvertAntiGravityItems = BindL(config, "炼金术士", "等价交换-转换-反重道具物品",
                    "Anti-Rope Spool,RopeShooterAnti,AntiZooka,Mandrake",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다.");
                ConvertPandoraChance = BindL(config, "炼金术士", "等价交换-转换-潘多拉概率", 0.03f,
                    "【등가교환】도구가 '판도라 상자'로 변환될 확률입니다. 기본값 0.03.");
                ConvertPandoraItems = BindL(config, "炼金术士", "等价交换-转换-潘多拉物品", "PandorasBox",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다. 기본값 PandorasBox.");
                ConvertExplosiveChance = BindL(config, "炼金术士", "等价交换-转换-炸药水晶概率", 0.025f,
                    "【등가교환】도구가 '다이너마이트 / 이상한 수정'으로 변환될 확률입니다. 기본값 0.025.");
                ConvertExplosiveItems = BindL(config, "炼金术士", "等价交换-转换-炸药水晶物品",
                    "Dynamite,Strange Gem",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다.");
                ConvertStatueChance = BindL(config, "炼金术士", "等价交换-转换-童军雕像概率", 0.01f,
                    "【등가교환】도구가 '정찰병 조각상'으로 변환될 확률입니다. 기본값 0.01.");
                ConvertStatueItems = BindL(config, "炼金术士", "等价交换-转换-童军雕像物品", "ScoutEffigy",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다. 기본값 ScoutEffigy.");
                ConvertDollChance = BindL(config, "炼金术士", "等价交换-转换-古老玩偶概率", 0.01f,
                    "【등가교환】도구가 '고대 인형'으로 변환될 확률입니다. 기본값 0.01.");
                ConvertDollItems = BindL(config, "炼金术士", "等价交换-转换-古老玩偶物品", "AncientIdol",
                    "【등가교환】해당 그룹의 결과 중 동일한 확률로 무작위 선택할 아이템입니다. 기본값 AncientIdol.");

                // ---------------- 【에너지 흡수】 ----------------
                DrainExemptItems = BindL(config, "炼金术士", "能量汲取-豁免物品",
                    "Mushroom Glow,Sports Drink,MedicinalRoot,Mandrake,PandorasBox,Cure-All",
                    "【에너지 흡수】이 아이템들은 식용 아이템이더라도 파괴되지 않고 일반적인 획득 방식으로 처리됩니다 (영문 쉼표로 구분).\n" +
                    "기본값: 발광 버섯, 스포츠 음료, 약용 뿌리, 맨드레이크, 판도라 상자, 만병통치약.");
                DrainExtraEdibleItems = BindL(config, "炼金术士", "能量汲取-额外食物物品", "AloeVera",
                    "【에너지 흡수】게임 기본 식용 판정인 '허기 회복 / 음식 태그 / 조리 완료' 조건 외에 추가로 식용 아이템으로 취급할 프리팹 이름입니다 (영문 쉼표로 구분).\n" +
                    "기본값 AloeVera (알로에).");
                DrainCooldownSeconds = BindL(config, "炼金术士", "能量汲取-冷却", 3f,
                    "【에너지 흡수】효과가 두 번 발동하는 사이의 대기시간입니다 (초). 기본값 3. 0으로 설정하면 대기시간이 사라집니다.");
                DrainStatusReduce = BindL(config, "炼金术士", "能量汲取-负面削减", 0.025f,
                    "【에너지 흡수】식용 아이템을 파괴할 때마다 자신에게 적용되는 부정 상태 감소량입니다 (0.025 = 2.5 포인트).\n" +
                    "적용 대상: 부상 / 허기 / 추위 / 중독 / 저주 / 졸음 / 더위 / 포자 / 거미줄 / 파리지옥.\n" +
                    "석화는 별도의 '에너지 흡수-석화 감소' 설정으로 계산합니다. 기본값 0.025.");
                DrainPetrifyReduce = BindL(config, "炼金术士", "能量汲取-石化削减", 3,
                    "【에너지 흡수】식용 아이템을 파괴할 때마다 자신에게서 감소하는 석화 수치입니다 (정수 퍼센트). 기본값 3. 0으로 설정하면 석화가 감소하지 않습니다.");
                DrainStamina = BindL(config, "炼金术士", "能量汲取-额外体力", 0.05f,
                    "【에너지 흡수】식용 아이템을 파괴할 때마다 자신에게 증가하는 추가 체력입니다 (0.05 = 5 포인트). 기본값 0.05.");
                DrainRewardEvery = BindL(config, "炼金术士", "能量汲取-触发次数", 12,
                    "【에너지 흡수】몇 번 발동할 때마다 추가 보상 판정을 진행할지 설정합니다. 기본값 12. 0으로 설정하면 보상 판정을 비활성화합니다.\n" +
                    "직전에 획득한 것과 같은 식용 아이템을 연속으로 주우면 횟수에 포함되지 않습니다 (같은 음식을 한자리에서 반복 획득하는 행위 방지).");
                DrainPandoraChance = BindL(config, "炼金术士", "能量汲取-潘多拉概率", 0.40f,
                    "【에너지 흡수】추가 보상 판정에서 '판도라 상자'를 획득할 확률입니다. 기본값 0.40.");
                DrainPandoraItem = BindL(config, "炼金术士", "能量汲取-潘多拉物品", "PandorasBox",
                    "【에너지 흡수】해당 보상의 아이템 프리팹 이름입니다. 기본값 PandorasBox.");
                DrainCureAllChance = BindL(config, "炼金术士", "能量汲取-万灵药概率", 0.50f,
                    "【에너지 흡수】추가 보상 판정에서 '만병통치약'을 획득할 확률입니다. 기본값 0.50.");
                DrainCureAllItem = BindL(config, "炼金术士", "能量汲取-万灵药物品", "Cure-All",
                    "【에너지 흡수】해당 보상의 아이템 프리팹 이름입니다. 기본값 Cure-All.");
                DrainDynamiteChance = BindL(config, "炼金术士", "能量汲取-炸药概率", 0.10f,
                    "【에너지 흡수】추가 보상 판정에서 '다이너마이트'를 획득할 확률입니다. 기본값 0.10.");
                DrainDynamiteItem = BindL(config, "炼金术士", "能量汲取-炸药物品", "Dynamite",
                    "【에너지 흡수】해당 보상의 아이템 프리팹 이름입니다. 기본값 Dynamite.\n" +
                    "보상은 빈 인벤토리 슬롯에 우선 배치됩니다. 세 슬롯이 모두 가득 차 있으면 주 손에 바로 넣고 즉시 들게 합니다.");

                // ---------------- 【현자의 돌】 ----------------
                SageThreshold = BindL(config, "炼金术士", "贤者之石-触发数量", 12,
                    "【현자의 돌】【등가교환】으로 돌을 누적해서 몇 개 획득하면 특별 연성을 발동할지 설정합니다. 기본값 12. 0으로 설정하면 비활성화합니다.");
                SageStatueChance = BindL(config, "炼金术士", "贤者之石-童军雕像概率", 0.25f,
                    "【현자의 돌】N번째 돌이 '정찰병 조각상'으로 변환될 확률입니다. 기본값 0.25.");
                SageStatueItem = BindL(config, "炼金术士", "贤者之石-童军雕像物品", "ScoutEffigy",
                    "【현자의 돌】해당 결과의 아이템 프리팹 이름입니다. 기본값 ScoutEffigy.");
                SageDollChance = BindL(config, "炼金术士", "贤者之石-古老玩偶概率", 0.10f,
                    "【현자의 돌】N번째 돌이 '고대 인형'으로 변환될 확률입니다. 기본값 0.10.");
                SageDollItem = BindL(config, "炼金术士", "贤者之石-古老玩偶物品", "AncientIdol",
                    "【현자의 돌】해당 결과의 아이템 프리팹 이름입니다. 기본값 AncientIdol.");
                SageGemChance = BindL(config, "炼金术士", "贤者之石-童军宝石概率", 0.05f,
                    "【현자의 돌】N번째 돌이 '정찰병 보석(5종 중 1개)'으로 변환될 확률입니다. 기본값 0.05.");
                SageGemItems = BindL(config, "炼金术士", "贤者之石-童军宝石物品",
                    "Amulet_Healing,Amulet_SuperJump,Amulet_Clone,Amulet_InfiniteStamina,ScoutsHonor",
                    "【현자의 돌】해당 결과로 동일한 확률로 무작위 선택할 정찰병 보석입니다 (영문 쉼표로 구분).\n" +
                    "기본값: 정찰병의 끈기 / 진취 / 호의 / 야망 / 명예.");
                SageCleanseEnabled = BindL(config, "炼金术士", "贤者之石-清负-启用", true,
                    "【현자의 돌】나머지 확률 (위의 세 가지 결과에 해당하지 않을 때): 돌이 사라지고 자신의 모든 부정 상태를 제거하며 추가 체력을 얻고 무적 효과를 한 번 획득합니다. 기본값 true.");
                SageCleanseStamina = BindL(config, "炼金术士", "贤者之石-清负-额外体力", 1f,
                    "【현자의 돌】부정 상태 제거 효과가 발동할 때 증가하는 추가 체력입니다 (1.0 = 100 포인트). 기본값 1.0.");
                SageCleanseInvincible = BindL(config, "炼金术士", "贤者之石-清负-无敌", true,
                    "【현자의 돌】부정 상태 제거 효과가 발동할 때 추가로 무적 효과를 한 번 얻을지 설정합니다. 기본값 true.");

                // ---------------- 【금단의 연성】 ----------------
                ForbiddenIntervalSeconds = BindL(config, "炼金术士", "禁忌炼成-检测间隔", 0.5f,
                    "【금단의 연성】다른 플레이어를 등에 업었는지 몇 초마다 확인할지 설정합니다 (초). 기본값 0.5. 0으로 설정하면 이 효과를 비활성화합니다.");
                ForbiddenSkeletonChance = BindL(config, "炼金术士", "禁忌炼成-骷髅概率", 0.70f,
                    "【금단의 연성】플레이어를 등에 업었을 때 해당 플레이어를 즉시 해골로 변환할 확률입니다. 나머지 확률은 '저주받은 해골 + 좀비' 분기로 처리됩니다. 기본값 0.70.");
                ForbiddenSelfCurse = BindL(config, "炼金术士", "禁忌炼成-自身诅咒", 0.20f,
                    "【금단의 연성】'해골로 변환' 분기에서 자신에게 증가하는 저주 수치입니다 (0.20 = 20 포인트). 기본값 0.20.");
                ForbiddenSkullItem = BindL(config, "炼金术士", "禁忌炼成-诅咒头骨物品", "Cursed Skull",
                    "【금단의 연성】'저주받은 해골 + 좀비' 분기에서 등에 업힌 플레이어에게 강제로 사용되는 아이템 프리팹 이름입니다. 기본값 Cursed Skull.");
                ForbiddenZombieItem = BindL(config, "炼金术士", "禁忌炼成-僵尸物品", "MushroomZombie",
                    "【금단의 연성】'저주받은 해골 + 좀비' 분기에서 등에 업힌 플레이어가 있던 자리에 생성되는 좀비 프리팹 이름입니다. 기본값 MushroomZombie.");
            }
        }

                /// <summary>
        /// 장난꾸러기(Trickster): 【사탕 나눠주기】/【장난】/【충치】.
        /// 수치 기준: 상태량 0.025 = 표시상 2.5점, 추가 체력 0.05 = 5점.
        /// </summary>
        public class TricksterConfig
        {
            public ConfigEntry<bool> Enabled { get; private set; }
            public ConfigEntry<int> MaxPlayers { get; private set; }
            public ConfigEntry<int> MinPlayers { get; private set; }
            public ConfigEntry<int> Weight { get; private set; }

            // ---------------- 【사탕 나눠주기】 ----------------
            public ConfigEntry<float> SugarIntervalSeconds { get; private set; }
            public ConfigEntry<float> SugarRadius { get; private set; }
            public ConfigEntry<float> SugarSelfStaminaPerPlayer { get; private set; }
            public ConfigEntry<string> CandyPool { get; private set; }
            public ConfigEntry<int> CandyWeightTrailMix { get; private set; }
            public ConfigEntry<int> CandyWeightMarshmallow { get; private set; }
            public ConfigEntry<int> CandyWeightLollipop { get; private set; }

            // ---------------- 사탕으로 변환 ----------------
            public ConfigEntry<float> PickupCandyChance { get; private set; }
            public ConfigEntry<string> PickupCandyBlacklist { get; private set; }

            // ---------------- 【장난】 ----------------
            public ConfigEntry<float> TrickDrowsy { get; private set; }
            public ConfigEntry<float> TrickTransferChance { get; private set; }
            public ConfigEntry<int> TrickPandoraCount { get; private set; }
            public ConfigEntry<float> TrickPandoraIntervalSeconds { get; private set; }
            public ConfigEntry<float> TrickTransferIntervalSeconds { get; private set; }
            public ConfigEntry<float> TrickSelfDrowsy { get; private set; }

            // ---------------- 【충치】 ----------------
            public ConfigEntry<string> CavityItems { get; private set; }
            public ConfigEntry<float> CavityInjury { get; private set; }

            public void Initialize(ConfigFile config)
            {
                Enabled = BindL(config, "捣蛋鬼", "启用职业", true, "장난꾸러기 직업을 활성화할지 여부입니다.");
                MaxPlayers = BindL(config, "捣蛋鬼", "最大人数", 2,
                    "장난꾸러기를 배정할 최대 플레이어 수입니다. 0으로 설정하면 제한이 없습니다. 기본값은 2입니다.");
                MinPlayers = BindL(config, "捣蛋鬼", "最小人数", 0,
                    "장난꾸러기를 배정할 최소 플레이어 수입니다. 인원이 부족하면 이 직업을 우선 배정합니다.");
                Weight = BindL(config, "捣蛋鬼", "抽取权重", 5,
                    "무작위 직업 배정에서 장난꾸러기가 선택될 가중치입니다. 기본값은 5입니다.");

                // ---------------- 【사탕 나눠주기】 ----------------
                SugarIntervalSeconds = BindL(config, "捣蛋鬼", "发糖-触发间隔", 123f,
                    "【사탕 나눠주기】몇 초마다 자신의 주변 플레이어에게 자동으로 사탕을 나눠줄지 설정합니다. 기본값은 123초이며, 0으로 설정하면 효과가 비활성화됩니다.");
                SugarRadius = BindL(config, "捣蛋鬼", "发糖-半径", 30f,
                    "【사탕 나눠주기】효과가 적용되는 반경(미터)입니다. 반경 안에 있는 자신을 제외한 다른 플레이어마다 한 번씩 판정합니다. 기본값은 30입니다.");
                SugarSelfStaminaPerPlayer = BindL(config, "捣蛋鬼", "发糖-自身每人额外体力", 0.05f,
                    "【사탕 나눠주기】다른 플레이어 한 명에게 사탕을 주는 데 성공할 때마다 자신이 얻는 추가 체력입니다. (0.05 = 5점) 기본값은 0.05입니다.");
                CandyPool = BindL(config, "捣蛋鬼", "糖果池", "TrailMix,Marshmallow,Lollipop",
                    "【사탕 나눠주기】나눠줄 사탕 아이템 목록입니다. (영문 쉼표로 구분한 프리팹 이름이며, 가중치는 아래 세 항목에서 설정합니다.) 기본값:\n" +
                    "TrailMix 혼합 견과류 / Marshmallow 마시멜로 / Lollipop 대형 막대사탕.\n" +
                    "잘못 입력하거나 비워 두면 기본 사탕 3종인 혼합 견과류 / 마시멜로 / 대형 막대사탕으로 대체됩니다.");
                CandyWeightTrailMix = BindL(config, "捣蛋鬼", "糖果权重-混合坚果", 5,
                    "【사탕 나눠주기】혼합 견과류 TrailMix가 선택될 가중치입니다. 기본값은 5입니다.");
                CandyWeightMarshmallow = BindL(config, "捣蛋鬼", "糖果权重-棉花糖", 3,
                    "【사탕 나눠주기】마시멜로 Marshmallow가 선택될 가중치입니다. 기본값은 3입니다.");
                CandyWeightLollipop = BindL(config, "捣蛋鬼", "糖果权重-大棒棒糖", 1,
                    "【사탕 나눠주기】대형 막대사탕 Lollipop이 선택될 가중치입니다. 기본값은 1입니다.");

                // ---------------- 획득 아이템 사탕으로 변환 ----------------
                PickupCandyChance = BindL(config, "捣蛋鬼", "拾取变糖概率", 1f,
                    "획득한 **먹을 수 있는 아이템**을 무작위 사탕으로 교체할 확률입니다. 기본값은 1(100%)이며, 0으로 설정하면 비활성화됩니다.\n" +
                    "사탕은 동일한 가중치 규칙에 따라 「사탕 목록」에서 선택됩니다. 「획득 아이템 사탕 변환 제외 목록」에 포함된 아이템은 영향을 받지 않습니다.");
                PickupCandyBlacklist = BindL(config, "捣蛋鬼", "拾取变糖黑名单",
                    "Mushroom Glow,TrailMix,Marshmallow,Lollipop,Cure-All,PandorasBox",
                    "이 목록에 있는 아이템을 획득해도 사탕으로 교체되지 않습니다. (영문 쉼표로 구분한 프리팹 이름) 기본값:\n" +
                    "기묘한 버섯 / 혼합 견과류 / 마시멜로 / 대형 막대사탕 / 만능 치료제 / 판도라 상자.\n" +
                    "앞의 네 가지는 전직 발동 아이템과 사탕 자체이므로 자기 자신으로 교체되는 것을 방지합니다. 나머지 두 가지는 치료제와 마법 상자입니다.");

                // ---------------- 【장난】 ----------------
                TrickDrowsy = BindL(config, "捣蛋鬼", "捣蛋-困倦", 0.15f,
                    "【장난】영향을 받은 플레이어의 인벤토리가 가득 찬 경우 대신 증가시키는 졸음 수치입니다. (0.15 = 15점) 기본값은 0.15입니다.");
                TrickTransferChance = BindL(config, "捣蛋鬼", "捣蛋-转移概率", 0.70f,
                    "【장난】특수 판정에서 「아이템 옮기기」가 선택될 확률입니다. 나머지 확률은 「판도라 효과 연속 적용」 분기로 진행됩니다. 기본값은 0.70입니다.");
                TrickPandoraCount = BindL(config, "捣蛋鬼", "捣蛋-潘多拉次数", 3,
                    "【장난】판도라 분기에서 해당 플레이어에게 판도라 효과를 연속으로 적용하는 횟수입니다. 기본값은 3이며, 0으로 설정하면 이 분기가 비활성화됩니다.");
                TrickPandoraIntervalSeconds = BindL(config, "捣蛋鬼", "捣蛋-潘多拉间隔", 1f,
                    "【장난】판도라 효과를 연속 적용할 때 각 적용 사이의 간격(초)입니다. 기본값은 1초입니다.");
                TrickTransferIntervalSeconds = BindL(config, "捣蛋鬼", "捣蛋-转移间隔", 1f,
                    "【장난】아이템을 옮기는 작업 사이에 적용되는 최소 간격(초)입니다. 기본값은 1초입니다.\n" +
                    "한 번 사탕을 나눠줄 때 여러 플레이어에게 동시에 장난을 칠 수 있습니다. 같은 프레임에 아이템을 연속으로 옮기면 인벤토리와 배낭의 동기화가 완료되기 전에 용량 판정이 겹쳐 여러 아이템이 사라질 수 있습니다.\n" +
                    "대기열을 사용해 설정한 간격에 따라 순서대로 처리하면 이를 방지할 수 있습니다.");
                TrickSelfDrowsy = BindL(config, "捣蛋鬼", "捣蛋-自身困倦", 0.05f,
                    "【장난】한 명의 플레이어에게 영향을 줄 때마다(아이템 옮기기와 판도라 효과 모두 포함) 자신에게 추가되는 졸음 수치입니다. (0.05 = 5점) 기본값은 0.05입니다.");

                // ---------------- 【충치】 ----------------
                CavityItems = BindL(config, "捣蛋鬼", "蛀牙-物品", "Marshmallow,Lollipop",
                    "【충치】이 아이템을 먹으면 자신이 피해를 입습니다. (영문 쉼표로 구분한 프리팹 이름)\n" +
                    "기본값: 마시멜로 Marshmallow / 대형 막대사탕 Lollipop.");
                CavityInjury = BindL(config, "捣蛋鬼", "蛀牙-损伤", 0.025f,
                    "【충치】위 아이템을 먹을 때마다 자신에게 추가되는 피해 수치입니다. (0.025 = 2.5점) 기본값은 0.025입니다.");
            }
        }
    }
}
