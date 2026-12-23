#!/usr/bin/env bash
# Kiểm tra project trong Editor đang mở: biên dịch -> test -> bot chơi trọn 1B -> lỗi console.
#   bash .claude/skills/kiem-tra/kiem-tra.sh          đầy đủ
#   bash .claude/skills/kiem-tra/kiem-tra.sh nhanh    chỉ biên dịch và test
cd "$(dirname "$0")/../../.." || exit 1
CANH=Assets/HaiTrinhKy/Scenes/Ch1B_DaoHoangSa.unity
export UNITY_PROJECT_PATH="$(pwd -W 2>/dev/null || pwd)"
u() { unity command "$@" --format json 2>/dev/null; }
hong() { echo "HỎNG: $*"; exit 1; }

TT=$(u editor status) || hong "không thấy Editor. Mở project bằng Unity rồi chạy lại (đang mở mà vẫn báo: chạy 'unity status', có thể là Safe Mode vì lỗi biên dịch)."
grep -q '"playMode":"stopped"' <<<"$TT" || hong "Editor đang Play. Có thể có người đang chơi; dừng Play rồi chạy lại."
grep -q '"sceneDirty":false' <<<"$TT" || hong "cảnh đang mở có thay đổi chưa lưu. Lưu hoặc bỏ thay đổi rồi chạy lại."

echo "1. Biên dịch"
BD=$(unity recompile --format json 2>/dev/null) || { echo "$BD"; hong "lỗi biên dịch"; }

echo "2. Test"
T=$(u test run --mode editor); MA=$?
DAT=$(grep -c '"status":"Passed"' <<<"$T"); TONG=$(grep -c '"fullName"' <<<"$T")
echo "   $DAT/$TONG đạt"
[ $MA = 0 ] && [ "$TONG" -gt 0 ] && [ "$DAT" = "$TONG" ] || { grep -v '"status":"Passed"' <<<"$T"; hong "test"; }
[ "$1" = nhanh ] && { echo "ĐẠT (nhanh, chưa chơi thử)"; exit 0; }

echo "3. Bot chơi 1B (tua nhanh 4 lần)"
don() { u editor.playmode stop >/dev/null; u editor.playmode set_run_in_background --enabled false >/dev/null; u editor set_auto_tick --enabled false >/dev/null; }
trap don EXIT
u scene open --path "$CANH" >/dev/null || hong "không mở được $CANH"
u console clear >/dev/null
u editor set_auto_tick >/dev/null; u editor.playmode set_run_in_background >/dev/null
u editor.playmode start >/dev/null || hong "không vào được Play"
unity status --until-ready --project-path "$UNITY_PROJECT_PATH" >/dev/null 2>&1
khung() { u script eval --code 'return UnityEngine.Application.isPlaying ? UnityEngine.Time.frameCount : 0;' | grep -oE '[0-9]+' | head -1; }
A=$(khung); sleep 1; B=$(khung)
[ "${B:-0}" -gt "${A:-0}" ] || hong "game đứng hình ở khung ${B:-?} (máy đang khóa màn hình?)"
u script eval --file .claude/skills/kiem-tra/choi-thu-1b.cs >/dev/null || hong "bot không chạy: thử lại lệnh 'unity command script eval --file .claude/skills/kiem-tra/choi-thu-1b.cs' để xem lỗi"
for _ in $(seq 90); do
  LOG=$(u console get --tail 200 | grep -oE '\[BOT\] [^"]*'); grep -q 'KET QUA' <<<"$LOG" && break; sleep 2
done
sed 's/^/   /' <<<"$LOG"

echo "4. Console"
LOI=$(u console get --tail 20 --level error)
grep -q '"entries":\[\]' <<<"$LOI" || { echo "$LOI"; hong "console có lỗi"; }
grep -q 'KET QUA: DAT' <<<"$LOG" || hong "bot chưa chơi được tới cuối"
echo "ĐẠT. Ảnh: Screenshots/bot_*.png"
