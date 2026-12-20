#!/usr/bin/env bash
# gszip.sh — берёт самый свежий GoldenSilk-*.zip из загрузок, распаковывает, собирает и ставит мод.
# Использование:  sh gszip.sh              (игра в стандартной папке Steam)
#                 sh gszip.sh "/путь/к/игре"
#                 sh gszip.sh "/путь/к/игре" ~/где/архив.zip
# Исходники каждой версии остаются в ~/GoldenSilk/<версия>, последняя — ещё и в ~/GoldenSilk/current.
if [ -z "$BASH_VERSION" ]; then exec bash "$0" "$@"; fi   # "sh gszip.sh" тоже работает
set -euo pipefail

GAME_DIR="${1:-$HOME/.local/share/Steam/steamapps/common/Hollow Knight Silksong}"
ZIP="${2:-}"
SRC_ROOT="$HOME/GoldenSilk"

say()  { printf '\033[1;35m[gszip]\033[0m %s\n' "$*"; }
fail() { printf '\033[1;31m[gszip] %s\033[0m\n' "$*" >&2; exit 1; }

# --- 1. найти архив
if [ -z "$ZIP" ]; then
    DIRS=("$HOME/Downloads" "$HOME/Загрузки")
    if command -v xdg-user-dir >/dev/null 2>&1; then DIRS=("$(xdg-user-dir DOWNLOAD)" "${DIRS[@]}"); fi
    ZIP="$( { for d in "${DIRS[@]}"; do
                # архив с исходниками (GoldenSilk-x.y.z-source.zip) важнее готового релиза без build.sh
                if [ -d "$d" ]; then find "$d" -maxdepth 1 -type f -name 'GoldenSilk-*.zip' ! -name 'GoldenSilk-*-source*.zip' -printf '%T@ %p\n' | awk '{ $1 = $1 - 1000000000; print }'; find "$d" -maxdepth 1 -type f -name 'GoldenSilk-*-source*.zip' -printf '%T@ %p\n'; fi
            done; } 2>/dev/null | sort -rn | head -n1 | cut -d' ' -f2- || true)"
fi
[ -n "$ZIP" ] && [ -f "$ZIP" ] || fail "не нашла GoldenSilk-*.zip в загрузках (или укажи путь вторым аргументом)"
say "архив: $ZIP"

[ -d "$GAME_DIR" ] || fail "нет папки игры: $GAME_DIR (укажи путь первым аргументом)"
command -v dotnet >/dev/null 2>&1 || fail "не найден dotnet (нужен .NET SDK: sudo pacman -S dotnet-sdk)"

# --- 2. распаковать во временную папку
TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
if command -v unzip >/dev/null 2>&1; then unzip -q "$ZIP" -d "$TMP"
elif command -v bsdtar >/dev/null 2>&1; then bsdtar -xf "$ZIP" -C "$TMP"
elif command -v python3 >/dev/null 2>&1; then python3 -m zipfile -e "$ZIP" "$TMP"
else fail "нечем распаковать zip (поставь unzip)"; fi

BUILD="$(find "$TMP" -type f -name build.sh -path '*/GoldenSilk/build.sh' | head -n1)"
[ -n "$BUILD" ] || fail "в архиве нет GoldenSilk/build.sh"
PKG="$(dirname "$(dirname "$BUILD")")"          # папка GoldenSilk-x.y.z
NAME="$(basename "$PKG")"

# --- 3. положить исходники в ~/GoldenSilk/<версия>
mkdir -p "$SRC_ROOT"
rm -rf "${SRC_ROOT:?}/$NAME"
cp -r "$PKG" "$SRC_ROOT/$NAME"
ln -sfn "$SRC_ROOT/$NAME" "$SRC_ROOT/current"
say "исходники: $SRC_ROOT/$NAME"

# --- 4. собрать и установить (chmod не нужен — запускаем через bash)
bash "$SRC_ROOT/$NAME/GoldenSilk/build.sh" "$GAME_DIR"
say "готово ♡ версия $NAME установлена"
