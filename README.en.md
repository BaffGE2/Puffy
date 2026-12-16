# Puffy 2.8.2 RC3

[ Türkçe ](README.md) · **English** · [Earlier source snapshots](https://github.com/BaffGE2/Puffy/tree/arsiv)

Puffy is a Windows desktop tool for translating and editing Ren’Py visual novels. This is a release candidate for testing. Keep your daily installation separate. The repository contains source code only. The test installer includes the Node.js runtime and an original sample story, The Last Ferry.

## What changed

- The editor preserves the draft and reports a failure if the game script disappears or an existing language pack takes over. Unknown commands stop with an error.
- Generated translations are checked against the local manifest before launch. Edits, imports and automatic translations must preserve formatting tokens such as `%s` and `%d`. The installer checks destination paths and packaging uses a reviewed list of files.
- Puffy smiles, bounces and sparkles briefly at startup and after a successful action. The progress ring and bar move together. **Settings → Turn effects off** is remembered. Motion also stops when minimized, in high contrast mode or with Windows menu animations disabled.

## Try the demo

1. On Windows x64 with .NET Framework 4.8, extract the test ZIP. Compare the installer digest with the release notes. This build is unsigned. Stop if a security warning appears and keep protection enabled.
2. Install into a separate **Puffy-Test** folder. To upgrade, close Puffy and select the existing test folder. Keep an independent backup of your data.
3. After setup choose English at the lower left. The top right selector controls the game language. Pick Turkish, German or Russian for the ferry demo. The sample has 51 lines and 50 unique texts. Curated translations work offline.
4. Translate and preview both branches. Change the player name and compare the original English. The built-in preview is separate from a Ren’Py runtime test.
5. In the editor search for “Check the date.” Edit the translation and wait for the draft indicator. Keep the draft when closing. Reopen and apply the change. Both occurrences should update. Preserve tags, variables and numbers.
6. Use the tools menu to remove or reapply the translation with the game closed. Translation memory and edits stay in the language profile. A changed script will fail verification. Rescan before retrying.

## Controls and feedback

Simple view keeps the main actions visible. Advanced view adds shortcuts for translation, suggestions and backup. The app remembers the view and window size. The bell stores 20 results in memory. Success notices close after 6.5 seconds. Errors and warnings stay visible until dismissed or replaced.

Report a line from the preview or editor. For awkward wording, include a suggested correction and scene. Save as UTF-8 TXT, copy the message or use the older .puffyreport format. Review the contents for personal information before sharing. In the editor open or paste the report in the matching game and language. Check the selected line before applying suggestions.

## Real games and privacy

Only use games and text you have permission to process. Add a game executable or scan Steam. A native language pack takes precedence when found. Coverage may be incomplete. English uses the original game. The offline demo and imported translation packs require no cloud account.

For online translation, configure your private Google Apps Script project using the unmodified Kaynak/Bridge.gs template. Keep PUFFY_KEY in script properties and in local app settings only. Online translation sends text to the configured service. Check permissions and quotas before starting. Local suggestions can use an optional model outside the package. Review names, register and meaning before accepting changes. Dynamic scripts, compiled text and text embedded in images may be missed.

## Build and test

Use Windows PowerShell in the source folder with .NET Framework 4.8 and an ICU-enabled Node.js 24 x64 executable at Motor/node.exe. See Kaynak/NODE-LICENSE.txt. Run each command only after the previous command succeeds.

```powershell
.\Kaynak\Derle.cmd
.\Motor\node.exe Kaynak\Testler.cjs
.\Motor\node.exe Kaynak\paket.cjs
.\Motor\node.exe Kaynak\yayin.cjs
```

For the upgrade check, pass a trusted previous test installation folder as the argument to paket.cjs. Use a clean working copy. Existing installers and ZIPs are preserved. Version and RC label come from Kaynak/Surum.cs.

## Release checklist

Name the working folder Puffy-<version>-<RC> after testing. Keep the daily installation in place. Update both guides and the checksums. Publish reviewed sources to a version branch, confirm the remote files and archive the previous source. Exclude executables, user profiles, service credentials, generated files, personal reports and third-party games. Promote a candidate only after real-game and user acceptance checks.
