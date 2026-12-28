#!/bin/bash
# One test build WITHOUT an open editor: batchmode export of the checkout this file is in (main or a worktree), archive,
# upload. Made for build 2026.12.20 (1): the open editor stood on a modal dialog nobody could click ("Enable Frame Timing
# Stats", then "Packages with Errors"). The checkout's own editor must be CLOSED; the version is the one committed in
# ProjectSettings (set it there first). Afterwards: git checkout the export's side effects in ProjectSettings.
#   bash Docs/tools/test_build_batch.sh <version>-<build> [upload]
V="$1"
P="$(cd "$(dirname "$0")/../.." && pwd)"; BUILDS=/Users/betzthebest/Desktop/Sept/Builds; A=$BUILDS/archives/FoodTruckCafe-$V.xcarchive
if [ "$2" != "upload" ]; then
  # the truck's motor is not in git (.gitignore): without it the map's truck drives in silence
  M=$P/Assets/Resources/Map/truck_drive.wav; [ -f "$M" ] || cp /Users/betzthebest/Desktop/Sept/Store/audio/clean_drive_2026-12-25/cut/drive_4.wav "$M" || { echo "no truck_drive.wav"; exit 1; }
  # the five day tracks are not in git either (music_check.sh puts them back from Store/music_2026-12-27/game)
  bash $P/Docs/tools/music_check.sh || exit 1
  rm -f $P/Temp/UnityLockfile
  echo "export start $(date +%H:%M:%S)"
  /Applications/Unity/Hub/Editor/6000.3.30f1/Unity.app/Contents/MacOS/Unity -batchmode -quit -projectPath $P -buildTarget iOS -executeMethod CommandLineBuild.iOS -exportPath $BUILDS/iOS-$V -logFile $BUILDS/export-$V.log
  echo "export exit $? $(date +%H:%M:%S): $(grep 'CommandLineBuild:' $BUILDS/export-$V.log | tail -1 | cut -c1-120)"
  grep -q "CommandLineBuild: Succeeded" $BUILDS/export-$V.log || { grep -n "error\|Error" $BUILDS/export-$V.log | tail -8 | cut -c1-200; exit 1; }
  cd $BUILDS/iOS-$V || exit 1
  echo "version $(/usr/libexec/PlistBuddy -c 'Print :CFBundleShortVersionString' Info.plist) ($(/usr/libexec/PlistBuddy -c 'Print :CFBundleVersion' Info.plist))"
  rm -rf "$A"
  xcodebuild -workspace Unity-iPhone.xcworkspace -scheme Unity-iPhone -configuration Release -destination generic/platform=iOS -archivePath "$A" archive -allowProvisioningUpdates DEVELOPMENT_TEAM=XY39924J9T CODE_SIGN_STYLE=Automatic ALWAYS_EMBED_SWIFT_STANDARD_LIBRARIES=NO > $BUILDS/archives/archive-$V.log 2>&1
  tail -3 $BUILDS/archives/archive-$V.log | grep -E "ARCHIVE (SUCCEEDED|FAILED)" || { echo "archive failed"; tail -20 $BUILDS/archives/archive-$V.log; exit 1; }
fi
[ -d "$A" ] || { echo "no archive $A"; exit 1; }
# "Failed to Use Accounts" while Xcode shows the account signed in: Xcode's session lapsed. Opening Xcode > Settings >
# Apple Accounts renews it (22 Dec 2026: failed 18:33, went through 18:42 after the owner opened that pane; failed four
# times 19:08-19:17 with nobody at the Mac). Try four times, two minutes apart, then re-run with 'upload' after the renewal.
for TRY in 1 2 3 4; do
  rm -rf /tmp/ftc-upload-$V
  xcodebuild -exportArchive -archivePath "$A" -exportOptionsPlist $BUILDS/archives/exportOptions-upload.plist -exportPath /tmp/ftc-upload-$V -allowProvisioningUpdates > $BUILDS/archives/upload-$V.log 2>&1
  grep -q "Failed to Use Accounts" $BUILDS/archives/upload-$V.log || break
  [ $TRY -lt 4 ] && { echo "upload try $TRY: Failed to Use Accounts, again in 2 minutes"; sleep 120; }
done
grep -E "EXPORT SUCCEEDED|EXPORT FAILED|Upload succeeded|Failed to Use Accounts|session has expired|PLA Update|Pre-Release Train" $BUILDS/archives/upload-$V.log | head -6
echo "done $(date +%H:%M:%S)"
