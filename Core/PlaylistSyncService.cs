using System.Text.RegularExpressions;

namespace EchoMusic.Core;

public sealed record PlaylistSyncResult(bool Success, int Added, int Removed, int Total, bool UpToDate, string Message)
{
    public static PlaylistSyncResult Fail(string message) => new(false, 0, 0, 0, false, message);
}

public sealed class PlaylistSyncService
{
    private readonly MusicDnaAndExtras _extras;

    public PlaylistSyncService(MusicDnaAndExtras extras)
    {
        _extras = extras;
    }

    private static bool IsSpotifyPlaylistUrl(string? url) =>
        Regex.IsMatch(url ?? "", @"^https?://(?:open\.)?spotify\.com/(?:intl-[a-z-]+/)?playlist/[A-Za-z0-9]+",
            RegexOptions.IgnoreCase);

    public static string? ResolveSourceUrl(LocalPlaylist playlist)
    {
        if (playlist is null) return null;
        var direct = (playlist.SourceUrl ?? "").Trim();
        if (direct.Length > 0 && (MusicDnaAndExtras.IsYouTubeHostUrl(direct) || IsSpotifyPlaylistUrl(direct)))
            return direct;

        // Legacy SpotifySourceId entries are validated before use: old album and track imports
        // stored the same field as snapshots and must not be treated as playlists.

        if (string.Equals(playlist.Source, "YouTube Music", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(playlist.Source, "YouTube", StringComparison.OrdinalIgnoreCase))
        {
            foreach (var raw in playlist.Tracks.Select(t => t.PlaylistId))
            {
                var pid = (raw ?? "").Trim();
                if (pid.Length == 0) continue;
                if (pid.StartsWith("VL", StringComparison.OrdinalIgnoreCase)) pid = pid[2..];
                if (pid.StartsWith("RD", StringComparison.OrdinalIgnoreCase)) continue;
                if (Regex.IsMatch(pid, @"^[A-Za-z0-9_-]{10,128}$"))
                    return "https://music.youtube.com/playlist?list=" + pid;
            }
        }
        return null;
    }

    public static bool CanSync(LocalPlaylist playlist) => ResolveSourceUrl(playlist) is not null;

    public static bool ShouldAutoSync(LocalPlaylist playlist) => CanSync(playlist) && playlist.AutoSync;

    public static bool NeedsLegacySpotifyClassification(LocalPlaylist playlist) =>
        playlist is not null &&
        string.IsNullOrWhiteSpace(playlist.SourceUrl) &&
        !string.IsNullOrWhiteSpace(playlist.SpotifySourceId);

    public static bool ApplyLegacySpotifyClassification(LocalPlaylist playlist, bool isPlaylist)
    {
        if (!NeedsLegacySpotifyClassification(playlist)) return false;
        string id = playlist.SpotifySourceId.Trim();
        if (isPlaylist)
        {
            playlist.SourceUrl = "https://open.spotify.com/playlist/" + id;
            return true;
        }
        playlist.SpotifySourceId = "";
        return true;
    }

    public async Task<bool?> ClassifyLegacySpotifySourceAsync(LocalPlaylist playlist, CancellationToken ct = default)
    {
        if (!NeedsLegacySpotifyClassification(playlist)) return null;
        return await _extras.IsSpotifyPlaylistIdAsync(playlist.SpotifySourceId.Trim(), ct);
    }

    public async Task<(string Name, string Owner, List<TrackItem> Tracks)> FetchAsync(
        LocalPlaylist playlist,
        Action<string, double>? onProgress = null,
        CancellationToken ct = default)
    {
        var url = ResolveSourceUrl(playlist)
                  ?? throw new InvalidOperationException("This playlist has no saved Spotify or YouTube Music source link.");
        if (MusicDnaAndExtras.IsYouTubeHostUrl(url))
        {
            if (!MusicDnaAndExtras.TryGetYouTubePlaylistId(url, out _))
                throw new InvalidOperationException("The saved YouTube Music link is not a playlist.");
            return await _extras.ImportYouTubeMusicUrlAsync(url, onProgress, ct);
        }
        if (!IsSpotifyPlaylistUrl(url))
            throw new InvalidOperationException("Only Spotify playlist links can be auto-synced.");
        // Imported Spotify playlists are cached for normal repeated imports. Refresh must bypass
        // that cache so additions and removals made in Spotify are actually detected.
        return await _extras.ImportSpotifyUrlAsync(url, onProgress, ct, forceRefresh: true,
            existingTracks: playlist.Tracks);
    }

    public static PlaylistSyncResult ApplyRefresh(LocalPlaylist playlist, IReadOnlyList<TrackItem> freshTracks)
    {
        var fresh = new List<TrackItem>();
        var freshById = new Dictionary<string, TrackItem>(StringComparer.Ordinal);
        foreach (var track in freshTracks ?? Array.Empty<TrackItem>())
        {
            if (track is null || string.IsNullOrWhiteSpace(track.Id)) continue;
            if (freshById.ContainsKey(track.Id)) continue;
            var copy = track.Clone();
            copy.IsManualAddition = false;
            freshById[copy.Id] = copy;
            fresh.Add(copy);
        }
        if (fresh.Count == 0)
            throw new InvalidOperationException("The source returned no playable songs; your playlist was not changed.");

        var merged = new List<TrackItem>();
        var present = new HashSet<string>(StringComparer.Ordinal);
        var removed = 0;
        foreach (var existing in playlist.Tracks)
        {
            // Echo-side additions and local files are never owned by the remote playlist.
            if (existing.IsManualAddition || existing.IsLocal)
            {
                merged.Add(existing);
                present.Add(existing.Id);
                continue;
            }
            if (freshById.TryGetValue(existing.Id, out var updated))
            {
                if (present.Add(existing.Id)) merged.Add(updated);
                else removed++;
            }
            else
            {
                removed++;
            }
        }

        var added = 0;
        foreach (var track in fresh)
        {
            if (!present.Add(track.Id)) continue;
            merged.Add(track);
            added++;
        }

        var now = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
        playlist.Tracks = merged;
        playlist.UpdatedAt = now;
        playlist.LastSyncedAt = now;
        var upToDate = added == 0 && removed == 0;
        var message = upToDate
            ? "Already up to date."
            : $"+{added} new, {removed} removed. {merged.Count} songs total.";
        return new PlaylistSyncResult(true, added, removed, merged.Count, upToDate, message);
    }
}
