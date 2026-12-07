# BrowserSwitcher

> **바로 다운로드**: [BrowserSwitcher.exe (최신 버전 다운로드)](https://github.com/Legioros-cloud/BrowserSwitcher/releases/latest/download/BrowserSwitcher.exe)

Windows에서 기본 브라우저(Brave, Edge, Chrome)를 클릭 한 번으로 간편하게 전환할 수 있는 초경량 유틸리티입니다.

외부 런타임 설치 없이 Windows 내장 .NET Framework 4.x 환경에서 바로 실행됩니다.

## 주요 기능

- **원클릭 기본 브라우저 전환**: `Brave`, `Edge`, `Chrome` 중 원하는 브라우저를 버튼 클릭으로 즉시 변경
- **자동 라우팅**: `http://`, `https://` 링크 및 로컬 `.htm`, `.html` 파일을 열 때 현재 선택된 브라우저로 자동 전달
- **단일 실행 파일**: 별도 설치 과정 없이 `BrowserSwitcher.exe` 하나로 동작 (현재 선택 상태는 같은 폴더의 `current.txt`에 저장)

## 사용 방법

### 1. 다운로드 및 실행
1. 상단의 **바로 다운로드** 링크 또는 [Releases](https://github.com/Legioros-cloud/BrowserSwitcher/releases) 페이지에서 최신 `BrowserSwitcher.exe`를 다운로드합니다.
2. 바탕화면이나 일반 폴더(`C:\Program Files` 등 관리자 권한이 필요한 시스템 폴더 제외)에 `BrowserSwitcher.exe`를 두고 **최초 1회 실행**합니다.
   - 실행 시 Windows 기본 앱 목록에 `BrowserSwitcher`가 자동으로 등록됩니다.
   - 처음 실행할 때 *"Windows의 PC 보호"* 파란색 경고창이 뜨면 왼쪽의 **[추가 정보]** → 아래쪽 **[실행]**을 눌러주세요. (서명 없는 개인 제작 실행 파일에 표시되는 기본 안내입니다.)
3. Windows **설정 → 앱 → 기본 앱**에서 `BrowserSwitcher`를 찾아 기본 브라우저(`http`, `https`, `.htm`, `.html`)로 한 번만 지정합니다.
4. 이후 브라우저를 바꾸고 싶을 때마다 `BrowserSwitcher.exe`를 실행해 **Brave / Edge / Chrome** 버튼을 클릭하면 즉시 반영됩니다.

> **참고:** `BrowserSwitcher.exe`를 다른 폴더로 옮겼다면 새 위치에서 프로그램을 한 번만 다시 실행해 주세요. Windows에 등록된 실행 경로가 자동으로 갱신됩니다.

### 2. 직접 빌드하기
Windows에 기본 포함된 `.NET Framework 4.0` C# 컴파일러(`csc.exe`)를 사용해 빌드할 수 있습니다.

```bat
build.bat
```

- `build.bat`을 실행하면 현재 폴더에 `BrowserSwitcher.exe`가 생성되며, 바탕화면(`%USERPROFILE%\Desktop`)에도 자동으로 복사됩니다.

## 파일 구성

- `BrowserSwitcher.cs`: 전체 소스 코드 (C# WinForms)
- `build.bat`: `csc.exe` 기반 빌드 스크립트
- `README.md`: 사용 안내 문서