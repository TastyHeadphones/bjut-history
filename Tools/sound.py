"""Render the original sound bank for Pingleyuan. Only the Ogg files ship.

Run with uv as in the README. For speech, pass --model pointing at the
extracted sherpa-onnx kokoro-multi-lang-v1_1 directory. Without that argument
the existing broadcasts are left alone. No downloaded recordings are needed.
"""
import argparse
import json
from pathlib import Path

import numpy as np
import soundfile as sf
from scipy import signal

ROOT = Path(__file__).resolve().parents[1] / "Assets/Resources"
BANK = ROOT / "Sound"
RATE = 24000
TAU = np.pi * 2
rng = np.random.default_rng(196010)
rand = rng.uniform


def time(seconds):
    return np.arange(round(seconds * RATE)) / RATE


def pitch(t, hz):
    return np.sin(TAU * hz * t)


def attack(t, seconds):
    return np.minimum(1, t / seconds)


def band(y, lo, hi, poles=2):
    return signal.sosfilt(signal.butter(poles, [lo, hi], btype="bandpass",
                                      fs=RATE, output="sos"), y)


def noise(t, lo, hi):
    y = band(rng.standard_normal(len(t)), lo, hi)
    return y / y.std()


def level(y, rms):
    return y * min(rms / np.sqrt(np.mean(y**2)), .80 / np.max(np.abs(y)))


def save(name, y, fade=.028):
    # Keep the ends quiet through AAC priming and sample-rate conversion.
    edge = np.sin(np.linspace(0, np.pi / 2, round(fade * RATE)))**2
    y[:len(edge)].T[:] *= edge
    y[-len(edge):].T[:] *= edge[::-1]
    assert np.isfinite(y).all() and abs(y).max() < .98, (name, abs(y).max())
    sf.write(BANK / (name + ".ogg"), y, RATE, subtype="VORBIS", compression_level=.38)


def add(y, at, sample, gain=1, pan=0):
    i = round(at * RATE)
    src = sample[:len(y)-i] * gain
    if y.ndim == 2:
        src = src[:, None] * np.sqrt([1-pan, 1+pan])
    y[i:i+len(src)] += src


def space(y, decay, delay, wet, cutoff=3800):
    """Stereo early reflections and a diffuse, darker exponential tail."""
    t = time(decay)
    result = []
    for ear in [-1, 1]:
        ir = noise(t, 130, cutoff) * np.exp(-6.9*t/decay) * attack(t, .03)
        ir *= .64 / np.linalg.norm(ir)
        for d, a in ((.013, .64), (.037, .46), (.073, .32), (.154, .23)):
            ir[round(RATE * d * (1+ear*.065))] += a
        reflected = signal.fftconvolve(y, ir)
        out = y.copy()
        add(out, delay, band(reflected, 135, cutoff), wet)
        result.append(out)
    return np.column_stack(result)


def metal(t, hz, life=1):
    # Two slightly different vibration frequencies for each mode of the bell.
    ring = np.zeros_like(t)
    for ratio, amp, seconds in [(0.501, .39, 1.24), (1, .87, 1.76), (1.206, .31, 1.35),
                                (1.493, .27, .85), (2.01, .29, .72), (2.701, .16, .49),
                                (3.94, .118, .23), (5.12, .077, .11)]:
        f = hz * ratio
        ring += amp * (pitch(t, f) + .57 * pitch(t, f*1.0019)) * np.exp(-t/(life*seconds))
    return ring * attack(t, .003) + noise(t, 880, 6200) * .28 * np.exp(-170*t)


def bells():
    # The short double call travels across the yard. A vibrating striker
    # gives the longer call a mechanical school-bell attack.
    for name, strikes, hz, life in [
        ("Yard", [0, 1.38], 584, 1.05),
        ("Recess", np.r_[np.arange(0, .78, .084), np.arange(1.31, 1.81, .084)], 884, .41)]:
        y = np.zeros_like(time(8.6))
        for s in strikes:
            add(y, .12+s, metal(time(7), hz*rand(.999, 1.001), life), rand(.76, 1))
            # Let the metal chatter at contact before the lower modes take over.
            u = time(.45)
            clapper = .84*noise(u, 1600, 4100)*np.exp(-83*u)
            for freq in (1361, 1678, 2364, 2980):
                clapper += .51*pitch(u, freq)*np.exp(-12*u)
            add(y, .12+s, clapper, .96)
        y = band(y, 220, 3400, 3)
        add(y, .235, y.copy(), .21)
        save(name, level(space(y, 2.5, .093, .82).mean(1), .044), .19)


def air():
    # Independent loop lengths prevent the clock, wind and canal from
    # falling into step. The distant fifth also underlies the crane notes.
    t = time(28.73)
    sky = []
    for side in [-1, 1]:
        gust = .69+.23*pitch(t, .083)+.14*pitch(t+.53*side, .193)+.09*pitch(t, .337)
        rustle = noise(t, 850, 5600) * (.11+.055*pitch(t+side, .23))
        low = noise(t, 59, 354)*.52 + noise(t, 329, 860)*.12
        wires = (.13*pitch(t, 146.83+side*.15)+.079*pitch(t, 220.1))*gust
        sky.append(gust*(low+rustle)+wires)
    save("Poplars", level(np.column_stack(sky), .026), .68)

    # A moving surface, with short rising resonances at the water's edge.
    t = time(14.79)
    water = np.column_stack([noise(t, 180, 2900), noise(t, 230, 3200)])*.096
    for _ in range(850):
        u = time(.115)
        f = rand(330, 1910)
        bubble = pitch(u, f*(1+u*rand(1, 4))) * np.exp(-u*rand(71, 210)) * attack(u, .001)
        at = rand(0, 14.71)
        add(water, at, bubble, rand(.03, .52)**2 * (1+np.sin(at*3.1)), rand(-1, 1))
    for _ in range(24):
        u = time(rand(.24, .89))
        ripple = noise(u, 450, 4200) * np.sin(np.pi*u/u[-1])**2
        add(water, rand(0, 14.6), ripple, rand(.03, .21), rand(-1, 1))
    save("Canal", level(water, .028), .35)

    t = time(16.37)
    grass = np.zeros((len(t), 2))
    for side, freq in [(-.64, 3987), (.17, 3598), (.83, 4145), (-.19, 2833)]:
        for start in np.arange(rand(0, 2), 15.8, rand(1.13, 2.64)):
            for k in range(rng.integers(2, 6)):
                u = time(.037)
                trill = pitch(u, freq*(.987+u*.8))*np.sin(np.pi*u/u[-1])**2
                add(grass, start+k*.059, trill, rand(.1, .75), side)
    save("Crickets", level(grass, .0067), .52)

    t = time(8.11)
    birds = np.zeros_like(t)
    for start, base in [(.2, 2300), (.76, 2100), (2.9, 3120), (5.55, 2160)]:
        for k in range(rng.integers(2, 5)):
            u = time(rand(.085, .166))
            bend = np.sin(np.pi*u/u[-1])
            hz = base + rand(-330, 210) + bend*rand(330, 1500)-u*4300
            call = np.sin(np.cumsum(hz)*TAU/RATE + .8*pitch(u, 49)) * np.abs(bend)**1.6
            add(birds, start+k*.168, call, rand(.24, 1))
    save("Sparrows", level(space(birds, 1.3, .064, .39).mean(1), .013))


def rooms():
    t = time(18)
    hum = (.74*pitch(t, 100)+.28*pitch(t, 150)+.22*pitch(t, 200)+.07*pitch(t, 600))
    room = .45*noise(t, 75, 400) + .095*noise(t, 500, 3300) + hum*(.77+.19*pitch(t,.5))
    # The mechanism keeps moving even though the hands are stuck.
    for j in range(18):
        u = time(.115)
        sound = noise(u, 870, 4900)+pitch(u, 1630-310*(j%2))*.62
        add(room, .312+j, sound*np.exp(-u*139), 2.95)
        add(room, .333+j, sound*np.exp(-u*202), 1.47)
    save("Lamps", level(space(room, .87, .016, .48), .022), .16)

    # Fragments of a breathy bamboo flute, separated by empty bars.
    tune = np.zeros_like(time(29.41))
    for start, f, length, slide in [
        (1.73, 587.33, .88, -.11), (2.66, 659.25, .46, -.03), (3.13, 739.99, 1.9, -.063),
        (6.12, 493.88, .92, .09), (7.32, 440, 2.1, -.041), (16.53, 369.99, 1.34, -.09),
        (18.01, 440, .67, -.078), (18.89, 587.33, 2.4, -.17), (22.81, 293.66, 2.88, .04)]:
        t = time(length)
        bend = 1 + slide*np.exp(-t*23) + .0046*pitch(t, 5.1)*attack(t, .51) - .009*(t/length)**5
        phase = TAU/RATE * np.cumsum(bend*f)
        tone = np.sin(phase)+.21*np.sin(phase*2)+.07*np.sin(phase*3)
        breath = noise(t, 820, 3880)*(.056+.24*np.exp(-20*t))
        add(tune, start, (tone+breath)*attack(t,.072)*(1-(t/length)**2)**1.5)
    add(tune, .43, tune.copy(), .29)
    save("FourTen", level(space(tune, 3.8, .127, 1.47, 2170), .023), .61)

    # A page, an eraser on slate and two enamel bowls, with different room tails.
    for name in ("Paper", "Slate", "Bowls"):
        y = np.zeros_like(time(5.3))
        if name == "Paper":
            for at in [.23, .56, 2.69]:
                u = time(rand(.26, .46))
                shape = np.sin(np.pi*u/u[-1])**2
                add(y, at, noise(u, 530, 6400)*shape*(.53+.18*pitch(u, 31)))
                add(y, at+.26, noise(u, 126, 920)*np.exp(-47*u), 1.45)
        if name == "Slate":
            for at in [.21,.43,.64,1.09,1.32,2.47,2.86,3.19]:
                t = time(rand(.103,.249))
                raw = noise(t, 900, 5600) + .28*pitch(t, rand(1280,2250)+t*630)
                add(y, at, raw*(1+.28*pitch(t, 68))*np.sin(np.pi*t/t[-1])**2, .59)
                add(y, at, noise(t, 280, 1700)*np.exp(-76*t), 1.5)
        if name == "Bowls":
            for at, f in [(.3, 1327), (.585, 1541), (1.97, 1064), (2.13, 1730), (3.5, 894)]:
                t = time(.68)
                clink = metal(t, f, .047) + noise(t, 230,1600)*np.exp(-t*81)
                add(y, at, clink, rand(.38, .93))
        save(name, level(space(y, 1.41, .034, .99), .017), .15)


def shoes():
    # Contact, weight, toe roll and loose debris. Four distinct takes per surface.
    for surface in ("Plank", "Gravel", "Grass", "Tile", "Stair"):
        for take in range(4):
            t = time(.63 if surface in ("Tile", "Stair") else .4)
            y = np.zeros_like(t)
            for at, force in [(.041, 1), (rand(.107,.167), rand(.27, .52))]:
                u = time(.238)
                fall = np.exp(-u*rand(27, 40))*attack(u,.007)
                sole = .46*noise(u, 57, 410)+.28*noise(u, 95, 680)+.53*pitch(u, rand(75,106)+38*np.exp(-u*39))
                add(y, at, fall*sole, force)
                if surface == "Plank":
                    for hz, a in [(118, .62),(218,.46),(374,.32),(702,.14)]:
                        add(y, at, a*pitch(u,hz*rand(.94,1.04))*np.exp(-u*rand(18,34)),force)
                    add(y, at, noise(u, 1230,4390)*np.exp(-u*108),force*.31)
                if surface in ("Tile", "Stair"):
                    edge = noise(u, 470, 3670)*np.exp(-u*130)*attack(u,.0019)
                    add(y, at, edge, .31*force)
                    add(y, at+.013, edge,.17*force)
                    if surface == "Stair":
                        add(y, at, pitch(u, 236)*np.exp(-u*36),.16*force)
            # A quieter scuff before contact and a cloth swish on lift.
            scuff = noise(t, 340, 2820) * (.48+.25*pitch(t,rand(16,31))+.18*pitch(t,42))
            y += scuff * (.13*np.exp(-((t-.039)/.019)**2)+.17*np.exp(-((t-rand(.136,.211))/.057)**2))
            if surface == "Gravel":
                for _ in range(62):
                    u = time(.017)
                    grit = (pitch(u, rand(720,4600)) + noise(u,590,4850)) * np.exp(-u*rand(220,612))
                    add(y, .023+rand(0,.237), grit, rand(.026,.195))
            if surface == "Grass":
                y *= .67
                rustle = noise(t, 520, 6080)*(.68+.36*pitch(t, 49)+.21*pitch(t, 13))
                y += .23*rustle*np.sin(np.pi*t/t[-1])**3
            pan = (-1 if take%2 else 1)*.14
            if surface in ("Tile", "Stair"):
                stair = surface == "Stair"
                out = space(y, 1.21 if stair else .78, .017, .69 if stair else .39)
            else:
                out = np.column_stack((y,y))
            out *= np.sqrt([1-pan,1+pan])
            save(surface+str(take), level(np.tanh(out), .036 if surface=="Grass" else .043), .016)


def broadcasts(folder):
    import sherpa_onnx as onnx
    def path(name):
        return str(folder / name)
    model = onnx.OfflineTtsKokoroModelConfig(
        model=path("model.onnx"), voices=path("voices.bin"), tokens=path("tokens.txt"),
        data_dir=path("espeak-ng-data"), lexicon=path("lexicon-zh.txt"), lang="zh")
    tts = onnx.OfflineTts(onnx.OfflineTtsConfig(model=onnx.OfflineTtsModelConfig(
        kokoro=model, num_threads=3)))
    for line in json.loads((ROOT / "Archive.json").read_text())["broadcasts"]:
        voice = tts.generate(line["caption"][0], sid=50, speed=.97)
        assert voice.sample_rate == RATE
        # Switch contact, tuning tones, microphone hiss and tape speed drift.
        t = time(len(voice.samples)/RATE + 2.58)
        y = np.zeros_like(t)
        add(y, 1.07, level(np.array(voice.samples), .17))
        for start, f in [(.19, 587.33), (.47, 739.99), (.69, 440.)]:
            u = time(.77)
            add(y, start, pitch(u, f)*attack(u, .017)*np.exp(-u*5.3), .134)
        for start in [.098, .141, t[-1]-1.38]:
            u = time(.144)
            add(y, start, noise(u, 175, 3520)*np.exp(-u*120), .134)
        window = attack(t, .125)*np.clip((t[-1]-1.35-t)*70, 0, 1)
        y += window*(.008*noise(t, 320, 4610)+.012*pitch(t, 150))
        warp = t+.00073*pitch(t,.606)+.00014*pitch(t, 3.75)+.000046*pitch(t,13.81)
        y = np.interp(warp, t, y)
        cone = band(y, 320, 3670, 3) + .48*band(y, 980, 1470)
        direct = band(np.tanh(cone*3.8), 230, 3780, 3)
        # The horn is a world source. Its reflection is a separate stereo pair,
        # so walls can suppress the direct signal without losing the words.
        echo = np.zeros_like(t)
        add(echo, .043, band(direct, 305, 1950, 3))
        add(echo, .211, band(direct, 360, 1390), .28)
        add(echo, .449, band(direct, 420, 1220), .12)
        save(line["clip"]+"Horn", level(direct, .132), .048)
        save(line["clip"]+"Return", level(space(echo, 1.36, .04, .64, 1770), .105), .048)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--model", type=Path)
    args = parser.parse_args()
    BANK.mkdir(exist_ok=True)
    bells()
    air()
    rooms()
    shoes()
    if args.model:
        broadcasts(args.model)
