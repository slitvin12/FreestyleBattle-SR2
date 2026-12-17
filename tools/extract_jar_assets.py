import io
import os
import shutil
import zipfile

JAR_PATH = r"c:\Users\litvi\Downloads\Telegram Desktop\FreestyleBattle-1.0.0.jar"
USER_DATA_DIR = r"D:\SteamLibrary\steamapps\common\Slime Rancher 2\UserData\FreestyleBattle"


def ensure_dir(path: str):
    os.makedirs(path, exist_ok=True)


def extract_prefix(z: zipfile.ZipFile, prefix: str, out_dir: str):
    ensure_dir(out_dir)
    count = 0
    for info in z.infolist():
        if info.is_dir():
            continue
        if not info.filename.startswith(prefix):
            continue
        rel = info.filename[len(prefix):].lstrip("/")
        if not rel:
            continue
        dest = os.path.join(out_dir, rel.replace("/", os.sep))
        ensure_dir(os.path.dirname(dest))
        with z.open(info) as src, open(dest, "wb") as dst:
            shutil.copyfileobj(src, dst)
        count += 1
    return count


def extract_nested_model(z: zipfile.ZipFile, zip_entry: str, out_dir: str):
    ensure_dir(out_dir)
    data = z.read(zip_entry)
    with zipfile.ZipFile(io.BytesIO(data)) as mz:
        names = [i.filename for i in mz.infolist() if not i.is_dir()]
        top_dirs = {n.split("/", 1)[0] for n in names if "/" in n}
        strip_prefix = ""
        if len(top_dirs) == 1:
            strip_prefix = next(iter(top_dirs)) + "/"
        count = 0
        for info in mz.infolist():
            if info.is_dir():
                continue
            rel = info.filename
            if strip_prefix and rel.startswith(strip_prefix):
                rel = rel[len(strip_prefix):]
            if not rel:
                continue
            dest = os.path.join(out_dir, rel.replace("/", os.sep))
            ensure_dir(os.path.dirname(dest))
            with mz.open(info) as src, open(dest, "wb") as dst:
                shutil.copyfileobj(src, dst)
            count += 1
    return count


def main():
    if not os.path.exists(JAR_PATH):
        raise FileNotFoundError(f"JAR not found: {JAR_PATH}")

    ensure_dir(USER_DATA_DIR)
    with zipfile.ZipFile(JAR_PATH, "r") as z:
        n_beats = extract_prefix(z, "assets/freestyle/beats/", os.path.join(USER_DATA_DIR, "beats"))
        n_sounds = extract_prefix(z, "assets/freestyle/sounds/judge/", os.path.join(USER_DATA_DIR, "sounds"))
        n_rhymes = extract_prefix(z, "assets/freestyle/rhymes/", os.path.join(USER_DATA_DIR, "rhymes"))
        n_gui = extract_prefix(z, "assets/freestyle/textures/gui/", os.path.join(USER_DATA_DIR, "gui"))
        n_natives = extract_prefix(z, "freestyle-vosk/natives/win32-x86-64/", os.path.join(USER_DATA_DIR, "vosk", "natives"))
        n_ru = extract_nested_model(z, "freestyle-vosk/vosk-model-small-ru-0.22.zip", os.path.join(USER_DATA_DIR, "vosk", "models", "ru"))
        n_en = extract_nested_model(z, "freestyle-vosk/vosk-model-small-en-us-0.15.zip", os.path.join(USER_DATA_DIR, "vosk", "models", "en"))

    print(
        f"Extracted to {USER_DATA_DIR}: beats={n_beats}, sounds={n_sounds}, "
        f"rhymes={n_rhymes}, gui={n_gui}, natives={n_natives}, vosk_ru={n_ru}, vosk_en={n_en}"
    )


if __name__ == "__main__":
    main()
