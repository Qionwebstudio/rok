// 화면 문자열은 번역할 수 있게 여기에 모은다. 개조식으로 짧게 쓴다.
namespace Rok
{
    public static class Texts
    {
        public const string YearFormat = "{0}년 {1}/{2} · {3}초";   // 甲子년 1/60 · 30초(다음 해까지)
        public const string MonsterFormat = "몬스터 {0}/{1}  ♥{2}"; // ♥ = 라이프
        // 연결
        public static readonly string[] LinkKinds = { "삼합", "충", "육합" };
        public static readonly string[] AllLinks = { "모두\n삼합", "모두\n충", "모두\n육합" };
        public const string Unlink = "풀기";   // 연결된 동물을 끌어 땅에 놓을 때
        // 가운데
        public const string Bounty = "현상금";
        public const string BountyButtonFormat = "현상금\n{0}";  // 현상금 보스 부르기 버튼: 부를 수 있는 수
        public const string Boss = "보스";
        public const string SecondsSuffix = "초";
        public const string BountyRewardFormat = "현상금 +{0}";
        public const string BossDown = "보스 처치";
        public const string LifeLossFormat = "♥ -{0}";
        public const string OpenCostFormat = "열기\n{0}";   // 닫힌 기둥 여는 엽전
        public const string Locked = "잠김";
        public const string CoinFormat = "엽전 {0}";
        public const string Free = "무료";      // 리롤 비용 자리: 소환마다 처음 2번
        public static readonly string[] GuardianNames = { "현무", "청룡", "주작", "백호" }; // 북·동·남·서
        public static readonly string[] WardNames = { "간 결계", "손 결계", "곤 결계", "건 결계" }; // 동북·동남·서남·서북
        public static readonly string[] WardHanja = { "艮", "巽", "坤", "乾" };
        public const string GuardianSummonFormat = "{0} 강림";
        public const string WardSummonFormat = "{0}";
        public const string Lost = "패배";
        public const string Cleared = "육십갑자 완주";
        public const string Retry = "다시";
        public const string LevelFormat = "Lv{0}";
        public static readonly string[] StageNames = { "새끼", "성체", "왕", "영수" };
        public const string ExpGainFormat = "+{0}";         // 경험치 구슬이 닿을 때 동물 위에 뜨는 글자
        public const string ExpGainMultFormat = "+{0} ×{1}"; // 같은 공명 겹침 배수가 붙었을 때
        public const string ResonanceFormat = "공명 {0} · 경험치 ×{1}";
        public const string SpeedFormat = "×{0}";   // 배속
        public const string PauseButton = "II";     // 일시정지 버튼 (모양으로 알림)
        public const string Paused = "일시정지";
        public const string Resume = "계속";
        public const string GiveUp = "포기";

        // 명식판
        public const string Board = "명식";
        public static readonly string[] PillarNames = { "연주", "월주", "일주", "시주" };
        public const string Yang = "양", Yin = "음";
        public const string Resonance = "공명";   // 별 장식은 배지 그림에 있다
        public const string OpenYearFormat = "{0}년";  // 닫힌 기둥이 열리는 해
        public static readonly string[] ElementHanja = { "木", "火", "土", "金", "水" };
        public static readonly string[] StemReadings = { "갑", "을", "병", "정", "무", "기", "경", "신", "임", "계" };
        public static readonly string[] BranchReadings = { "자", "축", "인", "묘", "진", "사", "오", "미", "신", "유", "술", "해" };
        public static readonly string[] AnimalNames = { "쥐", "소", "호랑이", "토끼", "용", "뱀", "말", "양", "원숭이", "닭", "개", "돼지" };
        public const string BranchLabelFormat = "{0} · {1}"; // 유 · 닭

        // 동물 정보창 (동물을 누르면 뜨고, 땅을 누르면 닫힘)
        public static readonly string[] ElementNames = { "목", "화", "토", "금", "수" };
        public const string InfoTitleFormat = "{0} {1}";          // 쥐 새끼
        public const string InfoLevelFormat = "Lv{0}";
        public const string InfoExpFormat = "경험치 {0}/{1}";
        public const string InfoExpMax = "최고 레벨";
        public const string InfoNextFormat = "다음 {0} Lv{1}";    // 다음 성체 Lv5
        public const string InfoStats = "능력치";
        public const string InfoTraits = "특성";
        public static readonly string[] InfoStatNames = { "공격력", "공격 간격", "초당 피해", "마릿수", "치명타", "사거리" };
        public const string InfoGapFormat = "{0:0.00}초";
        public const string InfoCritFormat = "{0}% ×{1}";
        public const string RangeNear = "눈앞";
        public const string RangeBoss = "눈앞·보스";
        public const string YangHanja = "陽", YinHanja = "陰";
        public const string InfoYinYangFormat = "{0} {1}";   // 이름 옆 음양 배지: 陽 양
        public const string InfoElementFormat = "{0} {1}";   // 이름 옆 오행 배지: 水 수
        public const string TraitLinkFormat = "{0} {1}";               // 삼합 申子辰
        public const string TraitNoLink = "연결 없음";
        public const string TraitBossLater = "왕부터 보스 평타";
        public const string TraitBoss = "보스 평타";
        public const string TraitCurseFormat = "저주 {0} · 공격 느림 +{1}%";
        public const string TraitHasteFormat = "손 결계 · 공격 빠름 +{0}%";
    }
}
