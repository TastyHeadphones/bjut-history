"""Generate the 2020s sound layer. See the README for the voice model."""
from sound import (ROOT, BANK, RATE, band, time, space, pitch, level, save, add, attack, noise, np, json)
from pathlib import Path
import argparse


def urban():
    t = time(23.5)
    street = .08*noise(t, 75, 290) + .029*noise(t, 270, 1300)
    y = np.column_stack([street, street])
    # A passing electric drive, tyres, then a double bicycle bell.
    for start, side in [(1, -.52), (14, .56)]:
        u = time(8)
        shift = 1/(1+np.exp(-(u-4)*2))
        whine = pitch(np.cumsum(1-.12*shift)/RATE, 636)
        add(y, start, (.24*noise(u, 82, 550)+.039*whine+.046*noise(u, 680, 3200))
            * np.exp(-.29*(u-4)**2), pan=side)
    for start in [9, 9.27]:
        u = time(2)
        add(y, start, attack(u, .004)*np.exp(-u*3.2) *
            (.29*pitch(u, 1435)+.18*pitch(u, 1441)+.105*pitch(u, 2852)), pan=.42)
    save('Avenue', level(y, .087), .36)
    t = time(5)
    tap = np.zeros_like(t)
    for offset in [.3, .44, 1.72, 2.06, 2.21, 3.03, 3.11, 3.32, 3.66]:
        u = time(.16)
        add(tap, offset, (noise(u, 320, 1120)+.6*noise(u, 2000, 2900))*np.exp(-u*42))
    save('Keyboard', level(space(tap, .53, .01, .4), .044))


def record(folder):
    import sherpa_onnx as onnx
    def path(name):
        return str(folder / name)
    model = onnx.OfflineTtsKokoroModelConfig(
        model=path("model.onnx"), voices=path("voices.bin"), tokens=path("tokens.txt"),
        data_dir=path("espeak-ng-data"), lexicon=path("lexicon-zh.txt"), lang="zh")
    voice = onnx.OfflineTts(onnx.OfflineTtsConfig(model=onnx.OfflineTtsModelConfig(
        kokoro=model, num_threads=3)))
    for line in json.loads((ROOT / "Archive.json").read_text())["messages"]:
        speech = voice.generate(line['caption'][0], sid=50, speed=1.02)
        assert speech.sample_rate == RATE
        t = time(len(speech.samples)/RATE + 2.1)
        y = np.zeros_like(t)
        for start, f in [(.09, 739.99), (.26, 987.76), (.51, 1174.66)]:
            u = time(.9)
            add(y, start, pitch(u, f)*attack(u, .013)*np.exp(-u*4.8), .106)
        add(y, .94, level(np.array(speech.samples), .153))
        direct = band(np.tanh(y*2.5), 175, 6100, 3)
        save(line['clip']+'Horn', level(direct, .128), .044)
        save(line['clip']+'Return', level(space(band(direct, 200, 2220), 1.1, .067, .72), .094))


if __name__ == '__main__':
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--model', type=Path)
    options = parser.parse_args()
    BANK.mkdir(exist_ok=True)
    urban()
    if options.model:
        record(options.model)
