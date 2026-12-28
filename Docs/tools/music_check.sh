#!/bin/bash
# The owner's five music picks (27 December 2026; OpenTracks, Pixabay) are not in git: their licences forbid passing the
# files on alone, and this repository is public. This checks that the checkout it is run in holds them, and puts back
# what is missing from the masters on this Mac (Desktop/Sept/Store/music_2026-12-27/game, with their .meta files).
# Run before every build:  bash Docs/tools/music_check.sh   (exit 1 when a track is still missing)
cd "$(dirname "$0")/../.." || exit 1
M=/Users/betzthebest/Desktop/Sept/Store/music_2026-12-27/game; bad=0
mkdir -p Assets/Resources/Music
[ -f Assets/Resources/Music.meta ] || cp "$M/Music.meta" Assets/Resources/Music.meta 2>/dev/null
for n in happy_go_whistle ukulele_of_siesta whistle_ukulele tropical_marimba sundays_great_adventure; do
  for f in "$n.wav" "$n.wav.meta"; do [ -f "Assets/Resources/Music/$f" ] || cp "$M/$f" "Assets/Resources/Music/$f" 2>/dev/null; done
  { [ -f "Assets/Resources/Music/$n.wav" ] && [ -f "Assets/Resources/Music/$n.wav.meta" ]; } || { echo "MISSING: $n"; bad=1; }
done
[ $bad = 0 ] && echo "music: all five day tracks are in Assets/Resources/Music"
exit $bad
