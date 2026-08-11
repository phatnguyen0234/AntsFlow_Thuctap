# AntsFlow2D

**AntsFlow2D** là game puzzle 2D được phát triển bằng Unity. Người chơi chọn các thẻ kiến để điều phối đàn kiến có màu tương ứng đến những ô mục tiêu trên bản đồ, rồi trở về tổ. Thứ tự chọn thẻ quyết định liệu bạn có thể dọn sạch toàn bộ bản đồ hay không.

---

## Tính năng

- Gameplay giải đố theo màu sắc: mỗi thẻ triệu hồi một số lượng kiến mang màu tương ứng.
- Kiến tự tìm đường trên lưới để đến ô đích cùng màu, sau đó tiếp tục di chuyển về tổ.
- Hệ thống hàng đợi nhiều làn; chỉ thẻ ở đầu mỗi làn được phép chọn.
- Giới hạn ô chờ tạo thêm yếu tố chiến thuật khi chọn thẻ.
- Điều kiện thắng/thua rõ ràng: dọn hết các ô mục tiêu để thắng; hết chỗ chờ và không còn nước đi hợp lệ thì thua.
- Hỗ trợ khởi động lại màn chơi và chuyển sang màn tiếp theo.
- Tái sử dụng đối tượng kiến bằng object pool để giảm số lần tạo/hủy trong lúc chơi.

## Công nghệ

- `Unity 2022.3.62f3`
- `C#`
- `TextMeshPro`
- Dữ liệu level bằng `ScriptableObject` và JSON
- Thuật toán tìm đường A* trên grid 2D

## Kiến trúc

Dự án được chia thành các thành phần chính:

- `LevelBuilder`: nạp level hiện tại, dựng bản đồ và hàng đợi thẻ.
- `LevelCatalog` / `LevelData`: lưu danh sách level và cấu hình grid, ô mục tiêu, vị trí tổ, ô chờ, thẻ.
- `MapManager` / `GridNode`: quản lý grid, các ô mục tiêu và tìm đường A*.
- `QueueManager` / `QueueLane`: tạo, hiển thị và kiểm soát thẻ ở đầu hàng đợi.
- `GameController`: xử lý lượt chọn thẻ, trạng thái thắng/thua, chơi lại và qua màn.
- `Ant` / `AntPool`: điều khiển kiến di chuyển và tái sử dụng đối tượng kiến.
- `BlockCell`: biểu diễn ô mục tiêu theo màu và trạng thái đã được kiến xử lý.

## Cách chơi

1. Quan sát màu của các ô trên bản đồ và các thẻ kiến đang ở đầu hàng đợi.
2. Nhấn một thẻ để đưa thẻ vào ô chờ và thả đàn kiến tương ứng.
3. Kiến sẽ đi đến các ô mục tiêu cùng màu rồi trở về tổ.
4. Chọn thứ tự thẻ hợp lý để không làm đầy ô chờ và dọn hết tất cả ô mục tiêu.

## Hình ảnh minh hoạ

### Board khi bắt đầu màn chơi

![Board khi bắt đầu màn chơi](docs/images/gameplay-board.png)

### Kiến đang di chuyển đến các ô mục tiêu

![Kiến đang di chuyển đến các ô mục tiêu](docs/images/gameplay-action.png)

### Hoàn thành level

![Màn hình chuyển level](docs/images/next-level.png)

## Web thiết kế level

Web editor hỗ trợ tô map từ ảnh PNG, thiết lập hàng đợi thẻ kiến, xem trước gameplay và kiểm tra tính hợp lệ của level trước khi import vào Unity.

### Thiết kế map

![Giao diện thiết kế map](docs/images/level-editor-map.png)

### Xem trước gameplay

![Giao diện xem trước gameplay](docs/images/level-editor-gameplay-preview.png)

### Chỉnh sửa hàng đợi thẻ

![Giao diện chỉnh sửa hàng đợi](docs/images/level-editor-queue.png)

### Kiểm tra tính hợp lệ của level

![Kết quả kiểm tra level hợp lệ](docs/images/level-editor-validation.png)

## Mở dự án

1. Cài đặt Unity Hub và Unity `2022.3.62f3`.
2. Clone repository:

   ```bash
   git clone https://github.com/phatnguyen0234/AntsFlow.git
   ```

3. Mở thư mục dự án bằng Unity Hub.
4. Mở scene trong `Assets/Scenes` và nhấn **Play** để chạy game.
