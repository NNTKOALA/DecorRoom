# Dev: Chọn và di chuyển sticker trong phòng (`select-move`)

**Trạng thái: xong code cả ba đợt SM1 (chạm để chọn), SM2 (kéo, thả, xóa, gián đoạn) và SM3 (dấu hiệu chọn). SM3 sẵn sàng để thử.** Test tự động đạt. Chưa có ai xem dấu hiệu chọn mới bằng mắt trong lúc chơi, và chưa thử trên máy Android.

**Người dùng đã xác nhận bằng chuột thật (2026-12-31):**

- SM1: "khung cam chuyển đúng, khay vẫn chạy như trước". Bấm vào sticker trong phòng thì khung cam (lúc đó) chuyển đúng. Khay (bấm, cuộn, giữ rồi kéo) vẫn chạy như trước.
- SM2: "kéo thả được rồi, xóa và Esc cũng đúng". Nhấn vào sticker trong phòng rồi kéo thì nó đi theo con trỏ (AC-83, AC-85). Thả xuống khay thì xóa được. Nhấn Esc khi đang kéo thì sticker về chỗ cũ (phần Esc của gián đoạn).

Các mục khác chưa được xác nhận, xem mục 3.

Người dùng duyệt kế hoạch class ngày 2026-12-31, gồm 3 đợt, cho phép để màu và độ dày của dấu hiệu chọn trong Inspector (đã dùng ở SM3), và để lỗi "giữ khoảng 1 giây" thành việc riêng.

## 1. File đã tạo/sửa

Gốc: `Assets/_Project/`.

**Tạo mới**

| File | Trách nhiệm |
|---|---|
| `Scripts/Gestures/AbstractGestureInput.cs` | Theo dõi một ngón tay từ lúc nhấn đến lúc nhấc hoặc gián đoạn. Dùng chung cho khay và phòng, gồm cả phần chuột giả làm cảm ứng trong Editor. SM2: giữ đúng điểm nhấn khi chuột di chuyển ngay trong cùng frame |
| `Scripts/Room/RoomGesture.cs`, `RoomGestureState.cs` | Phân biệt chạm và kéo. Báo chạm, bắt đầu kéo, đang kéo, thả, hủy kéo |
| `Scripts/Room/RoomGestureInput.cs` | Nhận lần nhấn vào phòng. Phím Back (Esc trong Editor) cũng là gián đoạn |
| `Scripts/Room/StickerPicker.cs` | Tìm sticker tại điểm chạm, quyết định chạm thì chọn cái nào, kéo thì cái nào đi theo tay |
| `Scripts/Room/SelectMoveController.cs` | Chọn, kéo, thả, xóa. Bị gián đoạn thì trả lại vị trí, thứ tự, lựa chọn và độ mờ |
| `Scripts/Editor/StickerOutlineTracer.cs` | Lần theo mép ngoài phần nhìn thấy khi bake |
| `Scripts/Room/SelectionMark.cs` | SM3: hiện dấu hiệu của sticker đang chọn. Mỗi phòng một bộ, tự nghe `StickerRoom.ChangeAction` |
| `Scripts/Room/SelectionRingBuilder.cs` | SM3: dựng mesh vòng viền hai màu, nét liền hoặc đứt, từ đường viền đã bake |
| `Prefabs/Stickers/SelectionMark.prefab` | SM3: gồm `Ring` và `Ghost`. Màu, độ dày, gạch, hở, độ đậm bóng hình chỉnh ở đây |
| `Tests/EditMode/`: `RoomGestureTests`, `StickerMaskTests`, `StickerOutlineTracerTests`, `StickerPickerTests`, `SelectionRingBuilderTests` | Unit test |
| `Tests/PlayMode/AbstractRoomSceneTests.cs`, `SelectMoveFlowTests.cs` | Phần chung để giả lập chạm và chuột, và test luồng chọn, kéo, xóa |

**Sửa**

| File | Sửa gì |
|---|---|
| `Scripts/Tray/TrayGestureInput.cs` | Phần chung chuyển sang `AbstractGestureInput`, hành vi giữ nguyên |
| `Scripts/Data/StickerMask.cs` | Thêm lưới phần nhìn thấy (ô 2 × 2 px ảnh) và đường viền ngoài. SM3: `Overlaps` |
| `Scripts/Data/DragStickerSettings.cs`, `Data/DragStickerSettings.asset` | Thêm `touchToleranceDp` = 8. SM3: `ConvertDpToPixels` thành public |
| `Scripts/Editor/StickerAssetBuilder.cs`, `Data/Stickers/*.asset` (10 file) | Bake thêm lưới và đường viền. Báo lỗi nếu hình gồm nhiều mảnh rời |
| `Scripts/Room/Sticker.cs`, `StickerRoom.cs` | Xét điểm chạm trên sticker. `Select` thành public, nhận null để bỏ chọn. SM2: `MoveToFront`, `Remove`. SM3: `IsCovered`, `ChangeAction`, bỏ khung cam |
| `Prefabs/Stickers/Sticker.prefab` | SM3: bỏ con `SelectionMark` (khung cam, `LineRenderer`) |
| `Scripts/Constant.cs`, `GameStat.cs` | Cỡ ô lưới, sai số khi so "cùng gần nhất". SM3: thứ tự hiển thị và độ mịn của vòng viền |
| `Scenes/RoomScene.unity` | Thêm `UI/HudCanvas/RoomTouchArea` và `Managers/SelectMoveController`. SM3: thêm `World2D/SelectionMark`. Ngoài ra không đổi gì |
| `Tests/EditMode/RoomDecor2D.Tests.EditMode.asmdef`, `Tests/PlayMode/DragStickerFlowTests.cs` | Tham chiếu assembly Editor, chuyển hàm dùng chung sang `AbstractRoomSceneTests` |

## 2. Cách gắn trong Editor

`RoomScene` đã gắn đủ, mở ra là chạy được.

- **Khoảng cho phép khi chạm trượt:** `Touch Tolerance Dp` trong `Data/DragStickerSettings.asset`. Được đọc lại ở mỗi lần nhấn. Nên lớn hơn 4 dp, là độ dày vòng viền.
- **Ngưỡng:** dùng chung `Move Threshold Dp` với khay.
- **`RoomTouchArea`** phải là con đầu tiên của `HudCanvas`. Nút, khay và popup nằm trên nó thì tự chặn được thao tác xuống phòng.
- **Dấu hiệu chọn:** mở `Prefabs/Stickers/SelectionMark.prefab`, component `SelectionMark`, phần `Ring Builder` và `Ghost Opacity`. Đổi trên object trong scene lúc đang Play thì thấy ngay, nhưng thoát Play sẽ mất, nhớ chép sang prefab.
- **`Ring` phải dùng material `Sprites-Default` có sẵn của Unity.** `Sprite-Unlit-Default` của URP không vẽ được mesh này (mục 4).
- **Thêm hoặc đổi ảnh sticker:** chạy lại `RoomDecor2D/Bake Stickers`. Không bake thì sticker không chạm được đúng chỗ.

## 3. Cách test theo AC

Kết quả ngày 2026-12-31, Unity Test Runner:

| Lần chạy | Đạt | Lỗi |
|---|---|---|
| Mốc trước SM1: EditMode / PlayMode | 48 / 20 | 0 |
| Xong SM1: EditMode / PlayMode 1080 × 1920 | 69 / 33 | 0 |
| Xong SM2, 1080 × 1920: EditMode / PlayMode | 75 / 51 | 0 |
| **Xong SM3, bản cuối, 1080 × 1920: EditMode / PlayMode** | **80 / 57** | **0** |

57 test PlayMode gồm đủ 20 test cũ của khay. SM2 và SM3 chưa chạy ở cỡ màn hình khác. Một lần chạy giữa chừng của SM3 có 3 test lỗi và 4 test bỏ dở: 1 lỗi do test viết sai (đã sửa), 4 test bỏ dở vì Game view không có focus. 2 lỗi "did not lift" không tái hiện ở lần chạy cuối, nhiều khả năng cũng do mất focus nhưng chưa chứng minh được. Compile script cho Android đạt, trong dll không có phần chuột giả.

| AC | Test tự động |
|---|---|
| 01, 02, 03, 04, 12, 13 | `TapSelectsOnlyWhenLifted` |
| 05, 06, 07, 08, 09 | `TapsGoThroughTheLayers`, `StickerPickerTests` |
| 10 | `TapOnAStickerJustPlacedGoesUnderIt` |
| 11, 25, 27, 103 | `StickerPickerTests` |
| 14, 15, 16 | `MarkShowsWhetherTheStickerIsCovered`: nét liền/đứt và bóng hình cập nhật cả khi sticker khác đổi thứ tự hoặc bị gỡ. `RingIsDrawnInItsColorsAboveTheCoveringSticker`: đọc pixel thật. `SelectionRingBuilderTests`, `StickerMaskTests` |
| 11, 103 (dấu hiệu) | `MarkTellsTwoEqualStickersApart` |
| 39, 51, 52, 74, 76, 102 (dấu hiệu) | `MarkFollowsAndFadesWithTheDraggedSticker` |
| 17, 18, 19, 20 | `EmptyPlaceDeselectsOnATapOnly` |
| 22 | `TransparentPartOfTheFrontStickerIsNotTouched`, `StickerMaskTests` |
| 23, 24 | `NearMissSelectsWithinTheTolerance`, `StickerPickerTests` |
| 29 | `ToleranceSettingIsReadFromTheAsset`: đổi trị số thì số pixel đổi theo. Cần thử tay thêm |
| 47 | `StickerOnTheSkyCanBeSelected` |
| 59, 60, 61, 62 | `ButtonsAndTrayKeepTheSelection` |
| 65 | `SecondFingerIsIgnored` |
| 70, 71 | `InterruptedPressKeepsTheSelection`: hệ thống hủy cảm ứng, mất focus (gọi thẳng callback), Esc |
| 80, 81, 82, 84 | `MouseClickWithAShakingHandSelects`: con trỏ nhảy theo bước 5 px game (1 px màn hình ở scale 0,20) đến sát ngưỡng, tổng quãng dài hơn ngưỡng nhiều lần |
| 86 | `MouseClicksGoOneLayerEach` |
| 21 | `DragFromAnEmptyPlaceMovesNothing` |
| 26, 28, 104 | `StickerPickerTests` |
| 30, 31, 35 đến 39, 98, 99 | `DraggedStickerKeepsTheFingerOnThePressedPoint` |
| 32, 46 | `SelectedStickerUnderOthersMovesAndADropAtTheStartBringsItToFront`, `StickerPickerTests` |
| 33, 34, 41, 45, 87, 92, 101 | `DroppedStickerIsInFrontAndTheOthersKeepTheirOrder` (thứ tự và lớp hiển thị, không so ảnh chụp) |
| 40 | `CenterStaysOnScreen` |
| 42, 48, 100 | `SkyKeepsStickersInFront` |
| 43, 44, 53 | `CenterAgainstTheTrayTopDecides`: tâm cao hơn và thấp hơn mép khay 1 px. Đúng ranh giới do `RoomView.IsInTray` quyết định, đã có test ở `drag-sticker` |
| 49, 50 | `DragWhileZoomedKeepsTheCamera`, zoom giả lập bằng camera |
| 51 đến 55, 102 | `DropInTheTrayDeletesACleanSticker`: sticker đã xóa được lấy lại từ khay, không còn mờ, kéo lại được. AC-102 mới test là dùng đúng tham số chung |
| 56, 57, 58 | `DropOnAButtonKeepsTheStickerUnderIt` |
| 64, 66, 67, 68 | `SecondFingerDoesNotTakeOver` |
| 72 đến 76 | `InterruptedDragPutsEverythingBack`: hệ thống hủy cảm ứng, mất focus, Esc, tắt `RoomGestureInput`, tắt `SelectMoveController`. Mỗi cách thử cả trong phòng lẫn trong khay |
| 77, 78 | `LosingFocusAfterTheDropKeepsTheResult` |
| 83 | `MouseDragsSlowlyFromTheFirstFrame` (mỗi frame 5 px game, bằng 1 px màn hình), `MouseDragsWithOneBigJump`, `MouseShakesBeforeDragging`, `MouseDragsRightAfterPlacingFromTheTray` |
| 85 | `MouseDragsRightAfterPlacingFromTheTray` |

Ngoài AC:
- `NewStickerFromTheTrayLeavesTheMarkAlone`: kéo sticker mới từ khay thì dấu hiệu trong phòng giữ nguyên.
- `RingKeepsItsWidthOnScreenAndIsBuiltOnlyWhenNeeded`: độ dày trên màn hình không đổi khi zoom, di chuyển không dựng lại mesh, mesh được hủy cùng dấu hiệu.
- `RingCoversItsWidthOnceAroundEverySticker`: dò theo lưới điểm quanh cả 10 sticker, không có chỗ hở, không có chỗ vẽ chồng.
- `MouseClickWithinOneFrameSelectsOnce`: nhấn và nhả trong cùng một frame vẫn chọn đúng một lần.
- `MouseWorksInTheRoomWithoutTheTrayAndBack`: tắt phần nhận thao tác của khay hoặc của phòng thì bên còn lại vẫn dùng được chuột.
- `BakedMasksMatchTheImages`: so từng pixel của 10 ảnh với dữ liệu đã bake, chỉ lệch ở mép, dưới 2%.
- Thoát Play không còn sót cảm ứng giả.

**Phải thử tay:**

- **AC-14, 15, 16:** nhìn ra ngay sticker đang chọn, nhất là khi bị che. Để Game view ở scale từ 0,4 trở lên thì mới thấy rõ nét đứt.
- Kéo chậm, vẩy nhanh, Alt+Tab khi đang kéo.
- AC-80, 81, 82, 84, 86: rung tay, bỏ chọn, chuyển lớp ở chỗ chồng nhau. Thêm bấm sát mép.
- Thử lại khay bằng chuột thật, vì SM2 có sửa phần chuột dùng chung sau lần xác nhận ở SM1.
- AC-29, AC-102: đổi trị số trong Inspector rồi chơi lại.
- AC-79: thông báo hiện lên khi đang kéo. Chỉ thử được trên máy thật.
- AC-70 đến AC-76 với gián đoạn thật trên máy Android.
- Cảm giác của 8 dp và 10 dp trên máy thật.

## 4. AC chưa đạt và lý do

- **AC-63:** chưa có popup.
- **AC-69:** chờ đợt 5 của `drag-sticker`.
- **AC-79:** chưa có test, xem mục 3.
- **SM-09 còn mở:** hiện thả khi tâm ở trong khay là xóa. Chưa gặp trường hợp của SM-09 vì chưa có zoom.

**Lệch so với kế hoạch và `art.md`:**

- SM3: vòng viền dùng `Sprites-Default` có sẵn của Unity, không phải Sprite-Unlit như `art.md` đề xuất. Sprite-Unlit của URP cần giá trị mà chỉ `SpriteRenderer` có, nên mesh không hiện gì. Test dữ liệu mesh vẫn đạt lúc đó, chỉ thấy khi xem ảnh chụp, nên đã thêm test đọc pixel.
- SM3: mép vòng viền làm mềm trong 1 px để đỡ răng cưa.
- `RoomGesture.Press` nhận luôn ngưỡng, thay cho hàm `SetThreshold` riêng.
- `AbstractGestureInput` có ba biến static, chỉ trong Editor. Cả Editor chỉ có một cảm ứng giả nên khay và phòng phải đếm chung, bên tắt sau cùng mới trả chuột lại.
- Không sửa `StickerPool` theo đúng kế hoạch, nên chú thích của hàm `Return` (sticker chưa đặt vào phòng) chưa nhắc đến sticker bị xóa.

**Lỗi đã gặp và đã sửa ở SM2:** trong Editor, Input System gộp lần nhấn chuột với lần di chuyển ngay sau nó nếu cả hai rơi vào cùng một frame. Điểm nhấn khi đó bị tính ở chỗ chuột đã đi tới, nên nhấn rồi vẩy nhanh có thể không trúng sticker. `AbstractGestureInput` tắt việc gộp này trong lúc Play và trả lại cài đặt cũ khi thoát. Bản build không có phần này, còn cảm ứng thật không bị gộp như vậy.

**Giới hạn còn lại:** UI xét khay, phòng hay nút nhận lần nhấn theo vị trí con trỏ lúc UI xử lý. Nhấn sát mép khay hoặc nút rồi vẩy qua mép đó ngay trong cùng một frame thì có thể bên kia nhận. Suy ra từ code, chưa gặp khi chạy.

**Chưa kiểm chứng:** máy Android thật, Device Simulator, hiệu năng khi phòng đông.

**Còn thấy ở SM3 (ảnh chụp 1080 × 1920, phóng to 3 đến 4 lần):**

- Cây chậu: khe hẹp giữa lá và miệng chậu bị lấp kín như `art.md` chấp nhận, còn sót một chấm 1 đến 2 px.
- Khi mờ trong khay, bóng đổ của sticker hiện nhẹ qua vòng viền ở cạnh dưới. Dải kem gần như trùng màu nền khay.
- Nét đứt ở góc lõm và góc cong có thể bị cắt chéo hoặc trông ngắn hơn. Cốc có 9 gạch.
- Dựng lại mesh mất khoảng 3 đến 14 ms trong Editor, chỉ khi đổi lựa chọn, đổi kiểu nét hoặc đổi zoom. Chưa đo trên máy Android. `zoom-pan` sẽ dựng lại mỗi frame khi đang zoom nên cần đo lại lúc đó.

## BÀN GIAO
- Đã làm: SM1, SM2, SM3. EditMode 80 đạt, PlayMode 57 đạt ở 1080 × 1920, 0 lỗi. SM3 sẵn sàng để thử.
- File: danh sách ở mục 1, `docs/select-move/dev.md`.
- Role sau cần:
  - Người dùng thử dấu hiệu chọn bằng chuột thật, Game view scale từ 0,4 trở lên, và các mục còn lại ở "Phải thử tay".
  - `qa-tester`: viết `test.md` sau khi người dùng thử SM3.
  - `art-director`: xem ảnh thật, quyết định có chỉnh màu hay độ dày không, và sửa đề xuất material trong `art.md`.
- Câu hỏi còn mở: không có câu nào chặn. SM-09 chờ `zoom-pan`. Lỗi "giữ khoảng 1 giây" chưa đo.
