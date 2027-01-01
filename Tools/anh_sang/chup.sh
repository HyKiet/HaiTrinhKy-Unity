#!/usr/bin/env bash
# Chụp bộ góc máy cố định (và đo ms mỗi khung) vào Temp/anh_sang/<tên>.
#   bash Tools/anh_sang/chup.sh <tên> [lọc cảnh, cách bằng phẩy] [số khung đo] [mức đồ họa 0..2] [giu: để nguyên Play cho lần sau]
cd "$(dirname "$0")/../.." || exit 1
export UNITY_PROJECT_PATH="$(pwd -W 2>/dev/null || pwd)"; u() { unity command "$@" --format json 2>/dev/null; }
mkdir -p Temp/anh_sang; printf '%s\n%s\n%s\n%s\n' "$1" "$2" "${3:-0}" "$4" > Temp/anh_sang/lenh.txt
if ! u editor status | grep -q '"playMode":"playing"'; then
  u scene open --path Assets/HaiTrinhKy/Scenes/Game.unity >/dev/null || { echo "không mở được cảnh"; exit 1; }
  u editor set_auto_tick >/dev/null; u editor.playmode set_run_in_background >/dev/null
  u script eval --code 'HTK.PhienChoi.ThuMucThu = System.IO.Path.GetFullPath("Temp/bot2"); System.IO.Directory.CreateDirectory("Temp/bot2"); return 0;' >/dev/null
  u editor.playmode start >/dev/null; unity status --until-ready --project-path "$UNITY_PROJECT_PATH" >/dev/null 2>&1; sleep 2
elif u script eval --code 'return UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;' | grep -q 1B; then
  u script eval --code 'UnityEngine.SceneManagement.SceneManager.LoadScene("Game"); return 0;' >/dev/null; sleep 2
fi
u console clear >/dev/null
don() { [ "$GIU" = giu ] && return; u editor.playmode stop >/dev/null; u editor.playmode set_run_in_background --enabled false >/dev/null; u editor set_auto_tick --enabled false >/dev/null; }
GIU=$5; trap don EXIT
K=$(unity command script eval --file Tools/anh_sang/chup.cs 2>&1); grep -q "đang chụp" <<<"$K" || { echo "$K"; exit 1; }
for _ in $(seq 60); do L=$(u console get --tail 30 | grep -oE '\[ANHSANG\] [^"]*'); [ -n "$L" ] && break; sleep 1; done; echo "${L:-quá giờ}"
