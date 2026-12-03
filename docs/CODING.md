# 코딩 형식과 Unity 작업 방식

천명록(cheonmyeongrok 저장소)에서 쓰던 방식을 그대로 가져왔다. 코드 구조를 만들거나 바꿀 때 읽는다.

## 구조
- **규칙 클래스와 화면 클래스를 나눈다.**
  - 규칙 클래스(천명록의 `DefenseRun`): 순수 C#. `UnityEngine`을 참조하지 않는다. 게임 상태, 규칙, 계산을 모두 여기에 둔다. 그래서 Unity 없이 dotnet으로 컴파일·시뮬레이션할 수 있다.
  - 화면 클래스(천명록의 `Sanctuary`): `MonoBehaviour`. 규칙 클래스의 메서드를 호출하고 상태를 그리기만 한다. 입력, 고정 틱, 저장도 여기서 한다.
  - 출시 전에 IMGUI 화면을 uGUI(Canvas)로 바꿀 것이므로, 화면 클래스에는 규칙을 넣지 않는다.
- **씬은 비워 둔다.** 오브젝트는 런타임에 만든다(`[RuntimeInitializeOnLoadMethod(AfterSceneLoad)]`로 부트스트랩).
- **밸런스 숫자는 JSON 데이터**(`Assets/Resources/<이름>.json`)에 둔다. 코드에 숫자를 박지 않는다. 데이터 클래스는 `[Serializable]` + public 필드, `JsonUtility.FromJson`으로 읽는다.
- **연출 설정**(크기·속도·색·위치)도 따로 JSON으로 빼서, 게임을 켠 채로 고치면 바로 반영되게 한다(천명록 `Effects.json`).

## 규칙 코드
- 난수는 `Func<int,int> draw`로 주입한다(시뮬레이션·재현용). `draw(n)`은 0..n-1.
- 반올림은 `floor(x + .5)`(`Round` 헬퍼)를 쓴다. `Math.Round`의 은행가 반올림을 쓰지 않는다.
- 전투는 고정 틱(예: 0.1초)으로 계산한다. 화면 프레임과 분리하고, 배속은 틱을 여러 번 돌려서 낸다.
- 좌표는 전장 비율(0~1)로 저장하고, 그릴 때 화면 크기를 곱한다.

## 저장
- 규칙 클래스의 public 필드가 곧 저장 포맷이다(`JsonUtility.ToJson` → `PlayerPrefs`).
- 필드를 바꾸면 예전 저장을 이어 쓸 수 있게 `Migrate`에서 채우거나 고친다. 안 되면 저장 키 버전을 올린다.
- 앱이 언제든 꺼질 수 있으므로 자주 저장한다(라운드 끝, 중요한 조작 뒤, 앱 일시정지·종료 때).

## 화면(IMGUI 프로토타입)
- 세로 1080×1920 기준으로 배율을 구해 글자 크기·칸 크기에 곱한다(천명록은 가로 1360×800이었음). 노치는 `Screen.safeArea`로 피한다.
- 전장은 IMGUI가 아니라 스프라이트로 그린다. 전장 그림 너비를 월드 10으로 두고, 카메라를 폰 너비에 맞춘다. 좌표는 `Layout.json`에 전장 그림 비율로 적는다.
- **회전 주의**: `GUIUtility.RotateAroundPivot`·`ScaleAroundPivot`은 `GUI.matrix`에 배율이 있으면 축이 어긋난다. 기존 행렬 안쪽에서 직접 곱한다: `GUI.matrix = old * Matrix4x4.TRS(pivot, Quaternion.Euler(0,0,angle), Vector3.one) * Matrix4x4.TRS(-pivot, …)`. 클립 안이면 클립 위치를 더한 점을 축으로 쓴다.
- 글씨는 배율만큼 글자 크기를 바꿔 실제 화면 픽셀 크기로 그려야 선명하다.
- 누르는 대상은 최소 40px(손가락 크기). 호버 전용 기능을 만들지 않는다(터치 전용).
- 매 프레임 LINQ·문자열 생성·`new`를 줄인다. 바뀔 때만 다시 만드는 캐시를 쓴다.

## 그림
- 게임용 그림은 `Assets/Resources/Art/<종류>/<영어 소문자>.png`, `Resources.Load<Texture2D>("Art/...")`로 읽고 캐시한다.
- `tools/unity/ArtImport.cs`를 `Assets/Editor/`에 넣어, Art 그림이 2의 거듭제곱으로 늘어나지 않게 한다(npotScale = None, alphaIsTransparency).
- 동물 그림은 왼쪽을 보게 저장하고 게임이 오른쪽으로 뒤집는다(천명록 기준. 원형 전장에서는 방향 규칙을 새로 정한다).
- 그림 분리·측정은 `tools/art/`(README 참고).

## 검증
- Unity Editor 없이도 Unity에 들어 있는 dotnet(`<Unity 설치>/Editor/Data/DotNetSdk/dotnet.exe`)으로 Unity가 만든 `Assembly-CSharp.csproj`를 빌드해 컴파일 오류를 확인한다.
- 밸런스는 규칙 클래스를 링크한 임시 콘솔 프로젝트로 시뮬레이션한다(저장소 밖 임시 폴더). 결과는 `docs/simulations.md`에 남긴다.
- Unity 화면을 확인하지 못했으면 그렇다고 밝힌다.
