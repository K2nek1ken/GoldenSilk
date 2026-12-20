#!/usr/bin/env bash
# Сборка и установка GoldenSilk. Использование: ./build.sh ["/путь/к/игре"]
# Мод ставится в BepInEx/plugins/GoldenSilk (папка создаётся, если её нет).
set -e
GAME_DIR="${1:-$HOME/.local/share/Steam/steamapps/common/Hollow Knight Silksong}"
cd "$(dirname "$0")"
dotnet build -c Release -p:GameDir="$GAME_DIR"

DEST="$GAME_DIR/BepInEx/plugins/GoldenSilk"
mkdir -p "$DEST" "$DEST/needolin" "$DEST/hud"
cp bin/Release/netstandard2.1/GoldenSilk.dll "$DEST/"
cp notes.*.txt "$DEST/"
cp -n needolin/README.txt "$DEST/needolin/" 2>/dev/null || true
cp -n hud/README.txt "$DEST/hud/" 2>/dev/null || true

# старая копия прямо в plugins мешает: BepInEx загрузил бы мод дважды
if [ -f "$GAME_DIR/BepInEx/plugins/GoldenSilk.dll" ]; then
    mv "$GAME_DIR/BepInEx/plugins/GoldenSilk.dll" "$GAME_DIR/BepInEx/plugins/GoldenSilk.dll.old"
    echo "Старая копия переименована: BepInEx/plugins/GoldenSilk.dll.old (можно удалить)"
fi
echo "Готово: $DEST/GoldenSilk.dll"
