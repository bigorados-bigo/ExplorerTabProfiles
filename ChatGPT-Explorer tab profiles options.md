# Explorer tab profiles options

**User:** Bigorados (bigorados@gmail.com)  
**Created:** 3/30/2026 16:33:52  
**Updated:** 3/30/2026 16:53:36  
**Exported:** 3/30/2026 17:05:08  
**Link:** [https://chatgpt.com/g/g-p-692dbb95d5288191bdb54b22d4e134a1-general-pc/c/69cacff7-3ce4-83e9-a62d-73e62fbad88b](https://chatgpt.com/g/g-p-692dbb95d5288191bdb54b22d4e134a1-general-pc/c/69cacff7-3ce4-83e9-a62d-73e62fbad88b)  

## Prompt:
Hey is there a software that can remember my windows explorer tabs and re-use them as profiles? like OneCommander can save pre-made profiles of open tabs to restore.
But for windows explorer?
Like a supporting software or something.

## Response:
Thought for 1m 47s

Yes, but **not natively in File Explorer** in the same “saved named tab profiles/workspaces” sense as OneCommander. The closest built-in thing in Windows 11 is **restoring the last Explorer windows/tabs after sign-in/restart**, not saving multiple named tab sets you can recall on demand. Microsoft’s January 2025 File Explorer update notes say Windows can restore previously open tabs when **“Restore previous folder windows at logon”** is enabled, and this ties into the **restartable apps** sign-in option. [Microsoft Support+1](https://support.microsoft.com/en-us/topic/january-29-2025-kb5050092-os-builds-22621-4830-and-22631-4830-preview-fc9d13d6-09c6-412e-aab5-939e2c13a768)

Best current options
--------------------

### 1\. **Explorer Tab Utility** — best current “Explorer enhancer”

This is probably the **best current add-on for Windows 11 File Explorer**. It requires Windows 11 22H2+ with Explorer tabs, and it can auto-convert new Explorer windows into tabs, reopen closed tabs/windows, and restore previous windows after Explorer restarts/crashes or reboot. It also has hotkey profiles for opening locations/actions. [GitHub+3GitHub+3GitHub+3](https://github.com/w4po/ExplorerTabUtility)

**Important caveat:** from what I found, its “profiles” are mainly **hotkey/action profiles**, not true named multi-tab workspaces like “Project A / Project B” that you save and reopen later as tab sets. So it is the closest good modern tool, but not a perfect OneCommander clone. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

### 2\. **QTTabBar** — closer to saved tab sessions

QTTabBar’s current site explicitly says it supports **“Tab Grouping and Session Saving”**, meaning saved sets of folders can be reopened later like a browser session. That is much closer to the exact thing you want. [QTTabBar+1](https://qttabbar.com/top-10-qttabbar-features-to-improve-windows-explorer/)

**But:** its Windows 11 compatibility looks shakier. There are recent GitHub issues reporting it disappearing or breaking on newer Windows 11 24H2/25H2 builds and after recent security updates, even though some users still report it working with fixes/workarounds. [GitHub+2GitHub+2](https://github.com/indiff/qttabbar/issues/431?utm_source=chatgpt.com)

### 3\. **PowerToys Workspaces** — not a good fit yet

PowerToys Workspaces can save and relaunch desktop layouts/app positions, but Microsoft’s own docs describe it as a desktop/app layout launcher, and there are open PowerToys issues specifically asking for File Explorer tabs to be saved because that is **not handled properly yet**. [Microsoft Learn+2GitHub+2](https://learn.microsoft.com/en-us/windows/powertoys/workspaces)

Bottom line
-----------

If you want the **most stable current add-on for native Explorer**, go with **Explorer Tab Utility**. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

If you want the feature that is **closest to actual saved tab/session profiles**, **QTTabBar** is the closer match, but it is more likely to be flaky on modern Windows 11 builds. [QTTabBar+2GitHub+2](https://qttabbar.com/top-10-qttabbar-features-to-improve-windows-explorer/)

If you want, I can give you the **least-annoying setup path** for either one, and tell you which I’d pick specifically for **Windows 11 24H2/25H2 stability**.

## Prompt:
But how do I save tab profiles, it seems as if Explorer Tab Utility can save the last opened tab session and restore it, like windows already kinda can, not save specific windows explorer profiles with select tabs open, to quick load on the fly.
Or am I missing something.

## Response:
Thought for 43s

You’re **not missing it**.

What Explorer Tab Utility actually saves
----------------------------------------

**Explorer Tab Utility does not appear to have true named “tab workspace/profile” saving** like OneCommander. Its documented features are:

*   reopen closed tabs/windows,
*   restore the **previous** windows after restart/crash,
*   and manage **hotkey profiles** for actions like `Open`, `Duplicate`, `ReopenClosed`, `SetTargetWindow`, `Snap`, etc. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

In its config section, “profiles” are clearly described as **hotkey/action profiles**, not saved named sets of tabs. [GitHub](https://github.com/w4po/ExplorerTabUtility)

So the answer is
----------------

For **Explorer Tab Utility** specifically: **no**, it is not a real “save Explorer tab set as Project A / Project B and launch it later” tool, at least not from the documented feature set. What it does have is “restore previous windows” and “reopen closed” history. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

Closest thing that matches what you want
----------------------------------------

The one that is **closer to actual saved tab sets/sessions** is **QTTabBar**. The current QTTabBar documentation/guides describe **tab grouping and session saving**, including saving multiple sessions for different projects. [QTTabBar](https://qttabbar.com/top-10-qttabbar-features-to-improve-windows-explorer/?utm_source=chatgpt.com)

Catch
-----

QTTabBar has had **Windows 11 compatibility friction** on some newer builds, with reports around 23H2/24H2 and recent updates, although there are also reports of it working again with newer builds/fixes. [GitHub+2GitHub+2](https://github.com/indiff/qttabbar/issues/379?utm_source=chatgpt.com)

Bottom line
-----------

*   **Explorer Tab Utility** = better Explorer tabs, history, restore-last-session, hotkey actions. **Not real named workspace saving.** [GitHub+1](https://github.com/w4po/ExplorerTabUtility)
*   **QTTabBar** = the one that is **actually closer** to “saved tab profiles/sessions.” [QTTabBar](https://qttabbar.com/top-10-qttabbar-features-to-improve-windows-explorer/?utm_source=chatgpt.com)

If you want, I can give you the **least-janky current setup** to test QTTabBar on modern Windows 11, or a fallback method to fake “profiles” with shortcuts/scripts.

## Prompt:
but qttabbar is not using the vanilla tabs, right, you are just replacing with their custom solution, i'd liek something that uses vanilla windows 11 tabs

## Response:
Thought for 36s

Correct.

QTTabBar
--------

**QTTabBar is not using the native Windows 11 tab system.** It is an Explorer extension that **adds its own tabbed browsing layer / tab bar** inside Explorer. Its manual describes QTTabBar as something that “adds tabbed browsing functionality to Windows Explorer,” with its own **Tab Bar** and **Tab Group** features. [qttabbar.wdfiles.com+1](https://qttabbar.wdfiles.com/local--files/documents/tab.html)

Explorer Tab Utility
--------------------

**Explorer Tab Utility does use the native Windows 11 Explorer tabs.** Its README explicitly says it **requires Windows 11 with the File Explorer Tabs feature** and that it converts new Explorer windows into tabs. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

Your exact requirement
----------------------

For **“vanilla Windows 11 tabs + saved named tab profiles/workspaces”**, I do **not** see a solid current tool that really does that. Explorer Tab Utility documents reopen/restore/history features, but not named tab workspaces, and there is even an open feature request titled **“Saved Tabs”**, which strongly suggests that feature is still missing. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)

What Windows itself can do
--------------------------

Windows 11 can now **restore the last previously open Explorer windows/tabs at logon** when **“Restore previous folder windows at logon”** is enabled, but that is just **last-session restore**, not saved named profiles you can launch on demand. Microsoft documented that tab restore behavior in the January 2025 updates. [Microsoft Support+1](https://support.microsoft.com/en-us/topic/january-29-2025-kb5050092-os-builds-22621-4830-and-22631-4830-preview-fc9d13d6-09c6-412e-aab5-939e2c13a768?utm_source=chatgpt.com)

Bottom line
-----------

*   **QTTabBar**: closer to saved groups/sessions, but **not native tabs**. [qttabbar.wdfiles.com+1](https://qttabbar.wdfiles.com/local--files/documents/tab.html)
*   **Explorer Tab Utility**: **native tabs**, but **not real named tab profiles**. [GitHub+1](https://github.com/w4po/ExplorerTabUtility)
*   **Vanilla tabs + named saved profiles**: I could not verify a good current solution for that exact combo. [GitHub+2GitHub+2](https://github.com/w4po/ExplorerTabUtility)

The closest workaround would be to fake profiles with shortcuts or a script that opens a chosen set of folders into Explorer tabs/windows.

## Prompt:
Is it possible to make my custom solution? what's the path of least resistance?
Like would AHK be able to do this.
Or would I need another language.

## Response:
Thought for 1m 4s

Yes.

Practical answer
----------------

### Path of least resistance

**AHK v2 is the easiest way to make a personal-use version.**

Because what you want is mostly:

1.  save a list of folder paths as a profile,
2.  open one Explorer window,
3.  create native tabs with `Ctrl+T`,
4.  navigate each tab to a stored path.

Explorer already supports native tabs and `Ctrl+T`, so AHK can drive that part directly. [Microsoft](https://www.microsoft.com/en-us/windows/tips/file-explorer?utm_source=chatgpt.com)

The catch
---------

Windows still does **not** expose a nice built-in “open these folders as tabs in this Explorer window” workflow from normal scripts/commands. Microsoft’s own support answers say opening folders by command/script opens new windows, not tabs, and that this functionality was not implemented in File Explorer. [Microsoft Learn](https://learn.microsoft.com/en-us/answers/questions/4043524/opening-folders-in-windows-11-file-explorer)

So your choices are:

### Option A — **AHK v2**

Best for:

*   quick prototype,
*   your own machine,
*   hotkeys / tray menu / simple profiles.

How it would work:

*   save profiles in `.ini` or `.json`,
*   activate or open one Explorer window,
*   use first tab for folder 1,
*   send `Ctrl+T` for each extra tab,
*   use address bar navigation for each path,
*   optional hotkeys like `Alt+1 = load profile 1`.

This is the **lowest-effort** route.

### Option B — **C# / .NET**

Best for:

*   something more reliable,
*   better UI,
*   less timing jank,
*   future expansion.

Explorer Tab Utility is a good proof point here: its current implementation uses **native Windows COM/Shell integration** and explicitly moved away from UI automation for reliability. [GitHub+1](https://github.com/w4po/ExplorerTabUtility/blob/master/README.md?utm_source=chatgpt.com)

So if you want a **real tool**, not just a macro, **C# is the better long-term language**.

My recommendation
-----------------

Use this split:

*   **Prototype:** AHK v2
*   **Final robust app:** C#

What I would not use
--------------------

*   **PowerShell / batch only**: fine for opening folders, but not good for assembling native Explorer tab sets. Microsoft’s own support answers reflect that gap. [Microsoft Learn+1](https://learn.microsoft.com/en-us/answers/questions/4043524/opening-folders-in-windows-11-file-explorer)
*   **QTTabBar route**: wrong direction, since you want vanilla tabs.

Best architecture for you
-------------------------

### Fastest working version

**AHK v2 + JSON/INI profiles**

Example profile idea:

```
{
  "Work": [
    "D:\\Projects",
    "D:\\Projects\\Assets",
    "D:\\Downloads"
  ],
  "Editing": [
    "E:\\Footage",
    "E:\\Exports",
    "E:\\Audio"
  ]
}
```

Then one hotkey loads one profile.

Reality check
-------------

So, very bluntly:

*   **Yes, you can make this.**
*   **AHK is enough** for a usable first version.
*   **AHK will be a bit brittle**, because native Explorer tabs are not nicely scriptable from official commands/APIs.
*   **C# is the better final answer** if you want it clean and dependable. [Microsoft Learn+2GitHub+2](https://learn.microsoft.com/en-us/answers/questions/4043524/opening-folders-in-windows-11-file-explorer)

If you want, I’ll write you the **AHK v2 MVP** that saves named profiles and loads them into **native Windows 11 Explorer tabs**.



---
Powered by [ChatGPT Exporter](https://www.chatgptexporter.com)
