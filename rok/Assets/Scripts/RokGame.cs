using System;
using System.Collections.Generic;
using UnityEngine;

namespace Rok
{
    // 연출 설정 (Resources/Layout.json).
    // 전장 안 좌표·크기는 전장 그림의 픽셀(왼쪽 위 0,0), 화면 배치는 세로 줄(column) 너비 비율로 적는다.
    [Serializable]
    public sealed class LayoutData
    {
        public string field;
        public string circle;
        public string[] enemies;
        public string summonButton;
        public string yangButton, yinButton, rerollButton;

        // 전장 그림(세로로 긴 배경). 위쪽(원형 전장)은 그대로 두고, 아래 풀밭 가운데만 화면 길이에 맞춰 늘린다.
        public float fieldTopFixed;    // 위에서부터 늘리지 않는 높이(px) — 원형 전장 전체
        public float fieldBottomFixed; // 아래에서부터 늘리지 않는 높이(px) — 구석 덤불
        // 원형 전장 조각 (RokGame.Arena.cs). 원판 그림을 두 번 그린다: 가운데 고리(줄여서) 위에 가운데 비운 원판.
        public string arenaInner, arenaOuter; // 원판 그림, 가운데를 비운 원판 그림
        public float[] arenaPivot;     // 원판 그림 속 가운데(px, 왼쪽 위 0,0)
        public float[] arenaPathCenter; // 원판 그림 속 길 고리 가운데(px). 없으면 arenaPivot
        public float arenaRimPx, arenaPathPx, arenaBottomPx; // 원판 그림 속 가장자리·길 가운데 반지름, 가운데~아래 장식 끝(px)
        public float[] arenaCenter;    // 전장 가운데(전장 px)
        public float arenaRadius;      // 원판 가장자리 반지름(전장 px)
        public float innerScale;       // 가운데 주황·회색 고리 배율 (원판 대비)
        public string[] pedestals;     // 받침대 그림 목·화·토·금·수 (좌우 대칭, 돌리지 않음)
        public float[] pedestalPivot;  // 받침대 그림 속 큰 원 가운데(px) x,y × 5
        public float[] pedestalD;      // 받침대 그림 크기 기준(px): 금테 꼭대기 ~ 작은 원 가운데, × 5
        public int[] seatElement;      // 자리(子~亥)별 받침대 오행
        public float pedestalSize;     // 받침대 크기(전장 px, 크기 기준 D)
        public float[] seatSize;       // 자리마다 크기 배율 × 12
        public float levelRatio;       // 레벨 글자: 큰 원 가운데에서 pedestalSize × 이 비율만큼 아래(작은 원 가운데)
        // 안테나 12개: 자리 방향, 몬스터 길 바깥 테두리에 똑바로 선다. 삼합이 갖춰지면 번개로 이어진다(RokGame.Trine.cs).
        public bool antennaShow;
        public string antennaImage;
        public float[] antennaPivot;   // 그림 속 보석 가운데(px, 왼쪽 위 0,0) — 번개가 이어지는 곳
        public float antennaHeight;    // 안테나 키(전장 px)
        public float antennaAngle;     // 자리 방향에서 더 돌린 각도(도)
        public float antennaRingPx;    // 원판 그림 속 주황 고리 바깥 반지름(px)
        public float antennaOut;       // 보석을 테두리에서 바깥으로 더 내는 거리(전장 px, - 면 안쪽)
        // 삼합 번개 연출
        public string[] trineBolts;    // 번개 흰 빛 그림(번갈아 깜빡임, 두 자리 오행 색을 합쳐 물들임). 양 끝 별이 안테나 보석에 닿는다
        public string[] trineBoltCores; // 번개 흰 심지 그림(trineBolts와 짝, 물들이지 않음)
        public float trineTintWhite;   // 번개 빛 색을 흰색 쪽으로 밝히는 비율(0 = 오행 색 그대로)
        public float trineBoltSpan;    // 번개 그림 너비 중 양 끝 별 사이 비율
        public float trineBoltThick;   // 번개 굵기(전장 px, 성체 기준)
        // 소환 경험치 구슬: 기둥마다 구슬 수, 나는 시간(초), 구슬 사이 간격(초), 구슬 반지름(기준 화면 px)
        public int expOrbs;
        public float expSeconds, expStagger, expOrbSize;
        public float expTrail;          // 구슬 꼬리 길이(초 단위로 뒤따름)
        public float expCardFlash;      // 소환 순간 지지 카드 번쩍임 시간(초)
        public float expImpactSeconds;  // 구슬이 닿았을 때 빛·고리·글자 시간(초)
        public float expTextSize;       // 닿았을 때 뜨는 글자 크기(기준 화면 px)
        public float evolveSeconds;    // 진화 연출 시간(초)
        // 신수(북 현무·동 청룡·남 주작·서 백호): 그림, 가운데 고리 안 위치(길 반지름 비율), 키(전장 px), 좌우 뒤집기, 오행 색 번호
        public string[] guardianImages;
        public float guardianRing, guardianHeight, guardianAppearSeconds, guardianWaveSeconds;
        public bool[] guardianFlip;
        public int[] guardianElement;
        public float[] trineStageThick; // 단계(새끼·성체·왕·영수)별 굵기 배수. 선 굵기 = 양 끝 동물 배수 평균
        public float trineSeconds, trineFlicker; // 번개가 보이는 시간, 깜빡이는 간격(초)
        public string trineBurst, trineSpark; // 맞은 몬스터 위 터짐, 안테나 보석 위 불꽃
        public float trineBurstSize, trineSparkSize, trineBurstSeconds; // 크기(전장 px), 터짐 시간(초)
        // 연결 선·받침대 빛 (RokGame.Links.cs)
        public float linkEdge;         // 받침대 큰 원 반지름 = pedestalSize × seatSize × 이 값 (선이 나가는 끝자락)
        // 받침대 땅 밑에서 부채꼴로 퍼져 오르는 빛살 (연결된 동안 늘 켜짐): 진하기, 시작 높이(받침대 반지름 배수만큼 가운데 아래),
        // 빛살 길이·굵기(받침대 반지름 배수), 퍼지는 각도(세로에서 좌우로, 도)
        public float linkBeamAlpha, linkGlowBase, linkGlowWidth, linkGlowHeight; // 받침대 밑 빛 번짐: 진하기, 기준점(받침대 가운데 아래로 반지름×), 너비·높이(반지름×)
        // 연결마다 고유 색 r,g,b: 삼합 4개(申子辰·亥卯未·寅午戌·巳酉丑 순서는 RokRun.Links), 충 6개, 육합 6개
        public float[] linkTrineColors, linkClashColors, linkHarmonyColors;
        public float linkGlowSeconds;  // 이을 때 받침대 밑에서 솟는 빛기둥 시간(초)
        // 충 임팩트: 전체 시간, 가운데까지 가는 시간, 번개 굵기 배수, 임팩트 크기(전장 px)·시간, 화면 흔들림(전장 px)·시간
        public float clashSeconds, clashTravel, clashThick, clashImpactSize, clashImpactSeconds, clashShake, clashShakeSeconds;
        public float clashIdleScale;
        public float clashPathAt;      // 충 번개가 길을 지나는 때(가운데까지 가는 시간 비율): 선 위 몬스터 숫자가 뜨는 때   // 칠 보스가 없을 때 충 임팩트 크기 배수(흔들림 없음)
        // 육합 "음양 구슬 춤" (RokGame.Harmony): 전체 시간(초), 구슬 크기(전장 px), 휘는 정도(거리 배수), 가운데에서 도는 바퀴 수, 잔상 간격(초)
        public float harmonySeconds, harmonyOrbSize, harmonyArc, harmonySpins, harmonyTrailGap;
        // 고급 몬스터(회색 칸)·보스(가운데): 위치(길 반지름 비율), 키(전장 px), 종류 색(치유·수호·저주 r,g,b), 그림 번호(enemies)
        public float eliteRing, eliteHeight, eliteWaveSeconds, bossHeight, bossAppearSeconds;
        public float bountyHeight; // 길 위 현상금 보스 키(전장 px, 0이면 일반 몬스터의 1.6배)
        // 타격감 (RokGame.Hits). 데미지 숫자(메이플 느낌): 글자 크기(고급 몬스터·보스·일반 몬스터), 처치 배수, 떠 있는 시간, 처음 멈춰 있는 시간, 솟는 높이,
        // 처음 튀어나오는 배수·시간, 시작 높이, 끝에서 흐려지는 비율, 테두리 굵기(px), 쌓기(묶는 시간·최대 줄·줄 간격 = 글자 크기 배수),
        // 글자끼리 겹침 비율, 글자 위아래 엇갈림(px), 두 톤 나누는 높이(0 위 ~ 1 아래), 일반 몬스터에도 띄울지
        public float hitSize, hitBossSize, hitMonsterSize, hitKillScale, hitSeconds, hitHold, hitRise, hitPop, hitPopSeconds, hitOffsetY, hitFade, hitOutline;
        public float hitStackWindow, hitStackGap, hitDigitOverlap, hitDigitJitter, hitSplit;
        public float hitStagger;
        public float hitLinkScale, hitLinkTilt; // 연결 데미지 숫자: 크기 배수, 기울기(도)
        public float monsterHpWidth, monsterHpHeight, monsterHpGap; // 일반 몬스터 체력 막대: 몬스터 키 배수 너비·높이, 머리 위 간격
        public float countdownSeconds, countdownSize, countdownOffsetY; // 다음 해 카운트다운: 몇 초 전부터, 메달 지름·소환문 위 높이(화면 px, 1080 기준)       // 같은 대상 숫자끼리 뜨는 시간차(초): 아래에서 위로 차례로 쌓인다
        public int hitStackMax;
        public bool hitMonsters;
        // 숫자 색: 종류마다 r,g,b (0 일반 공격, 1 삼합, 2 충, 3 육합, 4 처치, 5 치명타). 위 = 진한 색, 아래 = 밝은 색. 테두리 색 r,g,b
        public float[] hitTop, hitBottom, hitOutlineColor;
        // 보스가 맞을 때: 옆으로 튕기는 폭(px)·시간, 찌그러짐 비율, 붉게 번쩍이는 시간. 체력 꼬리: 머무는 시간, 내려오는 속도(전체 비율/초)
        public float bossKick, bossKickSeconds, bossKickSquash, bossFlashSeconds, hpTrailDelay, hpTrailSpeed;
        public float[] eliteColors;
        public int[] eliteEnemy, bossEnemy; // 고급 몬스터 치유·수호·저주 / 현상금 보스·보스
        // 아래 넷은 원판 값에서 계산한다(ArenaDerive)
        [System.NonSerialized] public float arenaBottom;    // 원형 전장 맨 아래(px). 명식판은 이보다 아래에 놓는다.
        [System.NonSerialized] public float pathCx, pathCy, pathRx, pathRy; // 몬스터 길(주황 고리) 가운데 선(px)
        public float[] seats;          // 12자리 받침대 큰 원 가운데(px) x,y × 12 (子부터 亥까지)
        public string[] animalStages;  // 성장 단계별 그림 폴더: 새끼·성체·왕·영수
        public string[] animalNames;   // 12지 동물 파일 이름 (子부터 亥까지). 모두 왼쪽을 보는 그림
        public float[] animalHeights;  // 단계별 동물 몸 키(px, 전장 기준) — 그림 크기가 아니라 연출(공격 시작점·진화 빛) 높이에 쓴다
        public float animalArtScale;   // 동물 그림 1px이 전장 몇 px인지 (2026-12-12: 512 캔버스 공통 배율 그림)
        public float[] animalStageScale; // 단계별 추가 배율(새끼·성체·왕·영수) — 그림 속 단계 차이를 조금 줄이거나 늘린다
        public float[] animalSizeFix;  // 동물별 보정(子~亥 12개, 1 = 그대로)
        public float[] animalPivot;    // 그림 속 발 기준점(px, 위에서) — 캔버스 그림자 가운데
        public float shotSeconds;      // 공격이 날아가는 시간
        public float shotSize;         // 공격 구슬 지름(px)
        public float[] elementColors;  // 오행 색 r,g,b × 5 (목·화·토·금·수)
        public float popupSeconds;     // 공명 배수 알림이 보이는 시간
        public float animalFoot;       // 발끝을 받침대 윗면 가운데보다 아래로 내리는 거리(px)
        public float animalPop;        // 소환될 때 통통 튀는 시간(초)
        public float circleWidth;      // 소환문 너비(px) — 주황 길 폭 안에 들어가는 크기
        public float monsterHeight;    // 몬스터 키(px)
        public float monsterFoot;      // 발끝을 길 중심보다 아래로 내리는 정도 (몬스터 키 비율)
        public bool enemiesFaceLeft;
        public float beadSize;         // 구슬 지름(px)
        public float beadRx, beadRy;   // 구슬이 받침대 둘레를 도는 타원 반지름(px)
        public float beadSpin;         // 구슬 도는 속도(바퀴/초)
        public int beadMax;            // 한 자리에 그리는 구슬 최대 수

        // 화면 배치 (줄 너비 비율)
        public float hudHeight;        // 정보줄 높이
        public float[] hudShade;       // 정보줄 뒤 어두운 띠 색 r,g,b,a
        public float gap;              // 원형 전장·명식판·소환 버튼 사이 최소 간격
        public float bottomMargin;     // 소환 버튼 아래 여백
        public float[] speedRect;      // 배속 버튼 x,y,w,h (전장 왼쪽 위 기준, 줄 너비 비율)
        public float[] pauseRect;      // 일시정지 버튼 x,y,w,h (배속 버튼과 같은 기준)
        public float[] pauseMenu;      // 일시정지 창: 버튼 너비, 버튼 높이, 버튼 사이 간격 (줄 너비 비율)
        // 카드형 명식판 (줄 너비 전체를 쓴다). 위→아래: 기둥 이름 / 음양 배지 / 천간 카드 / (공명 배지) / 지지 카드 / 기둥 리롤
        public float boardPad;         // 명식판 안쪽 여백
        public float boardRightW;      // 오른쪽 줄(명식·전체 리롤·줄 리롤) 너비
        public float boardNameH, boardBadgeH, boardRerollH; // 기둥 이름·음양 배지·기둥 리롤 줄 높이
        public float cardAspect;       // 카드 높이 ÷ 너비
        public float cardGap;          // 기둥 사이 간격
        public float cardRowGap;       // 천간·지지 카드 사이 간격 (공명 배지가 걸친다)
        public float[] boardBack;      // 명식판 바탕 색 r,g,b,a
        public float cardHanja, cardReading, cardStamp, cardAnimal; // 카드 높이 비율: 큰 한자·한글 읽기·오행 도장·동물 키
        public float flashSeconds;     // 바뀐 칸에 금테가 보이는 시간
        // 명식판 그림 (Art/ui/board). 카드 틀·도장은 무채색이라 코드가 오행 색을 곱한다.
        public string cardFrame, cardGoldFrame, stamp, resonanceBadge, iconCell, iconRow, iconAll;
        public string goldAnimal;      // 지지 카드 금빛 동물: 이 경로 + animalNames (모두 왼쪽 보기)
        public float[] cardSlice;      // 카드 틀 9-slice 테두리 px: 왼·오른·위·아래 (오른쪽 위 대각선 보존)
        public float[] goldSlice;      // 금테 9-slice 테두리 px
        public float cardFrameAlpha;   // 오행 색 바탕 위에 카드 틀을 겹치는 진하기
        public float summonH;          // 소환 버튼 높이 (명식판 아래 가운데)
        public float minTouch;         // 누르는 영역 최소 높이 (줄 너비 비율, 그림보다 작으면 위아래로 넓힌다)

        public float pulseSeconds;     // 몬스터가 나올 때 소환문이 커졌다 돌아오는 시간
        public float pulseScale;
        public float gateRiseSeconds;  // 소환문이 땅에서 올라오는 시간
        public float gateSinkSeconds;  // 소환문이 땅 밑으로 가라앉는 시간
        public float gateShakeSeconds; // 가라앉기 전 흔들리는 시간
        public float gateSinkDepth;    // 가라앉으며 내려가는 거리 (소환문 높이 비율)
        public int dustCount;          // 가라앉을 때 튀는 흙먼지 수
        public float dustSeconds;
        public int maxSpeed;           // 배속 단계 (1~maxSpeed)

        // 오행 오각형 (오른쪽 위). 그림 한 장을 바탕·오행 삼각형 5개·테두리로 나눠 그린다.
        public string pentagon;
        public float[] pentagonBox;     // x(줄 너비 비율), 정보줄 아래 간격(줄 너비 비율), 너비(줄 너비 비율)
        public float[] pentagonCenter;  // 그림 안 다섯 선이 만나는 점(px, 왼쪽 위 0,0)
        public float[] pentagonInner;   // 색 칸 안쪽 꼭짓점(px) 위·오른쪽·오른쪽아래·왼쪽아래·왼쪽 순 x,y × 5
        public float[] pentagonOuter;   // 테두리 바깥 꼭짓점(px), 같은 순서
        public float pentagonFullShare; // 태과 기준 비율. 넘으면 그 칸 한자·숫자가 붉어진다.
        public float pentagonLineWidth; // 칸을 나누는 선 굵기(그림 px)
        public float pentagonEase;      // 크기 변화 속도(클수록 빠름)
        public float[] pentagonColors;  // 오행 칸 단색 r,g,b × 5 (목·화·토·금·수). 그림 속 아이콘 대신 한자를 얹는다
        public float pentagonHanja;     // 칸 한자 크기 (오각형 너비 비율)
        public float pentagonNumber;    // 칸 비율 숫자 크기 (오각형 너비 비율)
        public float pentagonLabelOut;  // 글자를 가운데 점에서 칸 테두리 쪽으로 내보내는 정도(0~1)
        public float pentagonLabelMin;  // 좁은 칸 글자 최소 배율 (20%일 때 1)
        public float pentagonOneLine;   // 이 비율 미만인 칸은 한자·숫자를 한 줄로
        public float pentagonLabelHide; // 이 비율 미만인 칸은 글자를 숨긴다
        public float[] background;     // 줄 밖 바탕색
    }

    // 화면 클래스: 규칙(RokRun)을 고정 틱으로 돌리고 그리기만 한다.
    public sealed partial class RokGame : MonoBehaviour
    {
        const float FieldWidth = 10f; // 전장 그림의 월드 너비
        const float RefW = 1080f;     // 글자 크기 기준 줄 너비

        enum Gate { Hidden, Rising, Open, Sinking }

        WaveData data;
        LayoutData layout;
        RokRun run;
        readonly System.Random rng = new System.Random();
        float acc;
        int speed = 1;
        bool paused;   // 일시정지: 시간을 멈추고 계속·포기 창을 띄운다

        Camera cam;
        SpriteRenderer fieldR;
        Transform circleT, holeT;
        SpriteRenderer circleR, holeR;
        float pxToWorld, gateW, gateH;   // 전장 그림 1px의 월드 길이, 소환문 크기(월드)
        Vector2 fieldTopLeft;            // 전장 그림 왼쪽 위의 월드 좌표
        int lastW, lastH;
        Rect lastSafe;

        // 소환문 상태
        Gate gate = Gate.Hidden;
        float gateT, pulse;
        int gateYear = -1;
        float gateLap;

        // 흙먼지 (가라앉을 때)
        Sprite softDot;
        SpriteRenderer[] dust;
        Vector2[] dustVel;
        float dustT = -1f;

        // 구슬 염주 (자리마다 beadMax개 미리 만들어 둔다)
        SpriteRenderer[] beads;

        // 자리마다 동물 1마리 (소환된 수가 1 이상이면 보인다). 가운데 길을 보도록 왼쪽 자리는 좌우를 뒤집는다.
        readonly SpriteRenderer[] animals = new SpriteRenderer[12];
        readonly Sprite[,] animalSprites = new Sprite[12, 4];
        readonly int[] shownSeats = new int[12];
        readonly int[] shownStage = new int[12];
        readonly float[] popT = new float[12];

        // 공격 연출: 자리에서 몬스터로 날아가는 오행 색 구슬, 처치하면 퍼지는 고리
        const int ShotPool = 96;
        readonly SpriteRenderer[] shotR = new SpriteRenderer[ShotPool];
        readonly Vector2[] shotFrom = new Vector2[ShotPool], shotTo = new Vector2[ShotPool];
        readonly float[] shotT = new float[ShotPool];
        readonly bool[] shotKill = new bool[ShotPool];
        int shotNext;
        Color[] elementColor;

        // 레벨 글자는 미리 만들어 둔다(매 프레임 문자열 생성 금지)
        string[] levelText;
        GUIStyle levelStyle, popupStyle;
        int shownSummon;
        float popupT;
        string popupText;

        // 화면 배치 (픽셀, 위에서 아래)
        float colX, colW;
        Rect hudRect, boardRect, speedRect, pauseRect, summonRect;
        float cardW, cardH;               // 카드 크기(화면 픽셀)

        // 명식판: 바뀐 칸 금테(기둥 × 천간·지지), 미리 만든 문구
        readonly float[] flashT = new float[8];
        readonly int[] shownPillars = { -1, -1, -1, -1 };
        string[] branchLabels, openYearText;
        string rerollCostText, summonCostText;   // 리롤 비용은 4종 모두 같고 리롤할 때마다 바뀐다
        int shownRerollCost = -1;
        GUIStyle cardStyle, smallStyle, penStyle;

        // 오행 오각형
        SpriteRenderer penFrame;
        const int PenSlots = 9;                       // 칸 하나 메시 점 수: 가운데 + 경계 2 + 꼭짓점 최대 5 (+1 여유)
        Mesh penMesh; Transform penMeshT;
        readonly Vector3[] penVerts = new Vector3[5 * PenSlots + 20];
        readonly Color[] penCols = new Color[5 * PenSlots + 20];
        readonly int[] penTris = new int[5 * (PenSlots - 2) * 3 + 30];
        readonly Vector2[] penIn = new Vector2[5], penPts = new Vector2[PenSlots];
        readonly float[] penEdgeArea = new float[5], penVertexArea = new float[5], penBound = new float[5];
        readonly Color[] penColor = new Color[5];
        Vector2 penC; float penTotal, penTexW;
        readonly float[] penShown = new float[5];     // 화면에 보이는 비율 (실제 비율로 부드럽게 따라감)
        float penWorldW;
        readonly Vector2[] penLabel = new Vector2[5]; // 칸 가운데(무게중심) — 그림 가운데 점에서, 그림 너비 비율(아래 +)
        Vector2 penScreenC; float penScreenW;         // 오각형 가운데 점(화면 px, 위에서 아래)과 너비
        string[] percentText, oneLineText;            // "0%"~"100%", "木0%"~"水100%" 미리 만들어 둔다

        Sprite[] enemySprites;
        readonly List<SpriteRenderer> pool = new List<SpriteRenderer>();
        Texture2D summonTex, yangTex, yinTex, rerollTex;
        Texture2D cardTex, goldFrameTex, stampTex, resonanceTex, iconCellTex, iconRowTex, iconAllTex;
        readonly Texture2D[] goldTex = new Texture2D[12];

        // 문자열은 바뀔 때만 다시 만든다.
        int shownYear = -1, shownCount = -1, shownLeft = -1, shownSpeed = -1, shownCoins = -1, shownLife = -1;
        string yearText, countText, speedText, coinText;
        GUIStyle hudStyle, bigStyle, buttonStyle;

        // 2026-12-12: 게임은 바깥 화면(RokPages, 홈)부터 시작하고 "전투 시작"을 누르면 이 클래스를 만든다.
        // 바로 전투부터 보려면 Resources/Pages.json startPage를 "battle"로.

        void Awake()
        {
            Application.targetFrameRate = 60;
            data = JsonUtility.FromJson<WaveData>(Resources.Load<TextAsset>("WaveData").text);
            layout = JsonUtility.FromJson<LayoutData>(Resources.Load<TextAsset>("Layout").text);
            ArenaDerive();
            run = new RokRun(data, rng.Next);

            SetupCamera();
            var fieldTex = Resources.Load<Texture2D>(layout.field);
            pxToWorld = FieldWidth / fieldTex.width;
            // 위(원형 전장)·아래(덤불)는 그대로, 가운데 풀밭만 늘어나는 9-slice
            var border = new Vector4(0f, layout.fieldBottomFixed, 0f, layout.fieldTopFixed);
            fieldR = new GameObject("Field").AddComponent<SpriteRenderer>();
            fieldR.sprite = Sprite.Create(fieldTex, new Rect(0, 0, fieldTex.width, fieldTex.height), new Vector2(.5f, 1f),
                                          1f / pxToWorld, 0, SpriteMeshType.FullRect, border);
            fieldR.drawMode = SpriteDrawMode.Sliced;
            fieldR.sortingOrder = -3000;
            SetupArena();

            softDot = MakeDot(64, false);
            var circleTex = Resources.Load<Texture2D>(layout.circle);
            gateW = layout.circleWidth * pxToWorld;
            gateH = gateW * circleTex.height / circleTex.width;
            holeR = new GameObject("GateHole").AddComponent<SpriteRenderer>();
            holeR.sprite = softDot;
            holeR.sortingOrder = -2600;
            holeT = holeR.transform;
            circleR = MakeSprite("SummonGate", circleTex, new Vector2(.5f, .5f), circleTex.width / gateW, -2500);
            circleT = circleR.transform;
            SetGateVisible(false);

            dust = new SpriteRenderer[Mathf.Max(0, layout.dustCount)];
            dustVel = new Vector2[dust.Length];
            for (int i = 0; i < dust.Length; i++)
            {
                dust[i] = new GameObject("Dust").AddComponent<SpriteRenderer>();
                dust[i].sprite = softDot;
                dust[i].sortingOrder = -2400;
                dust[i].enabled = false;
            }

            var beadSprite = MakeDot(32, true);
            float beadScale = layout.beadSize * pxToWorld;
            beads = new SpriteRenderer[12 * layout.beadMax];
            for (int i = 0; i < beads.Length; i++)
            {
                beads[i] = new GameObject("Bead").AddComponent<SpriteRenderer>();
                beads[i].sprite = beadSprite;
                beads[i].transform.localScale = Vector3.one * beadScale;
                beads[i].enabled = false;
            }

            for (int i = 0; i < 12; i++)
            {
                for (int st = 0; st < 4; st++)
                {
                    // 동물 그림은 모두 같은 크기 캔버스·같은 배율(AGENTS 4-1). 그림 1px = 전장 1px로 만들고, 크기는 DrawAnimals에서 AnimalScale로 곱한다.
                    var t = Resources.Load<Texture2D>(layout.animalStages[st] + layout.animalNames[i]);
                    var pv = layout.animalPivot != null && layout.animalPivot.Length == 2
                        ? new Vector2(layout.animalPivot[0] / t.width, 1f - layout.animalPivot[1] / t.height) : new Vector2(.5f, 0f);
                    animalSprites[i, st] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), pv, 1f / pxToWorld);
                }
                var r = new GameObject("Animal").AddComponent<SpriteRenderer>();
                r.sprite = animalSprites[i, 0];
                r.flipX = layout.seats[i * 2] < layout.pathCx - 20f; // 왼쪽 자리 → 오른쪽(가운데)을 보게
                r.enabled = false;
                animals[i] = r;
                shownStage[i] = -1;
            }

            elementColor = new Color[5];
            for (int e = 0; e < 5; e++)
                elementColor[e] = new Color(layout.elementColors[e * 3], layout.elementColors[e * 3 + 1], layout.elementColors[e * 3 + 2]);
            for (int i = 0; i < ShotPool; i++)
            {
                shotR[i] = new GameObject("Shot").AddComponent<SpriteRenderer>();
                shotR[i].sprite = softDot;
                shotR[i].sortingOrder = 3000;
                shotR[i].enabled = false;
            }
            levelText = new string[data.maxLevel + 1];
            for (int i = 0; i <= data.maxLevel; i++) levelText[i] = string.Format(Texts.LevelFormat, i);

            enemySprites = new Sprite[layout.enemies.Length];
            float monsterH = layout.monsterHeight * pxToWorld;
            for (int i = 0; i < enemySprites.Length; i++)
            {
                var t = Resources.Load<Texture2D>(layout.enemies[i]);
                enemySprites[i] = Sprite.Create(t, new Rect(0, 0, t.width, t.height), new Vector2(.5f, 0f), t.height / monsterH);
            }

            summonTex = Resources.Load<Texture2D>(layout.summonButton);
            yangTex = Resources.Load<Texture2D>(layout.yangButton);
            yinTex = Resources.Load<Texture2D>(layout.yinButton);
            rerollTex = Resources.Load<Texture2D>(layout.rerollButton);
            cardTex = Resources.Load<Texture2D>(layout.cardFrame);
            goldFrameTex = Resources.Load<Texture2D>(layout.cardGoldFrame);
            stampTex = Resources.Load<Texture2D>(layout.stamp);
            resonanceTex = Resources.Load<Texture2D>(layout.resonanceBadge);
            iconCellTex = Resources.Load<Texture2D>(layout.iconCell);
            iconRowTex = Resources.Load<Texture2D>(layout.iconRow);
            iconAllTex = Resources.Load<Texture2D>(layout.iconAll);
            for (int i = 0; i < 12; i++) goldTex[i] = Resources.Load<Texture2D>(layout.goldAnimal + layout.animalNames[i]);
            branchLabels = new string[12];
            for (int i = 0; i < 12; i++) branchLabels[i] = string.Format(Texts.BranchLabelFormat, Texts.BranchReadings[i], Texts.AnimalNames[i]);
            openYearText = new string[4]; // 닫힌 기둥에 쓰는 여는 비용
            for (int i = 0; i < 4; i++)
            {
                int k = i - data.startPillars;
                var cs = data.pillarCosts;
                openYearText[i] = cs != null && k >= 0 && k < cs.Length ? string.Format(Texts.OpenCostFormat, cs[k]) : "";
            }
            summonCostText = data.summonCost.ToString();
            SetupPentagon();
            SetupTrine();
            SetupHarmony();
            SetupFx();
            SetupGuardians();
            InitHits();
            SetupLinks();
            SetupCenter();
            Place();
        }

        // 오행 오각형: 바탕(어둡게) → 오행 삼각형 5개(가운데 점 기준으로 크기 변화) → 테두리 순으로 겹친다.
        // 삼각형 e(목·화·토·금수)는 꼭짓점 e와 e+1 사이(위→오른쪽이 목, 오른쪽→오른쪽아래가 화 …, 왼쪽→위가 수).
        void SetupPentagon()
        {
            var tex = Resources.Load<Texture2D>(layout.pentagon);
            var c = new Vector2(layout.pentagonCenter[0], layout.pentagonCenter[1]);
            var inner = new Vector2[5];
            var outer = new Vector2[5];
            for (int i = 0; i < 5; i++)
            {
                inner[i] = new Vector2(layout.pentagonInner[i * 2], layout.pentagonInner[i * 2 + 1]);
                outer[i] = new Vector2(layout.pentagonOuter[i * 2], layout.pentagonOuter[i * 2 + 1]);
            }

            // 오행 칸: 오각형 안을 늘 꽉 채우고, 가운데에서 테두리로 뻗은 나누는 선 5개가 테두리를 따라 움직여
            // 칸 넓이 = 오행 비율이 되게 한다. 칸 5개와 선 5개를 메시 하나로 그리고, 비율이 바뀔 때만 다시 만든다.
            penC = c;
            float total = 0f;
            for (int i = 0; i < 5; i++)
            {
                penIn[i] = inner[i];
                var a = inner[i] - c; var b = inner[(i + 1) % 5] - c;
                penEdgeArea[i] = Mathf.Abs(a.x * b.y - a.y * b.x) * .5f;
                penVertexArea[i] = total;          // 꼭짓점 i까지 쓸고 온 넓이 (꼭짓점 0 = 위에서 시작)
                total += penEdgeArea[i];
            }
            penTotal = total;
            penTexW = tex.width;
            var pc = layout.pentagonColors;
            for (int i = 0; i < 5; i++) penColor[i] = new Color(pc[i * 3], pc[i * 3 + 1], pc[i * 3 + 2]);
            int tri = 0;
            for (int i = 0; i < 5; i++)
                for (int k = 0; k < PenSlots - 2; k++) { penTris[tri++] = i * PenSlots; penTris[tri++] = i * PenSlots + k + 1; penTris[tri++] = i * PenSlots + k + 2; }
            for (int i = 0; i < 5; i++)
            {
                int v0 = 5 * PenSlots + i * 4;
                penTris[tri++] = v0; penTris[tri++] = v0 + 1; penTris[tri++] = v0 + 2;
                penTris[tri++] = v0; penTris[tri++] = v0 + 2; penTris[tri++] = v0 + 3;
            }
            penMesh = new Mesh { name = "PentagonSectors" };
            penMesh.MarkDynamic();
            var go = new GameObject("PentagonSectors");
            go.AddComponent<MeshFilter>().sharedMesh = penMesh;
            var mr = go.AddComponent<MeshRenderer>();
            mr.sharedMaterial = new Material(Shader.Find("Sprites/Default"));
            mr.sortingOrder = 3001;
            penMeshT = go.transform;
            for (int i = 0; i < 5; i++) penShown[i] = run.ElementShare(i);
            BuildPentagon();
            percentText = new string[101];
            for (int i = 0; i <= 100; i++) percentText[i] = i + "%";
            oneLineText = new string[5 * 101];
            for (int e = 0; e < 5; e++) for (int i = 0; i <= 100; i++) oneLineText[e * 101 + i] = Texts.ElementHanja[e] + percentText[i];
            // 테두리: 바깥·안쪽 꼭짓점 사이 사다리꼴 5개
            var frameV = new Vector2[10];
            var frameT = new ushort[30];
            for (int i = 0; i < 5; i++)
            {
                frameV[i] = outer[i];
                frameV[i + 5] = inner[i];
                int j = (i + 1) % 5;
                frameT[i * 6] = (ushort)i; frameT[i * 6 + 1] = (ushort)j; frameT[i * 6 + 2] = (ushort)(j + 5);
                frameT[i * 6 + 3] = (ushort)i; frameT[i * 6 + 4] = (ushort)(j + 5); frameT[i * 6 + 5] = (ushort)(i + 5);
            }
            penFrame = MakePoly("PentagonFrame", tex, c, frameV, frameT, 3002);
        }

        // 그림의 일부(다각형)만 그리는 스프라이트. 좌표는 그림 픽셀(왼쪽 위 0,0), 기준점 = pivotPx, 월드 너비 1.
        // logicalW/H를 주면 좌표를 그 크기 기준으로 보고 tex(작은 단색 그림)에 맞춰 줄인다.
        static SpriteRenderer MakePoly(string name, Texture2D tex, Vector2 pivotPx, Vector2[] px, ushort[] tris, int order, float logicalW = 0f, float logicalH = 0f)
        {
            float w = tex.width, h = tex.height;
            float lw = logicalW > 0f ? logicalW : w, lh = logicalH > 0f ? logicalH : h;
            float kx = w / lw, ky = h / lh;
            var sp = Sprite.Create(tex, new Rect(0, 0, w, h), new Vector2(pivotPx.x / lw, 1f - pivotPx.y / lh), w, 0, SpriteMeshType.FullRect);
            var v = new Vector2[px.Length];
            for (int i = 0; i < px.Length; i++) v[i] = new Vector2(Mathf.Clamp(px[i].x * kx, 0f, w), Mathf.Clamp((lh - px[i].y) * ky, 0f, h));
            sp.OverrideGeometry(v, tris);
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = sp;
            r.sortingOrder = order;
            return r;
        }

        // 테두리 위 점: 꼭짓점 0(위)에서 시계 방향으로 넓이 area만큼 쓸고 간 곳 (0~penTotal을 넘으면 한 바퀴 돌림)
        Vector2 PenPoint(float area)
        {
            area %= penTotal; if (area < 0f) area += penTotal;
            int i = 4;
            for (int k = 1; k < 5; k++) if (area < penVertexArea[k]) { i = k - 1; break; }
            float f = Mathf.Clamp01((area - penVertexArea[i]) / penEdgeArea[i]); // 삼각형 넓이는 변 위 위치에 정비례
            return Vector2.Lerp(penIn[i], penIn[(i + 1) % 5], f);
        }

        // 비율(penShown)로 칸 경계를 정하고 메시를 다시 만든다.
        // 비율이 모두 같으면 경계가 원래 꼭짓점에 오도록, 경계가 꼭짓점에서 벗어난 정도의 평균만큼 전체를 돌린다.
        void BuildPentagon()
        {
            float cum = 0f, shift = 0f;
            for (int e = 0; e < 5; e++) { penBound[e] = cum * penTotal; shift += penVertexArea[e] - penBound[e]; cum += penShown[e]; }
            shift /= 5f;
            for (int e = 0; e < 5; e++) penBound[e] += shift;

            for (int e = 0; e < 5; e++)
            {
                float a0 = penBound[e], a1 = e < 4 ? penBound[e + 1] : penBound[0] + penTotal;
                int n = 0;
                penPts[n++] = PenPoint(a0);
                // a0과 a1 사이에 있는 꼭짓점을 차례로 넣는다
                float baseA = Mathf.Floor(a0 / penTotal) * penTotal;
                for (int k = 0; k < 10 && n < PenSlots - 2; k++)
                {
                    float va = baseA + penVertexArea[k % 5] + (k / 5) * penTotal;
                    if (va > a0 && va < a1) penPts[n++] = penIn[k % 5];
                }
                penPts[n++] = PenPoint(a1);
                int v0 = e * PenSlots;
                penVerts[v0] = PenLocal(penC);
                for (int k = 0; k < PenSlots - 1; k++) penVerts[v0 + 1 + k] = PenLocal(penPts[Mathf.Min(k, n - 1)]);
                for (int k = 0; k < PenSlots; k++) penCols[v0 + k] = penColor[e];

                // 글자 자리: 칸의 테두리 쪽 가운데(넓이 절반 지점) 방향으로 pentagonLabelOut만큼. 좁은 칸끼리 글자가 덜 겹친다.
                penLabel[e] = (PenPoint((a0 + a1) * .5f) - penC) * layout.pentagonLabelOut / penTexW;
            }
            // 나누는 선: 가운데 → 경계 점, 짙은 띠
            float hw = layout.pentagonLineWidth * .5f;
            var lc = new Color(.18f, .12f, .06f);
            for (int e = 0; e < 5; e++)
            {
                var b = PenPoint(penBound[e]);
                var d = (b - penC).normalized; var nrm = new Vector2(-d.y, d.x) * hw;
                int v0 = 5 * PenSlots + e * 4;
                penVerts[v0] = PenLocal(penC + nrm); penVerts[v0 + 1] = PenLocal(b + nrm);
                penVerts[v0 + 2] = PenLocal(b - nrm); penVerts[v0 + 3] = PenLocal(penC - nrm);
                for (int k = 0; k < 4; k++) penCols[v0 + k] = lc;
            }
            penMesh.vertices = penVerts;
            penMesh.colors = penCols;
            penMesh.triangles = penTris;
        }

        // 그림 픽셀(왼쪽 위 0,0) → 메시 좌표(가운데 점 0, 그림 너비 1, 위가 +)
        Vector3 PenLocal(Vector2 px) => new Vector3((px.x - penC.x) / penTexW, (penC.y - px.y) / penTexW, 0f);

        void DrawPentagon(float dt)
        {
            float k = 1f - Mathf.Exp(-layout.pentagonEase * dt), moved = 0f;
            for (int e = 0; e < 5; e++)
            {
                float d = (run.ElementShare(e) - penShown[e]) * k;
                penShown[e] += d; moved += Mathf.Abs(d);
            }
            if (moved > 1e-5f) BuildPentagon();
        }
        void OnDestroy() => Time.timeScale = 1f;

        void SetupCamera()
        {
            cam = Camera.main;
            if (cam == null) cam = new GameObject("Main Camera").AddComponent<Camera>();
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            var b = layout.background;
            cam.backgroundColor = new Color(b[0], b[1], b[2]);
            cam.transform.SetPositionAndRotation(new Vector3(0, 0, -10), Quaternion.identity);
        }

        SpriteRenderer MakeSprite(string name, Texture2D tex, Vector2 pivot, float ppu, int order)
        {
            var r = new GameObject(name).AddComponent<SpriteRenderer>();
            r.sprite = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), pivot, ppu);
            r.sortingOrder = order;
            return r;
        }

        // 흰 원 (월드 크기 1). bead = false: 가장자리가 부드러운 원(흙먼지·구멍 그림자),
        // bead = true: 짙은 테두리와 하이라이트가 있는 구슬(색은 등급에 따라 코드로 입힌다).
        static Sprite MakeDot(int n, bool bead)
        {
            var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[n * n];
            float c = (n - 1) / 2f;
            for (int y = 0; y < n; y++)
                for (int x = 0; x < n; x++)
                {
                    float d = Mathf.Sqrt((x - c) * (x - c) + (y - c) * (y - c)) / c;
                    if (!bead)
                    {
                        float a = Mathf.Clamp01(1f - d);
                        px[y * n + x] = new Color32(255, 255, 255, (byte)(a * a * (3f - 2f * a) * 255f));
                        continue;
                    }
                    float edge = Mathf.Clamp01((1f - d) * c);           // 바깥 경계 부드럽게
                    float hx = (x - c * .65f) / c, hy = (y - c * 1.35f) / c;
                    float hi = Mathf.Clamp01(1f - Mathf.Sqrt(hx * hx + hy * hy) / .35f);
                    float v = d > .72f ? .25f : Mathf.Lerp(.85f, 1f, hi); // 테두리는 짙게
                    byte g = (byte)(v * 255f);
                    px[y * n + x] = new Color32(g, g, g, (byte)(edge * 255f));
                }
            t.SetPixels32(px);
            t.Apply();
            return Sprite.Create(t, new Rect(0, 0, n, n), new Vector2(.5f, .5f), n);
        }

        // 세로 한 줄 배치: 전장 그림이 화면 위부터 아래까지 깔리고, 그 위에 정보줄(위)·배속 버튼·명식판(아래)을 얹는다.
        // 화면이 가로로 넓으면 줄을 가운데 두고 양옆을 비워, 어떤 비율에서도 잘리지 않게 한다.
        void Place()
        {
            lastW = Screen.width; lastH = Screen.height; lastSafe = Screen.safeArea;
            var safe = Screen.safeArea;
            float safeTop = Screen.height - safe.yMax;   // 위에서부터 픽셀
            float safeBottom = Screen.height - safe.yMin;
            var fieldTex = fieldR.sprite.texture;

            // 아래는 모두 줄 너비 비율. 카드 크기도 줄 너비에 비례하므로 필요한 세로 길이를 비율로 먼저 낸다.
            float arena = layout.arenaBottom / fieldTex.width;
            float cardWr = (1f - 2f * layout.boardPad - layout.boardRightW - 3f * layout.cardGap) / 4f;
            float boardHr = 2f * layout.boardPad + layout.boardNameH + layout.boardBadgeH
                          + 2f * cardWr * layout.cardAspect + layout.cardRowGap + layout.boardRerollH;
            float need = arena + layout.gap + boardHr + layout.gap + layout.summonH + layout.bottomMargin;
            colW = Mathf.Min(safe.width, safeBottom / need);
            colX = safe.x + (safe.width - colW) / 2f;

            hudRect = new Rect(colX, safeTop, colW, layout.hudHeight * colW);
            cardW = cardWr * colW; cardH = cardW * layout.cardAspect;
            // 소환 버튼은 맨 아래 가운데(엄지 자리), 명식판은 그 바로 위
            float sh = layout.summonH * colW, sw = sh * summonTex.width / summonTex.height;
            summonRect = new Rect(colX + (colW - sw) / 2f, safeBottom - layout.bottomMargin * colW - sh, sw, sh);
            float boardH = boardHr * colW;
            boardRect = new Rect(colX, summonRect.y - layout.gap * colW - boardH, colW, boardH);
            var sr = layout.speedRect;
            speedRect = new Rect(colX + sr[0] * colW, sr[1] * colW, sr[2] * colW, sr[3] * colW);
            var pr = layout.pauseRect;
            pauseRect = new Rect(colX + pr[0] * colW, pr[1] * colW, pr[2] * colW, pr[3] * colW);

            float ppw = colW / FieldWidth; // 월드 1당 화면 픽셀
            float worldH = Screen.height / ppw;
            cam.orthographicSize = worldH / 2f;
            float left = (colX - Screen.width / 2f) / ppw;
            fieldTopLeft = new Vector2(left, worldH / 2f);
            fieldR.transform.position = new Vector2(left + FieldWidth / 2f, worldH / 2f);
            fieldR.size = new Vector2(FieldWidth, worldH);
            PlaceArena();

            // 오행 오각형: 정보줄 바로 아래 오른쪽. 화면 픽셀(위에서 아래) → 월드
            var pb = layout.pentagonBox;
            var tex = penFrame.sprite.texture;
            float boxW = pb[2] * colW;
            float sx = colX + pb[0] * colW + layout.pentagonCenter[0] / tex.width * boxW;
            float sy = hudRect.yMax + pb[1] * colW + layout.pentagonCenter[1] / tex.height * boxW;
            var at = new Vector2((sx - Screen.width / 2f) / ppw, (Screen.height / 2f - sy) / ppw);
            penWorldW = boxW / ppw;
            penScreenC = new Vector2(sx, sy); penScreenW = boxW;
            penFrame.transform.position = penMeshT.position = at;
            penFrame.transform.localScale = penMeshT.localScale = Vector3.one * penWorldW;
        }

        // 전장 그림 픽셀 좌표(왼쪽 위 0,0)를 월드 좌표로. 원형 전장은 늘어나지 않는 위쪽에 있어 그대로 맞는다.
        Vector2 FieldToWorld(float px, float py) => fieldTopLeft + new Vector2(px * pxToWorld, -py * pxToWorld);

        // 길 위 점: lap 0 = 맨 위(子 앞), 시계 방향
        Vector2 PathPoint(float lap)
        {
            float a = lap * Mathf.PI * 2f;
            return FieldToWorld(layout.pathCx + layout.pathRx * Mathf.Sin(a), layout.pathCy - layout.pathRy * Mathf.Cos(a));
        }

        void Update()
        {
            if (Screen.width != lastW || Screen.height != lastH || Screen.safeArea != lastSafe) Place();
#if UNITY_EDITOR
            SyncArena(); // Scene 창에서 손으로 옮긴 전장 조각 반영
            LayoutHotReload(Time.unscaledDeltaTime); // Play 중 Layout.json 저장 → 연출 숫자 바로 반영
#endif

            // 배속은 Time.timeScale로: 틱·연출이 함께 빨라진다.
            Time.timeScale = paused ? 0f : speed;
            acc += Time.deltaTime;
            int guard = 0;
            while (acc >= data.tick && guard++ < 20)
            {
                acc -= data.tick;
                run.Tick(rng.Next);
                QueueShots();
                QueueTrine();
                QueueCenter();
                QueueHits();
                QueueGuardians();
                QueueSacred();
                if (run.spawnedThisTick > 0) pulse = layout.pulseSeconds;
            }
            if (guard >= 20) acc = 0f;
            QueueSummonFx(); // 소환 버튼은 OnGUI에서 눌리므로 틱과 따로 본다

            UpdateGate(Time.deltaTime);
            DrawGate();
            DrawDust(Time.deltaTime);
            DrawAnimals(Time.deltaTime);
            DrawShots(Time.deltaTime);
            DrawTrine(Time.deltaTime);
            DrawHarmony(Time.deltaTime);
            DrawGuardians(Time.deltaTime);
            UpdateOrbs(Time.deltaTime);
            DrawEvolve(Time.deltaTime);
            UpdateLinks(Time.deltaTime);
            DrawCenter(Time.deltaTime);
            UpdateHits(Time.deltaTime);
            DrawBeads();
            DrawMonsters();
            DrawPentagon(Time.deltaTime);
            UpdateFlash(Time.unscaledDeltaTime);
        }

        // 소환문: 해가 시작되면 그해 자리에서 올라오고, 그해 몬스터가 다 나오면 땅 밑으로 가라앉는다.
        void UpdateGate(float dt)
        {
            switch (gate)
            {
                case Gate.Hidden:
                    if (run.GateOpen) { gate = Gate.Rising; gateT = 0f; gateYear = run.year; gateLap = RokRun.GateLap(run.year); SetGateVisible(true); }
                    break;
                case Gate.Rising:
                    gateT += dt;
                    if (!run.GateOpen || gateYear != run.year) StartSink();
                    else if (gateT >= layout.gateRiseSeconds) gate = Gate.Open;
                    break;
                case Gate.Open:
                    if (!run.GateOpen || gateYear != run.year) StartSink();
                    break;
                case Gate.Sinking:
                    gateT += dt;
                    if (gateT >= layout.gateShakeSeconds && dustT < 0f) StartDust();
                    if (gateT >= layout.gateShakeSeconds + layout.gateSinkSeconds) { gate = Gate.Hidden; SetGateVisible(false); }
                    break;
            }
        }

        void StartSink() { gate = Gate.Sinking; gateT = 0f; pulse = 0f; }

        void SetGateVisible(bool on) { circleR.enabled = on; holeR.enabled = on; }

        void DrawGate()
        {
            if (gate == Gate.Hidden) return;
            Vector2 at = PathPoint(gateLap);
            float sx = 1f, sy = 1f, down = 0f, alpha = 1f, hole = 0f, shake = 0f;
            Color tint = Color.white;

            if (gate == Gate.Rising)
            {
                float p = Mathf.Clamp01(gateT / layout.gateRiseSeconds);
                float e = 1f - (1f - p) * (1f - p);
                sx = Mathf.Lerp(.5f, 1f, e); sy = e;
                down = (1f - e) * layout.gateSinkDepth * gateH;
                alpha = e; hole = (1f - p) * .6f;
            }
            else if (gate == Gate.Open)
            {
                if (pulse > 0f) pulse -= Time.deltaTime;
                float k = pulse > 0f ? Mathf.Sin(pulse / layout.pulseSeconds * Mathf.PI) : 0f;
                sx = sy = 1f + layout.pulseScale * k;
                tint = Color.Lerp(Color.white, new Color(1f, .85f, 1f), k);
            }
            else // 가라앉기: 잠깐 떨다가 납작해지며 땅 밑으로 내려가고 어두워진다.
            {
                if (gateT < layout.gateShakeSeconds)
                {
                    shake = Mathf.Sin(gateT * 90f) * .04f * gateH;
                    tint = new Color(1f, .9f, .9f);
                }
                else
                {
                    float q = Mathf.Clamp01((gateT - layout.gateShakeSeconds) / layout.gateSinkSeconds);
                    float e = q * q;
                    sx = 1f - .45f * e; sy = 1f - e;
                    down = e * layout.gateSinkDepth * gateH;
                    tint = Color.Lerp(Color.white, new Color(.35f, .2f, .45f), q);
                    alpha = 1f - e;
                    hole = Mathf.Sin(q * Mathf.PI) * .65f;
                }
            }

            circleT.position = at + new Vector2(shake, -down);
            circleT.localScale = new Vector3(sx, sy, 1f);
            tint.a = alpha;
            circleR.color = tint;

            // 땅에 난 구멍 그림자
            holeT.position = at;
            holeT.localScale = new Vector3(gateW * 1.15f, gateH * 1.15f, 1f);
            holeR.color = new Color(.12f, .06f, .05f, hole);
        }

        void StartDust()
        {
            dustT = 0f;
            Vector2 at = PathPoint(gateLap);
            for (int i = 0; i < dust.Length; i++)
            {
                float a = (i + (float)rng.NextDouble() * .6f) / dust.Length * Mathf.PI * 2f;
                var dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a) * gateH / gateW);
                dust[i].transform.position = at + dir * gateW * .45f;
                dustVel[i] = dir * gateW * (.6f + (float)rng.NextDouble() * .5f) + new Vector2(0f, gateH * .9f);
                dust[i].enabled = true;
            }
        }

        void DrawDust(float dt)
        {
            if (dustT < 0f) return;
            dustT += dt;
            float p = dustT / layout.dustSeconds;
            if (p >= 1f)
            {
                for (int i = 0; i < dust.Length; i++) dust[i].enabled = false;
                dustT = -1f;
                return;
            }
            float size = gateW * Mathf.Lerp(.22f, .4f, p);
            var c = new Color(.78f, .62f, .45f, (1f - p) * .85f);
            for (int i = 0; i < dust.Length; i++)
            {
                var t = dust[i].transform;
                dustVel[i] *= 1f - 3f * dt;              // 공기 저항
                dustVel[i].y -= gateH * 2.5f * dt;       // 떨어짐
                t.position = (Vector2)t.position + dustVel[i] * dt;
                t.localScale = new Vector3(size, size * .8f, 1f);
                dust[i].color = c;
            }
        }

        // 동물: 그 자리에 소환된 수가 1 이상이면 받침대 위에 선다. 새로 소환되면 통통 튄다.
        void DrawAnimals(float dt)
        {
            for (int s = 0; s < 12; s++)
            {
                var r = animals[s];
                int n = run.seats[s];
                int st = run.Stage(s);
                // 경험치 구슬이 닿을 때까지 지난 모습 그대로
                if (seatHold[s] > 0f) { seatHold[s] -= dt; n = shownSeats[s]; st = shownStage[s]; }
                if (n > shownSeats[s] || st != shownStage[s]) popT[s] = layout.animalPop;
                if (st > shownStage[s] && shownStage[s] >= 0) StartEvolve(s);
                shownSeats[s] = n;
                if (st != shownStage[s]) { shownStage[s] = st; if (st >= 0) r.sprite = animalSprites[s, Mathf.Min(st, 3)]; }
                if (n <= 0 || st < 0) { if (r.enabled) r.enabled = false; continue; }
                r.enabled = true;
                r.color = run.CurseCount(s) > 0 ? CurseTint : Color.white; // 저주: 어둡게 (진화 연출이 있으면 그쪽이 덮는다)
                float k = 0f;
                if (popT[s] > 0f) { popT[s] -= dt; k = Mathf.Sin(Mathf.Clamp01(popT[s] / layout.animalPop) * Mathf.PI); }
                Vector2 foot = FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1] + layout.animalFoot);
                r.transform.position = foot;
                float size = AnimalScale(s, st);
                r.transform.localScale = new Vector3(size * (1f - .15f * k), size * (1f + .3f * k), 1f); // 위로 늘었다 돌아옴
                r.sortingOrder = -(int)(foot.y * 100f);
            }
        }

        // 동물 그림 배율(전장 px ÷ 그림 px) = 전체 × 단계 × 동물별 보정. Play 중 Layout.json을 고치면 바로 바뀐다.
        float AnimalScale(int s, int st)
        {
            float k = layout.animalArtScale > 0f ? layout.animalArtScale : 1f;
            var ss = layout.animalStageScale; var fx = layout.animalSizeFix;
            if (ss != null && st >= 0 && st < ss.Length) k *= ss[st];
            if (fx != null && s < fx.Length && fx[s] > 0f) k *= fx[s];
            return k;
        }

        // 동물 몸 가운데(공격이 나가는 곳)
        Vector2 AnimalCenter(int s)
        {
            int st = Mathf.Max(0, run.Stage(s));
            return FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1] + layout.animalFoot - layout.animalHeights[st] * .5f);
        }

        // 몬스터 몸 가운데
        Vector2 MonsterCenter(float lap) =>
            PathPoint(lap) + new Vector2(0f, (.5f - layout.monsterFoot) * layout.monsterHeight * pxToWorld);

        // 이번 틱 공격 기록을 연출 구슬로 바꾼다
        void QueueShots()
        {
            var shots = run.shots;
            for (int i = 0; i < shots.Count; i++)
            {
                var sh = shots[i];
                int k = shotNext; shotNext = (shotNext + 1) % ShotPool;
                shotFrom[k] = AnimalCenter(sh.seat);
                shotTo[k] = sh.boss ? BossCenter() : MonsterCenter(sh.lap);
                shotT[k] = 0f;
                shotKill[k] = sh.kill;
                shotR[k].color = elementColor[RokRun.BranchElement(sh.seat)];
                shotR[k].enabled = true;
            }
        }

        // 공격 구슬이 날아가고, 처치했으면 그 자리에서 고리가 퍼진다
        void DrawShots(float dt)
        {
            float fly = layout.shotSeconds, ring = .3f;
            float size = layout.shotSize * pxToWorld;
            for (int k = 0; k < ShotPool; k++)
            {
                var r = shotR[k];
                if (!r.enabled) continue;
                shotT[k] += dt;
                float t = shotT[k];
                if (t < fly)
                {
                    float p = t / fly;
                    Vector2 pos = Vector2.Lerp(shotFrom[k], shotTo[k], p) + new Vector2(0f, Mathf.Sin(p * Mathf.PI) * size * 1.5f);
                    r.transform.position = pos;
                    r.transform.localScale = Vector3.one * size;
                    continue;
                }
                if (!shotKill[k] || t >= fly + ring) { r.enabled = false; continue; }
                float q = (t - fly) / ring;
                r.transform.position = shotTo[k];
                r.transform.localScale = new Vector3(size * (1f + 3f * q), size * (1f + 3f * q) * .7f, 1f);
                var c = r.color; c.a = 1f - q; r.color = c;
            }
        }

        // 구슬 염주: 자리마다 소환된 수만큼 흰 구슬(1성)이 받침대 둘레를 천천히 돈다.
        void DrawBeads()
        {
            int max = layout.beadMax;
            float spin = Time.time * layout.beadSpin * Mathf.PI * 2f;
            for (int s = 0; s < 12; s++)
            {
                int n = Mathf.Min(shownSeats[s], max); // 경험치 구슬이 닿은 뒤 늘어난다
                Vector2 c = FieldToWorld(layout.seats[s * 2], layout.seats[s * 2 + 1]);
                for (int k = 0; k < max; k++)
                {
                    var b = beads[s * max + k];
                    if (k >= n) { if (b.enabled) b.enabled = false; continue; }
                    b.enabled = true;
                    float a = spin + k * Mathf.PI * 2f / n;
                    Vector2 p = c + new Vector2(Mathf.Cos(a) * layout.beadRx, -Mathf.Sin(a) * layout.beadRy) * pxToWorld;
                    b.transform.position = p;
                    b.sortingOrder = -(int)(p.y * 100f);
                }
            }
        }

        void DrawMonsters()
        {
            var list = run.monsters;
            while (pool.Count < list.Count)
            {
                var r = new GameObject("Monster").AddComponent<SpriteRenderer>();
                pool.Add(r);
                // 머리 위 체력 막대 (2026-12-09 사용자 요청): 어두운 바탕 + 붉은 채움, 왼쪽 기준
                if (hpBarSprite == null) hpBarSprite = Sprite.Create(Texture2D.whiteTexture, new Rect(0, 0, 4, 4), new Vector2(0f, .5f), 4f);
                var bg = new GameObject("MonsterHpBg").AddComponent<SpriteRenderer>();
                bg.sprite = hpBarSprite; bg.color = new Color(.12f, .06f, .04f, .85f); bg.sortingOrder = 2940;
                var fill = new GameObject("MonsterHp").AddComponent<SpriteRenderer>();
                fill.sprite = hpBarSprite; fill.sortingOrder = 2941;
                hpBg.Add(bg); hpFill.Add(fill);
            }
            // 틱 사이를 이어 그려 부드럽게 움직인다.
            float ahead = (run.lost || run.cleared) ? 0f : acc / run.data.lapSeconds;
            float foot = layout.monsterFoot * layout.monsterHeight * pxToWorld;
            for (int i = 0; i < pool.Count; i++)
            {
                var r = pool[i];
                if (i >= list.Count) { if (r.enabled) r.enabled = hpBg[i].enabled = hpFill[i].enabled = false; continue; }
                var m = list[i];
                r.enabled = true;
                r.sprite = enemySprites[m.kind % enemySprites.Length];
                float lap = m.lap + ahead;
                Vector2 p = PathPoint(lap) - new Vector2(0f, foot);
                r.transform.position = p;
                bool movingRight = Mathf.Cos(lap * Mathf.PI * 2f) > 0f;
                r.flipX = layout.enemiesFaceLeft ? movingRight : !movingRight;
                r.color = run.tickCount - m.lastHit < 2 ? new Color(1f, .45f, .45f) : Color.white; // 맞으면 붉게
                r.sortingOrder = -(int)(p.y * 100f); // 아래쪽이 앞에
                // 체력 막대: 머리 위 가운데. 테두리 겸 바탕을 조금 크게
                float mh = layout.monsterHeight * pxToWorld;
                float bw = mh * layout.monsterHpWidth, bh = mh * layout.monsterHpHeight, edge = bh * .25f;
                Vector2 bp = PathPoint(lap) + new Vector2(-bw * .5f, (1f - layout.monsterFoot) * mh + mh * layout.monsterHpGap);
                float f = Mathf.Clamp01(m.hp / Mathf.Max(.01f, m.maxHp));
                var bg = hpBg[i]; var fill = hpFill[i];
                bg.enabled = fill.enabled = true;
                bg.transform.position = bp - new Vector2(edge, 0f);
                bg.transform.localScale = new Vector3(bw + edge * 2f, bh + edge * 2f, 1f);
                fill.transform.position = bp;
                fill.transform.localScale = new Vector3(bw * f, bh, 1f);
                fill.color = Color.Lerp(new Color(1f, .2f, .15f), new Color(.45f, .95f, .3f), f); // 많으면 초록, 적으면 빨강
            }
        }

        readonly List<SpriteRenderer> hpBg = new List<SpriteRenderer>(), hpFill = new List<SpriteRenderer>();
        Sprite hpBarSprite;

        void OnGUI()
        {
            float s = colW / RefW;
            if (hudStyle == null) MakeStyles();
            hudStyle.fontSize = Mathf.RoundToInt(42 * s);
            bigStyle.fontSize = Mathf.RoundToInt(110 * s);
            buttonStyle.fontSize = Mathf.RoundToInt(48 * s);
            if (!paused)
            {
                HandleSacredTap(); // 신수·결계 칸 누르기
                HandleDrag(); // 동물끼리 끌어 잇기 (버튼보다 먼저 손가락을 받는다)
            }
            GUI.enabled = !paused; // 일시정지 중에는 아래 버튼을 막고 일시정지 창만 받는다

            int left = Mathf.CeilToInt(run.YearLeft);
            if (shownYear != run.year || shownLeft != left)
            {
                shownYear = run.year; shownLeft = left;
                yearText = string.Format(Texts.YearFormat, RokRun.YearName(run.year), run.year, data.years, left);
            }
            if (shownCount != run.monsters.Count || shownLife != run.life)
            {
                shownCount = run.monsters.Count; shownLife = run.life;
                countText = string.Format(Texts.MonsterFormat, shownCount, data.lossCount, run.life);
            }
            if (shownCoins != run.coins) { shownCoins = run.coins; coinText = string.Format(Texts.CoinFormat, run.coins); }
            if (shownRerollCost != run.RerollCost) { shownRerollCost = run.RerollCost; rerollCostText = shownRerollCost == 0 ? Texts.Free : shownRerollCost.ToString(); }
            if (shownSpeed != speed) { shownSpeed = speed; speedText = string.Format(Texts.SpeedFormat, speed); }

            // 정보줄: 풀밭 위에서도 읽히게 뒤에 어두운 띠
            var hs = layout.hudShade;
            GUI.color = new Color(hs[0], hs[1], hs[2], hs[3]);
            GUI.DrawTexture(new Rect(colX, 0, colW, hudRect.yMax), Texture2D.whiteTexture);
            GUI.color = Color.white;
            float pad = 24 * s;
            var bar = new Rect(hudRect.x + pad, hudRect.y, hudRect.width - pad * 2, hudRect.height);
            hudStyle.alignment = TextAnchor.MiddleLeft; GUI.Label(bar, yearText, hudStyle);
            bool danger = run.monsters.Count > data.lossCount * 3 / 4 || run.life <= 5;
            var old = hudStyle.normal.textColor;
            if (danger) hudStyle.normal.textColor = new Color(1f, .45f, .4f);
            hudStyle.alignment = TextAnchor.MiddleCenter; GUI.Label(new Rect(bar.x + bar.width * .2f, bar.y, bar.width * .6f, bar.height), countText, hudStyle);
            hudStyle.normal.textColor = new Color(1f, .86f, .35f);
            hudStyle.alignment = TextAnchor.MiddleRight; GUI.Label(bar, coinText, hudStyle);
            hudStyle.normal.textColor = old;

            DrawLevels(s);
            DrawCenterBars(s);
            DrawSacred(s);
            DrawHits(s);
            DrawCountdown(s);
            DrawPentagonLabels();
            DrawPopup(s);
            DrawBoard(s);
            DrawLinkButtons(s);
            DrawBountyButton(s);
            DrawOrbs(s);
            DrawDragGuide(s);
            DrawInfo(s); // 동물 정보창 (누른 동물)

            // 배속 (누를 때마다 1→2→…→최대→1)
            if (GUI.Button(speedRect, speedText, buttonStyle)) speed = speed % Mathf.Max(1, layout.maxSpeed) + 1;
            if (GUI.Button(pauseRect, Texts.PauseButton, buttonStyle)) paused = true;
            GUI.enabled = true;

            if (paused) { DrawPauseMenu(s); return; }

            if (run.lost || run.cleared)
            {
                var mid = new Rect(colX, colW * .45f, colW, 160 * s);
                GUI.Label(mid, run.lost ? Texts.Lost : Texts.Cleared, bigStyle);
                var btn = new Rect(colX + (colW - 360 * s) / 2, mid.yMax + 30 * s, 360 * s, 130 * s);
                if (GUI.Button(btn, Texts.Retry, buttonStyle)) Restart();
            }
        }

        // 일시정지 창: 화면을 어둡게 덮고 계속(위)·포기(아래) 버튼. 포기는 전투를 지우고 홈으로.
        void DrawPauseMenu(float s)
        {
            GUI.color = new Color(0f, 0f, 0f, .6f);
            GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), Texture2D.whiteTexture);
            GUI.color = Color.white;
            var pm = layout.pauseMenu;
            float bw = pm[0] * colW, bh = pm[1] * colW, gap = pm[2] * colW;
            float top = Screen.height * .5f - bh - gap * .5f;
            GUI.Label(new Rect(colX, top - 200 * s, colW, 160 * s), Texts.Paused, bigStyle);
            var bx = colX + (colW - bw) / 2f;
            if (GUI.Button(new Rect(bx, top, bw, bh), Texts.Resume, buttonStyle)) paused = false;
            if (GUI.Button(new Rect(bx, top + bh + gap, bw, bh), Texts.GiveUp, buttonStyle)) RokPages.BackToHome();
        }

        // 앱이 뒤로 가면(전화·홈 버튼) 저절로 일시정지
        void OnApplicationPause(bool pause) { if (pause && !run.lost && !run.cleared) paused = true; }

        // 그림 영역 r보다 누르는 영역을 위아래로 넓혀 손가락 크기를 지킨다.
        Rect Touch(Rect r)
        {
            float min = layout.minTouch * colW;
            if (r.height >= min) return r;
            float d = (min - r.height) / 2f;
            return new Rect(r.x, r.y - d, r.width, min);
        }

        static readonly Color Dim = new Color(.55f, .55f, .55f, .6f);
        static readonly Color Gold = new Color(1f, .82f, .35f);
        static readonly Color CardDark = new Color(.09f, .1f, .14f);

        // 바뀐 칸(리롤·음양·소환·기둥 열림)을 찾아 금테를 잠깐 켠다. 규칙 쪽 호출마다 표시할 필요가 없다.
        void UpdateFlash(float dt)
        {
            for (int i = 0; i < 8; i++) if (flashT[i] > 0f) flashT[i] -= dt;
            for (int c = 0; c < 4; c++)
            {
                int v = run.pillars[c], old = shownPillars[c];
                if (v == old) continue;
                shownPillars[c] = v;
                if (v < 0) continue;
                if (old < 0 || old % 10 != v % 10) flashT[c * 2] = layout.flashSeconds;
                if (old < 0 || old % 12 != v % 12) flashT[c * 2 + 1] = layout.flashSeconds;
            }
        }

        // 테두리 있는 사각형 (임시 카드·배지. 출시 그림이 오면 9-slice 틀로 바꾼다)
        static void Box(Rect r, Color fill, Color border, float t)
        {
            GUI.color = border; GUI.DrawTexture(r, Texture2D.whiteTexture);
            GUI.color = fill; GUI.DrawTexture(new Rect(r.x + t, r.y + t, r.width - 2f * t, r.height - 2f * t), Texture2D.whiteTexture);
            GUI.color = Color.white;
        }

        // 9-slice: 테두리(px: 왼·오른·위·아래)는 카드 높이 비율로 줄여 그대로 두고, 가운데만 늘린다.
        static readonly float[] xs = new float[4], ys = new float[4], sx = new float[4], sy = new float[4]; // 매 프레임 new 금지
        static void Slice9(Rect r, Texture2D tex, float[] b, Color tint)
        {
            if (tex == null) return;
            float tw = tex.width, th = tex.height, k = r.height / th;
            xs[0] = 0f; xs[1] = b[0]; xs[2] = tw - b[1]; xs[3] = tw;          // 그림 px (위에서 아래)
            ys[0] = 0f; ys[1] = b[2]; ys[2] = th - b[3]; ys[3] = th;
            sx[0] = r.x; sx[1] = r.x + b[0] * k; sx[2] = r.xMax - b[1] * k; sx[3] = r.xMax;
            sy[0] = r.y; sy[1] = r.y + b[2] * k; sy[2] = r.yMax - b[3] * k; sy[3] = r.yMax;
            GUI.color = tint;
            for (int j = 0; j < 3; j++)
                for (int i = 0; i < 3; i++)
                {
                    var uv = new Rect(xs[i] / tw, 1f - ys[j + 1] / th, (xs[i + 1] - xs[i]) / tw, (ys[j + 1] - ys[j]) / th);
                    GUI.DrawTextureWithTexCoords(new Rect(sx[i], sy[j], sx[i + 1] - sx[i], sy[j + 1] - sy[j]), tex, uv);
                }
            GUI.color = Color.white;
        }

        // 그림자 있는 글자
        static void Shadowed(Rect r, string text, GUIStyle st, Color c, float off)
        {
            st.normal.textColor = new Color(0f, 0f, 0f, .7f * c.a);
            GUI.Label(new Rect(r.x + off, r.y + off, r.width, r.height), text, st);
            st.normal.textColor = c;
            GUI.Label(r, text, st);
        }

        // 카드형 명식판: 기둥 4개(연주·월주·일주·시주, 왼쪽부터 열림).
        // 기둥마다 이름 / 음양 배지(누르면 음양 바꾸기, 무료) / 천간 카드 / 지지 카드(동물) / 기둥 리롤 ↕.
        // 카드를 누르면 그 칸 리롤. 오른쪽 줄: 전체 리롤 ↻, 천간 줄·지지 줄 리롤 ⇄. 공명 기둥은 두 카드 사이에 배지.
        void DrawBoard(float s)
        {
            float u = colW, pad = layout.boardPad * u, gap = layout.cardGap * u;
            var bb = layout.boardBack;
            GUI.color = new Color(bb[0], bb[1], bb[2], bb[3]);
            GUI.DrawTexture(boardRect, Texture2D.whiteTexture);
            GUI.color = Color.white;

            float top = boardRect.y + pad;
            float nameY = top, badgeY = nameY + layout.boardNameH * u;
            float stemY = badgeY + layout.boardBadgeH * u;
            float branchY = stemY + cardH + layout.cardRowGap * u;
            float rerollY = branchY + cardH;
            float rerollH = layout.boardRerollH * u, badgeH = layout.boardBadgeH * u;
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            smallStyle.alignment = TextAnchor.MiddleCenter;

            for (int c = 0; c < 4; c++)
            {
                int v = run.pillars[c];
                bool open = v >= 0;
                float x = boardRect.x + pad + c * (cardW + gap);

                Shadowed(new Rect(x, nameY, cardW, layout.boardNameH * u), Texts.PillarNames[c], smallStyle, open ? Color.white : Dim, 2f * s);

                if (open)
                {
                    // 음양 배지: 양은 태극이 오른쪽이라 글자 왼쪽, 음은 태극이 왼쪽이라 글자 오른쪽
                    float bh = badgeH * .8f, bw = bh * yangTex.width / yangTex.height;
                    var br = new Rect(x + (cardW - bw) / 2f, badgeY + (badgeH - bh) / 2f, bw, bh);
                    bool yang = RokRun.IsYang(v);
                    GUI.DrawTexture(br, yang ? yangTex : yinTex, ScaleMode.StretchToFill);
                    var tr = new Rect(br.x + bw * (yang ? .06f : .38f), br.y, bw * .56f, bh);
                    Shadowed(tr, yang ? Texts.Yang : Texts.Yin, smallStyle, Color.white, 2f * s);
                    if (GUI.Button(Touch(br), GUIContent.none, GUIStyle.none)) run.FlipYinYang(c);
                }

                DrawCard(new Rect(x, stemY, cardW, cardH), c, 0, s);
                branchCardRect[c] = new Rect(x, branchY, cardW, cardH);
                DrawCard(branchCardRect[c], c, 1, s);

                if (!open) continue;

                // 공명 배지: 천간·지지 카드 사이에 걸친다
                if (RokRun.IsResonant(v))
                {
                    float rh = layout.cardRowGap * u * 1.5f, rw = Mathf.Min(cardW * .8f, rh * resonanceTex.width / resonanceTex.height);
                    var rr = new Rect(x + (cardW - rw) / 2f, stemY + cardH + (layout.cardRowGap * u - rh) / 2f, rw, rh);
                    GUI.DrawTexture(rr, resonanceTex, ScaleMode.StretchToFill);
                    smallStyle.fontSize = Mathf.RoundToInt(rh * .6f);
                    // 그림 왼쪽의 별 장식 오른쪽에 글자
                    Shadowed(new Rect(rr.x + rw * .18f, rr.y, rw * .74f, rh), Texts.Resonance, smallStyle, Gold, 1.5f * s);
                    smallStyle.fontSize = Mathf.RoundToInt(34 * s);
                }

                // 기둥 리롤 ↕
                float ph = rerollH * .8f, pw = ph * rerollTex.width / rerollTex.height;
                var pr = new Rect(x + (cardW - pw) / 2f, rerollY + (rerollH - ph) / 2f, pw, ph);
                if (RerollButton(pr, run.CanReroll(c), rerollCostText, s, null)) run.Reroll(c, rng.Next);
            }

            // 오른쪽 줄
            float rx = boardRect.xMax - pad - layout.boardRightW * u, rw2 = layout.boardRightW * u;
            Shadowed(new Rect(rx, nameY, rw2, layout.boardNameH * u), Texts.Board, smallStyle, Gold, 2f * s);
            float ib = Mathf.Min(rw2 * .8f, badgeH * 1.1f);
            if (RerollButton(new Rect(rx + (rw2 - ib) / 2f, badgeY + (badgeH - ib) / 2f, ib, ib), run.CanRerollAll, rerollCostText, s, iconAllTex)) run.RerollAll(rng.Next);
            float ir = Mathf.Min(rw2 * .8f, cardH * .6f);
            if (RerollButton(new Rect(rx + (rw2 - ir) / 2f, stemY + (cardH - ir) / 2f, ir, ir), run.CanRerollRow, rerollCostText, s, iconRowTex)) run.RerollRow(0, rng.Next);
            if (RerollButton(new Rect(rx + (rw2 - ir) / 2f, branchY + (cardH - ir) / 2f, ir, ir), run.CanRerollRow, rerollCostText, s, iconRowTex)) run.RerollRow(1, rng.Next);

            // 소환 버튼: 엽전이 모자라면 흐리게. 오른쪽 아래에 비용. 누르면 소환 뒤 명식이 자동으로 새로 뽑힌다.
            bool can = run.CanSummon;
            if (!can) GUI.color = Dim;
            GUI.DrawTexture(summonRect, summonTex, ScaleMode.ScaleToFit);
            GUI.color = Color.white;
            smallStyle.fontSize = Mathf.RoundToInt(40 * s);
            smallStyle.alignment = TextAnchor.MiddleCenter;
            float sc = 48 * s;
            Shadowed(new Rect(summonRect.xMax - sc * .9f, summonRect.yMax - sc * .9f, sc, sc), summonCostText, smallStyle, can ? Gold : Dim, 2f * s);
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            if (GUI.Button(summonRect, GUIContent.none, GUIStyle.none) && can) run.Summon(rng.Next);
        }

        // 리롤 버튼(눌렀고 엽전이 있으면 true): icon == null이면 ↕ 알약 그림, 아니면 아이콘 그림. 오른쪽 아래에 엽전 비용. 엽전이 모자라면 흐리게.
        bool RerollButton(Rect r, bool can, string cost, float s, Texture2D icon)
        {
            if (!can) GUI.color = Dim;
            GUI.DrawTexture(r, icon == null ? rerollTex : icon, icon == null ? ScaleMode.StretchToFill : ScaleMode.ScaleToFit);
            GUI.color = Color.white;
            smallStyle.fontSize = Mathf.RoundToInt(28 * s);
            smallStyle.alignment = TextAnchor.MiddleCenter;
            float cs = 34 * s;
            var cr = new Rect(r.xMax - cs * .6f, r.yMax - cs * .7f, cs, cs);
            Shadowed(cr, cost, smallStyle, can ? Gold : Dim, 2f * s);
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);
            return GUI.Button(Touch(r), GUIContent.none, GUIStyle.none) && can;
        }

        // 카드 한 장: 오행 색 바탕 + 큰 한자 + 한글 읽기 + 오행 도장 + (지지면 동물) + 작은 리롤 표시. 누르면 그 칸 리롤.
        void DrawCard(Rect r, int c, int row, float s)
        {
            int v = run.pillars[c];
            float t = 3f * s;
            if (v < 0)
            {
                Box(r, new Color(.12f, .12f, .15f, .9f), new Color(.12f, .12f, .15f, .9f), t);
                Slice9(r, cardTex, layout.cardSlice, new Color(.5f, .5f, .55f, layout.cardFrameAlpha));
                // 닫힌 기둥: 가장 왼쪽 기둥만 엽전으로 연다 (천간 칸에 비용, 두 칸 어디를 눌러도 열기)
                bool next = c == run.NextPillar, canOpen = next && run.CanOpenPillar;
                if (row == 0)
                {
                    smallStyle.alignment = TextAnchor.MiddleCenter;
                    smallStyle.fontSize = Mathf.RoundToInt(r.height * .2f);
                    Shadowed(r, next ? openYearText[c] : Texts.Locked, smallStyle, canOpen ? Gold : Dim, 2f * s);
                    smallStyle.fontSize = Mathf.RoundToInt(34 * s);
                }
                if (canOpen) Slice9(r, goldFrameTex, layout.goldSlice, new Color(1f, 1f, 1f, .5f + .5f * Mathf.Sin(Time.unscaledTime * 4f)));
                if (GUI.Button(r, GUIContent.none, GUIStyle.none) && canOpen) run.OpenPillar(rng.Next);
                return;
            }

            int el = row == 0 ? RokRun.StemElement(v) : RokRun.BranchElement(v);
            Color ec = elementColor[el];
            float flash = Mathf.Clamp01(flashT[c * 2 + row] / Mathf.Max(.01f, layout.flashSeconds));
            // 오행 색 바탕 위에 무채색 카드 틀(테두리·오른쪽 위 대각선)을 오행 색으로 물들여 겹친다
            var fill = Color.Lerp(CardDark, ec, .45f);
            Box(r, fill, fill, t);
            var ft = Color.Lerp(ec, Color.white, .35f); ft.a = layout.cardFrameAlpha;
            Slice9(r, cardTex, layout.cardSlice, ft);
            if (flash > 0f) Slice9(r, goldFrameTex, layout.goldSlice, new Color(1f, 1f, 1f, flash));

            // 지지 카드: 금빛 동물을 오른쪽에 (없으면 그 자리 지금 단계 그림)
            if (row == 1)
            {
                int b = v % 12;
                var tex = goldTex[b] != null ? goldTex[b] : animalSprites[b, Mathf.Clamp(run.Stage(b), 0, 3)].texture;
                float ah = r.height * layout.cardAnimal, aw = ah * tex.width / tex.height;
                if (aw > r.width * .52f) { aw = r.width * .52f; ah = aw * tex.height / tex.width; }
                // 아래 한글 읽기·리롤 표시 줄을 가리지 않게 그 위에 세운다
                GUI.DrawTexture(new Rect(r.xMax - aw - r.width * .04f, r.y + r.height * .8f - ah, aw, ah), tex, ScaleMode.ScaleToFit);
            }

            // 큰 한자
            cardStyle.fontSize = Mathf.RoundToInt(r.height * layout.cardHanja);
            cardStyle.alignment = TextAnchor.MiddleCenter;
            var hr = new Rect(r.x + r.width * .04f, r.y + r.height * .02f, r.width * .42f, r.height * .72f);
            Shadowed(hr, row == 0 ? RokRun.StemName(v) : RokRun.BranchName(v), cardStyle, Color.Lerp(ec, Color.white, .55f), 3f * s);

            // 한글 읽기 (지지는 "유 · 닭")
            smallStyle.fontSize = Mathf.RoundToInt(r.height * layout.cardReading);
            smallStyle.alignment = TextAnchor.MiddleLeft;
            Shadowed(new Rect(r.x + r.width * .08f, r.y + r.height * .72f, r.width * .8f, r.height * .24f),
                     row == 0 ? Texts.StemReadings[v % 10] : branchLabels[v % 12], smallStyle, Color.white, 2f * s);

            // 오행 도장 (오른쪽 위)
            float ss = r.height * layout.cardStamp;
            var sr = new Rect(r.xMax - ss - r.width * .05f, r.y + r.height * .07f, ss, ss);
            float si = ss * .06f;
            GUI.color = Color.Lerp(CardDark, ec, .7f);
            GUI.DrawTexture(new Rect(sr.x + si, sr.y + si, ss - 2f * si, ss - 2f * si), Texture2D.whiteTexture);
            GUI.color = Color.Lerp(ec, Color.white, .5f);
            GUI.DrawTexture(sr, stampTex, ScaleMode.StretchToFill);
            GUI.color = Color.white;
            smallStyle.fontSize = Mathf.RoundToInt(ss * .7f);
            smallStyle.alignment = TextAnchor.MiddleCenter;
            Shadowed(sr, Texts.ElementHanja[el], smallStyle, Color.white, 1.5f * s);

            // 작은 리롤 표시 + 비용 (오른쪽 아래, 표시만. 누르는 곳은 카드 전체)
            bool can = run.CanRerollCell(c);
            float is2 = r.height * .22f;
            var ir = new Rect(r.xMax - is2 * 1.1f, r.yMax - is2 * 1.1f, is2, is2);
            GUI.color = can ? new Color(1f, 1f, 1f, .85f) : Dim;
            GUI.DrawTexture(ir, iconCellTex, ScaleMode.ScaleToFit);
            GUI.color = Color.white;
            smallStyle.fontSize = Mathf.RoundToInt(is2 * .7f);
            smallStyle.alignment = TextAnchor.MiddleRight;
            Shadowed(new Rect(ir.x - is2, ir.y, is2 * .95f, is2), rerollCostText, smallStyle, can ? new Color(1f, 1f, 1f, .85f) : Dim, 1.5f * s);
            smallStyle.fontSize = Mathf.RoundToInt(34 * s);

            if (GUI.Button(r, GUIContent.none, GUIStyle.none) && can) run.RerollCell(c, row, rng.Next);
        }

        // 오행 오각형 칸마다 한자와 비율(%). 칸 크기가 줄어도 글자는 원래 칸 가운데에 두고, 굵은 검은 테두리로 잘 보이게 한다.
        void DrawPentagonLabels()
        {
            float w = penScreenW;
            int hs = Mathf.RoundToInt(w * layout.pentagonHanja), ns = Mathf.RoundToInt(w * layout.pentagonNumber);
            float o = Mathf.Max(1f, w * .008f);
            for (int e = 0; e < 5; e++)
            {
                var p = penScreenC + penLabel[e] * w;
                float share = run.ElementShare(e);
                int pct = Mathf.Clamp(Mathf.FloorToInt(share * 100f + .5f), 0, 100);
                var col = share >= layout.pentagonFullShare ? new Color(1f, .45f, .35f) : Color.white; // 태과 기준을 넘으면 붉게
                if (share < layout.pentagonLabelHide) continue;            // 너무 가는 칸은 글자 자리가 없다
                // 좁은 칸은 글자를 줄이고, pentagonOneLine 미만이면 "水10%"처럼 한 줄로
                float ls = Mathf.Clamp(Mathf.Sqrt(share / .2f), layout.pentagonLabelMin, 1f);
                int h2 = Mathf.RoundToInt(hs * ls), n2 = Mathf.RoundToInt(ns * ls);
                if (share < layout.pentagonOneLine)
                {
                    penStyle.fontSize = n2;
                    Outlined(new Rect(p.x - w * .2f, p.y - n2 * .6f, w * .4f, n2 * 1.2f), oneLineText[e * 101 + pct], o, col);
                    continue;
                }
                penStyle.fontSize = h2;
                Outlined(new Rect(p.x - w * .15f, p.y - h2 * 1.05f, w * .3f, h2 * 1.2f), Texts.ElementHanja[e], o, col);
                penStyle.fontSize = n2;
                Outlined(new Rect(p.x - w * .15f, p.y - n2 * .05f, w * .3f, n2 * 1.2f), percentText[pct], o, col);
            }
        }

        // 검은 테두리(8방향) + 흰 글자
        void Outlined(Rect r, string text, float o, Color c)
        {
            penStyle.normal.textColor = new Color(0f, 0f, 0f, .9f);
            for (int dx = -1; dx <= 1; dx++)
                for (int dy = -1; dy <= 1; dy++)
                    if (dx != 0 || dy != 0) GUI.Label(new Rect(r.x + dx * o, r.y + dy * o, r.width, r.height), text, penStyle);
            penStyle.normal.textColor = c;
            GUI.Label(r, text, penStyle);
        }

        // 자리마다 받침대 앞에 레벨
        void DrawLevels(float s)
        {
            levelStyle.fontSize = Mathf.RoundToInt(30 * s);
            float w = 110 * s, h = 40 * s;
            for (int i = 0; i < 12; i++)
            {
                int lv = run.seatLevel[i];
                if (lv <= 0) continue;
                Vector3 sp = cam.WorldToScreenPoint(FieldToWorld(layout.seats[i * 2], layout.seats[i * 2 + 1] + LevelOffset(i)));
                var r = new Rect(sp.x - w / 2f, Screen.height - sp.y - h / 2f, w, h);
                string t = levelText[Mathf.Min(lv, levelText.Length - 1)];
                levelStyle.normal.textColor = new Color(0f, 0f, 0f, .8f);
                GUI.Label(new Rect(r.x + 2 * s, r.y + 2 * s, w, h), t, levelStyle);
                levelStyle.normal.textColor = run.Stage(i) >= 3 ? new Color(1f, .85f, .3f) : Color.white;
                GUI.Label(r, t, levelStyle);
            }
        }

        // 공명 배수 알림: 배수가 붙은 소환이면 전장 가운데에 잠깐 크게
        void DrawPopup(float s)
        {
            if (shownSummon != run.summonSerial)
            {
                shownSummon = run.summonSerial;
                if (run.lastMultiplier > 1)
                {
                    popupT = layout.popupSeconds;
                    popupText = string.Format(Texts.ResonanceFormat, run.lastResonance, run.lastMultiplier);
                }
            }
            if (popupT <= 0f) return;
            popupT -= Time.unscaledDeltaTime;
            float p = 1f - popupT / layout.popupSeconds;           // 0 → 1
            float a = p < .8f ? 1f : (1f - p) / .2f;
            float grow = 1f + .25f * Mathf.Clamp01(1f - p * 4f);  // 처음에 크게 떴다가 제자리
            popupStyle.fontSize = Mathf.RoundToInt(70 * s * grow);
            Vector3 c = cam.WorldToScreenPoint(FieldToWorld(layout.pathCx, layout.pathCy));
            var r = new Rect(colX, Screen.height - c.y - 60 * s - p * 40 * s, colW, 120 * s);
            popupStyle.normal.textColor = new Color(0f, 0f, 0f, .7f * a);
            GUI.Label(new Rect(r.x + 3 * s, r.y + 3 * s, r.width, r.height), popupText, popupStyle);
            popupStyle.normal.textColor = new Color(1f, .85f, .3f, a);
            GUI.Label(r, popupText, popupStyle);
        }

        void MakeStyles()
        {
            hudStyle = new GUIStyle(GUI.skin.label) { fontStyle = FontStyle.Bold };
            hudStyle.normal.textColor = Color.white;
            bigStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
            buttonStyle = new GUIStyle(GUI.skin.button) { fontStyle = FontStyle.Bold };
            cardStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
            smallStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
            penStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter, clipping = TextClipping.Overflow };
            levelStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
            popupStyle = new GUIStyle(hudStyle) { alignment = TextAnchor.MiddleCenter };
        }

        void Restart()
        {
            run = new RokRun(data, rng.Next);
            acc = 0f;
            gate = Gate.Hidden; gateYear = -1; SetGateVisible(false);
            shownYear = shownCount = shownLeft = shownCoins = shownLife = -1;
            cam.transform.position = new Vector3(0, 0, -10);
        }
    }
}
