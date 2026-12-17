"""SUPER FAST Pong!: makes the goal sounds (#PONG-GOAL-SFX1, #PONG-GOAL-SFX2).

Original sounds synthesized here (sine / triangle waves with soft bell-like decays), so there is no licence to worry about.
Run from anywhere:  python Tools/make_goal_sfx.py
Writes Assets/Sounds/Goal - <Name>.wav (44.1 kHz, 16-bit, mono), each normalized to the same loudness (LOUDNESS).
Only the .wav files are rewritten; their .meta files (and so their GUIDs and the scene's references) stay.

(2026-12-17 #PONG-GOAL-SFX2) Leo: the first three (square waves at -9 dBFS) were far too loud and harsh. They are kept as
"Goal - ... (Not Used).wav"; their recipe is in git (commit 0d66a89). These are soft: no square waves, every note dies
away by itself, about 11 dB quieter (softer than the intro's Yooo).
"""
import math
import os
import struct
import wave

RATE = 44100
LOUDNESS = 0.10  # RMS of every goal sound (-20 dBFS): softer than the intro's Yooo (-16.7 dB), far under the Boing
PEAK_MAX = 0.50  # never above -6 dBFS
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "Assets", "Sounds")


def note(name):
    """Frequency of a note such as C5 or G#4."""
    names = {"C": 0, "C#": 1, "D": 2, "D#": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "G#": 8, "A": 9, "A#": 10, "B": 11}
    pitch, octave = name[:-1], int(name[-1])
    semitones = names[pitch] + 12 * (octave + 1) - 69  # A4 = 69
    return 440.0 * 2 ** (semitones / 12.0)


def sine(phase):
    return math.sin(2 * math.pi * phase)


def triangle(phase):
    p = phase % 1.0
    return 4 * p - 1 if p < 0.5 else 3 - 4 * p


def bell(freq, seconds, decay, partials=((1, 1.0),), wave_fn=sine, attack=0.003):
    """A struck note: a few partials (multiple, level) that die away exponentially (decay = seconds to fall to ~37%)."""
    n = int(RATE * seconds)
    out = []
    for i in range(n):
        t = i / RATE
        env = min(1.0, t / attack) * math.exp(-t / decay)
        tail = min(1.0, (n - i) / (RATE * 0.01))  # last 10 ms to zero: no click
        out.append(sum(level * wave_fn(freq * mult * t) for mult, level in partials) * env * tail)
    return out


def place(track, sound, at):
    """Mixes sound into track starting at `at` seconds."""
    start = int(RATE * at)
    need = start + len(sound)
    if len(track) < need:
        track.extend([0.0] * (need - len(track)))
    for i, s in enumerate(sound):
        track[start + i] += s
    return track


def soften(samples, amount=0.35):
    """A gentle one-pole low-pass: takes the edge off the highs."""
    out, y = [], 0.0
    for s in samples:
        y += amount * (s - y)
        out.append(y)
    return out


def write(name, samples):
    rms = math.sqrt(sum(s * s for s in samples) / len(samples)) or 1.0
    top = max(abs(s) for s in samples) or 1.0
    k = min(LOUDNESS / rms, PEAK_MAX / top)
    data = b"".join(struct.pack("<h", int(max(-1, min(1, s * k)) * 32767)) for s in samples)
    path = os.path.normpath(os.path.join(OUT, "Goal - " + name + ".wav"))
    with wave.open(path, "wb") as w:
        w.setnchannels(1)
        w.setsampwidth(2)
        w.setframerate(RATE)
        w.writeframes(data)
    print("%-48s %.2f s" % (path, len(samples) / RATE))


BELL = ((1, 1.0), (2.0, 0.25), (3.0, 0.08))
MARIMBA = ((1, 1.0), (4.0, 0.12))


def soft_chime():
    """Two bell notes, a fifth apart (G5 then D6), ringing out."""
    s = place([], bell(note("G5"), 0.9, 0.22, BELL), 0.0)
    s = place(s, bell(note("D6"), 1.0, 0.30, BELL), 0.11)
    return soften(s)


def marimba_up():
    """Three wooden notes up (C5 E5 G5), short and round."""
    s = []
    for i, n in enumerate(("C5", "E5", "G5")):
        s = place(s, bell(note(n), 0.45, 0.09 if i < 2 else 0.16, MARIMBA), i * 0.085)
    return soften(s, 0.3)


def coin():
    """Two quick triangle notes, low then high (A5 then E6), the second one rings a little."""
    s = place([], bell(note("A5"), 0.12, 0.05, wave_fn=triangle), 0.0)
    s = place(s, bell(note("E6"), 0.55, 0.14, wave_fn=triangle), 0.075)
    return soften(s, 0.25)


def warm_pluck():
    """One low, round note (C4 with its octave), like a soft pluck: the quietest choice."""
    return soften(bell(note("C4"), 0.7, 0.16, ((1, 1.0), (2.0, 0.35))), 0.4)


if __name__ == "__main__":
    write("Soft Chime", soft_chime())
    write("Marimba Up", marimba_up())
    write("Coin", coin())
    write("Warm Pluck", warm_pluck())
