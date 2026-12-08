"""Synthesises the 30 s promo soundtrack (no samples, no third-party audio).

Usage: python3 promo_music.py out.wav
The cue times follow the edit in build_promo.sh (CUES below).
"""
import math
import random
import struct
import sys
import wave

RATE = 44100
LENGTH = 30.0
N = int(RATE * LENGTH)
TAU = 2 * math.pi
random.seed(7)

# edit points (seconds), shared with build_promo.sh
CUES = {
    "reveal": 2.0,       # room appears
    "phone": 6.0,        # phone rings
    "montage": 13.0,     # fast cuts start
    "cut": 15.6,         # black, silence
    "blinds": 16.4,      # blinds go up: first hit
    "street": 20.0,      # street drone shot: second hit
    "title": 27.0,       # logo: last hit
}

L = [0.0] * N
R = [0.0] * N


def add(i, v, pan=0.0):
    if 0 <= i < N:
        L[i] += v * (1 - pan) * 0.5 * 2 ** 0.5
        R[i] += v * (1 + pan) * 0.5 * 2 ** 0.5


def env_ar(t, a, d):
    if t < 0:
        return 0.0
    if t < a:
        return t / a
    return math.exp(-(t - a) / d)


def drone():
    """Low A with a fifth, slowly opening, from the reveal to the cut and back louder after the blinds."""
    freqs = [(55.0, 1.0), (82.41, 0.55), (110.0, 0.35), (164.8, 0.12)]
    for i in range(N):
        t = i / RATE
        if t < 0.5:
            continue
        if t < CUES["cut"]:
            g = min(1.0, (t - 0.5) / 6.0) * (0.35 + 0.25 * (t / CUES["cut"]))
        elif t < CUES["blinds"]:
            g = 0.0
        elif t < CUES["title"]:
            g = 0.75
        else:
            g = 0.75 * math.exp(-(t - CUES["title"]) / 1.2)
        if g <= 0:
            continue
        wob = 1 + 0.002 * math.sin(TAU * 0.13 * t)
        v = 0.0
        for f, a in freqs:
            ph = TAU * f * wob * t
            v += a * (math.sin(ph) + 0.3 * math.sin(2 * ph) + 0.12 * math.sin(3 * ph))
        add(i, v * g * 0.09, 0.15 * math.sin(TAU * 0.07 * t))


def kick(t0, amp=1.0):
    for k in range(int(0.45 * RATE)):
        t = k / RATE
        f = 48 + 90 * math.exp(-t * 28)
        v = math.sin(TAU * f * t - 3.0 * math.exp(-t * 28)) * math.exp(-t * 7)
        add(int(t0 * RATE) + k, v * 0.55 * amp)


def ping(t0, amp=0.5, pan=0.0, pitch=1.0):
    """Phone notification: two quick bell tones."""
    for n, (dt, f) in enumerate([(0.0, 1760.0), (0.09, 2637.0)]):
        start = int((t0 + dt) * RATE)
        for k in range(int(0.9 * RATE)):
            t = k / RATE
            e = env_ar(t, 0.003, 0.18)
            v = (math.sin(TAU * f * pitch * t) + 0.25 * math.sin(TAU * f * pitch * 2.01 * t)) * e
            add(start + k, v * amp * 0.22, pan)


def phone_bell(t0, seconds):
    """Same bell as PhoneView.MakeBell in the game: double burst, then silence."""
    for k in range(int(seconds * RATE)):
        t = k / RATE
        c = t % 2.0
        if not (c < 0.4 or 0.5 <= c < 0.9):
            continue
        hammer = (c * 22.0) % 1.0
        e = math.exp(-hammer * 3.0)
        v = (math.sin(TAU * 1180 * t) + 0.6 * math.sin(TAU * 1530 * t)) * e
        fade = min(1.0, (seconds - t) / 0.3)
        add(int(t0 * RATE) + k, v * 0.12 * fade, -0.3)


def braam(t0, amp=1.0, length=3.5):
    """Big low brass-like hit: detuned saws, soft-clipped, long tail."""
    voices = [41.2, 41.5, 55.0, 55.3, 82.4, 110.0]
    for k in range(int(length * RATE)):
        t = k / RATE
        e = env_ar(t, 0.04, length * 0.33)
        v = 0.0
        for f in voices:
            ph = (f * t) % 1.0
            v += (2 * ph - 1)
        v = math.tanh(v * 0.55) * e
        # sub thump
        v += math.sin(TAU * 36 * t) * math.exp(-t * 3) * 0.8
        add(int(t0 * RATE) + k, v * 0.32 * amp)


def riser(t0, t1):
    """Noise and a rising tone that build up to the cut."""
    prev = 0.0
    for i in range(int(t0 * RATE), int(t1 * RATE)):
        t = (i / RATE - t0) / (t1 - t0)
        g = t ** 2.2
        n = random.uniform(-1, 1)
        a = 0.02 + 0.5 * t
        prev = prev + a * (n - prev)
        f = 200 + 1400 * t ** 2
        tone = math.sin(TAU * f * (i / RATE))
        add(i, (prev * 0.35 + tone * 0.08) * g, random.uniform(-0.3, 0.3))


def tick(t0, amp=0.25, pan=0.0):
    for k in range(int(0.05 * RATE)):
        t = k / RATE
        v = random.uniform(-1, 1) * math.exp(-t * 160) + math.sin(TAU * 3200 * t) * math.exp(-t * 90) * 0.5
        add(int(t0 * RATE) + k, v * amp * 0.35, pan)


def pad(t0, t1, chords, beat):
    """Slow minor chords under the street shots."""
    per = (t1 - t0) / len(chords)
    for c, notes in enumerate(chords):
        s = t0 + c * per
        for k in range(int((per + 1.5) * RATE)):
            t = k / RATE
            e = min(1.0, t / 0.6) * (math.exp(-(t - per) / 0.7) if t > per else 1.0)
            v = 0.0
            for f in notes:
                v += math.sin(TAU * f * t) + 0.3 * math.sin(TAU * f * 2.003 * t)
            add(int(s * RATE) + k, v * e * 0.035, 0.2 * math.sin(TAU * 0.2 * t))
    # music-box arpeggio on top, eighth notes
    t = t0
    step = beat / 2
    idx = 0
    while t < t1:
        notes = chords[min(len(chords) - 1, int((t - t0) / per))]
        f = notes[idx % len(notes)] * 4
        for k in range(int(0.6 * RATE)):
            tt = k / RATE
            v = math.sin(TAU * f * tt) * math.exp(-tt * 6)
            add(int(t * RATE) + k, v * 0.05, -0.4 if idx % 2 else 0.4)
        idx += 1
        t += step


def build():
    drone()
    ping(0.35, 0.6)
    # heartbeat from the reveal, speeding up through the montage
    t = CUES["reveal"]
    gap = 1.0
    while t < CUES["cut"] - 0.1:
        kick(t, 0.6 + 0.4 * (t / CUES["cut"]))
        if t > CUES["montage"] - 2:
            gap = max(0.22, gap * 0.82)
        t += gap
    phone_bell(CUES["phone"], 2.0)
    # notifications pile up from the feed shot to the cut
    t = 8.2
    gap = 1.1
    while t < CUES["cut"] - 0.05:
        ping(t, 0.35 + 0.3 * (t / CUES["cut"]), random.uniform(-0.8, 0.8), random.choice([1.0, 1.122, 0.891, 1.335]))
        gap = max(0.07, gap * 0.8)
        t += gap
    riser(CUES["montage"] - 1.0, CUES["cut"])
    braam(CUES["blinds"], 1.0, 4.0)
    # clock ticks while the blinds go up
    t = CUES["blinds"] + 0.5
    while t < CUES["street"] - 0.1:
        tick(t, 0.5)
        t += 0.5
    braam(CUES["street"], 1.1, 4.0)
    beat = 0.5
    pad(CUES["street"], CUES["title"], [[110.0, 130.8, 164.8], [87.3, 110.0, 130.8], [130.8, 164.8, 196.0], [98.0, 123.5, 146.8]], beat)
    t = CUES["street"]
    while t < CUES["title"] - 0.1:
        kick(t, 0.8)
        t += beat * 2
    braam(CUES["title"], 1.25, 3.0)
    ping(CUES["title"] + 1.6, 0.45, 0.0, 0.891)


def write(path):
    peak = max(max(abs(x) for x in L), max(abs(x) for x in R)) or 1.0
    g = 0.89 / peak
    with wave.open(path, "wb") as w:
        w.setnchannels(2)
        w.setsampwidth(2)
        w.setframerate(RATE)
        frames = bytearray()
        for i in range(N):
            frames += struct.pack("<hh", int(L[i] * g * 32767), int(R[i] * g * 32767))
        w.writeframes(bytes(frames))


if __name__ == "__main__":
    build()
    write(sys.argv[1] if len(sys.argv) > 1 else "promo_music.wav")
