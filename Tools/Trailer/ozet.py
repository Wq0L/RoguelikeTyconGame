"""Bir videonun her vuruşundan bir kare alıp tek bir özet görsele dizer (kurguyu izlemeden kontrol için).

Kullanım (repo kökünden):  python -I Tools/Trailer/ozet.py <video.mp4> [--sutun=10] [--genislik=320]
Çıktı: <video>_ozet.jpg (soldan sağa, yukarıdan aşağı; her kare bir vuruş = 60/145 sn, ilk kare 0,2. sn).
"""
import os
import shutil
import subprocess
import sys

FFMPEG = shutil.which("ffmpeg") or r"C:\Users\User\Desktop\JamVideo\tools\ffmpeg-9.0.2-essentials_build\bin\ffmpeg.exe"
FFPROBE = shutil.which("ffprobe") or FFMPEG.replace("ffmpeg.exe", "ffprobe.exe")
BEAT = 60.0 / 145.0


def arg(name, default):
    return next((a.split("=", 1)[1] for a in sys.argv if a.startswith(f"--{name}=")), default)


def main():
    pos = [a for a in sys.argv[1:] if not a.startswith("--")]
    if not pos:
        raise SystemExit(__doc__)
    video = os.path.abspath(pos[0])
    cols, width = int(arg("sutun", "10")), int(arg("genislik", "320"))
    duration = float(subprocess.run([FFPROBE, "-v", "error", "-show_entries", "format=duration", "-of", "csv=p=0", video],
                                    capture_output=True, text=True, check=True).stdout.strip())
    count = int((duration - 0.2) / BEAT) + 1
    rows = (count + cols - 1) // cols
    out = os.path.splitext(video)[0] + "_ozet.jpg"
    subprocess.run([FFMPEG, "-v", "error", "-y", "-ss", "0.2", "-i", video, "-vf",
                    f"fps=1/{BEAT:.6f},scale={width}:-1,tile={cols}x{rows}", "-frames:v", "1", out], check=True)
    print(f"{out}  ({count} kare, {cols}×{rows})")


if __name__ == "__main__":
    main()
