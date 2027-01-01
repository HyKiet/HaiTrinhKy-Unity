# Chương 3 · Văn khố và dựng bia

## Xem trong game

Trong Unity, chọn **Hải Trình Ký → Chơi thử → Chương 3 → Cả màn**. Muốn xem từng cảnh, chọn hoạt động 1, 2, 3 hoặc 4 trong cùng menu. Bàn và đạo cụ được gắn khi chơi. Chế độ chỉnh sửa cảnh vẫn hiện hình cũ.

| Nguồn Blender | Sản phẩm trong Assets/HaiTrinhKy | Nơi dùng |
| --- | --- | --- |
| VanKho.blend | UI/BanVanKho.png | Nền bàn hồ sơ 3A và 3C |
| VanKho.blend | Resources/VanKho/DauVanKho.fbx | Con dấu trên đảo |
| HanhTrinh1956.blend | Resources/VanKho/{XuongGo,PhaoCo,RanNgam}.fbx | Xuồng, cờ đánh dấu bãi và đá ngầm |
| HanhTrinh1956.blend | Resources/VanKho/{DaiThu,NumDai}.fbx | Máy thu và núm xoay cho cảnh tháng 4/1975 |
| ChiTietCh3.blend | Resources/VanKho/{MayChu3,Quat3,CanhQuat3,DongHo3}.fbx | Bàn đánh máy và đồng hồ trong phòng văn khố |
| ChiTietCh3.blend | Resources/VanKho/{PhongBa3,MuongBien3,SaoBien3,MaiCheo3,ChoiDa3}.fbx | Bãi cát, xuồng và bàn chế tác bia |
| ChiTietCh3.blend | Resources/VanKho/{BanChungCu3,Ghim3}.fbx | Bàn điều tra và ghim đồng |
| CheTacBia.blend | Resources/VanKho/{Bia1956,ChuBia}.fbx | Thân bia và chữ trên mặt đá |
| CheTacBia.blend | Resources/VanKho/{BanDuc,DucDa,BanMai}.fbx | Bàn kê, đục và bàn mài |
| DungBia.blend | Resources/VanKho/BeDa.fbx | Bệ đá |
| DungBia.blend | Resources/VanKho/DoNghe.fbx | Dây thừng và ván gỗ |
| DungBia.blend | Resources/VanKho/VoGo.fbx | Vồ động, tâm tại đầu vồ |
| DungBia.blend | Resources/VanKho/DayCoc.fbx | Hàng cọc căng dây |
| CanhDao.blend | Resources/VanKho/{DuaBien,BuiHoa,DaCat,Soi,MaiBat}.fbx | Cây, đá và mái che trên đảo |
| CuaBien.blend | Resources/VanKho/CuaBien.fbx | Cua chạy ngang trên cát và trốn sau nhát vồ đầu tiên |

## Bổ sung cho đảo và phim kết

Dựng lại năm mẫu trong `DaoVaDai.blend` bằng `blender -b --factory-startup --python-exit-code 1 -P Tools/dung-dao-va-dai.py`. San hô nằm sát mép nước. Tập giấy đi cùng ngăn kéo. Vòng núm và mặt đồng hồ gắn trên máy thu. Lá cờ trên cột đồng được Unity tạo bằng lưới động.

Khi kiểm tra, nhìn hai tay người chèo ở đầu và cuối nhịp. Lên bãi rồi đi bộ để xem dấu chân và bọt biển. Mở ngăn kéo để xem các bìa hồ sơ. Ở bảng chứng cứ, dùng nút Lật hồ sơ để đọc mặt sau rồi kéo dây. Hiệu ứng nổi mô phỏng giấy dập theo tông màu bản đồ gốc, không cung cấp số liệu địa hình. Khi bắt được tín hiệu, xem hết đoạn cận cảnh cờ rồi thử lại với nút bỏ qua.

## Màn chuyển cảnh

Chương 3 dùng chung sóng nước `SongPhu` với Chương 1 và 2. Khi nước phủ kín màn hình, `Game.ChuyenCanh3.cs` đổi cảnh và đặt máy quay. Khi nước rút hết, phim bắt đầu chạy và người chơi có thể thao tác. Các bước gọt, mài, khắc vẫn nối nhau bằng chuyển động máy quay.

Khi chơi thử, kiểm tra cả lối vào từ nhật ký và lối vào trực tiếp. Quan sát lúc lên xuồng, vào bàn bản đồ và mở phim tháng 4. Giấy, HUD và phụ đề cần nhường chỗ cho sóng. Thử cả xem và bỏ qua trang tưởng niệm trước khi tới trang kết.

## Chỉnh sửa

- Bàn rộng 1920 × 1080. Chừa vùng nỉ giữa cho giấy, bảng luật và nút do Unity vẽ. Giữ nét cắt cạnh, gỗ nâu, xanh rêu và đỏ son.
- Khi xuất lại từ Blender, đưa riêng model cần xuất về gốc, giữ trục đứng và điểm đặt chân. Trong file nguồn, các model được xếp cách nhau để dễ xem. Con dấu trên bàn có tỉ lệ trang trí, xuất FBX với scale 1 và rotation 0.
- Giữ màu đỉnh sRGB. Unity dùng vật liệu M_MauDinh của game. Bệ có mặt đóng dấu ở độ cao 0,45 và mặt đặt bia ở 0,95 so với gốc. Con dấu cao khoảng 1,41.
- Vị trí cây và đạo cụ trong game do `Scripts/Chuong/DungBia.Canh.cs` và `Chuong3.cs` điều khiển. Khi sửa vồ, giữ đầu vồ dài 0,896 và cán nằm dọc trục X.
- Khi sửa bia, giữ hai vai vát trùng đường bao trong `PhoiDa.cs`. Tâm đục nằm ở mũi. Unity tạo mảnh đá, mặt nhám và rãnh số 1956 trong `DungBia.MatDa.cs`. Phần chữ Blender dùng tên đảo và số hiệu từ `RULES_1956`. Đây là tạo hình minh họa cho trò chơi.
- Mũi xuồng hướng theo trục −Y của Blender. Tọa độ luồng, vị trí đá và độ rộng cửa vào bãi nằm trong `LuongXuong`. Hai núm máy thu dùng chung mẫu có tâm ở trục xoay. Vị trí của chúng và khung hiển thị dạng sóng nằm trong `ThangTu1975.Dai.cs`.
- Khi sửa cua, giữ các tên Mai, CangT, CangP, ChanA, ChanB và tâm xoay từng càng. Cua có hai nhóm chân chuyển động luân phiên.
- Có thể tái tạo từ thư mục dự án với Blender 5.2 bằng các lệnh dưới đây. Mỗi lệnh ghi lại file nguồn tương ứng và sản phẩm xuất. Sao lưu chỉnh sửa tay trước khi chạy. Các script sau dùng các hàm chung của script thứ nhất.

```powershell
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-van-kho.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-be-bia.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-che-tac-bia.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-hanh-trinh-1956.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-chi-tiet-ch3.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-canh-van-kho.py
blender -b --factory-startup --python-exit-code 1 -P Tools/dung-cua-bien.py
```

## Kiểm tra tương tác

1. **Phục chế công văn.** Mang tập hồ sơ tới bàn. Kéo sáu mảnh giấy vào khung giữa bàn. Rê chuột lên mảnh và dùng Q, E hoặc chuột phải để xoay. Thử đặt ngược một mảnh rồi xoay lại. Miết keo theo hai đường ngang và một đường dọc. Sau khi ghép xong, soi và duyệt công văn. Để kiểm tra nhánh sửa sai, duyệt cả bốn tờ ở 3A.
2. **Lái xuồng.** Bẻ lái bằng A/D hoặc giữ chuột về phía muốn đi. W tăng tốc, S giảm tốc. Nhấn Cách khi lời nhắc chuyển xanh để chèo mạnh. Thử giữ S trong lúc tăng tốc. Thử va đá, sau đó đi tiếp qua hai phao cờ vàng. Khi vào bờ, máy quay chuyển sang nhân vật đi bộ.
3. **Chế tác bia.** Đi tới hòm gỗ và bấm E. Kéo dọc vạch vàng để gọt phôi, chà vùng sẫm rồi khắc theo nét cam. Giữ chuột đứng yên để kiểm tra tiến độ không tăng. Với bàn phím, di chuyển dụng cụ bằng WASD hoặc phím mũi tên và giữ Cách để tì xuống.
4. **Dựng bia.** Quét sạch các vụn đá. Kéo từ nút đỏ tới điểm vàng quanh bốn góc và quay lại điểm đầu. Nhả tay giữa chừng rồi kéo tiếp từ nút đỏ. Bấm E vác bia đến bệ. Nếu hồ sơ có sai sót, sửa xong quay về hòm và lấy lại bia đã khắc. Kéo hoặc dùng phím mũi tên để giữ bọt nước ở giữa trong 0,8 giây. Thử lệch khỏi tâm ngay trước khi thanh đầy. Đóng dấu, nhấc vồ trên ván, nhấp bia khi kim vào vùng xanh ba lần. Cũng có thể dùng phím Cách.
5. **In bản dập.** Kéo cuộn giấy xuống hết bia. Giữ chuột và chà túi mực lên giấy, rồi kéo mép dưới lên trên. Sau đoạn phim, mở Sổ Hải Trình bằng Tab. Bản dập hiện ở trang trái khi đã hoàn thành 3B. Các bản lưu cũ đã qua 3B cũng mở được hiện vật này.
6. **Nối chứng cứ.** Sau khi kiểm tra công văn ở 3C, kéo từ bản dập tới năm, rồi kéo từ năm tới quần đảo và tỉnh. Thử nối sai rồi tra cứu và nối lại. Hai văn bản kế tiếp dùng cùng thao tác. Hoàn thành ba lượt để mở phần căn bản đồ.
7. **Dò sóng.** Kéo núm trái để chỉnh tần số, núm phải để chỉnh pha. Cũng có thể dùng A/D và hai phím mũi tên ngang. Giữ hai sóng khớp trong một giây để mở phim năm lá cờ. Thử bấm xem nhanh và kiểm tra đủ năm cờ trên sa bàn.

Đạo cụ, bản dập và thao tác dò sóng là minh họa phục vụ trò chơi. Dữ liệu tên đảo, năm, tỉnh và số hiệu lấy theo hồ sơ của dự án. Không thêm tài liệu lịch sử hay thay đổi số thẻ sưu tập.
