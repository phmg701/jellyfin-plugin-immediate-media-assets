# Isolated test environment

A disposable Jellyfin 12.4 server used to verify chapters and trickplay without
touching a real installation. Everything lives under git-ignored `testenv/`.

## Safety

- Explicit `--datadir`, `--configdir`, `--cachedir`, `--logdir` under `testenv/`.
- Loopback only (`127.0.0.1`), ports `18096`/`18920`, no discovery, UPnP, HTTPS
  or remote access.
- Portable ZIP run as a normal process; no service or firewall changes.
- Writes/deletes are path-guarded; shutdown uses the API and a PID/path check.

## Commands

```powershell
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 setup
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 install-plugin -Restart
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 start
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 bootstrap
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 publish
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 verify-library-types
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 status
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 stop
./plugins/immediate-media-assets/scripts/testenv/testenv.ps1 reset
```

`setup` downloads the pinned portable build; `bootstrap` completes the wizard,
creates a realtime-monitored library and lowers the monitor delay; `verify`
publishes a uniquely named chaptered probe and asserts four chapter images plus
trickplay tiles in under 60 seconds. `verify-library-types` creates temporary
movies, TV, music-video, home-video and mixed libraries plus an audio-only
library, asserting video assets, folder posters and that audio is ignored.
`reset` wipes generated state but keeps the downloaded binaries.

The web UI display language is browser-local; it resets when `reset` creates a
new user id. Choose English again after a reset for English screenshots.
