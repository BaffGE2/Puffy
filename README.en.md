# Puffy 2.6.1

[Türkçe](README.md) · [English](README.en.md) · [Arşiv / Archive](https://github.com/BaffGE2/Puffy/tree/arsiv)

**2.8.2 RC3** · [Türkçe test kılavuzu](https://github.com/BaffGE2/Puffy/blob/surum/2.8.2-rc3/README.md) · [English testing guide](https://github.com/BaffGE2/Puffy/blob/surum/2.8.2-rc3/README.en.md) · [SHA-256](https://github.com/BaffGE2/Puffy/blob/surum/2.8.2-rc3/Puffy-Test-Rehberi.txt)

This branch contains the stable Windows source. Keep the new candidate in its own Puffy-Test folder. Older releases are stored as source snapshots. This private repository excludes games, profiles, credentials, Node.js and executable installers.

## Getting started with 2.6.1

1. Close Puffy. Install the trusted 2.6.1 build into its own folder. To update an existing installation, back up your data first. Keep antivirus protection enabled and stop if a warning appears.
2. Scan Steam or choose the executable of a Ren’Py game you are authorized to translate. Select the interface language at the top. The target language selector controls the game. English opens the original.
3. For online translation, configure your own signed Google Apps Script connection in the additional actions menu. Test the connection, then translate a ten-line sample first. Untranslated text is sent to the configured service. You can pause the queue and resume later. Wait when the service reaches its quota.
4. For an offline test, import a trusted translation pack for the same game and language. Review results before using them. Keep tags, numbers and variables intact. Report a single problem line without sending an entire game or profile.
5. Character and listener preferences help check consistency of formal and informal dialogue. Model-free suggestions are available. An optional local model can suggest corrections. Check the meaning, speaker and addressee before applying changes.

## Development

Use Windows with .NET Framework 4.8 and ICU-enabled Node.js 24 at Motor/node.exe. From the project root run the following in Windows PowerShell, checking each result before continuing.

```powershell
.\Kaynak\Derle.cmd
.\Motor\node.exe Kaynak\Testler.cjs
.\Motor\node.exe Kaynak\paket.cjs
```

Keep configuration secrets out of source templates. Review the distribution before sharing it. Use the candidate guide for the offline ferry demo, the new editor, UI effects and the separate test installer.
