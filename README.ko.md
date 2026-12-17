# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

버전 1.3.3

TaskbarStats는 Windows 작업 표시줄 오른쪽에 CPU, 메모리, GPU 사용률과 디스크, 네트워크 상태를 표시하는 가벼운 시스템 모니터입니다. 지표는 1초마다 갱신됩니다.

## 스크린샷

샘플 데이터로 본 v1.3.3 그래프입니다. 작업 표시줄의 항목에 포인터를 올리면 해당 항목의 그래프 하나가 열립니다.

![CPU, RAM, GPU, VRAM, 디스크 2개, LAN, Wi-Fi의 최근 60초 그래프 예시](docs/images/taskbarstats-v1.3.3-hover-example.png)

![TaskbarStats v1.3.2: 작업 표시줄의 지표 위에 표시된 CPU 사용률 그래프](docs/images/taskbarstats-v1.3.2.png)

CPU 지표에 마우스 포인터를 올리면 최근 60초의 CPU 사용률 그래프가 표시됩니다. 작업 표시줄의 지표도 계속 볼 수 있습니다.

## 다운로드 및 첫 실행

- 지원 환경: Windows 10 또는 11, x64 PC.
- [릴리스](https://github.com/masacgt/taskbar-stats/releases) 페이지의 **Assets**에서 ZIP 또는 단일 EXE를 다운로드하세요. `SHA256SUMS.txt`가 제공되면 다운로드한 파일의 SHA-256 값을 비교하세요.
- ZIP은 모든 파일의 압축을 푼 다음 `TaskbarStats.exe`를 실행하세요. 단일 EXE는 바로 실행할 수 있습니다. 두 패키지 모두 설치 프로그램이나 별도의 .NET 8 런타임 설치가 필요하지 않습니다.
- Windows SmartScreen 경고가 표시되면 실행하기 전에 파일의 배포 출처와 이름을 확인하세요.

## 사용 방법

- 작업 표시줄에 표시된 항목의 이름이나 값에 마우스 포인터를 올리면 현재 값과 최근 60초의 꺾은선 그래프를 볼 수 있습니다. CPU, RAM, GPU, VRAM과 각 디스크는 백분율로, LAN과 Wi-Fi의 전송 속도는 Mbps로 표시됩니다. 측정값이 없는 구간은 선이 끊겨 표시됩니다. 그래프는 1초마다 갱신되며 포인터를 옮기면 닫힙니다.
- 알림 영역의 아이콘이나 작업 표시줄의 지표를 마우스 오른쪽 버튼으로 클릭하면 표시 항목, 항상 위에 표시, Windows 로그인 시 자동 실행을 설정하거나 앱을 종료할 수 있습니다. 기록 그래프는 메뉴 또는 두 번 클릭으로 열 수 있으며 CPU, RAM, GPU, VRAM의 최근 약 5분을 보여 줍니다. 앱을 종료하면 기록은 저장되지 않습니다.
- **CPU/RAM/GPU/VRAM**은 사용률, **Disk1, Disk2…**는 실제 디스크별 활성 시간, **LAN/WIFI**는 전송 속도(Mbps)를 나타냅니다. 연결되지 않은 네트워크에는 **--**가 표시됩니다.
- GPU 기능은 하드웨어와 드라이버에 따라 달라집니다. 지원하는 GPU를 감지하지 못하면 GPU와 VRAM에는 **-** 또는 **--**가 표시되며, 다른 지표는 계속 사용할 수 있습니다.

## 앱 표시 언어

Windows 표시 언어가 `ja-*`인 경우 앱은 일본어로, 그 외에는 영어로 표시됩니다. 이 한국어 README는 앱의 표시 언어를 변경하지 않습니다.

## 실행되지 않을 때

작업 관리자에서 앱이 이미 실행 중인지 확인하고, ZIP의 모든 파일을 풀었는지와 보안 프로그램이 파일을 격리했는지 확인하세요. 지표가 갱신되지 않으면 `%LOCALAPPDATA%\TaskbarStats\crash.log`를 확인하세요. 문제가 계속되면 Windows 버전, 파일 이름, 관련 로그 내용을 포함해 [이슈](https://github.com/masacgt/taskbar-stats/issues)를 등록하세요.

.NET 8 SDK를 사용한 빌드 방법은 [영어 README](README.en.md#build-for-developers)를 참고하세요.

## 라이선스

[MIT](LICENSE)
