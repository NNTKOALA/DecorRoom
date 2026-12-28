# Dev: Kéo sticker từ khay vào phòng (`drag-sticker`)

**Trạng thái: xong đợt 1 (gồm P-20 đến P-22, P-24) và đợt 2, đã chạy thử trong Unity Editor bằng cảm ứng giả lập.** Chưa thử trên máy Android. Các đợt 3-5 chưa làm. Trong Editor thử được bằng chuột ở Game view.

## 1. File đã tạo/sửa

Gốc: `Assets/_Project/`.

| File | Trách nhiệm |
|---|---|
| `Scripts/RoomDecor2D.asmdef`, `Scripts/Editor/RoomDecor2D.Editor.asmdef`, `Tests/EditMode/RoomDecor2D.Tests.EditMode.asmdef`, `Tests/PlayMode/RoomDecor2D.Tests.PlayMode.asmdef` | Assembly |
| `Scripts/Constant.cs`, `Scripts/GameStat.cs` | Hằng chung, thông số không thuộc mục 3.6 của spec |
| `Scripts/Data/DragStickerSettings.cs` | Tham số chỉnh trong Inspector. Đủ 5 tham số mục 3.6: thời gian giữ, ngưỡng, khoảng nổi (`liftOffsetDp`), khoảng tối thiểu, độ mờ khi sắp hủy (`cancelOpacity`) |
| `Scripts/Data/StickerDefinition.cs`, `StickerCatalog.cs`, `StickerMask.cs` | Dữ liệu sticker. `StickerMask` mới có khung phần nhìn thấy |
| `Scripts/Tray/TrayGesture.cs`, `TrayGestureState.cs` | Phân biệt chạm nhanh, cuộn, giữ và kéo |
| `Scripts/Tray/TrayGestureInput.cs` | Theo dõi ngón tay, đưa vào `TrayGesture`. Riêng trong Editor, bật mô phỏng cảm ứng từ chuột (`TouchSimulation`), bản build không có phần này |
| `Scripts/Tray/TrayScrollRect.cs`, `TrayPanel.cs`, `TrayItem.cs`, `StickerImageLoader.cs` | Khay, ô sticker, tải ảnh bằng Addressables |
| `Scripts/Tray/DragStickerController.cs` | Chạm nhanh thì đặt. Giữ thì bật sticker lên, kéo theo ngón tay, mờ, thả hoặc hủy |
| `Scripts/Room/QuickPlacementFinder.cs` | Chỗ đặt của chạm nhanh: giữa phần phòng đang nhìn thấy, đã có sticker trùng khít thì ngẫu nhiên và chứa cả hình (P-11, P-12, P-16, P-18, P-20, P-21, P-22, P-24) |
| `Scripts/Room/RoomView.cs` | Canh camera, tính vùng nhìn thấy phía trên khay (P-19), kiểm tra tâm trong khay (P-15), giữ tâm trong màn hình |
| `Scripts/Room/Sticker.cs`, `StickerPool.cs`, `StickerRoom.cs` | Sticker (độ mờ, lớp hiển thị, khung chọn), tái sử dụng sticker bị hủy, danh sách và sticker đang được chọn |
| `Scripts/UI/SafeArea.cs` | Theo convention 5.2 |
| `Scripts/Editor/StickerAssetBuilder.cs` | Menu `RoomDecor2D/Bake Stickers`: đặt import, bake khung nhìn thấy, báo lỗi nếu mép dưới không cách đáy 4 px |
| `Tests/EditMode/TrayGestureTests.cs`, `QuickPlacementFinderTests.cs` | Unit test |
| `Tests/PlayMode/DragStickerFlowTests.cs` | Test luồng kéo thả trong `RoomScene` bằng cảm ứng giả lập và chuột giả lập |
| `Art/Stickers/` (10 ảnh), `Art/Backgrounds/bg_cozy_room_01.png` | Hình tạm, đúng tên và kích thước trong `art.md` |
| `Data/DragStickerSettings.asset`, `Data/StickerCatalog.asset`, `Data/Stickers/` (10 file) | Dữ liệu mẫu, đã bake khung nhìn thấy |
| `Prefabs/Stickers/Sticker.prefab`, `Prefabs/UI/TrayItem.prefab`, `Prefabs/UI/TrayPanel.prefab` | Sticker trong phòng, ô khay, khay |
| `Scenes/RoomScene.unity` | Scene của phòng. Có `TemporaryRoomButton` (chữ "NÚT TẠM") chỉ để thử AC-22 đến AC-24, xóa khi có nút thật |
| `Assets/AddressableAssetsData/` | Cài đặt Addressables, nhóm `Stickers` gồm 10 ảnh, mỗi ảnh một bundle để ảnh này lỗi không kéo theo ảnh khác |
| `ProjectSettings/` | Khóa màn hình dọc, 5 sorting layer, `RoomScene` đứng đầu Build Settings |
| `Packages/manifest.json` | Thêm `com.unity.addressables` 4.2.0 |

Chưa tạo vì chưa dùng: `StickerKind`, `StickerGroup`, `StickerSorter` (đợt 3), `StickerAvailability`, `StickerUnlock`, ba dấu hiệu khay (đợt 4).

## 2. Cách gắn trong Editor

`RoomScene` đã gắn đủ tham chiếu, mở ra là chạy được.

- **Chỉnh tham số:** `Data/DragStickerSettings.asset`.
- **Số lần thử vị trí ngẫu nhiên:** `GameStat.STICKER_RANDOM_PLACE_ATTEMPTS`, hiện là 100.
- **Thêm sticker:** tạo `StickerDefinition` (menu Create > RoomDecor2D), đánh dấu ảnh là Addressable rồi gán vào, thêm vào `StickerCatalog`, thêm ô vào `TrayPanel.items` nếu thiếu, chạy menu `RoomDecor2D/Bake Stickers`.
- **Thay ảnh:** chạy lại `RoomDecor2D/Bake Stickers`.
- **Hình phòng:** `RoomView.roomCorners`, đơn vị world, theo khung dựng ở `art.md` mục 2.2. Phải là hình lồi.

**Tự chạy thử bằng chuột:** mở `RoomScene`, mở tab Game, chọn tỉ lệ dọc (ví dụ 1080 × 1920) rồi bấm Play. Nút trái chuột thay cho ngón tay:

- Bấm nhanh một ô trong khay: đặt sticker.
- Giữ chuột và vuốt ngang trên khay: cuộn khay.
- Giữ yên khoảng 0,25 giây, **đợi sticker bật lên rồi mới kéo**: đưa sticker vào phòng. Kéo ngay khi vừa nhấn thì thành cuộn khay, đúng spec (AC-03). Kéo trở lại khay thì sticker mờ đi, thả ở đó là hủy.

Chuột đi qua đúng đường xử lý cảm ứng, không có nhánh riêng. Device Simulator cũng dùng được như trước.

**Chuột không thử được:**

- Nhiều ngón tay cùng lúc (đợt 5, zoom bằng hai ngón).
- Gián đoạn thật của hệ thống, ví dụ có cuộc gọi đến.
- Cảm giác tay trên màn hình thật: ngón che sticker, rung tay, dp thật. Năm tham số vẫn phải chốt trên máy thật.

**dp trong Game view:** Game view báo dpi của màn hình máy tính nên không dùng được. Riêng trong Editor, code coi Game view là một điện thoại có cạnh ngắn 360 dp (`Constant.EDITOR_PHONE_WIDTH_DP`). Ở 1080 px, 10 dp là 30 px game. Device Simulator và bản build vẫn tính theo dpi thật.

**Game view thu nhỏ:** ở scale 0,20, ngưỡng 30 px game là khoảng 6 px trên màn hình máy tính, lớn hơn mức 4 px mặc định của Windows để coi là kéo chuột. Đủ khi giữ yên có chủ ý nhưng không dư nhiều. Nếu vẫn khó, phóng to Game view: ở scale 0,40 là khoảng 12 px. Không tăng 10 dp vì đó là tham số cho máy thật.

**Nếu chuột không có tác dụng:** kiểm tra Game view có đang được chọn không. Unity bỏ qua chuột khi đang dùng cửa sổ khác. Nếu đã bật "Simulate Touch Input From Mouse or Pen" trong Input Debugger thì game dùng luôn và không tắt nó khi thoát.

## 3. Cách test theo AC

Test tự động: Window > General > Test Runner. Kết quả ngày 2026-12-28 bằng Unity Test Runner:

| Lần chạy | Đạt | Lỗi | Ghi chú |
|---|---|---|---|
| EditMode | 47 | 0 | |
| PlayMode, Game view 1080 × 1920 | 20 | 0 | Unity có focus |
| PlayMode, Game view 1080 × 2400 | 16 | 0 | 4 test chuột không kết luận được vì Unity không có focus |
| PlayMode, Device Simulator 1440 × 3088 | 16 | 0 | 4 test chuột tự bỏ qua |

Bốn test chuột dùng đúng cài đặt focus của Editor, nên cần để Unity ở cửa sổ đang dùng trong lúc chạy. Mất focus thì test báo "inconclusive", không báo lỗi. Trong Device Simulator chúng tự bỏ qua, vì lúc đó Input System tắt mô phỏng từ chuột. EditMode dùng nguồn ngẫu nhiên cố định nên lần nào cũng cho cùng kết quả.

Play Mode: đưa sự kiện cảm ứng giả lập vào Input System trong `RoomScene`, ở 1080 × 1920, 1080 × 2400 (Game view, tính 1 dp = 3 px) và 1440 × 3088 (Device Simulator, 560 dpi, có tai thỏ). Zoom và pan được giả lập bằng cách đổi camera. Mỗi cỡ chạy 77 mục kiểm tra. Tất cả đạt, trừ một mục ở 1080 × 1920: khoảng cách sau 15 sticker (xem AC-96).

### Đợt 1, P-20 và P-21

| AC | Cách test | Kết quả |
|---|---|---|
| 01 | Chạm nhanh một ô, đếm sticker | Đạt |
| 09, 90 | Chạm khi chưa zoom, so với tâm phần phòng tính bằng cách quét màn hình | Đạt |
| 10 | Như trên, camera phóng 2 lần và dời đi | Đạt |
| 11 | Chạm cùng ô 15 lần, từ lần 2 không vào giữa | Đạt |
| 79 | Sau đó chạm 5 loại khác | Đạt, không loại nào vào giữa |
| 12, 36 | Chạm cùng một ô 5 và 15 lần | Đạt, thêm đúng số sticker |
| 13 | Chạm cùng sticker ở hai mức zoom, so kích thước | Đạt |
| 71 | Chạm khi khay đang trôi | Đạt |
| 72 | Nhấc tay sau lần chạm đó | Đạt phần không đặt sticker. Phần popup ở đợt 4 |
| 74 | Chạm lại sau khi khay dừng | Đạt |
| 75 | So tâm mọi cặp trong 126 sticker | Đạt |
| 80 | Để một sticker gần giữa nhưng không trùng tâm rồi chạm | Đạt, vẫn vào giữa |
| 81 | 30 lần chạm khi phóng 4 lần, 30 lần khi chưa zoom | Đạt |
| 82 | Unit test 300 lần chạm khi khay che một phần phòng. Trong scene: 15 lần chạm khi chưa zoom | Đạt, không tâm nào ở nền trời hay sau khay |
| 87 | Cây chậu, khung ảnh trống 74 px phía trên và 4 px phía dưới | Đạt. Tâm phần nhìn thấy ở giữa, tâm khung ảnh lệch 0,35 đơn vị |
| 92 | Camera ở góc phòng, phần nhìn thấy bị cắt chéo | Đạt |
| 93 | Xem mục 4 | Chưa kiểm chứng được |
| 94 | Camera để phòng kéo dài sau khay | Đạt |
| 95 | Unit test 10 lần từ cùng trạng thái. Trong scene: so vị trí sticker thứ hai giữa các lần Play | Đạt |
| 96 | Khoảng cách tâm nhỏ nhất khi phòng còn nhiều chỗ (5 sticker) | Đạt: 213,6 và 172,0 px (cần 144 px), 170,8 px (cần 168 px). Ở 1080 × 1920, sau 15 sticker có lần chỉ còn 141,2 px. Code chỉ chọn chỗ dưới 144 px khi cả 100 vị trí đã thử đều không đủ, tức là trường hợp phòng đông của AC-98 |
| 97 | Thu nhỏ phòng còn khoảng 3 lần khoảng tối thiểu rồi chạm 40 lần | Đạt, thêm đúng 40 sticker, không cặp nào trùng tâm |
| 98, 104 | Unit test: phòng đông, còn chỗ cho cả hình nhưng không đủ khoảng. Liệt kê 100 vị trí đã thử, so với vị trí được chọn | Đạt ở unit test. Chọn chỗ thoáng nhất và chứa cả hình, dù có chỗ khác đủ khoảng mà hình ló ra. Trong scene không quan sát được |
| 105 | Như trên, sticker cao hơn phần phòng nhìn thấy | Đạt ở unit test |
| 99 | 14 lần chạm ngẫu nhiên khi phòng còn chỗ; thêm 15 lần mỗi loại với sofa, thảm, đèn, ghế bành | Đạt, không khung hình nào ló ra ngoài |
| 100, 101 | Phóng 4 lần để sofa lớn hơn phần nhìn thấy, chạm 15 lần | Đạt, thêm đúng 15, mọi tâm trong phần phòng nhìn thấy |
| 102 | Như trên, lần chạm đầu khi giữa còn trống | Đạt, tâm ở giữa dù hình ló ra |
| 103 | Phóng 2 lần, thu 1,3 lần rồi đo khoảng cách tâm trên màn hình | Đạt: nhỏ nhất 156,8 px (cần 144 px) và 170,9 px (cần 168 px) |

### Đợt 2

Mỗi AC đều có test trong `DragStickerFlowTests` (tên test ghi số AC) và đã chạy lại bằng kịch bản riêng có chụp ảnh.

| AC | Cách test | Kết quả |
|---|---|---|
| 03, 04 | Vuốt lên, xuống, chéo rồi giữ yên 0,4 giây | Đạt, không bật lên |
| 73 | Giữ 0,4 giây khi khay đang trôi | Đạt, không bật lên |
| 07 | Giữ yên, chưa nhấc tay | Đạt. Chưa bật lên lúc 0,15 giây, đã bật lên lúc 0,35 giây |
| 08 | So vị trí khay trước và sau khi kéo | Đạt, khay không cuộn |
| 14 | Đo từ ngón tay đến mép dưới phần nhìn thấy | Đạt: 72 px ở Game view 1080, 84 px ở Simulator 560 dpi (đúng 24 dp) |
| 106 | Đo kích thước trên màn hình lúc vừa bật lên và sau khi thả, ở hai mức zoom | Đạt, lệch dưới 0,1 px |
| 15 | Di chuyển 5 dp sau khi bật lên, rồi kéo xa | Đạt, dưới ngưỡng thì đứng yên, quá ngưỡng thì đi theo |
| 16 | Kéo cốc qua sofa đã đặt | Đạt |
| 17 | Kéo ngón tay ra ngoài cạnh trên, trái, phải | Đạt, tâm dừng ở mép màn hình |
| 18 | So vị trí trước và sau khi thả | Đạt, không nhảy |
| 19 | Thả khi tâm ở nền trời | Đạt, giữ nguyên |
| 20, 21, 26, 88 | Thả cây chậu khi tâm phần nhìn thấy thấp hơn và cao hơn mép trên khay 0,5 px, ngón tay vẫn trên khay | Đạt. Thấp hơn thì hủy, cao hơn thì đặt, dù tâm khung ảnh đều ở trên khay. Đúng ranh giới: kiểm tra trên `RoomView.IsInTray` |
| 22, 23, 24 | Thả sticker trên `TemporaryRoomButton`, rồi thả khi ngón tay trên nút | Đạt. Sticker được đặt và nằm dưới nút, nút không kích hoạt. Chạm thẳng vào nút thì nút chạy |
| 25 | Kéo thả khi phóng 1,7 lần | Đạt, camera không đổi |
| 27, 28, 29 | Kéo trong khay, ra phòng, vào khay, ra phòng | Đạt, chỉ mờ khi vào lại khay |
| 30, 31, 32 | Bật lên rồi nhấc tay ngay, khi tâm trong khay và khi tâm đã ngoài khay | Đạt, không mờ, không thêm sticker |
| 33, 34 | Hủy khi phòng đã có sticker | Đạt, lựa chọn và thứ tự giữ nguyên |
| 35 | Đặt bằng chạm nhanh rồi bằng kéo | Đạt, chỉ sticker mới có khung chọn |
| 89 | Thả khi ngón tay ra ngoài cạnh trái, phải, dưới của khay | Đạt, đều hủy |
| 91 | Bật lên khi tâm đã ở ngoài khay, kéo vào khay | Đạt, mờ đi. Phóng camera 2 lần để tạo tình huống này ở mọi cỡ màn hình |

### Chuột trong Editor

Dùng sự kiện giả lập của thiết bị Mouse, không phải tay người bấm chuột.

| Cách thử | Kết quả |
|---|---|
| Game view: bấm nhanh, cuộn khay, giữ rồi thả vào phòng, kéo lại vào khay, thả ở nền trời, bấm nút tạm | Đạt |
| Device Simulator: chạm 3 lần, kéo 1 lần | Đạt, mỗi lần đúng một sticker. Thiết bị Mouse không tạo thêm lần chạm nào |
| Vào và thoát Play hai lần liên tiếp | Đạt. Chuột trở lại bình thường, không còn object ẩn hay Touchscreen giả, Console không có lỗi mới |
| Bật sẵn mô phỏng từ Input Debugger rồi vào, thoát Play hai lần | Đạt, mô phỏng vẫn bật |
| Compile script bản player Android | Đạt, trong dll không có phần mô phỏng |
| Tay rung tối đa 20 px game trong lúc giữ, rồi kéo thả | Đạt. Với cách tính ngưỡng cũ thì test này trượt |
| Lần Play đầu tiên sau khi biên dịch | Đạt. Trước khi sửa thì chuột không có tác dụng |
| Kéo ra ngoài Game view rồi quay lại, thả ở ngoài | Đạt, sticker không bị treo |
| Nhấn khi Game view chưa có focus, mất focus khi đang kéo (focus giả lập trong Input System) | Đạt, lần nhấn đầu dùng được, mất focus thì hủy kéo |

**Ba nguyên nhân làm chuột không kéo thả được, đã sửa:**

1. Ngưỡng 10 dp tính theo 96 dpi của màn hình máy tính chỉ còn 6 px game, tay hơi nhích là thành cuộn.
2. Input System tắt mô phỏng chuột mỗi khi cài đặt của nó đổi, và một lần nữa ở lần Play đầu sau mỗi lần biên dịch. Lần Play đó chuột không có tác dụng gì. `TrayGestureInput` giờ tự bật lại.
3. Ngưỡng đo từ vị trí UI báo, có thể trễ so với điểm nhấn thật (đo được 14 px). Giờ đo từ điểm chạm đầu tiên của ngón tay. Phần này áp dụng cả trên máy thật. Chưa có test tự động bắt được lỗi này. Kịch bản chạy thử trượt 2 trên 3 lần trước khi sửa, và đạt cả 9 lần sau khi sửa.

Ngưỡng và thời gian giữ được đọc lại ở mỗi lần nhấn, nên đổi cỡ Game view hoặc chỉnh tham số khi đang Play có tác dụng ngay.

**Touchscreen trong danh sách thiết bị khi không Play:** là màn hình cảm ứng thật của máy tính (thiết bị native, Windows báo hỗ trợ 2 điểm chạm), không phải đồ sót lại.

Ngoài AC: cảm ứng bị hệ thống hủy hoặc app mất focus khi đang kéo thì sticker biến mất, không bị treo. Mất focus được thử bằng cách gọi thẳng callback. Các tình huống gián đoạn khác và nhiều ngón tay thuộc đợt 5.

Khay sau khi sửa: cuộn vẫn đi theo ngón tay, chạm khi khay trôi vẫn chỉ dừng khay.

**Kết quả cũ trước P-20 (không còn hiệu lực):** AC-11 và AC-79 từng đạt với cách lệch 16 dp (đo được 9,6 px ở 96 dpi). AC-82 từng đạt ở unit test với nội dung cũ là đổi hướng lệch ở mép.

**Bố cục khi chưa zoom** (cả phòng nằm trong màn hình, khay không che phòng):

| Màn hình | Mép trên khay | Phòng theo chiều ngang | Phòng theo chiều dọc | Khoảng hở trái, phải / dưới, trên |
|---|---|---|---|---|
| 1080 × 1920 (9:16) | y = 960 | 22 đến 1058 | 990 đến 1890 | 22 / 30 px |
| 1080 × 2400 (9:20) | y = 1200 | 22 đến 1058 | 1350 đến 2250 | 22 / 150 px |
| 1440 × 3088 (tai thỏ 89 px) | y = 1500 | 29 đến 1411 | 1650 đến 2849 | 29 / dưới 150, trên 239 px |

y tính từ đáy màn hình.

**Chưa thử:** máy Android thật, bản build Addressables (trong Editor đang đọc thẳng từ Asset Database), hiệu năng.

## 4. AC chưa đạt và lý do

- **AC-93 chưa kiểm chứng được với phòng lồi.** Phòng hiện tại là hình lục giác lồi. Với hình lồi, tâm khung chữ nhật bao quanh luôn nằm trong hình hoặc đúng trên biên. Code có lấy điểm gần nhất trong phần đang nhìn thấy, nhưng test chỉ kiểm tra được trường hợp nằm trên biên. Phòng không lồi sẽ cần mở rộng `QuickPlacementFinder`.
- **AC-72:** phần "không mở popup" kiểm tra ở đợt 4.
- **F-01 (chưa chốt):** khi không còn thấy phần nào của phòng, code tạm tính theo cả phòng. Chưa xảy ra được vì chưa có zoom và pan.
- "Cả hình nằm trong phòng" xét bằng khung chữ nhật quanh phần nhìn thấy, đúng theo P-24. Vì vậy sticker lớn ít khi vào sát các góc nhọn của phòng.
- Sticker mới luôn nằm trước, kể cả khi kéo thả. Quy tắc R-1 đến R-3 ở đợt 3.
- Sticker nhỏ đi khi bật lên khỏi khay là đúng theo P-23. Cỡ hình trong khay xem lại khi làm `sticker-tray`.
- Khung chọn màu cam là dấu hiệu tạm, hình thật thuộc `select-move`. Sticker nằm dưới nút hoặc khay thì khung cũng bị che.
- Giữ sticker chưa tải xong ảnh rồi mới vuốt thì khay vẫn cuộn. Cách xử lý đúng theo T-10 làm ở đợt 4.
- Bóng tạm dùng bản sao của ảnh nhuộm màu, chưa phải bóng phẳng một màu như `art.md` mục 1.5.

**Lỗi đã gặp và đã sửa:** khay cuộn nhanh hơn ngón tay khoảng 54 lần, vì dữ liệu lần nhấn bị UI module xóa trước khi bắt đầu cuộn. Sau khi sửa, khay đi đúng theo ngón tay (trừ quãng dùng để vượt ngưỡng).

**Lưu ý khi dùng Coplay:** mỗi lần chạy script, Coplay tự đánh dấu scene đang mở là có thay đổi, dù không sửa gì.

## BÀN GIAO
- Đã làm: sửa ba nguyên nhân làm chuột không kéo thả được trong Editor, thêm test rung tay. EditMode 47 đạt, PlayMode 20 đạt ở Game view 1080 × 1920, 0 lỗi. Chưa thử bằng chuột thật do người bấm.
- File: `docs/drag-sticker/dev.md`, `Constant.cs`, `DragStickerSettings.cs`, `TrayGesture.cs`, `TrayGestureInput.cs`, `TrayGestureTests.cs`, `DragStickerFlowTests.cs`.
- Role sau cần: người dùng thử lại bằng chuột thật. `qa-tester` test đợt 2 theo mục 3, thử trên máy Android thật để chốt 5 tham số. `unity-developer` chỉ làm đợt 3 khi người dùng yêu cầu.
- Câu hỏi còn mở: không có câu nào chặn. F-01 trả lời khi thiết kế `zoom-pan`.
