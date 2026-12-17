"""SUPER FAST Pong!: makes the goal sounds (#PONG-GOAL-SFX1).

Original 8-bit sounds synthesized here (square / triangle waves), so there is no licence to worry about.
Run from anywhere:  python Tools/make_goal_sfx.py
Writes Assets/Sounds/Goal - <Name>.wav (44.1 kHz, 16-bit, mono), each normalized to the same loudness (RMS, see LOUDNESS).
Only the .wav files are rewritten; their .meta files (and so their GUIDs and the scene's references) stay.
"""
import math
import os
import struct
import wave

RATE = 44100
LOUDNESS = 0.35  # RMS of every goal sound (-9 dBFS): it stands out over the bounces, a little under the Boing
PEAK_MAX = 0.89  # never above -1 dBFS
HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, "..", "Assets", "Sounds")


def note(name):
    """Frequency of a note such as C5 or G#4."""
    names = {"C": 0, "C#": 1, "D": 2, "D#": 3, "E": 4, "F": 5, "F#": 6, "G": 7, "G#": 8, "A": 9, "A#": 10, "B": 11}
    pitch, octave = name[:-1], int(name[-1])
    semitones = names[pitch] + 12 * (octave + 1) - 69  # A4 = 69
    return 440.0 * 2 ** (semitones / 12.0)


def square(phase, duty=0.5):
    return 1.0 if (phase % 1.0) < duty else -1.0


def triangle(phase):
    p = phase % 1.0
    return 4 * p - 1 if p < 0.5 else 3 - 4 * p


def tone(freq_start, seconds, wave_fn, freq_end=None, attack=0.004, release=0.03, vibrato=0.0):
    """One note: a pitch (sliding to freq_end if given), a short attack and a release so it never clicks."""
    n = int(RATE * seconds)
    out, phase = [], 0.0
    for i in range(n):
        t = i / n
        f = freq_start if freq_end is None else freq_start * (freq_end / freq_start) ** t
        if vibrato:
            f *= 1 + vibrato * math.sin(2 * math.pi * 18 * i / RATE)
        phase += f / RATE
        env = min(1.0, i / max(1, RATE * attack)) * min(1.0, (n - i) / max(1, RATE * release))
        out.append(wave_fn(phase) * env)
    return out


def silence(seconds):
    return [0.0] * int(RATE * seconds)


def mix_echo(samples, delay=0.09, gain=0.35):
    d = int(RATE * delay)
    out = samples + [0.0] * d
    for i, s in enumerate(samples):
        out[i + d] += s * gain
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
    print("%-40s %.2f s" % (path, len(samples) / RATE))


def arcade_jingle():
    """C5 E5 G5 quick, then C6 held: a classic arcade 'you scored'."""
    s = []
    for n in ("C5", "E5", "G5"):
        s += tone(note(n), 0.07, square)
    s += tone(note("C6"), 0.32, lambda p: square(p, 0.25), release=0.22, vibrato=0.006)
    return mix_echo(s)


def double_blip():
    """Two high triangle blips, the second one higher, each sliding up a little."""
    s = tone(note("E6"), 0.09, triangle, freq_end=note("G6"), release=0.05)
    s += silence(0.05)
    s += tone(note("B6"), 0.16, triangle, freq_end=note("E7"), release=0.12)
    return mix_echo(s, 0.07, 0.3)


def sweep_up():
    """A square sweep up an octave and a half, then a short sparkle: 'point!'."""
    s = tone(note("C4"), 0.28, lambda p: square(p, 0.4), freq_end=note("G5"), release=0.02)
    for n in ("G5", "C6", "G5", "C6"):
        s += tone(note(n), 0.045, lambda p: square(p, 0.25), release=0.01)
    s += tone(note("E6"), 0.18, lambda p: square(p, 0.25), release=0.15)
    return s


if __name__ == "__main__":
    write("Arcade Jingle", arcade_jingle())
    write("Double Blip", double_blip())
    write("Sweep Up", sweep_up())
