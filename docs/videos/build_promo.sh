#!/bin/bash
# Builds the 30 s promo from the frames TrailerCapture wrote to Recordings/promo/<shot>/.
# Run from the repository root: bash docs/videos/build_promo.sh
# Output: Recordings/promo_build/echo_chamber_promo.mp4 (1920x1080, 30 fps, H.264 + AAC)
set -euo pipefail

SRC=Recordings/promo
B=Recordings/promo_build
F=Assets/_Project/UI/Fonts
mkdir -p "$B/seg" "$B/cards"
FPS=30

# --- text cards -------------------------------------------------------------------------------
swiftc -O docs/videos/text_card.swift -o "$B/text_card" 2>/dev/null
card() { "$B/text_card" "$B/cards/$1.png" "$2" "$3" "$4" "${5:-0.5}" "${6:-FFFFFF}" "${7:-0}"; }
card t1 "Primeiro dia de trabalho." $F/FamiljenGrotesk-SemiBold.ttf 70 0.5 F4EBDD 1
card t2 "O chefe só quer uma coisa." $F/FamiljenGrotesk-SemiBold.ttf 70 0.80 F4EBDD 1
card t3 "Tempo na app." $F/FamiljenGrotesk-Bold.ttf 96 0.80 FFC94A 2
card t4 "Dá-lhes o que querem ver." $F/FamiljenGrotesk-SemiBold.ttf 70 0.80 F4EBDD 1
card t5 "O que os prende..." $F/Newsreader-Italic.ttf 84 0.80 F4EBDD 0
card t6 "...é o que os separa." $F/Newsreader-Italic.ttf 84 0.80 F4EBDD 0
card tag "Um jogo sobre o sistema que não vês." $F/Newsreader-Italic.ttf 50 0.80 F4EBDD 0
card foot "INVISIBLE SYSTEMS  ·  DESDJ  ·  ISEP" $F/JetBrainsMono-Regular.ttf 24 0.93 B9AFA0 4

# --- shot segments ------------------------------------------------------------------------------
# name  first-frame  frame-count
GRADE="eq=contrast=1.10:brightness=0.03:saturation=1.15:gamma=1.08,vignette=PI/5"
BARS="drawbox=x=0:y=0:w=iw:h=104:color=black:t=fill,drawbox=x=0:y=ih-104:w=iw:h=104:color=black:t=fill"
seg() {
  ffmpeg -nostdin -y -loglevel error -framerate $FPS -start_number "$2" -i "$SRC/$1/f_%04d.jpg" -frames:v "$3" \
    -vf "$GRADE,$BARS,format=yuv420p" -c:v libx264 -crf 14 -preset fast -r $FPS "$B/seg/$1.mp4"
}
black() {
  ffmpeg -nostdin -y -loglevel error -f lavfi -i "color=c=black:s=1920x1080:r=$FPS:d=$2" -c:v libx264 -crf 14 -pix_fmt yuv420p "$B/seg/$1.mp4"
}
black  00_black      2.0
seg 01_room_reveal   0 120
seg 02_phone_ring   10 60
seg 03_crt_feed     10 60
seg 04_station_low  15 45
seg 05_cork_pan     15 45
seg 06_crt_dutch     8 27
seg 07_clock         6 24
seg 08_calendar      6 27
black  08b_black     0.8
seg 09_blinds_rise   0 108
seg 10_street_drone 20 90
seg 11_street_low   10 75
seg 12_pullback      0 45

# title: logo on the room's dark brown, slow push
ffmpeg -nostdin -y -loglevel error -f lavfi -i "color=c=0x140d0a:s=1920x1080:r=$FPS:d=3" -loop 1 -t 3 -i Assets/_Project/UI/Logo/echo-chamber-logo.png \
  -filter_complex "[1]scale=w='900*(1+0.04*t/3)':h=-1:eval=frame,format=rgba,fade=in:st=0.15:d=0.5:alpha=1[l];[0][l]overlay=x=(W-w)/2:y=(H-h)/2-70:eval=frame,vignette=PI/4,format=yuv420p" \
  -c:v libx264 -crf 14 -r $FPS "$B/seg/13_title.mp4"

ls "$B"/seg/*.mp4 | sort | sed "s|^$B/seg/|file 'seg/|; s|$|'|" > "$B/concat.txt"
ffmpeg -nostdin -y -loglevel error -f concat -safe 0 -i "$B/concat.txt" -c copy "$B/cut.mp4"

# --- cards over the cut -----------------------------------------------------------------------
# card start end
OVER=( "t1 0.3 1.9" "t2 6.15 7.95" "t3 8.25 9.95" "t4 10.15 12.9" "t5 20.5 22.95" "t6 23.1 25.4" "tag 27.6 29.9" "foot 27.9 29.9" )
INPUTS=(-i "$B/cut.mp4")
FILTER=""
LAST="[0:v]"
i=1
for o in "${OVER[@]}"; do
  set -- $o
  INPUTS+=(-loop 1 -framerate $FPS -t 30 -i "$B/cards/$1.png")
  fo=$(echo "$3 - 0.3" | bc)
  FILTER+="[$i:v]format=rgba,fade=in:st=$2:d=0.3:alpha=1,fade=out:st=$fo:d=0.3:alpha=1[c$i];"
  FILTER+="${LAST}[c$i]overlay=shortest=1[v$i];"
  LAST="[v$i]"
  i=$((i+1))
done
FILTER+="${LAST}fade=out:st=29.4:d=0.6,format=yuv420p[vout]"

# --- music ------------------------------------------------------------------------------------
python3 docs/videos/promo_music.py "$B/music_raw.wav"
ffmpeg -nostdin -y -loglevel error -i "$B/music_raw.wav" \
  -af "aecho=0.8:0.6:60|130:0.25|0.15,acompressor=threshold=-18dB:ratio=3:attack=10:release=200,loudnorm=I=-14:TP=-1.0,afade=out:st=29.0:d=1.0" -ar 48000 \
  "$B/music.wav"

ffmpeg -nostdin -y -loglevel error "${INPUTS[@]}" -i "$B/music.wav" -filter_complex "$FILTER" -map "[vout]" -map "$i:a" \
  -c:v libx264 -crf 16 -preset slow -pix_fmt yuv420p -c:a aac -b:a 256k -t 30 -movflags +faststart "$B/echo_chamber_promo.mp4"
echo "done: $B/echo_chamber_promo.mp4"
