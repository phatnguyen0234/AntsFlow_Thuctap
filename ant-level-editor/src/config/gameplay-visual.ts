export const GAMEPLAY_VISUAL = {
  // PNG import luôn được chuẩn hóa thành 40×40.
  importImageWidth: 40,
  importImageHeight: 40,

  // Vùng world an toàn tương ứng camera Unity.
 unitySafeWorldWidth: 16,
 unitySafeWorldHeight: 32,

  // Block chỉ chiếm 85% diện tích cell để không đè nhau.
  blockFillRatio: 0.85,

  // Queue gameplay chỉ hiện ba card đầu.
  visibleCardsPerLane: 3,

  // Kích thước card trong preview web.
  cardWidthPx: 62,
  cardHeightPx: 46,
  cardGapPx: 10,

  // Vị trí tương đối của các khu vực.
  mapTopMarginRatio: 0.04,
  mapHoleGapCells: 3,

  // Tính từ đáy grid lên.
  waitingYRatioFromBottom: 0.24,
  laneYRatioFromBottom: 0.1,

  // Khoảng cách ngang giữa các anchor.
  waitingXGapRatio: 0.15,
  laneXGapRatio: 0.21,
} as const;

export type GameplayVisualConfig =
  typeof GAMEPLAY_VISUAL;