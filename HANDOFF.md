# HANDOFF
- 날짜: 2026-12-12
- 작업한 도구: Codex
- 한 일: 전체 페이지 시안 맞춤 요청서 확인. RokPages.cs에 한자 자동 글꼴·노드 font·PageScroll·ScrollRect·RectMask2D·Scrollbar 구현.
- 한 일: page_preview.cs/ps1에 한자 글꼴 선택·스크롤 영역 잘림 추가. 본명조 Black 원본과 OFL을 Resources/Fonts/hanja.otf, OFL-hanja.txt에 저장.
- 검증: Unity dotnet으로 Assembly-CSharp.csproj 빌드 성공(오류 0, 경고 6). 공통기능 홈 미리보기 생성. Unity 실행 화면과 터치 스크롤은 미확인.
- 다음 할 일: 글꼴 부분집합 생성, 스크롤 막대·겹침 순서 미리보기 완성 및 검증 후 공통기능 확정. 특성 1080x1920 시안 2장 제작.
- 다음 할 일: 요청서 순서대로 home → shop → shop_daily → shop_currency → traits → trait_detail → element → map → journey → onboarding. 페이지별 비교 그림·커밋·push 필수.
- 알려진 문제: 페이지 시안 맞춤은 아직 시작하지 않음. 글꼴은 아직 전체 원본(용량 축소 전). 미리보기의 스크롤 막대와 소속 노드 묶음 순서 보완 필요.
- 알려진 문제: 기존 상점 상인의 계산대 가림·뽑기 동물 가림 등 그대로. 기존 ArtConcepts 삭제 5건은 사용자 작업으로 유지.
