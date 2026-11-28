using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Layout;
using Avalonia.Media;
using EchoMusic.Core;

namespace EchoMusic.UI;

public partial class MainWindow
{
    private EventHandler<ScrollChangedEventArgs>? _podcastScrollChangedHandler;
    private int _podcastScrollGeneration;

    private void DetachPodcastAutoLoad()
    {
        _podcastScrollGeneration++;
        if (_podcastScrollChangedHandler is not null)
        {
            CenterScrollViewer.ScrollChanged -= _podcastScrollChangedHandler;
            _podcastScrollChangedHandler = null;
        }
    }

    private void AttachPodcastAutoLoad(Func<bool> hasMore, Func<Task> loadNextPage)
    {
        DetachPodcastAutoLoad();
        int generation = _podcastScrollGeneration;
        bool loading = false;
        DateTime lastAttemptUtc = DateTime.MinValue;
        async Task TryLoadAsync()
        {
            if (loading || generation != _podcastScrollGeneration || !hasMore()) return;
            loading = true;
            lastAttemptUtc = DateTime.UtcNow;
            try { await loadNextPage(); }
            finally { loading = false; }
        }

        _podcastScrollChangedHandler = (_, _) =>
        {
            if (generation != _podcastScrollGeneration || loading || !hasMore()) return;
            // Page only as the user approaches the end; never fetch a whole feed on initial render.
            double scrollableHeight = Math.Max(0, CenterScrollViewer.Extent.Height - CenterScrollViewer.Viewport.Height);
            double remaining = scrollableHeight - CenterScrollViewer.Offset.Y;
            double threshold = Math.Max(420, CenterScrollViewer.Viewport.Height * 0.7);
            if (CenterScrollViewer.Offset.Y > 0 && remaining <= threshold &&
                (DateTime.UtcNow - lastAttemptUtc).TotalMilliseconds >= 900)
                _ = TryLoadAsync();
        };
        CenterScrollViewer.ScrollChanged += _podcastScrollChangedHandler;
    }

    private async Task LoadPodcastsViewAsync()
    {
        DetachPodcastAutoLoad();
        ShowLoadingSkeleton("Loading podcasts…");
        try
        {
            var discovery = await _yt.GetPodcastDiscoveryAsync();
            var recentEpisodes = new List<TrackItem>();
            foreach (var show in _store.FollowedPodcasts.Take(12))
            {
                try
                {
                    var page = await _yt.GetPodcastShowAsync(show.Id, show.Params);
                    recentEpisodes.AddRange(page.Episodes.Take(3));
                }
                catch { }
            }
            RenderPodcasts(discovery, recentEpisodes);
        }
        catch (Exception ex)
        {
            SetCenterContent(ErrorCard("Podcasts couldn't load", ex.Message, () => _ = LoadPodcastsViewAsync()));
        }
    }

    private void RenderPodcasts(PodcastDiscoveryResult discovery, List<TrackItem> recentEpisodes)
    {
        DetachPodcastAutoLoad();
        var root = new StackPanel { Spacing = 20, Margin = new Avalonia.Thickness(28, 24, 28, 36) };
        root.Children.Add(new TextBlock { Text = "Podcasts", FontSize = 30, FontWeight = FontWeight.Bold });
        root.Children.Add(new TextBlock
        {
            Text = "Find your next favorite show, explore new episodes, and pick up right where the conversation left off.",
            FontSize = 13, Foreground = ResBrush("TextSecondaryBrush"), TextWrapping = TextWrapping.Wrap,
        });

        void AddHeader(string title, string? subtitle = null)
        {
            var stack = new StackPanel { Spacing = 3, Margin = new Avalonia.Thickness(0, 10, 0, 0) };
            stack.Children.Add(new TextBlock { Text = title, FontSize = 20, FontWeight = FontWeight.Bold });
            if (!string.IsNullOrWhiteSpace(subtitle)) stack.Children.Add(new TextBlock { Text = subtitle, FontSize = 12, Foreground = ResBrush("TextSecondaryBrush") });
            root.Children.Add(stack);
        }

        if (_store.FollowedPodcasts.Count > 0)
        {
            AddHeader("Your shows");
            var followedShows = new WrapPanel { Orientation = Orientation.Horizontal };
            foreach (var show in _store.FollowedPodcasts.ToList())
            {
                var captured = show;
                var card = new Button { Content = captured.Title, Classes = { "pill" }, Margin = new Avalonia.Thickness(0, 0, 8, 8), Padding = new Avalonia.Thickness(14, 9) };
                card.Click += async (_, _) => await NavigateToAsync("podcast:" + captured.Id, () => LoadPodcastShowViewAsync(captured));
                followedShows.Children.Add(card);
            }
            root.Children.Add(followedShows);
        }

        var progress = _store.GetPodcastInProgress();
        if (progress.Count > 0)
        {
            AddHeader("Continue listening");
            var continueTracks = progress.Select(p => new TrackItem
            {
                Id = p.Id, Title = p.Title, Thumbnail = p.Thumbnail, IsPodcastEpisode = true,
                DurationSeconds = (int)Math.Round(p.DurationSeconds),
                Artists = new List<ArtistRef> { new() { Name = p.Show, Id = p.ShowBrowseId } },
            }).ToList();
            root.Children.Add(BuildTrackListTable(continueTracks, showIndex: false));
        }

        if (recentEpisodes.Count > 0)
        {
            AddHeader("New episodes from your shows");
            root.Children.Add(BuildTrackListTable(recentEpisodes.DistinctBy(t => t.Id).ToList(), showIndex: false));
        }

        var uniqueShows = discovery.Shows.DistinctBy(s => s.Id).ToList();
        StackPanel? oneRow = null;
        WrapPanel? expandedRows = null;
        Button? expandButton = null;
        var shownShowIds = new HashSet<string>(StringComparer.Ordinal);
        if (uniqueShows.Count > 0)
        {
            AddHeader("Explore shows");
            var shell = new Grid { ColumnDefinitions = ColumnDefinitions.Parse("*,Auto"), VerticalAlignment = VerticalAlignment.Top };
            oneRow = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 8 };
            expandedRows = new WrapPanel { Orientation = Orientation.Horizontal, IsVisible = false };
            var singleRowScroll = new ScrollViewer
            {
                Content = oneRow, Height = 46,
                HorizontalScrollBarVisibility = ScrollBarVisibility.Hidden,
                VerticalScrollBarVisibility = ScrollBarVisibility.Disabled,
            };
            expandedRows.SetValue(Grid.ColumnProperty, 0);
            var contentHost = new Grid();
            contentHost.Children.Add(singleRowScroll);
            contentHost.Children.Add(expandedRows);
            shell.Children.Add(contentHost);
            expandButton = new Button
            {
                Content = new PathIcon { Data = Icons.ChevronDown, Width = 16, Height = 16 },
                Classes = { "ghost" }, Padding = new Avalonia.Thickness(8, 6),
                VerticalAlignment = VerticalAlignment.Top,
            };
            ToolTip.SetTip(expandButton, "Show all shows");
            var expandIndicator = (PathIcon)expandButton.Content;
            expandButton.Click += (_, _) =>
            {
                bool expand = !expandedRows.IsVisible;
                expandedRows.IsVisible = expand;
                singleRowScroll.IsVisible = !expand;
                expandIndicator.RenderTransform = new RotateTransform(expand ? 180 : 0);
                ToolTip.SetTip(expandButton, expand ? "Collapse shows" : "Show all shows");
            };
            Grid.SetColumn(expandButton, 1);
            shell.Children.Add(expandButton);
            root.Children.Add(shell);
        }

        void AppendShows(IEnumerable<MediaCardItem> shows)
        {
            if (oneRow is null || expandedRows is null) return;
            foreach (var show in shows)
            {
                if (string.IsNullOrWhiteSpace(show.Id) || !shownShowIds.Add(show.Id)) continue;
                Button MakeShowButton()
                {
                    var captured = show;
                    var button = new Button { Content = captured.Title, Classes = { "pill" }, Margin = new Avalonia.Thickness(0, 0, 8, 8), Padding = new Avalonia.Thickness(14, 9) };
                    button.Click += async (_, _) => await NavigateToAsync("podcast:" + captured.Id, () => LoadPodcastShowViewAsync(captured));
                    return button;
                }
                oneRow.Children.Add(MakeShowButton());
                expandedRows.Children.Add(MakeShowButton());
            }
        }
        AppendShows(uniqueShows);

        var episodes = discovery.Episodes.DistinctBy(t => t.Id).ToList();
        var seenEpisodeIds = new HashSet<string>(episodes.Select(t => t.Id), StringComparer.Ordinal);
        StackPanel? episodeHost = null;
        if (episodes.Count > 0)
        {
            AddHeader("Discover episodes");
            episodeHost = new StackPanel { Spacing = 4 };
            episodeHost.Children.Add(BuildTrackListTable(episodes, showIndex: false));
            root.Children.Add(episodeHost);
        }
        else if (uniqueShows.Count == 0 && recentEpisodes.Count == 0)
        {
            root.Children.Add(new TextBlock { Text = "No podcast results were returned. Try again later.", FontSize = 13, Foreground = ResBrush("TextSecondaryBrush"), TextWrapping = TextWrapping.Wrap });
        }

        var pageStatus = new TextBlock { Text = "", FontSize = 12, Foreground = ResBrush("TextSecondaryBrush"), IsVisible = false, Margin = new Avalonia.Thickness(0, 6, 0, 12) };
        root.Children.Add(pageStatus);
        SetCenterContent(root);

        async Task LoadNextDiscoveryPageAsync()
        {
            if (string.IsNullOrWhiteSpace(discovery.Continuation)) return;
            string requested = discovery.Continuation;
            pageStatus.Text = "Loading more shows and episodes…";
            pageStatus.IsVisible = true;
            try
            {
                var next = await _yt.GetPodcastContinuationAsync(requested);
                discovery.Continuation = string.Equals(next.Continuation, requested, StringComparison.Ordinal) ? null : next.Continuation;
                var newShows = next.Shows.Where(s => !shownShowIds.Contains(s.Id)).ToList();
                AppendShows(newShows);
                var newEpisodes = next.Episodes.Where(e => seenEpisodeIds.Add(e.Id)).ToList();
                if (newEpisodes.Count > 0)
                {
                    if (episodeHost is null)
                    {
                        var lateHeader = new StackPanel { Spacing = 3, Margin = new Avalonia.Thickness(0, 10, 0, 0) };
                        lateHeader.Children.Add(new TextBlock { Text = "Discover episodes", FontSize = 20, FontWeight = FontWeight.Bold });
                        root.Children.Insert(root.Children.Count - 1, lateHeader);
                        episodeHost = new StackPanel { Spacing = 4 };
                        root.Children.Insert(root.Children.Count - 1, episodeHost);
                    }
                    episodeHost.Children.Add(BuildTrackListTable(newEpisodes, showIndex: false));
                }
                pageStatus.Text = discovery.Continuation is null ? "You’re all caught up." : "Scroll to keep exploring.";
                pageStatus.IsVisible = discovery.Continuation is null;
            }
            catch (Exception ex)
            {
                pageStatus.Text = "Couldn’t load more right now. Scroll again to retry.";
                pageStatus.IsVisible = true;
                ShowToast("Could not load more podcasts: " + ex.Message);
            }
        }
        AttachPodcastAutoLoad(() => !string.IsNullOrWhiteSpace(discovery.Continuation), LoadNextDiscoveryPageAsync);
    }

    private async Task LoadPodcastShowViewAsync(MediaCardItem show)
    {
        DetachPodcastAutoLoad();
        ShowLoadingSkeleton("Loading episodes…");
        try
        {
            var page = await _yt.GetPodcastShowAsync(show.Id, show.Params);
            var resolved = page.Shows.FirstOrDefault() ?? show;
            if (string.IsNullOrWhiteSpace(resolved.Title) || resolved.Title == "Podcast") resolved.Title = show.Title;
            if (string.IsNullOrWhiteSpace(resolved.Thumbnail)) resolved.Thumbnail = show.Thumbnail;
            if (string.IsNullOrWhiteSpace(resolved.Params)) resolved.Params = show.Params;
            var root = new StackPanel { Spacing = 16, Margin = new Avalonia.Thickness(28, 24, 28, 36) };
            root.Children.Add(new TextBlock { Text = resolved.Title, FontSize = 28, FontWeight = FontWeight.Bold, TextWrapping = TextWrapping.Wrap });
            root.Children.Add(new TextBlock { Text = "Podcast show", FontSize = 13, Foreground = ResBrush("TextSecondaryBrush") });
            bool following = _store.FollowedPodcasts.Any(p => p.Id == resolved.Id);
            var follow = new Button { Content = following ? "Following" : "Follow show", Classes = { following ? "pill" : "accentBtn" }, HorizontalAlignment = HorizontalAlignment.Left, Padding = new Avalonia.Thickness(16, 9) };
            follow.Click += (_, _) =>
            {
                bool now = _store.TogglePodcastFollow(resolved);
                follow.Content = now ? "Following" : "Follow show";
                ShowToast(now ? "Podcast added to your shows" : "Podcast removed from your shows");
            };
            root.Children.Add(follow);
            root.Children.Add(new TextBlock { Text = $"{page.Episodes.Count} episodes", FontSize = 15, FontWeight = FontWeight.SemiBold, Margin = new Avalonia.Thickness(0, 8, 0, 0) });
            var episodeHost = new StackPanel { Spacing = 4 };
            var shownIds = new HashSet<string>(page.Episodes.Select(t => t.Id), StringComparer.Ordinal);
            if (page.Episodes.Count > 0) episodeHost.Children.Add(BuildTrackListTable(page.Episodes, showIndex: false));
            else episodeHost.Children.Add(new TextBlock { Text = "No playable episodes were returned for this show.", Foreground = ResBrush("TextSecondaryBrush") });
            root.Children.Add(episodeHost);
            var pageStatus = new TextBlock { Text = "", FontSize = 12, Foreground = ResBrush("TextSecondaryBrush"), IsVisible = false, Margin = new Avalonia.Thickness(0, 6, 0, 12) };
            root.Children.Add(pageStatus);
            SetCenterContent(root);

            async Task LoadNextShowPageAsync()
            {
                if (string.IsNullOrWhiteSpace(page.Continuation)) return;
                string requested = page.Continuation;
                pageStatus.Text = "Loading more episodes…";
                pageStatus.IsVisible = true;
                try
                {
                    var next = await _yt.GetPodcastContinuationAsync(requested);
                    page.Continuation = string.Equals(next.Continuation, requested, StringComparison.Ordinal) ? null : next.Continuation;
                    var batch = next.Episodes.Where(t => shownIds.Add(t.Id)).ToList();
                    if (batch.Count > 0) episodeHost.Children.Add(BuildTrackListTable(batch, showIndex: false));
                    pageStatus.Text = page.Continuation is null ? "You’re all caught up." : "Scroll to keep exploring.";
                    pageStatus.IsVisible = page.Continuation is null;
                }
                catch (Exception ex)
                {
                    pageStatus.Text = "Couldn’t load more episodes right now. Scroll again to retry.";
                    pageStatus.IsVisible = true;
                    ShowToast("Could not load more episodes: " + ex.Message);
                }
            }
            AttachPodcastAutoLoad(() => !string.IsNullOrWhiteSpace(page.Continuation), LoadNextShowPageAsync);
        }
        catch (Exception ex)
        {
            SetCenterContent(ErrorCard("Show couldn't load", ex.Message, () => _ = LoadPodcastShowViewAsync(show)));
        }
    }
}
