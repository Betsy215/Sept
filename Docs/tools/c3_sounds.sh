#!/bin/bash
# Chapter 3's own sounds (20 December 2026; owner: "find proper sound effect and apply to chapter 3").
#   bash Docs/tools/c3_sounds.sh <folder with the Pixabay downloads>
# Pixabay Content License; pages:
#   squeeze      "Opening and squeezing out a bottle of hair gel", freesound_community, household-opening-and-squeezing-out-a-bottle-of-hair-gel-60382
#   sprinkle     "Salt shaker", OxidVideos, film-special-effects-salt-shaker-414324
#   cookie_down  "Tap on Wooden Table", freesound_community, household-tap-on-wooden-table-44998
# From the game's own sounds: oven_done (the kitchen's bake-complete sound), pour (the kitchen's refill sound), drink (its first 0.9 s).
# NOT YET HEARD OR TESTED IN THE GAME: the cuts were chosen from the loudness over time only.
P=$1; G=/Users/betzthebest/Desktop/Sept/FoodTruckCafe/.claude/worktrees/recipe-flow; O=$G/Assets/Resources/Chapter3/sfx; mkdir -p $O
F="-v error -y"; R="-ac 1 -ar 44100"
ffmpeg $F -i $P/hair_gel.mp3 -af "atrim=6.65:7.45,asetpts=PTS-STARTPTS,afade=t=in:d=0.03,afade=t=out:st=0.68:d=0.12,volume=2dB" $R $O/squeeze.wav
ffmpeg $F -i $P/salt_shaker.mp3 -af "atrim=0:0.85,asetpts=PTS-STARTPTS,afade=t=out:st=0.70:d=0.15,volume=5dB" $R $O/sprinkle.wav
ffmpeg $F -i $P/wood_tap.mp3 -af "atrim=0.15:0.56,asetpts=PTS-STARTPTS,afade=t=out:st=0.30:d=0.11,volume=-16dB" $R $O/cookie_down.wav
ffmpeg $F -i $G/Assets/Audio/ovensound_EDITED.wav $R $O/oven_done.wav
ffmpeg $F -i $G/Assets/Audio/pour_EDITED.wav $R $O/pour.wav
ffmpeg $F -i $G/Assets/Audio/pour_EDITED.wav -af "atrim=0:0.9,asetpts=PTS-STARTPTS,afade=t=out:st=0.7:d=0.2,volume=-3dB" $R $O/drink.wav
ls -la $O | cut -c30-90
