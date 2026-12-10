namespace RollOfTheScout
{
    /// <summary>
    /// 职业「关键词 / 简介」文本表（中英双语，按游戏语言择一）。
    ///
    /// 用途：玩家按键显示「当前职业分配情况」时，在分配面板下方追加一块「本人职业」的介绍，
    /// 让玩家不必翻文档就能快速了解自己的职业（只显示本人，不列出全部职业）。
    /// 文案与仓库根目录的 <c>ModClassIntroduction.md</c>（中文部分的关键词 / 简介）保持一致；
    /// 英文为对应翻译。
    ///
    /// 本表由主模组与附属模组各自持有一份（两者必须能独立安装，客机可能只装附属模组）。
    /// 因此主模组新增 / 调整职业文案时，需同步更新 <c>RollOfTheScoutClient/ClassIntroText.cs</c>。
    /// </summary>
    internal static class ClassIntroText
    {
        /// <summary>当前语言下「职业介绍」板块的标题前缀（拼在职业名之前）。</summary>
        public static string TitlePrefix
        {
            get { return "[职业介绍 / Class Intro] "; }
        }

        /// <summary>该职业的关键词原文（中英双语，两行；含 Keywords / 关键词 标签）。未知职业返回空字符串。</summary>
        public static string Keywords(int code)
        {
            string en = KeywordsEn(code);
            string zh = KeywordsZh(code);
            if (string.IsNullOrEmpty(en) && string.IsNullOrEmpty(zh)) return string.Empty;
            if (string.IsNullOrEmpty(zh)) return "Keywords: " + en;
            if (string.IsNullOrEmpty(en)) return "关键词：" + zh;
            return "Keywords: " + en + "\n关键词：" + zh;
        }

        /// <summary>该职业的简介原文（中英双语，两行；两行都自带「【名称】」前缀）。未知职业返回空字符串。</summary>
        public static string Intro(int code)
        {
            string en = IntroEn(code);
            string zh = IntroZh(code);
            if (string.IsNullOrEmpty(en)) return zh;
            if (string.IsNullOrEmpty(zh)) return en;
            return en + "\n" + zh;
        }

        /// <summary>关键词行（中英双语）。职业未知时返回空字符串。</summary>
        public static string KeywordsLine(int code)
        {
            return Keywords(code);
        }

        /// <summary>简介行（中英双语）。职业未知时返回空字符串。</summary>
        public static string IntroLine(int code)
        {
            return Intro(code);
        }

        // ---------------------------------------------------------------
        // 中文（与 ModClassIntroduction.md 中文部分一致）
        // ---------------------------------------------------------------

        private static string KeywordsZh(int code)
{
    switch (code)
    {
        case 1: return "구역별 무작위 아이템 · 1회 기절 부활 · 높은 허기 소모 · 주기적 무한 질주";
        case 2: return "범위 강화 효과 · 시작 시 부채 · 모든 플레이어의 생사와 연결 · 사망 시 격려 효과 · 추가 신비 아이템";
        case 3: return "주기적 무작위 보급 · 시작 가방 · 시작 시 높은 석화 · 특별한 유대";
        case 4: return "구역별 의료 물품 · 범위 내 부상 및 중독 완화 · 동료 사망 시 자해 페널티";
        case 5: return "시작 무기 · 단검과 블로우건 · 아이템 획득 시 무기 변환 · 계약 유대 · 숨겨진 칼날";
        case 6: return "범위 판도라 효과 · 아이템 획득 시 변환 · 일정 확률로 소멸 · 지속적으로 증가하는 저주";
        case 7: return "뼈의 서 · 사망 강화 효과 · 해골 강화 · 시작 시 높은 저주 · 저주와 강화 효과 관리";
        case 8: return "독과 포자 저항 · 자연 식품만 섭취 · 주기적 핑크 바나나 · 도구 사용 불가";
        case 9: return "부정적 상태 변환 · 부정적 상태가 없을 때 페널티 · 주기적 부정 상태 내성";
        case 10: return "시작 시 무작위 보급 가방 · 혼자 있을 때 출혈 · 단체 행동 · 동료 강화 효과 · 상자 개봉 보너스";
        case 11: return "체크포인트 깃발 · 깃발 설치 시 범위 내 부정 효과 제거 · 자신은 석화 · 팀 무작위 강화 · 팀 전투 강화";
        case 12: return "춤으로 체력 회복 · 주변 플레이어 강제 춤 · 주기적 뒤로 공중제비 · 넘어질 위험";
        case 13: return "주기적 알 생성 · 전염성 직업 변경 · 같은 직업끼리 범위 회복 · 주기적 뒤로 공중제비";
        case 14: return "아이템 사용 불가 · 획득 아이템 소멸 · 주기적 초기화 · 피해 증폭 · 특정 직업 효과 면역";
        case 15: return "주기적 두루마리 · 두 가지 형태 · 무작위 효과 · 부정적 대가";
        case 16: return "시작 시 높은 부정 상태 · 황금 갈고리 · 플레이어를 갈고리로 맞히면 큰 페널티 · 판도라 면역";
        case 17: return "휴대용 화로 · 요리로 허기 회복 · 과도한 요리 시 중독 · 음식이 아닌 아이템 요리 보상 · 화로 소지 시 열기";
        case 18: return "휴대용 화로 · 날음식 요리 · 범위 팀 강화 · 익힌 음식 보너스 · 날음식 페널티 · 허기로 인한 기절 · 특별한 유대";
        case 19: return "잡기 대신 발차기 · 명중 시 체력 회복 · 빗나가면 졸음 · 기절한 플레이어 치료 · 연속 3회 발차기 시 질주 · 시작 저주";
        case 20: return "시작 가방 · 아이템 비축 · 무게 보상 · 주기적 질주 · 추가 체력 · 가방 아이템으로 피해 상쇄";
        case 21: return "기절 구조 · 순간이동 무적 · 구조 후 질주 · 업힌 플레이어 치료 · 자신의 부정 상태 제거 · 사망 페널티";
        case 22: return "자외선 차단제 · 구역마다 재충전 · 아이템 강제 덮어쓰기 · 사용 보너스 · 특별 보너스 · 우아함 중첩 · 완벽한 화장";
        case 23: return "혼자 있을 때 강화 · 동료와 함께 있으면 졸음 · 모닥불 주변 졸음 면제 · 고독한 늑대 중첩 · 재회 강화 효과 · 특정 중첩 이상 피해 감소";
        case 24: return "정찰병 대포 · 구역별 및 주기적 획득 · 부상 시 다이너마이트 · 주무기 슬롯 위험 · 대포 발사 보너스";
        case 25: return "나팔과 악기 · 연주 범위 강화 · 아이템 획득 시 악기 변환 · 보유 악기 보너스 · 시작 저주 · 특별 직업 변경";
        case 26: return "정찰병 보석 · 저주 고정 · 획득 아이템 소멸 · 특별 보너스 · 제로 규칙 · 심연의 해방";
        case 27: return "얼리버그 · 등반 중 잦은 손 놓침 · 쓰레기 분해 보상 · 전염성 직업 변경 · 같은 직업 강화 · 포자 면역 · 벌레 섭취 페널티";
        case 28: return "주기적 풍선 결속 · 아이템 획득 시 변환 · 포장 음식 또는 조리된 음식만 섭취 · 더위와 추위 저항 · 추가 부정 상태";
        case 29: return "주기적 킹베리 획득 · 섭취 보상 · 베리가 아닌 음식 페널티 · 식사 시 부상 · 특별 직업 변경";
        case 30: return "주기적 곤충 획득 · 추가 체력 초과분 나머지 계산 · 야간 질주 · 혼자 있을 때 부정 상태 제거 · 직업 효과 복제";
        case 31: return "순간이동 · 곡천 버섯 · 부정적 상태 · 주기적 상태 확인";
        case 32: return "석화 · 돌 · 상황에 따른 강화 효과 · 아이템 획득 시 변환 · 무작위 효과 · 범위 보호";
        case 33: return "도구 변환 · 무작위 부정 상태 · 음식 연금술 · 주기적 강력한 연성 · 플레이어를 업어 연성";
        case 34: return "주기적 범위 사탕 배포 · 인벤토리가 가득 찬 대상에게 장난 · 아이템 획득 시 변환 · 사탕 섭취 페널티";
        default: return string.Empty;
    }
}


       private static string IntroZh(int code)
{
    switch (code)
    {
        case 1: return "개척자: 매 구역마다 무작위 아이템이 든 배낭을 획득합니다. 처음 기절하면 모든 부정적 상태가 제거된 채 부활합니다. *초고속 대사* 효과로 허기 관리와 질주 유지가 중요합니다.";
        case 2: return "팀의 핵심: 주기적으로 강력한 범위 강화 효과를 부여해 주변 플레이어의 추가 체력을 회복시키고, 부상을 치료하며, 허기를 채우고 졸음을 줄입니다. 자신의 저주와 석화 수치는 모든 플레이어의 생사에 따라 변동합니다. 자신이 사망하면 모든 플레이어에게 사기 진작 효과를 부여합니다. 전원이 생존한 상태에서 고대 우상을 직접 열면 추가 아이템을 획득합니다.";
        case 3: return "이동 보급병: 시작할 때 무작위 배낭을 가지고 시작합니다. 일정 시간마다 무작위 보급품을 획득합니다. 시작 시 높은 저주와 석화 수치를 주의해서 관리해야 합니다. [취사병]과 특별한 유대 관계가 있습니다.";
        case 4: return "현장 의무병: 매 구역마다 무작위 의료용품 배낭을 획득합니다. 가까운 범위의 플레이어에게 지속적으로 부상과 중독을 완화합니다. 동료가 사망하면 자신에게 부상 페널티가 발생합니다.";
        case 5: return "생사의 계약: 의식용 단검과 블로우건을 가지고 시작합니다. 획득한 아이템이 일정 확률로 무기로 변합니다. 매 구역마다 가장 가까운 플레이어 한 명과 계약을 맺습니다. 서로 가까이 있으면 주기적으로 양쪽 모두 강화 효과를 얻지만, 계약 대상이 사망하면 저주 페널티를 받습니다. 인벤토리가 무기로 가득 차면 주기적으로 질주 효과를 얻습니다.";
        case 6: return "혼돈의 자식: 주변에 지속적으로 판도라 효과를 퍼뜨립니다. 획득한 아이템의 절반은 판도라 상자로 변하고 나머지 절반은 사라집니다. 자신의 저주가 계속 누적됩니다.";
        case 7: return "해골의 왕: 플레이어의 사망과 해골 플레이어의 협력을 통해 자신의 저주를 낮출 수 있습니다. 주변 인간 플레이어에게 지속적으로 중독 효과를 부여합니다. 해골 플레이어는 추가 체력과 무적 효과를 얻습니다.";
        case 8: return "자연의 힘: 중독과 포자에 강한 저항력을 가집니다. 자연에서 얻은 날음식만 먹을 수 있으며, 그렇지 않으면 부상을 입습니다. 일정 시간마다 핑크 바나나를 획득합니다. 등반 도구를 직접 사용할 수 없으며, 획득한 등반 도구는 나무 막대기로 변합니다.";
        case 9: return "부정 상태 전환: 대부분의 부정적 상태를 받으면 그에 비례하는 추가 체력으로 전환합니다. 부정적 상태가 하나도 없으면 주기적으로 추가 체력을 잃습니다. 특정 부정적 상태에는 내성을 가집니다.";
        case 10: return "함께하는 여정: 시작할 때 무작위 보급품이 든 허리 가방을 가지고 시작합니다. 혼자 떨어져 있으면 지속적으로 출혈과 허기 상태에 빠집니다. 다른 플레이어와 함께 다니면 이를 완화할 수 있습니다. 같은 직업인 [정찰병] 또는 [지도자]와 함께하면 강화된 유대 효과를 얻습니다. 상자를 열면 소량의 허기와 부상이 회복됩니다.";
        case 11: return "팀의 깃발 전달자: 매 구역마다 체크포인트 깃발을 획득합니다. 깃발을 설치하면 즉시 범위 내 부정적 상태를 제거하고, 3초 후 모든 플레이어에게 무작위 강화 효과를 부여합니다. 깃발을 설치할 때마다 자신의 석화 수치가 증가합니다.";
        case 12: return "함께 춤을: 자신의 범위 안에서 춤추는 플레이어는 추가 체력을 얻습니다. 자신이 춤추면 주변 플레이어도 강제로 함께 춤을 춥니다. 일정 시간마다 강제로 뒤로 공중제비를 돌며 반드시 넘어집니다.";
        case 13: return "밈의 전파: 음성 및 알 생성 주기에 추가 체력을 얻습니다. 전염성 직업 변경 능력을 가지며, 계란 프라이를 먹여 다른 플레이어를 강제로 같은 직업으로 만들 수 있습니다. 넓은 범위 안의 같은 직업 플레이어들은 주기적으로 체력을 회복하고 부상을 덜 입습니다. 다만 일정 시간마다 강제로 뒤로 공중제비를 돌며 반드시 넘어집니다.";
        case 14: return "텍스트를 입력하세요: 음식과 대부분의 아이템을 사용할 수 없으며, 획득한 아이템은 즉시 사라집니다. 매 구역 시작 시 허기가 0으로 초기화됩니다. 주기적으로 추가 체력이 완전히 회복됩니다. 부상을 입으면 피해가 증폭되어 즉시 넘어집니다. [판도라의 자식], [강령술사], [댄서], [취] 직업의 효과에 면역입니다.";
        case 15: return "무작위 마법 시전: 일정 시간마다 두루마리를 획득합니다. 두루마리를 열면 무작위 효과가 발동하고 자신의 석화 및 저주 수치가 증가합니다. 인간 형태는 지원 효과에 특화되어 있고, 해골 형태는 높은 위험을 감수하는 대신 큰 이득을 얻습니다.";
        case 16: return "입체 기동: 시작 시 높은 저주와 석화 수치를 주의해서 관리해야 합니다. 황금 갈고리와 활공 장비를 가지고 시작합니다. 갈고리로 플레이어를 맞히면 즉시 큰 부상 페널티가 발생합니다. [판도라의 자식] 효과에 면역이며, 획득한 판도라 도시락은 즉시 사라집니다.";
        case 17: return "그릴 마스터: 일정 시간마다 휴대용 화로를 획득합니다. 어떤 아이템이든 구우면 허기를 채울 수 있지만, 너무 많이 요리하면 중독됩니다. 주기적으로 음식이 아닌 아이템(도구)을 구우면 추가 체력을 얻습니다. 휴대용 화로를 들고 있으면 높은 빈도로 더위 상태에 빠집니다.";
        case 18: return "식량 보급: 일정 시간마다 휴대용 화로를 획득합니다. 날음식을 구워 익히면 주변 플레이어의 허기와 체력을 회복시킵니다. 익힌 음식을 먹으면 추가 이득을 얻지만, 날음식을 먹으면 큰 페널티를 받습니다. 주변에 허기진 플레이어가 있으면 졸음이 발생합니다. [보급병]과 특별한 유대 관계가 있습니다.";
        case 19: return "평화롭지만은 않은 자: 마우스 오른쪽 버튼의 잡기 동작이 발차기로 바뀝니다. 플레이어를 발로 차면 추가 체력을 얻고, 빗나가면 졸음이 증가합니다. 기절한 플레이어를 차면 특별한 치료 효과가 발생합니다. 같은 플레이어를 연속 세 번 차면 해당 플레이어에게 질주 효과를 부여합니다. 저주를 가지고 시작합니다.";
        case 20: return "무거운 짐을 지고: 배낭을 가지고 시작합니다. 소지 무게가 절반을 넘으면 주기적으로 질주와 추가 체력을 얻습니다. 강한 공격을 받으면 배낭 안의 아이템 하나를 소모해 피해를 상쇄합니다.";
        case 21: return "화재 현장 구조대: 동료가 기절하면 자동으로 순간이동하고 한 번의 무적 효과를 얻습니다. 동료를 등에 업으면 강력한 강화 효과와 추가 무적 효과를 얻습니다. 업고 있는 동안 업힌 플레이어의 부정적 상태가 지속적으로 감소합니다. 자신의 부정적 상태도 주기적으로 제거합니다. 플레이어가 사망하면 페널티를 받습니다.";
        case 22: return "완벽한 자외선 차단: 매 구역마다 자외선 차단제 3개를 획득하며, 인벤토리 아이템을 강제로 덮어씁니다. 자외선 차단제를 획득하면 체력과 온기를 회복합니다. 자외선 차단제를 모두 사용하면 *세련됨* 중첩이 쌓이고 석화 수치가 증가합니다. 사망하면 중첩이 초기화됩니다. 자외선 차단제를 세 개 사용할 때마다 무한 체력을 얻습니다. 일부 아이템을 먹으면 특별한 보너스를 얻습니다. *세련됨* 중첩이 최대치에 도달하면 특별한 강화 효과가 발동하며, 주기적으로 질주와 무적 효과를 얻습니다.";
        case 23: return "솔로 모드: 다른 플레이어와 멀리 떨어져 있으면 주기적으로 추가 체력을 얻고 *고독한 늑대* 중첩이 쌓입니다. 다른 플레이어에게 가까이 가면 모든 중첩이 즉시 소모되며, 주변 플레이어에게 중첩 수에 비례하는 추가 체력과 졸음 감소 효과를 부여합니다. 특정 중첩 이상이면 추가로 질주 효과도 부여합니다. 대신 졸음이 지속적으로 증가합니다. 정상의 모닥불 근처에서는 졸음이 발생하지 않습니다. 특정 중첩 이상을 보유하고 혼자 이동하면 주기적으로 피해 감소 효과를 얻습니다.";
        case 24: return "중화기 사수: 매 구역마다 정찰병 대포를 획득합니다. 일정 시간마다 정찰병 대포를 추가로 획득합니다. 부상을 입으면 다이너마이트를 얻으며, 인벤토리가 가득 차 있으면 다이너마이트가 주 손에 강제로 들어갑니다. 자신이나 주변 플레이어가 정찰병 대포에 의해 발사되면 즉시 질주와 풍선 효과를 얻습니다.";
        case 25: return "연주하는 밴드: 획득한 아이템이 일정 확률로 악기로 변합니다. 악기를 보유하거나 연주하면 범위 내 플레이어에게 추가 체력을 부여합니다. 세 종류의 악기를 모두 모으면 추가 질주 효과를 얻습니다. 다른 플레이어에게 악기를 주면 낮은 확률로 해당 플레이어의 직업을 변경합니다.";
        case 26: return "정찰대장의 잔혼: 시작 시 저주 수치가 고정되며 정찰병 보석 아이템을 획득해야만 낮출 수 있습니다. 정찰병 보석을 사용하면 전용 특별 강화 효과를 얻습니다. 정찰병 보석을 제외한 모든 아이템을 사용할 수 없으며, 획득한 아이템은 즉시 사라집니다. 순간이동으로 동료를 구조하며 다른 플레이어를 버릴 수 없습니다. 모든 정찰병 보석을 모으면 추가 보상을 얻습니다. 심연에 도달해 영혼을 해방하면 모든 플레이어가 보상을 받습니다.";
        case 27: return "꿈틀거리는 취: 등반 중 높은 빈도로 강제로 손을 놓칩니다. 분해 가능한 쓰레기 아이템을 획득하고 *얼리버그*를 모아 이득을 얻습니다. 전염성 직업 변경 능력을 가지며, 주기적으로 주변에 포자를 퍼뜨립니다. 일정 수준을 넘으면 다른 플레이어를 강제로 같은 직업으로 바꾸고 *얼리버그*를 획득합니다. 같은 직업끼리 모이면 질주와 무한 체력 효과를 얻습니다. 자신은 포자에 면역입니다. *얼리버그*를 먹으면 저주 페널티를 받습니다.";
        case 28: return "우주 표류: 일정 시간마다 몸에 풍선이 묶입니다. 풍선과 풍선 묶음은 획득할 수 없습니다. 획득한 아이템이 일정 확률로 로켓 팩 또는 제트 팩으로 변합니다. 포장된 음식이나 익힌 음식만 먹을 수 있으며, 그렇지 않으면 중독됩니다. 더위와 추위에 어느 정도 저항력이 있지만 일부 부정적 상태의 효과는 더 강하게 받습니다.";
        case 29: return "대형 베리 중독: 일정 시간마다 초록색 또는 보라색 킹베리를 획득합니다. 초록색 킹베리를 먹으면 질주 효과를 얻고, 보라색 킹베리를 먹으면 무한 체력을 얻습니다. 다른 음식을 먹으면 졸음이 증가하며, 킹베리를 오랫동안 먹지 않아도 졸음이 증가합니다. 음식을 먹을 때마다 고정된 부상을 입습니다. 다른 플레이어가 킹베리를 연속으로 여러 번 먹으면 강제로 같은 직업이 됩니다.";
        case 30: return "코드의 힘: 일정 시간마다 무작위 곤충을 획득하며, 획득할 때 높은 확률로 중독됩니다. 추가 체력이 최대치를 초과하면 나머지 값으로 초기화됩니다. 밤에는 주기적으로 질주 효과를 얻습니다. 혼자 이동하면 주기적으로 부정적 상태가 제거됩니다. 부정적 상태가 없고 곤충도 가지고 있지 않으면, 현재 게임에 있는 다른 플레이어의 직업 효과를 복제해 일정 시간 동안 사용합니다.";
        case 31: return "혼돈의 순간이동: 주기적으로 자신의 상태를 확인합니다. 특정 부정적 상태가 변하면 무작위 다른 플레이어와 위치를 서로 바꿉니다. 그렇지 않으면 곡천 버섯을 획득합니다. 아이템을 획득하면 높은 확률로 아이템이 즉시 사라지고 판도라 효과가 발동합니다. 스포츠 음료와 만병통치약을 사용하면 페널티를 받습니다. 맵의 물에 닿으면 추가로 무작위 순간이동이 발생합니다. 곡천 버섯을 모아두면 페널티를 받습니다.";
        case 32: return "살아 있는 석상: 움직이지 않고 서 있으면 석화가 계속 쌓이고, 움직이면 서서히 감소합니다. 석화 수치가 높을수록 강화 효과가 강해집니다. 석화 수치가 낮으면 낮 시간 동안 빛을 두려워해 졸음이 쌓입니다. 한 주기 동안 석화가 최고치에 도달하면 강제로 껍질을 깨고 나와 한 번 강력한 강화 효과를 발동하며 주변 플레이어에게도 영향을 줍니다. 획득한 음식은 돌로 변하고, 돌은 무작위 강화 효과를 줄 수 있습니다.";
        case 33: return "등가 연금술: 도구를 획득하면 무작위 부정적 상태를 얻는 대신 무작위 아이템으로 변환됩니다. 먹을 수 있는 아이템을 획득하면 부정적 상태 제거와 추가 체력으로 변환됩니다. 12회마다 특별한 보상을 얻습니다. 돌을 12개 연성할 때마다 한 번 강력한 특별 연성이 발동합니다. 플레이어를 등에 업으면 해당 플레이어가 해골로 변하거나 시체로 연성됩니다.";
        case 34: return "할로윈 노크: 일정 시간마다 범위 내 플레이어에게 사탕을 나눠줍니다. 성공하면 자신은 추가 체력을 얻습니다. 상대의 인벤토리가 가득 차 있다면 장난이 발동해 무작위 아이템 하나를 빼앗거나 판도라 효과를 연속으로 부여합니다. 획득한 음식은 사탕으로 변하지만, 사탕을 먹으면 충치로 인한 부상 페널티를 받습니다.";
        default: return string.Empty;
    }
}


        // ---------------------------------------------------------------
        // English
        // ---------------------------------------------------------------

        private static string KeywordsEn(int code)
        {
            switch (code)
            {
                case 1: return "Random items each level · One-time faint revive · High hunger drain · Periodic infinite sprint";
                case 2: return "Area buffs · Opening debt · Bound to everyone's life · Death-triggered rally · Extra mystery item";
                case 3: return "Periodic random supply · Starting backpack · High starting petrify · Special bond";
                case 4: return "Medical supplies each level · Area injury/poison relief · Self-injury on teammate death";
                case 5: return "Starting weapons · Dagger and blowgun · Pickup conversion · Patron bond · Hidden blade";
                case 6: return "Area Pandora · Pickup conversion · Chance to vanish · Steadily rising curse";
                case 7: return "Book of Bones · Death buffs · Skeleton empowerment · High starting curse · Curse/gain management";
                case 8: return "Poison/spore resistance · Natural food only · Periodic pink banana · Tools disabled";
                case 9: return "Debuff conversion · Penalty without debuffs · Periodic debuff tolerance";
                case 10: return "Starting random fanny pack · Solo bleeding · Group action · Companion buffs · Crate-opening bonus";
                case 11: return "Checkpoint flag · Area debuff purge on plant · Self petrify on plant · Random team buffs · Team burst";
                case 12: return "Dance for stamina · Forced group dance · Periodic backflip · Fall risk";
                case 13: return "Periodic eggs · Contagious reclass · Same-class area healing · Periodic backflip";
                case 14: return "Items disabled · Pickups vanish · Periodic reset · Amplified injury · Class immunity";
                case 15: return "Periodic scrolls · Two forms · Random effects · Negative cost";
                case 16: return "High starting debuffs · Golden grapnel · Heavy grab penalty · Pandora immunity";
                case 17: return "Portable stove · Cooking sates hunger · Cooking builds poison · Non-food rewards · Heat while holding";
                case 18: return "Portable stove · Cooking raw food · Group buffs · Cooked-food bonus · Raw-food penalty · Hunger-induced drowsiness · Special bond";
                case 19: return "Kick replaces grab · Hits restore stamina · Misses cause drowsiness · Downed-player heal · Triple-kick sprint · Starting curse";
                case 20: return "Starting backpack · Item hoarding · Load reward · Periodic sprint · Extra stamina · Backpack stop-loss";
                case 21: return "Faint rescue · Teleport invincibility · Post-rescue sprint · Carrying heals the carried · Self debuff cleanse · Death penalty";
                case 22: return "Sunscreen · Refreshed each level · Forced overwrite · Use bonuses · Special bonuses · Refined stacks · Perfect makeup";
                case 23: return "Solo buffs · Company drowsiness · Campfire exemption · LoneWolf stacks · Reunion burst · Special-stack damage reduction";
                case 24: return "Scout cannon · Each level and periodic · Injury dynamite · Main-hand risk · Cannon-launch bonus";
                case 25: return "Horns and instruments · Performance area buff · Pickup conversion · Inventory bonus · Starting curse · Special reclass";
                case 26: return "Scout gems · Locked curse · Pickups vanish · Special bonuses · Rule Zero · Nadir liberation";
                case 27: return "Early bug · Frequent climbing slips · Decomposing junk rewards · Contagious reclass · Same-class buffs · Spore immunity · Bug-eating penalty";
                case 28: return "Periodic balloons · Pickup conversion · Packaged/cooked food only · Heat/cold resistance · Extra debuffs";
                case 29: return "Periodic kingberries · Eating rewards · Non-berry penalty · Injury per meal · Special reclass";
                case 30: return "Periodic insects · Extra stamina overflow modulo · Night sprint · Solo debuff cleanse · Class-effect copy";
                case 31: return "Teleport · Warp Fungus · Negative statuses · Periodic checks";
                case 32: return "Petrify · Stones · Dynamic buffs · Pickup conversion · Random effects · Area guard";
                case 33: return "Tool transmutation · Random debuff · Food conversion · Forced periodic refining · Carrying taboo";
                case 34: return "Periodic area candy · Trick on full inventories · Pickup conversion · Sugar penalty";
                default: return string.Empty;
            }
        }

        private static string IntroEn(int code)
        {
            switch (code)
            {
                case 1: return "Pioneer: a random-item backpack every level; your first faint fully clears debuffs as you revive; *Hyper-metabolism* forces you to keep managing hunger and sprint uptime.";
                case 2: return "Team core: periodic strong area buffs that grant players extra stamina, heal injury, restore hunger and reduce drowsiness; your curse and petrify swing with everyone's life and death; your death rallies everyone; while all are alive, opening an Ancient Idol yourself yields an extra item.";
                case 3: return "Mobile supply: starts with a random backpack; receives random supplies on a timer; your starting curse and high petrify need careful management; special bond with the Cook.";
                case 4: return "Field medic: a random medical backpack every level; sustained close-range injury and poison relief; a teammate's death triggers a self-injury penalty.";
                case 5: return "A matter of life and death: starts with a ritual dagger and a blowgun; picked-up items may become weapons; bound to one nearby teammate — staying close sustains both, their death curses you; an inventory full of weapons periodically grants a sprint.";
                case 6: return "Child of chaos: keeps spreading the Pandora effect around you; half of the items you pick up become boxes and half vanish; your curse keeps stacking.";
                case 7: return "King of skeletons: a tribute to the mod's least small group; lower your curse through player deaths and skeleton allies; keep poisoning nearby humans while skeletons gain extra stamina and invincibility.";
                case 8: return "Power of nature: strong resistance to poison and spores; you can only eat raw natural food or take injury; gains a pink banana on a timer; climbing tools are unusable — picked-up ones turn into wooden sticks.";
                case 9: return "Negative conversion: most debuffs you take convert into an equal amount of extra stamina; with no debuffs you periodically lose extra stamina; tolerant against specific debuffs.";
                case 10: return "Better together: starts with a random-item fanny pack; alone you bleed and starve; you need company to ease it; strengthened bond with fellow Scouts or Leaders; opening crates restores a little hunger and injury.";
                case 11: return "Team standard-bearer: a checkpoint flag every level; planting it immediately clears debuffs in range and 3 s later grants everyone random buffs; each plant adds petrify to yourself.";
                case 12: return "Dance together: players dancing in your range grant extra stamina; your own dance forces nearby players to dance; periodic forced backflips that always end in a fall.";
                case 13: return "Meme spread: voice and egg cycles grant extra stamina; contagious reclassing — you can force-merge others by feeding fried eggs; same-class players heal and take less injury over a larger range, but periodic backflips always end in a fall.";
                case 14: return "Input text here: food and most items are disabled and picked-up items vanish; hunger resets to zero every level; extra stamina refills periodically; any injury is amplified into a knockdown; immune to the Pandora, Necromancer, Dancer and Qu class effects.";
                case 15: return "Random casting: scrolls on a timer; opening one triggers a random effect and adds petrify/curse; the human form leans support, the skeleton form trades a high cost for high gain.";
                case 16: return "Aerial mobility: high starting curse and petrify need careful management; starts with a golden grapnel and a glider; hooking a player with the grapnel immediately triggers a heavy injury penalty; immune to Pandora effects and picked-up Pandora lunchboxes vanish.";
                case 17: return "Grill master: portable stoves on a timer; cooking anything sates hunger; cooking too much poisons you; periodically cooking non-food (tools) grants extra stamina; holding a portable stove causes frequent heat.";
                case 18: return "Food security: portable stoves on a timer; cooking raw food restores hunger and stamina around you; cooked food pays extra, raw food punishes hard; nearby hungry players make you drowsy; special bond with the Logistician.";
                case 19: return "Not so peaceful: the right-click grab becomes a kick; kicking a player grants extra stamina, missing adds drowsiness; kicking a downed teammate heals them instead; three consecutive kicks send them a sprint; starts with curse.";
                case 20: return "Carrying the weight: starts with a backpack; once your load passes the threshold you periodically gain a sprint and extra stamina; a heavy hit consumes one backpack item to absorb the damage.";
                case 21: return "Fireline rescue: a teammate's faint auto-teleports you with invincibility; picking them up grants a large buff and another invincibility; carrying keeps reducing the carried player's debuffs; you periodically cleanse your own debuffs; a player's death brings a penalty.";
                case 22: return "Exquisite sunscreen: three sunscreens every level, force-overwriting your inventory; gaining sunscreen restores stamina plus warmth, finishing bottles builds *refined* stacks and grants petrify (stacks reset to 0 on death), every third bottle grants infinite stamina; eating some items gives special bonuses; a full *refined* stack count triggers a special buff with periodic sprint and invincibility.";
                case 23: return "Single-player mode: far from others you periodically gain extra stamina and accumulate *LoneWolf* stacks; staying near others immediately consumes all stacks, giving nearby players extra stamina and drowsy relief (a special stack count also grants a sprint), and keeps adding drowsiness; near the peak campfire you do not get drowsy; at or above the special stack count, going solo gives periodic damage reduction.";
                case 24: return "Heavy gunner: a scout cannon every level; scout cannons on a timer; taking damage grants dynamite, which is forced into your main hand when the inventory is full; after you or nearby players are launched by a scout cannon, they immediately gain a sprint and balloons.";
                case 25: return "The playing band: picked-up items may become instruments; inventory and performance grant area extra stamina; holding all three instruments grants an extra sprint, and giving them to others has a low chance to reclass them.";
                case 26: return "Scoutmaster's soul: starting curse is locked and only Scout gem items can lower it; Scout gems grant exclusive bonuses; all non-gem items are disabled and picked-up items vanish; instant teleport rescue, never abandon others; collecting every Scout gem grants an extra reward; freeing the soul at the Nadir rewards everyone.";
                case 27: return "Wriggling Qu: frequent forced let-go while climbing; profit from decomposing junk items and accumulating early bugs; contagious reclassing — periodically applies spores nearby, and past the threshold forces others to merge and grants early bugs; same-class clusters get sprint and infinite stamina rewards; immune to spores; eating early bugs costs curse.";
                case 28: return "Space drift: balloons are tied on periodically; balloons and bunches of balloons cannot be picked up; picked-up items may become rocket packs or jetpacks; only packaged or cooked food, otherwise poison; some heat/cold resistance but certain debuffs hit harder.";
                case 29: return "Big-berry addiction: green/purple kingberries on a timer; green grants a sprint, purple grants infinite stamina; other food adds drowsiness, and going too long without kingberries also adds drowsiness; every meal costs injury; others who chain-eat kingberries are forced to merge.";
                case 30: return "Power of code: random insects on a timer, usually with poison; extra stamina overflow wraps around; periodic sprint at night; solo play periodically cleanses debuffs; with no debuffs and no insects you copy another present class's effect for a while.";
                case 31: return "Chaos Teleport: periodically checks your own status; if the selected negative status changes, swap positions with a random other player; otherwise gain a Warp Fungus; picked-up items may vanish outright and trigger Pandora; sports drinks and Cure-All punish you, and touching water randomly teleports you again; hoarding Warp Fungi is punished.";
                case 32: return "Living statue: standing still builds petrify and moving slowly sheds it; the higher your petrify, the stronger your buffs; when petrify is low, daylight adds drowsiness; when petrify peaks within a cycle you are forced to break the shell, triggering a one-time powerful buff that also affects those around you; food you pick up turns to stone, and stones may bring random buffs.";
                case 33: return "Equivalent alchemy: picked-up tools gain a random debuff and are turned into random items; picked-up edible items are converted into debuff relief and extra stamina, with a special reward every 12 triggers; every 12 stones refined triggers one special powerful transmutation; carrying a player turns them into a skeleton, or refines them into a corpse.";
                case 34: return "Halloween knocker: candy to players in range on a timer, granting you extra stamina when it lands; a full inventory gets tricked — one item is snatched or Pandora strikes repeatedly; edible pickups turn into candy, but eating candy costs injury from cavities.";
                default: return string.Empty;
            }
        }
    }
}
