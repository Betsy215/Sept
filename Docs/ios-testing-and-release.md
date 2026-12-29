# Release guide: test builds, TestFlight and the App Store

Our release process, step by step, as used since 18 November 2026. Written for Claude Code driving the open Unity
editor through the bridge; the owner only signs in, tests and says yes. Refreshed 24 November 2026; 23 December 2026: the store build switch, the r37 media script, the release record (section 6).

| Item | Value |
| --- | --- |
| Unity | 6.3 LTS (6000.3.30f1) since 9 December 2026 (2026.12.07 (1) and older were built with 2022.3.50f1), iOS target 15.0, iPhone and iPad, portrait |
| Xcode | 27.2 on macOS 27 (iOS 27 SDK, which Apple requires for uploads from April 2027: ITMS-90725) |
| Bundle id / app id / team | `com.BetzzzGame.FoodTruckCafe` / 6755611355 / XY39924J9T |
| Exports, archives, logs | `Desktop/Sept/Builds/iOS-<ver>-<n>`, `Builds/archives/` (`FoodTruckCafe-<ver>-<n>.xcarchive`, `archive-*.log`, `upload-*.log`, `exportOptions-upload.plist`) |
| API key | `~/.private_keys/AuthKey_<id>.p8` and `asc.json` (key id, issuer). **Never** copy them or their values into the repo (it is public) |
| Tools | `Docs/tools/test_build.sh` (through the open editor), `Docs/tools/test_build_batch.sh` (editor closed; the route for branch `worktree-recipe-flow`), `Docs/tools/asc_release.py`, `Docs/tools/asc_token.py`, `Docs/tools/asc_media_r38.py` (newest media script), `Docs/tools/asc_ppo.py` (product page test), recipes `Docs/tools/recipes/setver.cs`, `getver.cs` |

## The rules

- **Test builds** go up when the owner asks for one ("build", "push it to a test build"). Fine without further asking.
- **Anything on the store** (create a version, submit, release, What's New, description, promotional text,
  screenshots, header, pricing, availability) needs the owner's explicit yes in the same conversation, each time.
- **Version rule** (owner, 18 November 2026): version = the build day as `YYYY.MM.DD`, build `0, 1, 2` within the day,
  back to 0 the next day. Keep the four-digit year (old `26.11.22`-style versions sort above two-digit-year dates).
  A version that went live closes its train: Apple takes no more builds of it, so the next test build takes the next
  day's date ("Invalid Pre-Release Train ... closed" in the upload log means exactly this).

## 1. A test build (about 5 to 10 minutes)

1. **Set the version** in `Docs/tools/recipes/setver.cs` (edit `Version` and `Build`), then
   `python3 Docs/tools/unity_mcp.py exec Docs/tools/recipes/setver.cs`.
2. **Check it**: `python3 Docs/tools/unity_mcp.py exec Docs/tools/recipes/getver.cs` returns e.g. `2026.11.24 (1)`.
   Play mode must be off (the script stops it anyway).
3. **Build**: `bash Docs/tools/test_build.sh <ver>-<n>` (e.g. `2026.11.24-1`), run in the background. It exports from
   the open editor through the bridge (`unity_mcp_long.py` + `build_in_editor.cs`; the call may answer
   `success:false` early, the `Builds/export-<ver>-<n>.result` file is the truth), prints the Info.plist version,
   archives with xcodebuild (`ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES=NO` is required) and uploads with
   `-exportArchive`. Incremental export under a minute, archive about 3 minutes. `... <ver>-<n> upload` repeats only
   the upload for an archive that exists.
   **If the editor does not answer** (a dialog is up: every bridge call returns `success:false` with nulls), or for a
   worktree: close that checkout's editor and run `bash Docs/tools/test_build_batch.sh <ver>-<n>` instead. Five of the seven day tracks and the truck's motor are not in git: that script puts them back first (`Docs/tools/music_check.sh`); a build made any other way needs it run by hand, or the game skips those tracks without an error. It exports
   in batch mode (`CommandLineBuild.iOS`) from the checkout the script is in, with the version COMMITTED in
   ProjectSettings, then archives and uploads the same way (build 2026.12.20 (1) was made so).
4. **Reset the export's change to ProjectSettings**: the export writes an entry into `preloadedAssets:` in
   `ProjectSettings/ProjectSettings.asset`. Set that line back to `  preloadedAssets: []` by hand. **Never**
   `git checkout ProjectSettings/ProjectSettings.asset`: it reverts the version too (the comment inside
   `test_build.sh` still suggests the checkout; ignore it). Since Unity 6 the export also flips
   `enableFrameTimingStats` to 1 in the same file and may touch `ProjectSettings/VersionControlSettings.asset`: set
   the first back to 0 by hand and `git checkout` the second (first seen 9 December 2026).
5. **Commit and push**: `Version <ver> (<n>), test build: <what is in it>`, then `git push origin main` (a build from branch `worktree-recipe-flow`: push that branch, never main).
6. **Processing**: Apple mails "ready to test" in 5 to 20 minutes, or poll
   `GET /v1/builds?filter[app]=6755611355&sort=-uploadedDate` (token from `python3 Docs/tools/asc_token.py`;
   `asc_release.py <ver> status` lists the newest builds) until `VALID`. The internal TestFlight group gets it
   by itself. Tell the owner plainly when a build they asked for did not reach TestFlight.
7. **The owner tests on TestFlight.** TestFlight builds show Unity test ads (sandbox receipt check,
   `Assets/Plugins/iOS/TestFlightCheck.mm`, `AdsInitializer.IsTestFlightBuild`), skip the between-days ad, report
   analytics to the `development` environment. Main (2026.12.17 and older): the "Chapter 2 test" button on the main menu
   (`Chapter2TestButton`). Branch `worktree-recipe-flow` (the live game since 2026.12.23): no test buttons on the menu; 100 stars, $ 1000 once, the
   map's SHOP and COOKIES buttons, the tutorial's skip button (`Chapter.TestBuild`, `Chapter.TestExtras`; MANUAL
   section 10), all of them off in a store build (section 2). The owner's TestFlight device id (memory note `unity-analytics`) is left out of every
   player count.

Upload failures seen: "Failed to Use Accounts" or "session has expired" = the Apple ID in Xcode signed out (only the
owner can sign in: Xcode > Settings > Accounts; the archive stays good, rerun with `upload`); "PLA Update available"
= the owner must accept Apple's new agreement; "Invalid Pre-Release Train" = the version is closed (see the rules).
The API key cannot replace the Xcode sign-in (the distribution certificate is cloud-managed).

If the bridge is down: delete `Docs/tools/.mcp_session` and retry; if it still fails the owner clicks Start in
Window > MCP for Unity. With the editor closed, the batchmode export still works:
`Unity -batchmode -quit -projectPath . -buildTarget iOS -executeMethod CommandLineBuild.iOS -exportPath ../Builds/iOS-<ver>-<n> -logFile ../Builds/export-<ver>-<n>.log`,
then `test_build.sh` steps by hand (or set the version in `ProjectSettings.asset`: `bundleVersion`, `buildNumber: iPhone:`).

Disk: each build adds about 1.5 GB (export, archive, DerivedData). After a build is VALID keep the newest export and
the archives of store-released builds only.

## 2. A store release (owner's yes first)

0. **The store build** (branch `worktree-recipe-flow`, from 2026.12.23 (11) on). Apple's reviewer passes the same
   sandbox receipt check as TestFlight, so a plain test build would show them the testers' extras. Steps:
   set `public static readonly bool StoreBuild = true;` in `Assets/Scripts/Map/Chapter.cs` and the build number in
   `ProjectSettings/ProjectSettings.asset` (line `bundleVersion:` and `iPhone:` under `buildNumber`), compile
   (CLAUDE.md), commit ("Store build <ver> (<n>): Chapter.StoreBuild on"), stop the window-less editor,
   `bash Docs/tools/test_build_batch.sh <ver>-<n>` (the export reads the committed tree; archive and upload do not
   need the project), then set `StoreBuild` back to `false` and reset `preloadedAssets: []` and
   `enableFrameTimingStats: 0` in the next commit. Check the archive carries `AppIconSky` while the product page test
   runs. Never upload a test build for the owner with `StoreBuild` true: they would lose the extras.
1. **Texts**: put the owner's own words into the constants at the top of `Docs/tools/asc_release.py`: `WHATS_NEW`,
   `PROMO_TEXT` ("" keeps the live one), `DESCRIPTION_EDITS` (`{"old words": "new words"}`, only on the owner's word).
   Keep earlier What's New texts as `WHATS_NEW_<date>` lines for history.
2. `python3 -I Docs/tools/asc_release.py <ver> create`: creates the version (MANUAL release), copies the live
   version's texts with the edits and sets What's New. App Store Connect copies the screenshots and previews over.
3. `python3 -I Docs/tools/asc_release.py <ver> build <n>`: attaches a `VALID` build of that version.
4. `python3 -I Docs/tools/asc_release.py <ver> whatsnew <file>`: only if the owner's words change after `create`.
5. `python3 -I Docs/tools/asc_release.py <ver> auto`: release by itself once approved (AFTER_APPROVAL), when the owner
   wants that (they did for 2026.11.20 and 2026.11.24). Without it the version waits for `release`.
6. `python3 -I Docs/tools/asc_release.py <ver> submit`: creates (or reuses) the review submission and submits.
   **The same turn, the report's MVP:** the sent version's list moves to its record in section 6, MVP keeps only what is not in it (owner, 26 December 2026).
7. **Watch** with `asc_release.py <ver> status` (WAITING_FOR_REVIEW, IN_REVIEW, PENDING_DEVELOPER_RELEASE,
   READY_FOR_DISTRIBUTION). Review took hours to a day so far. A manual-release version goes out with
   `asc_release.py <ver> release`. Once live, the date's train is closed: the next test build takes the next date.
8. Update MANUAL section 1 (Live / In review) and the report.

New screenshots or preview (owner's yes, after they approved the pictures on the report's Release section): take the
raw pictures in the editor (MANUAL section 7; the 2026.12.28 set was shot in the window-less editor with
`Docs/tools/recipes/r39_store`, phone 1320 x 2868 and iPad 2064 x 2752), compose into `Store/screenshots/final_<rNN>`
(`final_r38.py`: `iphone/N_key.png`, `ipad/N_key.png`), cut the video (`Store/video/cut_r38.py`), then copy the newest
`Docs/tools/asc_media_rNN.py`, set `SHOTS` and `VIDEO`, and run `<ver> status`, then `screenshots`, `ipad`, `preview`:
each prints a dry run; add `--go` to act. The preview goes into both iPhone slots (IPHONE_67, IPHONE_DUO). Up to ten
pictures per device size (eight were sent on 23 December 2026). Sizes: iPhone 6.9-inch `APP_IPHONE_67` 1320 x 2868, iPad
13-inch `APP_IPAD_PRO_3GEN_129` 2064 x 2752, preview 886 x 1920, 15 to 30 s of in-game footage (14.5 s failed
processing). iPhone Duo screenshots are required from April 2027 (`asc_fill.py duo`).

Header and other page assets (the store page header since 24 November 2026): there is no API. The owner uploads the
picture to the **Asset Library** in the App Store Connect web UI and submits it for review; once Apple approves it, on
the version page: **Header > Browse Assets > pick it > Next > Publish**.
**The header does not carry over to a new version** (2026.11.24 went live on 25 November 2026 with an empty slot).
Owner, 25 November 2026: keep the header on every release. So, every release: after `create`, set the header on the
new version page (Header > Browse Assets > `header_E3_upload.png` > Next); and on the day the version goes live, open
the live version page and check "1 of 1 Header Asset", else pick it again and Publish. This standing request is the
owner's yes for re-selecting the SAME approved header; a different header still needs their yes.
It did carry over once, on 2026.12.17, whose version record was the renamed 2026.12.16 (checked on the live day).
It carried over again on 2026.12.23 (checked on the live version, 24 December 2026).

Things with no API, done by the owner in the web UI: App Privacy (the label: Usage Data / Product Interaction, not
linked, not tracking, for Unity Analytics), pricing and availability (China mainland is off sale since
18 November 2026; Hong Kong, Macau and Taiwan stay), agreements, tax and banking.

Pull a submitted version back for an edit: `PATCH reviewSubmissions/<id>` with `canceled: true`, then submit again.
In-app purchases: Remove Ads (non-consumable, US$1.99) and 15 Stars (consumable, US$0.99) exist; `Docs/tools/asc_iap.py`
made them. A new purchase goes in with a version through the web UI's draft submission.

A rebuild for a release on a later day (owner, 1 December 2026): the build still takes ITS day's date, build 0
(for example 2026.12.01 (0)). If the store version was created under an older date and is not submitted (or was pulled
back), rename it first: `python3 -I Docs/tools/asc_release.py` cannot, `python3 -I Docs/tools/asc_rename_version.py
<old> <new>` does; then attach the new build. (On 1 December 2026 build 2026.11.30 (4) was made instead; the owner let it
pass once.)

## 3. Release checklist

- [ ] Owner asked for the build; version is today's date, next free build number (`getver`)
- [ ] `test_build.sh` printed the right version and "Upload succeeded" / "EXPORT SUCCEEDED"
- [ ] `preloadedAssets: []` restored by hand; version commit pushed
- [ ] Build `VALID`, owner tested it on TestFlight
- [ ] Owner's yes for the release, their What's New words in `asc_release.py`
- [ ] Store build made with `Chapter.StoreBuild` true in its own commit, and set back to false right after (section 2, step 0)
- [ ] Only What's New changes unless the owner named other texts; pictures and video only after they approved them
- [ ] `create`, `build <n>`, pictures and video (`asc_media_rNN.py ... --go`), (`auto`), `submit`; the report's MVP updated the same turn (only unreleased changes stay); status watched; MANUAL section 1, the release record (section 6), `Docs/analysis-log.md` section 2 and the report's Release section updated
- [ ] Header checked on the version page and on the live day
- [ ] First release with the second icon (see 5): after it is live, set up the product page test in App Store Connect

## 4. Background

- `Assets/Editor/IOSPostBuild.cs` writes `NSUserTrackingUsageDescription` and `ITSAppUsesNonExemptEncryption = NO`
  into Info.plist on every export; `Assets/Editor/CommandLineBuild.cs` is the batchmode entry.
- Unity Ads (package 4.19.0) comes through CocoaPods; the archive uses `Unity-iPhone.xcworkspace`, never the `.xcodeproj`.
- Xcode 27 builds only iOS 15 and newer, and some ad pods still declare iOS 12 or 13 (the archive then fails with
  "IPHONEOS_DEPLOYMENT_TARGET is set to 12.0"). `Assets/Editor/PodfileIos15.cs` adds a `post_install` block to the
  exported Podfile that sets every pod to iOS 15, before `pod install` runs. If an export has no `Pods/` folder
  (CocoaPods failed during the export, as on 7 December 2026 when the Xcode licence was not accepted yet), run
  `pod install --repo-update` in the export folder once.
- The first Unity 6 + Xcode 27 build was TestFlight 2026.12.07 (2) (7 December 2026, SDK iphoneos27.2): no
  ITMS-90725 mail came for it. The exported Info.plist carries the UIScene manifest Xcode 27 needs.
- Signing is automatic with team XY39924J9T. Errors from the Xcode UI era (March 2026): an unsigned target = automatic
  signing on all targets; "bundle version must be higher" = bump the build; Missing Compliance = the post-build key.
- `Docs/tools/asc_fill.py` (texts, build, screenshots, preview, duo, status) is the older version filler; ids at the top.
- `Docs/tools/preview_cut.py` composes preview videos (frames from `Assets/Editor/PreviewRecorder.cs`).

## 5. Second icon and Apple's product page test (owner's decision, 16 December 2026)

The owner wants both icons in the next release and Apple's product page test between them: the live icon (cookie truck
on red gingham, Player Settings, `Assets/Images/icon.png`) and the banked one (cookie truck on a sky with clouds,
`IOSAltIcons/AppIconSky.png`, from `Store/icon_2026-11-29/gemini/k6b.png` plus the two counter apples of the live icon,
owner's ask of 16 December, `Store/icon_2026-11-29/sky_apples.py`; 1024 x 1024, no alpha).

- `IOSPostBuild.AddAlternateIcon` copies the picture into the export as `Images.xcassets/AppIconSky.appiconset` and sets
  `ASSETCATALOG_COMPILER_INCLUDE_ALL_APPICON_ASSETS = YES` and `ASSETCATALOG_COMPILER_ALTERNATE_APPICON_NAMES = AppIconSky`
  on the Unity-iPhone target. Checked on 16 December 2026 with `xcrun actool` on a copy of the 2026.12.12 (0) catalog:
  the partial Info.plist lists `AppIconSky` under `CFBundleAlternateIcons` for iPhone and iPad. Not yet checked in a
  real archive: after the next export, look for `CFBundleAlternateIcons` in the archived app's Info.plist.
- The game never switches its own icon (no `setAlternateIconName`); the second icon is only there for the store test.
- Apple's rules (developer.apple.com, read 16 December 2026): the test icon must be in the binary that is live on the
  store; one test at a time, up to three treatments, up to 90 days; you set the share of visitors who see a treatment;
  treatments with new screenshots or previews go through App Review without a new version; results in App Analytics
  (impressions, conversion rate, improvement, confidence), Apple asks for 90 % confidence before deciding. Apple does
  NOT switch anything on its own. Applying a treatment copies only its screenshots and previews to the store page;
  a winning ICON becomes the store icon only when the next app version ships it as the default icon.
- So after the test: if the sky icon wins, run `Store/icon_2026-11-29/install_icon.py` with it for the next release
  and keep the gingham one as the alternate (swap the file in `IOSAltIcons/`, rename the set if wanted).
- Setting up the test is a change on the store page: it needs the owner's yes at that time, like every store change.
- 16 December 2026, the owner widened the test: a second treatment with the old red strip pictures, found complete:
  `Store/screenshots/final_r33` (seven iPhone, seven iPad; on the store 23 to 30 November) and
  `Store/video/FoodTruckCafe_preview_r31.mp4` (886 x 1920, 28.8 s). Proposed: A as now (gingham icon, `final_r35`,
  preview r36), B sky icon only, C red strip screenshots and video only. Icon, screenshots and video all changed with
  2026.11.30 (live 2 December), so the fall from 23 to 14 downloads per 1,000 cannot be pinned on the icon alone.
  The owner's choice (one test after the release, or the pictures test first) is on the report: `qa.test1216.*`.

### The test itself (set up and sent to review 21 December 2026, owner's yes in chat)

Tool: `python3 -I Docs/tools/asc_ppo.py status|create|media|submit|start|stop`. Experiment "Icon and pictures, Dec 2026":
A = the page as it is, B = sky icon (`AppIconSky`), C = red strip pictures (`Store/screenshots/final_r33`) and video
(`FoodTruckCafe_preview_r31.mp4`); 66 % of visitors see B or C, split evenly. Sent to App Review 21 December 12:59 PST.

What the API taught (none of it is in Apple's help):
- `trafficProportion` may not exceed 66 with two treatments ("Control cannot receive less traffic than treatment").
- Every treatment needs the same locales ("Treatments have different locales!"), so B has an en-US entry too.
- A new treatment localization starts as a COPY of the live page's screenshots and previews (its own records: deleting
  them does not touch the live page). `media` deletes the copies whose checksum differs and uploads the wanted files.
  The live page has two preview slots (IPHONE_67, IPHONE_DUO); C replaces both.
- Review is needed even for the icon-only treatment once another treatment has new pictures (`reviewRequired: true`).
- It started by itself when Apple approved it: **running since 22 December 2026, 10:43 am Pacific** (`asc_ppo.py start`
  was not needed; the API keeps the state `APPROVED` with a `startDate`). Results: App Analytics, with the daily
  analysis (`Docs/analysis.md`). Up to 90 days; a winning icon needs a release that ships it as the default.
- **A new app version does not end the test.** It kept running when 2026.12.23 went live (24 December 2026 14:45 UTC); from then on A shows the new
  pictures and video while B (the sky icon) still shows the ones it copied on 21 December, so the comparison is less
  clean. Stopping, changing or restarting the test is a store change: the owner's yes.
- **Stopped 26 December 2026, 1:32 pm Pacific** (`asc_ppo.py stop`; state `STOPPED`), on the owner's "yes icons" in chat: B and C still
  showed pictures from before chapter 3, so the owner wanted a test of the icons alone. Its numbers to 25 December: A 48
  saw it, 3.00 % downloaded; B 35, 5.17 %; C 30, 6.56 %; Apple's confidence 0 %.

**The icon-only test** (`asc_ppo.py ... --icons`): experiment "Icon only, Dec 2026", id `d4ed33ee-dbbf-4d30-ab92-19b8a10645c6`,
created 26 December 2026. A = the live page; B = treatment "B sky icon" (`AppIconSky`) with NO localization of its
own, so it shows the live page's pictures and video; `trafficProportion` 50 (half the visitors each).
- `reviewRequired` is true for it too, although it has no pictures of its own.
- **Apple takes two review submissions of a platform at a time** (`MAX_IN_REVIEW_SUBMISSIONS_PER_PLATFORM_LIMIT_REACHED`,
  "maximum limit of 2 in-flight"). On 26 December the release 2026.12.25 (in review) and the App Store event (waiting)
  filled both, so the test's submission `bd16f3ef-2124-45bf-adf5-f65549f38353` stayed open, `READY_FOR_REVIEW`, with the experiment in
  it (the experiment's own state read `READY_FOR_REVIEW` too). `submit --icons` again reuses the open submission.
- **Sent 26 December 2026, 1:48 pm Pacific** (21:48:38 UTC), two minutes after 2026.12.25 went live and freed a place: submission and
  experiment `WAITING_FOR_REVIEW`. The first test started by itself on approval; if this one reads `APPROVED` without a `startDate`,
  `start --icons`. Until the test runs, every visitor sees A.
- Not known yet: whether Apple accepts a treatment without a localization at review. If it is refused for that, add an
  en-US localization (it copies the live pictures; they then stay as they were on that day, as B's did in the first test).

## 6. Release record (newest first)

Older releases: MANUAL section 1 (rows "Live" and "Before it").

**2026.12.28, the 20-day chapters: in test, not submitted.**

- Test build 2026.12.28 (0), commit `adba9273`: `test_build_batch.sh 2026.12.28-0`, uploaded 28 December 13:53 PST, VALID 13:54. Testers' extras on
  (`StoreBuild` false).
- Test build 2026.12.28 (1), commit `0d68dd1a` (made a second time 28 December 17:12 PST; the first, `47c9d4d4`, never left the Mac). Against (0): the day maps on
  short screens (iPad: title higher, the truck and the stars clear of title and coins; `MapScreen.FitDays`), the three fixes of
  `962c7fd0`, all price tags alike, chapter 1's days 13 to 20 at $ 47. The upload failed four times with "Failed to Use Accounts": the Mac was
  locked (`ioreg -n Root -d1 -a`, `IOConsoleLocked` true). It waits for the unlocked Mac; `test_build_batch.sh 2026.12.28-1 upload` sends the archive.
- Store pictures and video for it are made and shown on the report (`cur.rel28.*`), not sent: `Store/screenshots/final_r38`,
  `Store/video/FoodTruckCafe_preview_r38.mp4`, upload `Docs/tools/asc_media_r38.py` (dry run without `--go`), recipes `Docs/tools/recipes/r39_store`.
  What's New draft: `store_texts/whatsnew_2026-12-28_draft.txt`; notes for Apple's reviewer: `store_texts/review_notes_next.txt` (rewritten for this version).
- **Before the store build:** the owner's yes in chat; `Chapter.StoreBuild` true in that commit only, a new build number; header E3 on the version page.

**2026.12.25 (build 0): the owner's play-test notes of 25 December. LIVE since 26 December 2026, 1:46 pm PST (21:46 UTC). Submitted
25 December 2026, 5:57 pm PST (26 December 01:57 UTC); review and release took 19.8 hours (in review from about 1:30 pm).**

- Live: Apple's lookup shows 2026.12.25, `currentVersionReleaseDate` 2026-12-26T21:46:27Z; `asc_release.py 2026.12.25 status` reads
  READY_FOR_DISTRIBUTION. Header E3 read on the live version's page ("1 of 1 Header Asset"). Its train is closed: the next test
  build takes its build day as the version.

- Owner's yes, in chat, 25 December 2026: "let's draft rlease and send it out, for what's new, keep the same as last time."
- In it: the wooden day clock in all chapters, the redrawn decorating plates, chapter 3's sounds, sound and a quiet motor on the map, the
  beach table and kitchen, every chapter its own table and kitchen, welcome lines in chapters 1 and 2, an ad at every switch to
  another chapter, the small fixes of 24 December. The full list, as it stood in the report's MVP:
  1. Ad at every chapter switch, before that chapter's level map. Never when the same chapter opens again.
  2. Extra mug: a guest who had a cocoa tips $6, not $5. Big baking sheet: $150, was $300.
  3. Settings open while the game is paused.
  4. Food on the table and the coffee machine keep their exact places from day to day.
  5. New Game: each chapter gets its opening fanfare again.
  6. Kitchen: on a full counter the choux tray and the mixer no longer land on each other.
  7. Big decorating tray: its shop picture is the tray from the game.
  8. Tutorial notes lie in the middle of the screen.
  9. Store description: the two lines on recipes and customers that come with the days.
  10. Clock: the wooden cabin, redrawn in our style, in all three chapters.
  11. Decorating plates: redrawn with the thick line.
  12. Chapter 3 sounds: one bite for a served cookie, a cloth for table cleaning, the coffee bag's sound for the cocoa refill.
  13. Cocoa bag: its whole shadow while it pours.
  14. Map: you hear it now, the unlock fanfare too. A quiet motor while the truck drives.
  15. Chapter 2: ice cream at the top centre of the table, a kitchen without overlaps.
  16. Each chapter keeps its own table and kitchen.
  17. Welcome lines at the start of chapters 1 and 2.
- Checks: every note was tested in the editor the same day; a second reader went through the whole diff (nothing that blocks; two small
  things, `Docs/TODO.md`); a save in the live version's format (`session_pt_m24f`: chapter 2 day 4, $ 211, 41 stars) loaded into the
  store build's code: money, stars, foods and chapter 2's table kept, chapter 1 opens on its default table once, both kept from then on, the kitchen
  copied, no exception, testers' extras off. NOT done: a play on a phone; the owner has not played these changes on TestFlight.
- Build: commit `08bdeef3` (`StoreBuild` true); `test_build_batch.sh 2026.12.25-0`, uploaded 17:53, VALID 17:55; `AppIconSky`, the link and the motor's sound are in it.
- App Store Connect: version id `2b22ecd7-dd6d-42f4-bd07-5c8eeb24011c`, build id `26ab59ea-5e6e-4125-aeed-40c123622a82`, review submission
  `8b123d6c-455b-418e-a19a-940fb40164b7`. Header E3 carried over ("1 of 1 Header Asset").
- Test build 2026.12.25 (1), commit `8333487e`: the same game with the testers' extras and no welcome lines on a tutorial Replay; VALID 26 December
  09:03. Its uploads of the night failed with "Failed to Use Accounts" because the Mac was locked with the lid closed: Xcode cannot read
  its sign-in then ("Invalid credentials in keychain"). Unlocked, the same archive went up on the first try, with no new sign-in.
- Texts: What's New the same as 2026.12.24, compared with the live text; the description has the two lines the owner ticked on 24 December
  (`store_texts/description_2026-12-25.txt`); keywords, promotional text, subtitle, pictures and video as live.

**2026.12.24 (build 2): the owner's play feedback of 24 December. LIVE since 25 December 2026, 12:16 pm PST (20:16 UTC). Submitted
24 December 2026, 14:48 PST; review and release took 21.5 hours.**

- Live: Apple's lookup shows 2026.12.24, `currentVersionReleaseDate` 2026-12-25T20:16:20Z; `asc_release.py 2026.12.24 status` reads
  READY_FOR_DISTRIBUTION. Header E3 read on the live version's page ("1 of 1 Header Asset").
- **App Store event "Winter Cabin Cafe Opens"** sent to review 25 December, about 12:50 pm PST, in a submission of its own
  (`77f2ea6d-6ee0-41af-bdcc-141a5e12561a`): 27 December 2026 14:00 UTC to 27 January 2027 14:00 UTC, 174 countries (not China
  mainland). The owner's yes: chat, 24 December. State: `python3 -I Docs/tools/asc_event.py status`.

- Owner's yes, in chat, 24 December 2026: "i think everything looks good, we can draft the release once everything is
  ready", "after all your above tasks", "submit it automatically after you are done with everything".
- In it: stars by the day's tips in the whole game with new lines (`Docs/economy-2026-12-23.md` section 10), customers by
  day and without traits, a demo for every new recipe and cookie with its words, chapter 3's fresh day after its tutorial,
  the shelf clock, ticket receipts, chalk-glass jars, welcome notes, coins and stars on the level maps, ads before days 4,
  7, 10 (13) and once before a new chapter's first day map, the `foodtruckcafe://` link.
- Checked on the final code: the three tutorials, every demo, chapter 3's day-end card at five amounts of tips, the
  new-chapter ad (first visit, second visit, no ad, Remove Ads, the shop's Next); two whole robot games without a game
  fault; an independent read of the whole diff (three small finds, fixed). The owner did not play it on TestFlight first.
- Commits: `d07ccb15` (the ad), `5f58fc47` and `8ceabdf4` (star lines, fixes), `d6455457` (the store build: `StoreBuild`
  true, build number 2), `2a8e2746` (`StoreBuild` back to false, test build 3).
- Build: `test_build_batch.sh 2026.12.24-2`; upload succeeded 14:44, VALID 14:47; `AppIconSky` and the link are in it.
- App Store Connect: version id `6ad3b106-4ac2-40d9-a6e3-bbcb97627ab3`, build id `f130ae2a-1aa2-4ea4-a513-5ccdeda948cd`, review
  submission `33374534-125e-4cec-9872-e0e9d4e5cc3f`. Header E3 carried over ("1 of 1 Header Asset").
- Texts: What's New B and three description lines (owner: "The new texts are good"), compared line by line with the live
  page; keywords, promotional text, subtitle, pictures and video as live. Notes for the reviewer name each new feature
  (`Docs/tools/store_texts/review_notes_next.txt`, new command `reviewnotes`).

**2026.12.23 (build 11): the chapter 3 release. Live 24 December 2026, 06:45 PST (14:45 UTC) to 25 December. Submitted
23 December 2026, 23:48 PST; review and release took about seven hours.**

- Live: Apple's public lookup (`itunes.apple.com/lookup?id=6755611355`) shows version 2026.12.23 with
  `currentVersionReleaseDate` 2026-12-24T14:45:55Z and the new What's New; `asc_release.py 2026.12.23 status` reads
  READY_FOR_DISTRIBUTION (both read 24 December 08:08 PST). 2026.12.17 (0) was live 21 to 24 December. The live game
  now comes from the branch, not from main (main is behind; the owner decides whether main is brought up to it).

- Owner's yes, in chat, 23 December 2026 night: "release and submit it after you are done" and "go ahead and submit
  release after everything is done. don't change other texts, just change what's new."
- From branch `worktree-recipe-flow` (not merged into main). Commits: `0a4425f9` (stars by the day's money, Extra mug
  $ 100, receipt flight in chapters 1 and 2, the store-build switch), `c522f7c8` (the store build: `StoreBuild` true,
  build number 11), `03e0ba7f` (`StoreBuild` back to false, What's New in `asc_release.py`), `cf5f0b2d` (report).
- Build: export, archive and upload by `test_build_batch.sh 2026.12.23-11`; upload succeeded 23:15, VALID 23:17; the
  archive carries `AppIconSky`.
- App Store Connect: version id `aa6776b5-3313-4737-bd48-4f02a3fc5a12`, build id
  `0fb03cca-e8bd-4db9-b33f-f7ccb2244dea`, review submission `5e8547e6-d0a3-49cf-ba3f-0eb4f8e6d397`; release type
  AFTER_APPROVAL (live by itself).
- Texts: copied from 2026.12.17; only What's New is new (`WHATS_NEW` in `asc_release.py`; the owner approved it with
  "ten new designs", sent as "nine": the code has nine, `Chapter3Proto.Designs`; told on the report). The owner's word
  for the place: "warm cozy cabin", not "snowy cabin".
- Pictures: eight iPhone 6.9-inch and eight iPad 13-inch (`Store/screenshots/final_r37`), preview
  `Store/video/FoodTruckCafe_preview_r37.mp4` (29.5 s) in both iPhone slots; uploaded with `asc_media_r37.py`, all
  COMPLETE before the submission.
- Checks before it: compile with `StoreBuild` true; chapter 3 day 4 by money in the editor (stars lit live, day end
  right); the receipt's flight in chapters 1 and 2 on film; a code review of the diff (no real bug); every run without
  an exception. Not run: the live-save migration on a real 2026.12.17 save on a device.
- **Header E3:** checked on the live version 24 December 2026. **Open:** the description has lines that are no longer true (the promotional text was changed on the live page the same day, owner's yes)
  (`Docs/TODO.md`, "Store texts"); small known bugs in the build (`Docs/TODO.md`, "In build 2026.12.23 (11)").
- After it: the 2026.12.23 train is closed; test builds take 2026.12.24 (0) on, with `StoreBuild` false
  (2026.12.24 (0) = the live game with the testers' extras, built 24 December morning for the owner's app test).
