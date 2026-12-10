"""Çekimlerdeki aksiyon anlarını bulur (hızlı kesme için hangi saniyede ne patlıyor).

Kullanım (repo kökünden):  python -I Tools/Trailer/hareket.py [--klasor=<klasör>] [çekim ...]
Her <klasor>/ham*/<çekim>_master.mp4 için ardışık kare farkını ölçer (ffmpeg tblend + signalstats, 320 px). Sonuç önbelleğe
yazılır (<klasor>/hareket/<ham>_<çekim>.txt; video değişmediyse yeniden ölçülmez) ve her çekim için şunları yazar:
  tepe: ortalamanın 2,2 katını aşan yerel en büyük anlar (sn ve güç; büyük değer = patlama / ekran değişimi)
  0,5 sn pencerelerde ortalama hareket (düşük = sakin tarla, kesilecek yer)
"""
import glob
import os
import re
import shutil
import subprocess
import sys

TOOLS = os.path.dirname(os.path.abspath(__file__))
REPO = os.path.dirname(os.path.dirname(TOOLS))
# Videolar repo dışında durur (kullanıcı, 10 Aralık 2026: GitHub push boyut sınırı): Desktop\Games\Erigone-Medya\Fragman-<tarih>.
MEDIA = os.path.join(os.path.dirname(os.path.dirname(REPO)), "Erigone-Medya")
DEFAULT_FOLDER = os.path.join(MEDIA, "Fragman-20261210")
FFMPEG = shutil.which("ffmpeg") or r"C:\Users\User\Desktop\JamVideo\tools\ffmpeg-9.0.2-essentials_build\bin\ffmpeg.exe"


def measure(video, cache):
    if not os.path.exists(cache) or os.path.getmtime(cache) < os.path.getmtime(video):
        os.makedirs(os.path.dirname(cache), exist_ok=True)
        rel = os.path.relpath(cache, os.path.dirname(video)).replace("\\", "/")
        subprocess.run([FFMPEG, "-v", "error", "-i", os.path.basename(video), "-vf",
                        f"scale=320:-1,tblend=all_mode=difference,signalstats,metadata=print:key=lavfi.signalstats.YAVG:file={rel}",
                        "-f", "null", "-"], check=True, cwd=os.path.dirname(video))
    values, t = [], None
    for line in open(cache):
        m = re.search(r"pts_time:([\d.]+)", line)
        if m:
            t = float(m.group(1))
        m = re.search(r"YAVG=([\d.]+)", line)
        if m and t is not None:
            values.append((t, float(m.group(1))))
    return values


def main():
    folder = os.path.abspath(next((a.split("=", 1)[1] for a in sys.argv if a.startswith("--klasor=")), DEFAULT_FOLDER))
    wanted = [a for a in sys.argv[1:] if not a.startswith("--")]
    for video in sorted(glob.glob(os.path.join(folder, "ham*", "*_master.mp4"))):
        shot = os.path.basename(video)[:-len("_master.mp4")]
        if wanted and shot not in wanted:
            continue
        ham = os.path.basename(os.path.dirname(video))
        values = measure(video, os.path.join(folder, "hareket", f"{ham}_{shot}.txt"))
        if not values:
            continue
        mean = sum(v for _, v in values) / len(values)
        peaks = []
        for i in range(2, len(values) - 2):
            t, v = values[i]
            if v > max(2.2 * mean, 1.0) and v == max(x for _, x in values[i - 2:i + 3]):
                if not peaks or t - peaks[-1][0] > 0.25:
                    peaks.append((t, v))
        windows = {}
        for t, v in values:
            windows.setdefault(int(t * 2), []).append(v)
        print(f"{ham}/{shot}  ortalama {mean:.2f}  tepe: " + " ".join(f"{t:.2f}({v:.0f})" for t, v in peaks[:14]))
        print("    " + " ".join(f"{k / 2:.1f}:{sum(w) / len(w):.1f}" for k, w in sorted(windows.items())))


if __name__ == "__main__":
    main()
