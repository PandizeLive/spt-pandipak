// The launcher's changelog (PandipakChangelogPanel): tells .NET when the last update shown comes into view.
let pandipakWatcher = null;

window.pandipakWatchLast = function (panel, bridge) {
    pandipakWatcher?.disconnect();
    pandipakWatcher = null;
    const last = panel?.querySelector('article:last-of-type');
    if (!last) return;
    pandipakWatcher = new IntersectionObserver(function (seen, watcher) {
        if (!seen.some(e => e.isIntersecting)) return;
        watcher.disconnect();
        bridge.invokeMethodAsync('More');
    }, { root: panel });
    pandipakWatcher.observe(last);
};
