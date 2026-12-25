#!/bin/bash
# clip.sh SECTION FROM TO OUT : frames FROM..TO of a rec7 recording, with its sound
cd /private/tmp/claude-501/s/505996376642/scratchpad/r38; d=rec37/$1; n=$(($3-$2)); ss=$(python3 -c "print($2/30)"); t=$(python3 -c "print($n/30)")
ffmpeg -y -loglevel error -framerate 30 -start_number $2 -i $d/f%05d.jpg -ss $ss -f f32le -ar 48000 -ac 2 -i $d/sound.f32 -t $t -vf "${VF:-scale=460:-2}" -c:v libx264 -pix_fmt yuv420p -crf 26 -c:a aac -b:a 96k -movflags +faststart films/$4.mp4; ls -la films/$4.mp4 | awk '{print $5,$9}'
