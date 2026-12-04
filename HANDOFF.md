# HANDOFF

- 날짜: 2026-12-04
- 작업한 도구: Claude (앞서 Codex)
- 한 일(Claude): 오행 오각형을 화면 오른쪽 위에 연결. `RokRun.elements`(소환한 기둥마다 천간·지지 오행 1씩)·`ElementShare`(처음 20%). `RokGame`이 오각형 그림을 바탕(어둡게)·오행 삼각형 5개·테두리로 나눠 그리고, 삼각형 넓이를 비율에 비례하게(45%에서 테두리에 꼭 맞음) 부드럽게 바꿈. 좌표·크기는 `Layout.json` pentagon*. 확인용 `ArtConcepts/2026-12-04_오행오각형/미리보기-오행오각형-비율면적-20·쏠림·태과.png`.
- 한 일(Codex): `five_elements_pentagon.png` 중심점에서 꼭짓점으로 선이 이어지는 5색 오각형.
- 다음 할 일: Unity에서 오각형 위치·크기 확인(오른쪽 위 丑 자리 구슬과 겹치지 않는지). 동물 공격, 쏠림/태과 몬스터.
- 알려진 문제: 이 컴퓨터에 Unity·.NET SDK가 없어 컴파일·화면 미확인. `Resources/Art/ui/cell_metal.png`(금 칸)가 저장소에 없음 — Layout.json은 불러오므로 금 칸이 비어 보일 수 있음. 엽전 숫자가 WaveData.json에 없고 코드 기본값에만 있음.
