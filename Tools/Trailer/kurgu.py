"""Erigone fragman kurgusu: kesme listesinden (EDL) müziğe oturan video.

Kullanım (repo kökünden):
    python -I Tools/Trailer/kurgu.py <edl> <çıktı_adı> [--klasor=<klasör>] [--efekt] [--onizleme] [--logo=8]

- <edl>: Tools/Trailer/edl/<ad>.txt (ya da tam yol). Satır: çekim  kaynakta_başlangıç_sn  vuruş  [hız]; '#' sonrası yorum.
  Bir vuruş 60/145 sn (RoundMusic 145 BPM). Yarım vuruş (0.5) en hızlı kesme.
- Çekimler --klasor altındaki ham*/ klasörlerinde <çekim>_master.mp4 (SteamTrailerShots.cs, 2560×1440, 60 kare/sn).
  Aynı çekim birden çok ham klasöründe varsa adı en büyük olan (en yeni) kullanılır.
- Çıktı: <klasor>/<çıktı_adı>.mp4 (1920×1080, 60 kare/sn, H.264 NVENC + AAC, −15 LUFS, tepe ≤ −1 dBFS).
- Ses: yalnız müzik (kullanıcı kararı, 10 Aralık 2026). --efekt oyunun kısa seslerini patlama / tık anlarına ekler.
- Son: onaylı kapsül görseli vuruşla "çarpar" (--logo=<vuruş>, varsayılan 9).
Müzik: Assets/Resources/Music/RoundMusic.wav (nene, "Boss Battle #3", CC0; Docs/ThirdParty-Licenses.md). Belge: Docs/Fragman-Altyapisi.md
"""
import glob
import os
import shutil
import subprocess
import sys

TOOLS = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(TOOLS))
# Videolar repo dışında durur (kullanıcı, 10 Aralık 2026: GitHub push boyut sınırı): Desktop\Games\Erigone-Medya\Fragman-<tarih>.
MEDIA = os.path.join(os.path.dirname(os.path.dirname(REPO)), "Erigone-Medya")
DEFAULT_FOLDER = os.path.join(MEDIA, "Fragman-20261210")
FFMPEG = shutil.which("ffmpeg") or r"C:\Users\User\Desktop\JamVideo\tools\ffmpeg-9.0.2-essentials_build\bin\ffmpeg.exe"
MUSIC = os.path.join(REPO, "Assets", "Resources", "Music", "RoundMusic.wav")
END_ART = os.path.join(REPO, "output", "Steam-Approved-20261114", "PNG", "main_1232x706.png")
SFX = {
    "thump": os.path.join(REPO, "Assets", "Art", "LateGame", "CritBurst", "CritBurstThump.wav"),       # proje içinde özgün
    "hit": os.path.join(REPO, "Assets", "Audio", "Generated", "cartoon-roguelike-hit-v7.wav"),        # kullanıcının ürettiği
    "click": os.path.join(REPO, "Assets", "3D Assets", "Kenney UI", "Sounds", "click-a.ogg"),         # Kenney, CC0
}
BPM = 145.0
BEAT = 60.0 / BPM
NAVY = "0x13162e"

# --efekt: kaynak klipte sesin düşeceği anlar (sn). Patlama paketi (b*) 0,30'da vurur; arayüz basışları SteamTrailerShots'taki kareler.
EVENTS = {
    "b1close": [(0.30, "thump")], "b2elec": [(0.30, "thump")], "b3frost": [(0.30, "thump")], "b4sand": [(0.30, "thump")],
    "b5wide": [(0.30, "thump")], "b6wide2": [(0.30, "thump")], "b7dense7": [(0.30, "thump")], "b8late": [(0.30, "thump")],
    "b9hud": [(0.30, "thump")], "b11small": [(0.30, "thump")], "b12huge": [(0.30, "thump")], "t1hook": [(0.27, "thump")],
    "t14climax": [(4.42, "thump")], "t15clear": [(1.02, "thump"), (3.10, "hit")],
    "t3card": [(3.05, "click")], "t5shop": [(1.15, "click"), (2.75, "click")], "t5land": [(0.42, "hit")],
    "t6fast": [(0.35 + i * 0.48, "click") for i in range(6)], "t7mid": [(2.84, "thump")], "t18reward": [(3.10, "click")],
}


def arg(name, default=None):
    return next((a.split("=", 1)[1] for a in sys.argv if a.startswith(f"--{name}=")), default)


def load_edl(path):
    if not os.path.exists(path):
        path = os.path.join(TOOLS, "edl", path if path.endswith(".txt") else path + ".txt")
    shots = []
    for line in open(path, encoding="utf-8"):
        line = line.split("#", 1)[0].strip()
        if line.startswith("!"):
            # Müzik yönergesi: "!nefes" … "!nefes" arası müzik alçak geçiren süzgeçten geçer ve biraz kısılır ("boğuk" nefes
            # bölümü); bitişte süzgeç vuruşla açılır (düşüş). Yalnız müziğe uygulanır, görüntüye dokunmaz.
            shots.append(("!", line[1:].strip(), 0.0, 1.0, ()))
        elif line:
            # çekim  başlangıç  vuruş  [hız] [etki …]
            # başlangıç "0.33@1": kaynakta 0,33. saniyedeki olay (patlamanın tepesi, tık) kesmenin 1. vuruşuna düşer.
            # etkiler: zoom (kesme %8 yakından başlar, 0,3 sn'de oturur: vuruşa darbe), flash (beyazdan açılış: düşüş anı),
            #          itme (kesme boyunca %5 yavaş yakınlaşma: sakin sahne)
            p = line.split()
            rest = p[3:]
            speed = float(rest[0]) if rest and rest[0].replace(".", "", 1).isdigit() else 1.0
            effects = tuple(r for r in rest if not r.replace(".", "", 1).isdigit())
            if "@" in p[1]:
                hit, at = p[1].split("@")
                start = float(hit) - float(at) * BEAT * speed
            else:
                start = float(p[1])
            shots.append((p[0], max(0.0, start), float(p[2]), speed, effects))
    return shots


def find(folder, shot):
    found = sorted(glob.glob(os.path.join(folder, "ham*", shot + "_master.mp4")))
    if not found:
        raise SystemExit("eksik çekim: " + shot)
    # ham, ham2, … ham10: sayısal sıra (en yeni en sonda).
    def order(p):
        d = os.path.basename(os.path.dirname(p))[3:]
        return int(d) if d.isdigit() else 1
    return max(found, key=order)


def run(edl, name):
    folder = os.path.abspath(arg("klasor", DEFAULT_FOLDER))
    use_sfx = "--efekt" in sys.argv
    preview = "--onizleme" in sys.argv
    end_beats = float(arg("logo", "9"))
    entries = load_edl(edl)
    shots = [e for e in entries if e[0] != "!"]
    breaths, open_at = [], None
    t = 0.0
    for shot, start, beats, speed, _ in entries:
        if shot == "!":
            if start == "nefes":
                if open_at is None: open_at = t
                else: breaths.append((open_at, t)); open_at = None
            continue
        t += beats * BEAT
    inputs, parts, labels, hits = [], [], [], []
    t = 0.0
    for i, (shot, start, beats, speed, effects) in enumerate(shots):
        dur = beats * BEAT
        src = dur * speed
        inputs += ["-i", find(folder, shot)]
        base = f"[{i}:v]trim=start={start:.4f}:duration={src:.4f},setpts=(PTS-STARTPTS)/{speed},fps=60"
        zoom = None
        if "zoom" in effects:
            zoom = "1+0.08*pow(max(0,1-t/0.3),2)"   # tırnak içinde virgül kaçışsız (logo kartındaki gibi)
        elif "itme" in effects:
            zoom = f"1+0.05*t/{dur:.4f}"
        flash = f",fade=t=in:st=0:d=0.12:color=white" if "flash" in effects else ""
        if zoom:
            # Değişken boy ölçek + sabit tuvale ortalı bindirme (logo kartındaki yol): çıktı her karede 1920×1080 kalır.
            parts.append(
                f"color=c=black:s=1920x1080:r=60:d={dur:.4f}[zb{i}];"
                f"{base},scale=w='trunc(1920*({zoom})/2)*2':h='trunc(1080*({zoom})/2)*2':eval=frame:flags=lanczos[zs{i}];"
                f"[zb{i}][zs{i}]overlay=(W-w)/2:(H-h)/2:eval=frame:shortest=1,format=yuv420p{flash},setsar=1[v{i}]")
        else:
            parts.append(f"{base},scale=1920:1080:flags=lanczos,format=yuv420p{flash},setsar=1[v{i}]")
        labels.append(f"[v{i}]")
        for at, kind in (EVENTS.get(shot, []) if use_sfx else []):
            if start <= at < start + src:
                hits.append((t + (at - start) / speed, kind))
        t += dur
    n = len(shots)
    end = end_beats * BEAT
    inputs += ["-loop", "1", "-framerate", "60", "-t", f"{end:.4f}", "-i", END_ART]
    parts.append(
        f"color=c={NAVY}:s=1920x1080:r=60:d={end:.4f}[bg];"
        f"[{n}:v]format=rgba,scale=w='1720*(1+0.18*max(0,1-t/0.18))':h=-1:eval=frame:flags=lanczos[art];"
        f"[bg][art]overlay=(W-w)/2:(H-h)/2:eval=frame,format=yuv420p,setsar=1[v{n}]")
    labels.append(f"[v{n}]")
    if use_sfx:
        hits.append((t, "thump"))
    total = t + end
    parts.append("".join(labels) + f"concat=n={n + 1}:v=1:a=0,fade=t=out:st={total - 0.5:.4f}:d=0.5[vout]")
    m = n + 1
    inputs += ["-t", f"{total:.4f}", "-i", MUSIC]
    breath = "".join(f"lowpass=f=650:p=2:enable='between(t,{a:.4f},{b:.4f})',volume=0.72:enable='between(t,{a:.4f},{b:.4f})',"
                     for a, b in breaths)
    parts.append(f"[{m}:a]{breath}volume={0.8 if use_sfx else 1.0},afade=t=out:st={total - 1.6:.4f}:d=1.6[mus]")
    mix = ["[mus]"]
    if hits:
        index = {}
        for kind, path in SFX.items():
            index[kind] = m + 1 + len(index)
            inputs += ["-i", path]
        counts = {}
        for _, kind in hits:
            counts[kind] = counts.get(kind, 0) + 1
        for kind, c in counts.items():
            outs = "".join(f"[{kind}{j}]" for j in range(c))
            parts.append(f"[{index[kind]}:a]aformat=sample_rates=44100:channel_layouts=stereo,asplit={c}{outs}")
        used = {}
        for k, (at, kind) in enumerate(hits):
            j = used.get(kind, 0); used[kind] = j + 1
            ms = int(round(at * 1000))
            parts.append(f"[{kind}{j}]volume={ {'thump': 1.6, 'hit': 1.1, 'click': 0.9}[kind] },adelay={ms}|{ms}[s{k}]")
            mix.append(f"[s{k}]")
    parts.append("".join(mix) + f"amix=inputs={len(mix)}:normalize=0:duration=first,"
                 "loudnorm=I=-14:TP=-1.5:LRA=9,alimiter=limit=0.7:level=false[aout]")
    graph_path = os.path.join(folder, "_graph.txt")
    open(graph_path, "w", encoding="utf-8").write(";".join(parts))
    out = os.path.join(folder, name + ".mp4")
    quality = ["-cq", "30"] if preview else ["-cq", "18"]
    cmd = [FFMPEG, "-y", "-v", "error"] + inputs + ["-/filter_complex", graph_path, "-map", "[vout]", "-map", "[aout]",
           "-c:v", "h264_nvenc", "-preset", "p7", "-rc", "vbr", "-b:v", "0"] + quality + \
          ["-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "256k", "-movflags", "+faststart", out]
    subprocess.run(cmd, check=True)
    print(f"{out}  ({total:.2f} sn, {total / BEAT:.1f} vuruş, {n} kesme, {len(hits)} efekt"
          + "".join(f", nefes {a:.1f}–{b:.1f} sn" for a, b in breaths) + ")")


if __name__ == "__main__":
    pos = [a for a in sys.argv[1:] if not a.startswith("--")]
    if len(pos) < 2:
        raise SystemExit(__doc__)
    run(pos[0], pos[1])
