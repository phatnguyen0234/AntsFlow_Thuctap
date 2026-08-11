import type { LevelV1 } from "../level/level-v1";

export function serializeLevelJson(level: LevelV1): string {
  return `${JSON.stringify(level, null, 2)}\n`;
}

export function downloadLevelJson(level: LevelV1): void {
  const json = serializeLevelJson(level);
  const blob = new Blob([json], {
    type: "application/json;charset=utf-8",
  });

  const url = URL.createObjectURL(blob);
  const link = document.createElement("a");

  link.href = url;
  link.download = `${level.levelId}.json`;

  document.body.appendChild(link);
  link.click();
  link.remove();

  URL.revokeObjectURL(url);
}