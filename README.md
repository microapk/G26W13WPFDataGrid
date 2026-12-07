# G26W13WPFDataGrid

DataGrid로 건담 목록을 보여주는 WPF 프로젝트

- 과목: 비주얼 프로그래밍
- 주차: 13주차 (DataGrid)
- 환경: Visual Studio, .NET 10, C#

## 수업에서 배운 내용

- DataGrid의 ItemsSource와 자동 열 생성
- List는 수동 Refresh가 필요하고 ObservableCollection은 자동 갱신됨
- Dialog에서 입력한 행 추가, SelectedItem 바인딩으로 선택 행의 이미지 표시

## 응용한 내용

- 소속 필터 ComboBox (`OnSelectedFilterChanged` + LINQ `Where`)
- 삭제 버튼 (선택된 행이 있을 때만 활성화)
- `AutoGenerateColumns=False`로 열 이름을 한글로 지정

## 주요 파일

| 파일 | 역할 |
| --- | --- |
| `GundamViewModel.cs` | 목록, 필터, 추가 / 삭제 Command |
| `GundamDlg.xaml` | 입력 다이얼로그 (12주차 프로젝트에서 가져옴) |
| `MainWindow.xaml` | 필터, DataGrid, 이미지 |

## 실행 방법

1. (선택) `Images` 폴더에 `기체 번호.jpg` 이미지 넣기
2. `G26W13WPFDataGrid.csproj`를 Visual Studio로 열기
3. NuGet 패키지 복원 (처음 빌드할 때 자동으로 됨)
4. Ctrl + F5로 실행

## 실행 화면

![실행 화면](screenshot.png)
