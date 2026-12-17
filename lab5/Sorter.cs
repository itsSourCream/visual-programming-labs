using System.Diagnostics;
using System.Threading;
namespace SortingComparison;

public enum Algorithm { Bubble, Quick, Insertion, Heap }
public record SortResult(int[] Values, long Comparisons, double Milliseconds);

public static class Sorter
{
    public static SortResult Sort(int[] source, Algorithm algorithm, CancellationToken token, IProgress<double> progress)
    {
        var values = (int[])source.Clone();
        int length = values.Length;
        long comparisons = 0;
        var clock = Stopwatch.StartNew();
        int lastProgress = -1;
        token.ThrowIfCancellationRequested();

        bool Less(int left, int right)
        {
            if ((++comparisons & 1023) == 0) token.ThrowIfCancellationRequested();
            return left < right;
        }
        void Report(double percent)
        {
            int rounded = (int)percent;
            if (rounded <= lastProgress) return;
            lastProgress = rounded;
            progress.Report(rounded);
        }
        void Swap(int left, int right) => (values[left], values[right]) = (values[right], values[left]);
        void Sift(int node, int count)
        {
            while (2 * node + 1 < count)
            {
                int child = 2 * node + 1;
                if (child + 1 < count && Less(values[child], values[child + 1])) child++;
                if (!Less(values[node], values[child])) return;
                Swap(node, child);
                node = child;
            }
        }

        switch (algorithm)
        {
            case Algorithm.Bubble:
                for (int end = length - 1; end > 0; end--)
                {
                    bool swapped = false;
                    for (int i = 0; i < end; i++)
                        if (Less(values[i + 1], values[i])) { Swap(i, i + 1); swapped = true; }
                    Report(100.0 * (length - end) / length);
                    if (!swapped) break;
                }
                break;
            case Algorithm.Insertion:
                for (int i = 1; i < length; i++)
                {
                    int item = values[i], j = i;
                    while (j > 0 && Less(item, values[j - 1]))
                    {
                        values[j] = values[j - 1];
                        j--;
                    }
                    values[j] = item;
                    Report(100.0 * i / length);
                }
                break;
            case Algorithm.Quick:
                var pending = new Stack<(int Left, int Right)>();
                if (length > 1) pending.Push((0, length - 1));
                int settled = 0;
                while (pending.TryPop(out var range))
                {
                    int left = range.Left, right = range.Right;
                    int pivot = values[left + (right - left) / 2];
                    int low = left, scan = left, high = right;
                    while (scan <= high)
                    {
                        if (Less(values[scan], pivot)) Swap(low++, scan++);
                        else if (Less(pivot, values[scan])) Swap(scan, high--);
                        else scan++;
                    }
                    settled += high - low + 1;
                    if (low - left > 1) pending.Push((left, low - 1));
                    else settled += low - left;
                    if (right - high > 1) pending.Push((high + 1, right));
                    else settled += right - high;
                    Report(100.0 * settled / length);
                }
                break;
            case Algorithm.Heap:
                for (int i = length / 2 - 1; i >= 0; i--) Sift(i, length);
                for (int end = length - 1; end > 0; end--)
                {
                    Swap(0, end);
                    Sift(0, end);
                    Report(100.0 * (length - end) / length);
                }
                break;
        }
        token.ThrowIfCancellationRequested();
        return new SortResult(values, comparisons, clock.Elapsed.TotalMilliseconds);
    }
}
