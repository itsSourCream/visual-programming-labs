using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Threading;
namespace SortingComparison;
public partial class MainViewModel : ObservableObject
{
    [ObservableProperty] private int arraySize = 3000;
    [ObservableProperty] private bool useThread;
    [ObservableProperty] private string original = "Сгенерируйте массив.";
    [ObservableProperty] private long totalComparisons;
    [ObservableProperty] private string bubbleResult = "";
    [ObservableProperty] private double bubbleProgress;
    [ObservableProperty] private string quickResult = "";
    [ObservableProperty] private double quickProgress;
    [ObservableProperty] private string insertionResult = "";
    [ObservableProperty] private double insertionProgress;
    [ObservableProperty] private string heapResult = "";
    [ObservableProperty] private double heapProgress;
    private int[]? source;
    private CancellationTokenSource? batch;
    private int active;
    private bool CanGenerate() => active == 0;
    private bool HasArray() => source is not null;
    private bool CanCancel() => active > 0;
    [RelayCommand(CanExecute = nameof(CanGenerate))]
    private void Generate()
    {
        if (ArraySize is < 1 or > 100000)
        {
            Original = "Введите размер от 1 до 100 000.";
            return;
        }
        source = Enumerable.Range(0, ArraySize).Select(_ => Random.Shared.Next(-9999, 10000)).ToArray();
        Original = "Исходный массив: " + Preview(source);
        TotalComparisons = 0;
        BubbleResult = ""; BubbleProgress = 0;
        QuickResult = ""; QuickProgress = 0;
        InsertionResult = ""; InsertionProgress = 0;
        HeapResult = ""; HeapProgress = 0;
        BubbleCommand.NotifyCanExecuteChanged();
        QuickCommand.NotifyCanExecuteChanged();
        InsertionCommand.NotifyCanExecuteChanged();
        HeapCommand.NotifyCanExecuteChanged();
    }

    [RelayCommand(CanExecute = nameof(HasArray))]
    private Task BubbleAsync() => SortAsync(Algorithm.Bubble, value => BubbleResult = value, value => BubbleProgress = value);
    [RelayCommand(CanExecute = nameof(HasArray))]
    private Task QuickAsync() => SortAsync(Algorithm.Quick, value => QuickResult = value, value => QuickProgress = value);
    [RelayCommand(CanExecute = nameof(HasArray))]
    private Task InsertionAsync() => SortAsync(Algorithm.Insertion, value => InsertionResult = value, value => InsertionProgress = value);
    [RelayCommand(CanExecute = nameof(HasArray))]
    private Task HeapAsync() => SortAsync(Algorithm.Heap, value => HeapResult = value, value => HeapProgress = value);
    [RelayCommand(CanExecute = nameof(CanCancel))]
    private void CancelAll() => batch?.Cancel();

    private async Task SortAsync(Algorithm algorithm, Action<string> result, Action<double> progress)
    {
        var input = source!;
        batch ??= new CancellationTokenSource();
        var token = batch.Token;
        active++;
        GenerateCommand.NotifyCanExecuteChanged();
        CancelAllCommand.NotifyCanExecuteChanged();
        progress(0);
        result("Сортируется…");
        bool running = true;
        var reporter = new Progress<double>(value => { if (running) progress(value); });
        try
        {
            SortResult Work() => Sorter.Sort(input, algorithm, token, reporter);
            var sorted = await (UseThread ? RunThread(Work) : Task.Run(Work, token));
            TotalComparisons += sorted.Comparisons;
            progress(100);
            result($"{Preview(sorted.Values)} | {sorted.Milliseconds:F2} мс | сравнений: {sorted.Comparisons}");
        }
        catch (OperationCanceledException) { result("Отменено"); }
        catch (Exception ex) { result(ex.Message); }
        finally
        {
            running = false;
            if (--active == 0)
            {
                batch.Dispose();
                batch = null;
            }
            GenerateCommand.NotifyCanExecuteChanged();
            CancelAllCommand.NotifyCanExecuteChanged();
        }
    }

    private static Task<SortResult> RunThread(Func<SortResult> work)
    {
        var completion = new TaskCompletionSource<SortResult>(TaskCreationOptions.RunContinuationsAsynchronously);
        new Thread(() =>
        {
            try { completion.SetResult(work()); }
            catch (OperationCanceledException) { completion.SetCanceled(); }
            catch (Exception ex) { completion.SetException(ex); }
        }) { IsBackground = true }.Start();
        return completion.Task;
    }

    private static string Preview(int[] values) =>
        string.Join(", ", values.Take(12)) + (values.Length > 12 ? " …" : "");
}
