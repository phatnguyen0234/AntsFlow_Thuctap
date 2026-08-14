BAO CAO TONG KET DU AN ANTSFLOW2D

- Ten du an: AntsFlow2D
- Nen tang phat trien: Unity 2D
- Ngon ngu lap trinh chinh: C#
- Cong cu mo rong: React + TypeScript + Vite cho level editor ngoai Unity
- Thoi diem tong hop: 14/08/2026
- Repository: https://github.com/phatnguyen0234/AntsFlow_Thuctap

1. Tong quan de tai

AntsFlow2D la mot game giai do 2D duoc xay dung tren Unity. Nguoi choi thao tac cac the kien theo tung mau sac, dua kien tu hang doi vao o cho, sau do kien di chuyen theo duong tim duoc den cac khoi cung mau tren ban do, xu ly khoi muc tieu va mang ve dich cuoi. Du an huong toi viec xay dung mot gameplay de hieu, co tinh chien luoc, de mo rong level, dong thoi co he thong cong cu ho tro tao noi dung nhanh hon trong qua trinh phat trien.

2. Muc tieu du an

- Xay dung mot game giai do 2D co gameplay ro rang va de tuong tac.
- To chuc source code theo huong de mo rong va de bao tri.
- Tach biet du lieu level khoi runtime gameplay.
- Ho tro nhieu cach tao level, bao gom tao thu cong, import tu anh va import tu JSON.
- Xay dung nen tang cho viec phat trien them level, giao dien, cong cu va noi dung trong tuong lai.

3. Cong nghe va cong cu su dung

- Unity 2022.3 LTS
- C#
- ScriptableObject de quan ly du lieu level
- Unity Editor scripting de xay dung cong cu tao va import level
- JSON level pipeline de doc, validate va tao LevelData asset
- React, TypeScript va Vite de chuan bi cho standalone level editor
- Git va GitHub de quan ly ma nguon va tai lieu bao cao

4. Mo ta gameplay

Gameplay cua AntsFlow2D tap trung vao co che thao tac theo mau:

- Moi the bai dai dien cho mot nhom kien co mau va so luong xac dinh.
- The bai duoc sap xep trong cac lane cua hang doi.
- Nguoi choi chi co the lay the hop le o vi tri dau cua lane.
- Khi the duoc dua vao waiting slot, kien se duoc sinh ra lan luot.
- Moi con kien tim duong den khoi muc tieu cung mau tren ban do.
- Sau khi den muc tieu, kien lay khoi va di chuyen ve dich cuoi.
- Man choi ket thuc khi tat ca khoi da duoc xu ly hoac khi khong con nuoc di hop le.

Game ket hop giua quyet dinh thu tu lay the, kha nang quan ly o cho, va logic tim duong tren luoi 2D.

5. Kien truc he thong

He thong hien tai duoc to chuc thanh 4 nhom chinh:

5.1. Nhom gameplay runtime

- `GameController`: dieu phoi luong gameplay, xu ly thao tac chon the, kiem tra trang thai thang thua, reset level va chuyen level.
- `QueueManager`: quan ly toan bo he thong hang doi, nhom card theo tung lane va cap nhat kha nang tuong tac.
- `QueueLane`: quan ly du lieu logic va card hien thi trong tung lane, ho tro visible card va thao tac lay front card.
- `WaitingSlot`: quan ly cac the da duoc dua vao khu cho tam thoi.
- `Card`: bieu dien the kien, hien thi mau sac va so luong kien.
- `Ant`: dieu khien tung don vi kien di chuyen tren map, xu ly waypoint va mang khoi ve dich.
- `AntPool`: tai su dung doi tuong kien de giam chi phi tao huy lien tuc.
- `BlockCell`: bieu dien khoi muc tieu theo mau tren ban do.
- `MapManager`: xay dung luoi, chuyen doi toa do, dat block, tim duong, reserve muc tieu va cap nhat node sau khi khoi bi xu ly.

5.2. Nhom du lieu va quan ly level

- `LevelData`: luu du lieu man choi gom grid, hole, waiting slot, queue lane, queue card, map cell va map pattern.
- `LevelCatalog`: danh sach cac level duoc su dung trong runtime.
- `LevelBuilder`: nap level hien tai, dung map, queue va layout theo du lieu level.
- `MapCellData` va `QueueCardData`: cac cau truc du lieu nho cho map va queue.
- `MapColorTokenUtility`: trung tam chuyen doi token, mau va display color cho tat ca cac loai ant color.

5.3. Nhom cong cu editor trong Unity

- `LevelEditorWindow`: custom editor de chinh sua level bang preview map, queue, waiting slot, lane va layout.
- `ImageToMapConverter`: import map tu PNG 40x40, doc pixel, match mau, dem so o colored, empty va unknown.
- `MapImportPalette`: bang quy doi mau anh sang mau trong game.
- `LevelJsonImporter`: import file JSON level thu cong tu menu editor.
- `LevelJsonAutoImporter`: tu dong import khi file JSON duoc them hoac cap nhat trong thu muc quy dinh.
- `LevelDataAssetWriter`: tao hoac cap nhat `LevelData.asset` tu du lieu da duoc validate va convert.

5.4. Nhom cong cu level editor ngoai Unity

Thu muc `ant-level-editor` la nen tang cho mot standalone level editor:

- Su dung React, TypeScript va Vite.
- Co cac module cho queue editor, grid canvas, gameplay preview, validation panel va level JSON I/O.
- Ho tro huong phat trien tao level ben ngoai Unity, sau do dua nguoc tro lai pipeline cua du an.

6. Quy trinh du lieu level

Du an hien tai ho tro nhieu cach lam level:

6.1. Tao level truc tiep trong Unity

- Chinh sua `LevelData` thong qua custom `LevelEditorWindow`.
- Ve map, dat hole, waiting slot, lane va queue card.
- Chuyen preview thanh `mapPattern`, sau do sinh `mapCells`.

6.2. Import map tu anh PNG

- Chon anh map 40x40.
- Dung `MapImportPalette` de match mau pixel voi `AntColor`.
- Sinh preview map va thong ke ket qua import.
- Validate unknown pixel truoc khi apply vao `LevelData`.

6.3. Import level tu JSON

- Doc file JSON qua DTO.
- Validate schema, grid, map, layout, queue lane va so luong mau.
- Convert DTO thanh `LevelDefinition`.
- Tao hoac cap nhat `LevelData.asset` trong Unity.

Quy trinh nay giup du an di tu mot he thong sua level thu cong sang mot pipeline du lieu co cau truc va de mo rong hon.

7. Cac chuc nang da hoan thanh

Tinh den thoi diem tong hop, du an da dat duoc cac nhom chuc nang chinh sau:

7.1. Chuc nang gameplay

- Co che chon card theo lane.
- Co che waiting slot.
- Sinh kien va di chuyen theo path.
- Tim duong tren luoi 2D.
- Reserve va xu ly block muc tieu theo mau.
- Co che thang thua va chuyen level co ban.
- Object pooling cho kien.

7.2. Chuc nang du lieu va level

- Ho tro nhieu level.
- Luu tru level bang ScriptableObject.
- Luu map bang `mapPattern` va `mapCells`.
- Validate so luong mau giua queue va map.
- Quan ly level catalog de runtime su dung.

7.3. Chuc nang editor trong Unity

- Level editor co preview map.
- Chinh sua queue, hole, waiting slot, lane position.
- Import map tu PNG.
- Match mau exact va nearest.
- Canh bao unknown pixel.
- Apply map preview vao `LevelData`.
- Import level tu JSON.
- Auto-import JSON thanh LevelData asset.

7.4. Mo rong he thong mau

He thong mau da duoc mo rong tu mot so mau co ban thanh tap mau lon hon:

- Red
- White
- Pink
- Blue
- Green
- Yellow
- Purple
- Cyan
- DarkBlue
- Orange
- Brown
- Gray
- Black
- Beige

Tat ca duoc dong bo thong qua `MapColorTokenUtility` de tranh lap logic giua card, block, map va import pipeline.

7.5. Cong cu level editor ngoai Unity

- Tao scaffold cho `ant-level-editor`.
- To chuc component va validation panel.
- Chuan bi I/O cho JSON level.
- Tao gameplay preview va queue preview trong level editor web.

8. Ket qua dat duoc qua cac giai doan

Du an da tien trien qua cac giai doan ro rang:

- Giai doan 1: tim hieu bai toan, gameplay va kien truc source code.
- Giai doan 2: phan tich requirement, gameplay flow, win/lose va cau truc level.
- Giai doan 3: mo rong he thong mau, import map tu anh va cai tien level editor trong Unity.
- Giai doan 4: xay dung JSON level pipeline, auto-import va refactor queue runtime.
- Giai doan 5: chuan bi nen tang cho standalone level editor ben ngoai Unity.

Ket qua lon nhat cua du an khong chi nam o gameplay dang choi duoc, ma con o viec hinh thanh mot he thong cong cu va pipeline du lieu de tiep tuc tao noi dung nhanh hon.

9. Cau truc thu muc source code

Mot so thu muc quan trong trong repo:

- `Assets/Scripts`: source code runtime gameplay.
- `Assets/Editor`: source code editor tool trong Unity.
- `Assets/Scripts/LevelJson`: lop du lieu, converter va validator cho JSON level.
- `Assets/Editor/LevelJson`: importer, auto-importer va asset writer cho JSON level.
- `Assets/Data`: level asset, palette, json data va tai nguyen map import.
- `Assets/Scenes`: scene choi game.
- `ProjectSettings`: cau hinh Unity project.
- `ant-level-editor`: level editor ben ngoai Unity duoc viet bang React + TypeScript + Vite.

10. Kho khan va han che hien tai

- Du an co nhieu module lien ket voi nhau, nen moi thay doi gameplay can kiem tra tren nhieu thanh phan.
- Pathfinding, reserve block va waiting slot yeu cau test can than de tranh phat sinh edge case.
- JSON import pipeline da hinh thanh, nhung van can test rong hon tren nhieu bo du lieu.
- Standalone level editor moi o giai doan nen tang, chua phai cong cu hoan thien.
- README hien tai van chua phan anh day du tat ca cac tien trien ky thuat moi nhat cua du an.

11. Huong phat trien tiep theo

- Hoan thien va test day du pipeline import level tu JSON.
- Dong bo standalone level editor voi runtime Unity mot cach tron ven hon.
- Mo rong he thong level va bo sung them man choi moi.
- Cai tien giao dien trong game va quy trinh level flow.
- Tang cuong validation, debug tools va bo test cho gameplay.
- Toi uu them cho queue system, movement va scene integration.

12. Danh gia tong ket

AntsFlow2D da phat trien tu mot prototype gameplay co ban thanh mot du an co cau truc ro rang hon, co data pipeline ro rang hon, va co cong cu ho tro tao level ngay trong Unity cung nhu ben ngoai Unity. Phan quan trong nhat cua du an hien tai la kha nang mo rong: gameplay, du lieu, level import, validation va editor tooling deu dang duoc tach thanh tung lop chuc nang de de bao tri va nang cap.

13. Ket luan

Tinh den ngay 14/08/2026, AntsFlow2D da dat duoc mot nen tang phat trien kha day du cho mot game giai do 2D tren Unity. Du an khong chi co gameplay chinh da duoc xay dung, ma con duoc bo sung cac cong cu quan trong nhu level editor, image import, JSON import va standalone editor scaffold. Day la mot ket qua co gia tri thuc te cho qua trinh thuc tap va la co so tot de tiep tuc hoan thien thanh mot san pham day du hon trong giai doan tiep theo.
