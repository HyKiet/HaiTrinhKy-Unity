#!/usr/bin/env bash
# Đóng bản chơi thử gửi nhóm: game dừng ở cuối một màn, lưu riêng, không gửi nhật ký. Ra file .zip trong Builds/.
#   bash .claude/skills/build-windows/ban-thu.sh ch2        build lại rồi đóng
#   bash .claude/skills/build-windows/ban-thu.sh ch2 co-san  dùng bản build đã có trong Builds/HaiTrinhKy_Windows
cd "$(dirname "$0")/../../.." || exit 1
MAN=${1:-ch2}; NGUON=Builds/HaiTrinhKy_Windows; TEN=HaiTrinhKy_ChoiThu; RA=Builds/$TEN
[ "$2" = co-san ] || bash .claude/skills/build-windows/build.sh || exit 1
rm -rf "$RA" "$RA.zip"; mkdir -p "$RA" && cp -r "$NGUON"/. "$RA"/ && rm -rf "$RA"/*ButDontShipIt* "$RA"/*DoNotShip* || exit 1
SA=$RA/HaiTrinhKy_Data/StreamingAssets; mkdir -p "$SA"; rm -f "$SA/supabase.json"; printf '{"dungSau":"%s"}\n' "$MAN" > "$SA/ban-thu.json"
cp .claude/skills/build-windows/doc-truoc-khi-choi.txt "$RA/DOC-TRUOC-KHI-CHOI.txt"
(cd Builds && powershell -NoProfile -Command "Compress-Archive -Path '$TEN' -DestinationPath '$TEN.zip' -CompressionLevel Optimal") || { echo "HỎNG: nén"; exit 1; }
echo "ĐẠT. $RA.zip, $(du -h "$RA.zip" | cut -f1), dừng sau $MAN"
