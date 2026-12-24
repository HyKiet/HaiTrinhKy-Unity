#!/usr/bin/env bash
# Build bản Windows bằng Editor đang mở, rồi mở thử file .exe vài giây và đọc log của nó.
#   bash .claude/skills/build-windows/build.sh
cd "$(dirname "$0")/../../.." || exit 1
RA=Builds/HaiTrinhKy_Windows; EXE=$RA/HaiTrinhKy.exe; LOG=Logs/chay-thu-exe.log
export UNITY_PROJECT_PATH="$(pwd -W 2>/dev/null || pwd)"
u() { unity command "$@" --format json 2>/dev/null; }
hong() { echo "HỎNG: $*"; exit 1; }

TT=$(u editor status) || hong "không thấy Editor. Mở project bằng Unity rồi chạy lại."
grep -q '"playMode":"stopped"' <<<"$TT" || hong "Editor đang Play. Dừng Play rồi chạy lại."

echo "1. Build vào $RA"
KQ=$(u build run --target StandaloneWindows64 --output-path "$EXE" --confirm true) || { echo "$KQ"; hong "không bắt đầu được build"; }
for _ in $(seq 280); do
  S=$(u build status); grep -qE '"status": ?"(completed|refused)"' <<<"$S" && break; sleep 2
done
grep -qE '"result": ?"Succeeded"' <<<"$S" || { head -c 3000 <<<"$S"; hong "build"; }
u editor save_project >/dev/null   # build để lại thay đổi tạm trong ProjectSettings, lưu lại là hết
echo "   xong, $(du -sh "$RA" | cut -f1)"

printf '@start "" "%%~dp0HaiTrinhKy_Windows\\HaiTrinhKy.exe" -vao ch2\r\n' > Builds/Choi-thu-Chuong-2.bat   # cho nhóm thử, không gửi người chơi

echo "2. Mở thử 10 giây"
"$EXE" -screen-fullscreen 0 -screen-width 1280 -screen-height 720 -logFile "$LOG" >/dev/null 2>&1 & P=$!
sleep 10; kill -0 $P 2>/dev/null || hong "game tự tắt, xem $LOG"
kill $P
grep -nE 'Exception|^Error|Crash' "$LOG" && hong "log của game có lỗi, xem $LOG"
echo "ĐẠT. Gửi người khác: nén cả thư mục $RA, trừ thư mục con có chữ ButDontShipIt."
