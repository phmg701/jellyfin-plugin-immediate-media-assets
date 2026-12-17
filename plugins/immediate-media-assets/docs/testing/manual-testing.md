# Manual testing

Use the disposable harness for the end-to-end check:
[`test-environment.md`](test-environment.md) → `testenv.ps1 verify`.

## On a real 12.4 server

1. Stop Jellyfin, unpack `Jellyfin.Plugin.ImmediateMediaAssets_<version>.zip`
   into `<data>/plugins/`, keeping the versioned folder, then start the server.
2. Confirm the plugin is active under Dashboard → Plugins.
3. In a library with **Extract chapter images** and/or **Extract trickplay
   images** enabled and real-time monitoring on, copy in a video with chapters.
4. Within seconds: chapter images appear under the item's metadata `chapters/`
   folder and trickplay tiles/manifest appear under the trickplay folder.
5. Turn the library options off and repeat: no new images or tiles appear, and
   existing ones are not cleared.
6. Remove the plugin folder and restart: Jellyfin's nightly tasks still work.

Check the server log for `Immediate asset coordinator started.` and, on failure,
`Asset work failed for {ItemId}.` at warning level.
