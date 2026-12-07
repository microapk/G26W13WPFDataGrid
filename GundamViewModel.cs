using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace G26W13WPFDataGrid;

public partial class GundamViewModel(Func<Gundam?> showDialog) : ObservableObject {
    private static readonly Gundam[] Seed =
    [
        new("건담", "RX-78-2", "연방군"),
        new("자쿠 II", "MS-06", "지온군")
    ];

    // 응용: 필터와 상관없이 전체 데이터를 보관하는 원본 목록
    private readonly List<Gundam> _all = [.. Seed];

    // DataGrid에 실제로 보이는 목록 (필터 결과)
    [ObservableProperty]
    private ObservableCollection<Gundam> _gundams = [.. Seed];

    // 응용: 소속 필터
    public string[] FactionFilters { get; } = ["전체", "연방군", "지온군", "기타"];

    [ObservableProperty]
    private string _selectedFilter = "전체";

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SelectedImagePath))]
    [NotifyCanExecuteChangedFor(nameof(RemoveCommand))]
    private Gundam? _selectedMS;

    public string? SelectedImagePath =>
        SelectedMS is null ? null : $"Images/{SelectedMS.Model}.jpg";

    // SelectedFilter가 바뀌면 자동으로 호출됨
    // [ObservableProperty]가 partial 메서드를 미리 선언해 두어서 내용만 채우면 됨
    partial void OnSelectedFilterChanged(string value) => ApplyFilter();

    // LINQ Where로 걸러서 화면용 목록을 다시 만듦
    private void ApplyFilter() {
        IEnumerable<Gundam> query = SelectedFilter == "전체"
            ? _all
            : _all.Where(g => g.Faction == SelectedFilter);

        Gundams = [.. query];
    }

    [RelayCommand]
    private void Add() {
        if (showDialog() is not { } item) return;

        _all.Add(item);
        ApplyFilter();
    }

    // 응용: 선택된 행이 있을 때만 삭제 버튼 활성화
    private bool HasSelection() => SelectedMS is not null;

    [RelayCommand(CanExecute = nameof(HasSelection))]
    private void Remove() {
        if (SelectedMS is not { } item) return;

        _all.Remove(item);
        ApplyFilter();
    }
}
