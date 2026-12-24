using System.Collections.Concurrent;
using System.Globalization;
using System.Text;
using System.Text.Json.Nodes;

namespace EchoMusic.Core;

public sealed record Heatmap(long SegmentMs, IReadOnlyList<float> Intensity)
{
    public long DurationMs => SegmentMs * Intensity.Count;
}

public sealed record BestPartLyricLine(long TimeMs, string Text);

public enum BestPartSource
{
    Heatmap,
    Lyrics,
    Fallback,
}

public sealed record BestPartResult(long StartMs, BestPartSource Source);

public static class BestPart
{
    public const long SkipHeadMs = 5_000;
    public const long SkipTailMs = 30_000;
    public const long MinSongMs = 60_000;
    private const int MinMarkers = 10;
    private const float MinRise = 0.08f;
    private const float MinLift = 0.03f;
    private const double SmoothHalfMs = 4_500.0;
    private const double TrendHalfMs = 45_000.0;
    private const float TrendFloor = 0.05f;
    private const double FallbackShare = 0.30;
    private const long FallbackMinMs = 20_000;
    private const long FallbackUnknownMs = 45_000;

    public static Heatmap? ParseHeatmap(JsonNode? answer)
    {
        var markersList = FindHeatmapMarkersList(answer);
        if (markersList?["markers"] is not JsonArray markersArray) return null;

        var parsed = new List<(long Start, long Length, float Heat)>();
        foreach (var element in markersArray)
        {
            if (element is not JsonObject marker) continue;
            long? start = ReadLong(marker["startMillis"]);
            long? length = ReadLong(marker["durationMillis"]);
            float? heat = ReadFloat(marker["intensityScoreNormalized"]);
            if (start is null || length is null || heat is null) continue;
            parsed.Add((start.Value, length.Value, Math.Clamp(heat.Value, 0f, 1f)));
        }
        if (parsed.Count < MinMarkers) return null;
        var sorted = parsed.OrderBy(item => item.Start).ToList();
        var lengths = sorted.Select(item => item.Length).OrderBy(length => length).ToList();
        long segment = lengths[lengths.Count / 2];
        if (segment <= 0) return null;
        return new Heatmap(segment, sorted.Select(item => item.Heat).ToList());
    }

    public static long? PeakMs(Heatmap heat, long durationMs = 0)
    {
        long duration = durationMs > 0 ? durationMs : heat.DurationMs;
        int n = heat.Intensity.Count;
        if (duration < MinSongMs || n < MinMarkers || heat.SegmentMs <= 0) return null;
        long seg = heat.SegmentMs;

        int half = Math.Max(1, (int)Math.Round(SmoothHalfMs / seg, MidpointRounding.AwayFromZero));
        var smooth = new float[n];
        for (int i = 0; i < n; i++)
        {
            float sum = 0;
            int count = 0;
            int from = Math.Max(0, i - half);
            int to = Math.Min(n - 1, i + half);
            for (int j = from; j <= to; j++)
            {
                sum += heat.Intensity[j];
                count++;
            }
            smooth[i] = count > 0 ? sum / count : 0f;
        }

        int wide = Math.Max(3, (int)Math.Round(TrendHalfMs / seg, MidpointRounding.AwayFromZero));
        var trend = new float[n];
        for (int i = 0; i < n; i++)
        {
            int from = Math.Max(1, i - wide);
            int to = Math.Min(n - 1, i + wide);
            if (from > to)
            {
                trend[i] = smooth[i];
                continue;
            }
            var window = new float[to - from + 1];
            for (int j = from; j <= to; j++) window[j - from] = smooth[j];
            Array.Sort(window);
            trend[i] = window[window.Length / 2];
        }

        float Rise(int index) => smooth[index] / Math.Max(trend[index], TrendFloor) - 1f;

        long head = Math.Max(SkipHeadMs, 2 * seg);
        var candidates = new List<int>();
        for (int i = 0; i < n; i++)
        {
            long time = i * seg;
            if (time >= head && time <= duration - SkipTailMs) candidates.Add(i);
        }
        if (candidates.Count == 0) return null;

        int peak = candidates[0];
        float bestRise = Rise(peak);
        foreach (int candidate in candidates.Skip(1))
        {
            float candidateRise = Rise(candidate);
            if (candidateRise > bestRise)
            {
                bestRise = candidateRise;
                peak = candidate;
            }
        }
        if (Rise(peak) < MinRise || smooth[peak] - trend[peak] < MinLift) return null;

        float floor = Rise(peak) * 0.5f;
        int start = peak;
        while (candidates.Contains(start - 1) && Rise(start - 1) >= floor) start--;
        int jump = start;
        for (int i = start; i <= peak; i++)
        {
            if (heat.Intensity[i] / Math.Max(trend[i], TrendFloor) - 1f >= floor)
            {
                jump = i;
                break;
            }
        }
        return jump * seg;
    }

    public static List<BestPartLyricLine> FromLyrics(LyricsData? lyrics)
    {
        var result = new List<BestPartLyricLine>();
        if (lyrics is null) return result;
        foreach (var line in lyrics.Lines)
        {
            if (line.TimeSec is not double time || !double.IsFinite(time) || time < 0) continue;
            if (string.IsNullOrWhiteSpace(line.Text)) continue;
            result.Add(new BestPartLyricLine((long)Math.Round(time * 1000.0), line.Text));
        }
        result.Sort((a, b) => a.TimeMs.CompareTo(b.TimeMs));
        return result;
    }

    public static long? ChorusMs(IReadOnlyList<BestPartLyricLine> lines, long durationMs)
    {
        if (durationMs is > 0 and < MinSongMs) return null;
        var timed = lines.Where(line => line.TimeMs >= 0 && !string.IsNullOrWhiteSpace(line.Text)).ToList();
        if (timed.Count < 4) return null;
        var keys = timed.Select(line => Normalize(line.Text)).ToList();
        var counts = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var key in keys)
        {
            if (key.Length < 4) continue;
            counts[key] = counts.GetValueOrDefault(key) + 1;
        }
        if (counts.Count == 0) return null;
        int most = counts.Values.Max();
        if (most < 2) return null;
        long limit = durationMs > 0 ? durationMs - SkipTailMs : long.MaxValue;
        int first = -1;
        for (int i = 0; i < keys.Count; i++)
        {
            if (counts.GetValueOrDefault(keys[i]) == most && timed[i].TimeMs >= SkipHeadMs && timed[i].TimeMs <= limit)
            {
                first = i;
                break;
            }
        }
        if (first < 0) return null;
        int start = first;
        while (start - 1 >= 0)
        {
            int count = counts.GetValueOrDefault(keys[start - 1]);
            if (count < 2 || count < most - 1) break;
            if (timed[start - 1].TimeMs < SkipHeadMs || first - start >= 4) break;
            start--;
        }
        return timed[start].TimeMs;
    }

    public static long Snap(long targetMs, IReadOnlyList<long> lineStarts)
    {
        long? best = null;
        long bestScore = long.MaxValue;
        foreach (long lineStart in lineStarts)
        {
            if (lineStart < targetMs - 4_000 || lineStart > targetMs + 1_500) continue;
            long score = Math.Abs(lineStart - targetMs) + (lineStart > targetMs ? 1_500 : 0);
            if (score < bestScore)
            {
                bestScore = score;
                best = lineStart;
            }
        }
        if (best is { } match) return Math.Max(0, match - 250);
        return Math.Max(0, targetMs - 1_000);
    }

    public static long FallbackMs(long durationMs)
    {
        if (durationMs <= 0) return FallbackUnknownMs;
        if (durationMs < MinSongMs) return 0;
        long share = (long)(durationMs * FallbackShare);
        return Math.Max(FallbackMinMs, share);
    }

    public static BestPartResult Pick(Heatmap? heat, IReadOnlyList<BestPartLyricLine> lines, long durationMs)
    {
        var lineStarts = lines.Where(line => line.TimeMs >= 0).Select(line => line.TimeMs).ToList();
        if (heat is not null && PeakMs(heat, durationMs) is { } heatPeak)
            return new BestPartResult(Snap(heatPeak, lineStarts), BestPartSource.Heatmap);
        if (ChorusMs(lines, durationMs) is { } chorus)
            return new BestPartResult(Snap(chorus, lineStarts), BestPartSource.Lyrics);
        return new BestPartResult(FallbackMs(durationMs), BestPartSource.Fallback);
    }

    public static long? PickStartMs(Heatmap? heat, IReadOnlyList<BestPartLyricLine> lines, long durationMs)
    {
        var result = Pick(heat, lines, durationMs);
        return result.Source == BestPartSource.Fallback ? null : result.StartMs;
    }

    private static string Normalize(string text)
    {
        var builder = new StringBuilder(text.Length);
        foreach (char ch in text.ToLowerInvariant())
            if (char.IsLetterOrDigit(ch)) builder.Append(ch);
        return builder.ToString();
    }

    private static JsonObject? FindHeatmapMarkersList(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                if (obj["markersList"] is JsonObject markersList &&
                    string.Equals(markersList["markerType"]?.GetValue<string>(), "MARKER_TYPE_HEATMAP",
                        StringComparison.OrdinalIgnoreCase))
                    return markersList;
                foreach (var pair in obj)
                {
                    var found = FindHeatmapMarkersList(pair.Value);
                    if (found is not null) return found;
                }
                break;
            case JsonArray array:
                foreach (var item in array)
                {
                    var found = FindHeatmapMarkersList(item);
                    if (found is not null) return found;
                }
                break;
        }
        return null;
    }

    private static long? ReadLong(JsonNode? node)
    {
        if (node is not JsonValue value) return null;
        if (value.TryGetValue<string>(out var raw) &&
            long.TryParse(raw, NumberStyles.Integer, CultureInfo.InvariantCulture, out var parsedString))
            return parsedString;
        if (value.TryGetValue<long>(out var parsedLong)) return parsedLong;
        if (value.TryGetValue<double>(out var parsedDouble) && double.IsFinite(parsedDouble))
            return (long)Math.Round(parsedDouble);
        return null;
    }

    private static float? ReadFloat(JsonNode? node)
    {
        if (node is not JsonValue value) return null;
        if (value.TryGetValue<string>(out var raw) &&
            float.TryParse(raw, NumberStyles.Float, CultureInfo.InvariantCulture, out var parsedString))
            return parsedString;
        if (value.TryGetValue<float>(out var parsedFloat)) return parsedFloat;
        if (value.TryGetValue<double>(out var parsedDouble) && double.IsFinite(parsedDouble))
            return (float)parsedDouble;
        return null;
    }
}

public sealed class BestPartService
{
    private const string WebClientVersion = "2.20250101.00.00";
    private static readonly TimeSpan FreshHeatAge = TimeSpan.FromDays(30);
    private static readonly TimeSpan FreshMissAge = TimeSpan.FromDays(7);
    private readonly HttpClient _http;
    private readonly ConcurrentDictionary<string, (Heatmap? Heat, DateTimeOffset FetchedAt)> _cache =
        new(StringComparer.Ordinal);

    public BestPartService(InnerTubeClient yt)
    {
        _http = yt.SharedHttp;
    }

    public async Task<Heatmap?> GetHeatmapAsync(string videoId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(videoId)) return null;
        var now = DateTimeOffset.UtcNow;
        if (_cache.TryGetValue(videoId, out var stored))
        {
            var maxAge = stored.Heat is not null ? FreshHeatAge : FreshMissAge;
            if (now - stored.FetchedAt < maxAge) return stored.Heat;
        }

        Heatmap? heat = null;
        try
        {
            using var timeout = CancellationTokenSource.CreateLinkedTokenSource(ct);
            timeout.CancelAfter(TimeSpan.FromSeconds(8));
            var payload = new JsonObject
            {
                ["context"] = new JsonObject
                {
                    ["client"] = new JsonObject
                    {
                        ["clientName"] = "WEB",
                        ["clientVersion"] = WebClientVersion,
                        ["hl"] = "en",
                        ["gl"] = "US",
                    }
                },
                ["videoId"] = videoId,
            };
            using var request = new HttpRequestMessage(HttpMethod.Post,
                "https://www.youtube.com/youtubei/v1/next?prettyPrint=false")
            {
                Content = new StringContent(payload.ToJsonString(), Encoding.UTF8, "application/json"),
            };
            request.Headers.TryAddWithoutValidation("User-Agent", YouTubeClients.WebUa);
            request.Headers.TryAddWithoutValidation("Origin", "https://www.youtube.com");
            request.Headers.TryAddWithoutValidation("Referer", "https://www.youtube.com/");
            request.Headers.TryAddWithoutValidation("X-YouTube-Client-Name", "1");
            request.Headers.TryAddWithoutValidation("X-YouTube-Client-Version", WebClientVersion);
            using var response = await _http.SendAsync(request, timeout.Token);
            if (response.IsSuccessStatusCode)
            {
                var body = await response.Content.ReadAsStringAsync(timeout.Token);
                heat = BestPart.ParseHeatmap(JsonNode.Parse(body));
            }
        }
        catch (OperationCanceledException) when (ct.IsCancellationRequested)
        {
            throw;
        }
        catch
        {
            return stored.Heat;
        }

        if (heat is null && stored.Heat is not null) return stored.Heat;
        _cache[videoId] = (heat, DateTimeOffset.UtcNow);
        return heat;
    }
}
