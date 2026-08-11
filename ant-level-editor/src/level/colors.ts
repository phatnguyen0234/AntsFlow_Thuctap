import type {
  AntColorName,
} from "./level-v1";

export type CellType =
  | "Empty"
  | AntColorName;

export type MapToken =
  | "."
  | "R"
  | "W"
  | "P"
  | "B"
  | "Y"
  | "G"
  | "U"
  | "C"
  | "D"
  | "O"
  | "N"
  | "A"
  | "K"
  | "E";

export interface AntColorDefinition {
  name: AntColorName;
  token: Exclude<MapToken, ".">;
  hex: string;
}

export const ANT_COLOR_PALETTE:
  readonly AntColorDefinition[] = [
    {
      name: "Red",
      token: "R",
      hex: "#EB3737",
    },
    {
      name: "White",
      token: "W",
      hex: "#F0F0EB",
    },
    {
      name: "Pink",
      token: "P",
      hex: "#FF78AF",
    },
    {
      name: "Blue",
      token: "B",
      hex: "#2D6EE6",
    },
    {
      name: "Green",
      token: "G",
      hex: "#23BE4B",
    },
    {
      name: "Yellow",
      token: "Y",
      hex: "#F5D723",
    },
    {
      name: "Purple",
      token: "U",
      hex: "#873CC8",
    },
    {
      name: "Cyan",
      token: "C",
      hex: "#23BEDC",
    },
    {
      name: "DarkBlue",
      token: "D",
      hex: "#1E415A",
    },
    {
      name: "Orange",
      token: "O",
      hex: "#F58219",
    },
    {
      name: "Brown",
      token: "N",
      hex: "#7D4619",
    },
    {
      name: "Gray",
      token: "A",
      hex: "#879196",
    },
    {
      name: "Black",
      token: "K",
      hex: "#191919",
    },
    {
      name: "Beige",
      token: "E",
      hex: "#E1B98C",
    },
  ];

const colorByName =
  new Map<AntColorName, AntColorDefinition>(
    ANT_COLOR_PALETTE.map(
      definition =>
        [
          definition.name,
          definition,
        ] as const
    )
  );

const colorByToken =
  new Map<
    Exclude<MapToken, ".">,
    AntColorName
  >(
    ANT_COLOR_PALETTE.map(
      definition =>
        [
          definition.token,
          definition.name,
        ] as const
    )
  );

export function getCellDisplayColor(
  cell: CellType
): string {
  if (cell === "Empty") {
    return "#202020";
  }

  return (
    colorByName.get(cell)?.hex ??
    "#FF00FF"
  );
}

export function cellToToken(
  cell: CellType
): MapToken {
  if (cell === "Empty") {
    return ".";
  }

  return (
    colorByName.get(cell)?.token ??
    "."
  );
}

export function tokenToCell(
  token: string
): CellType | null {
  if (token === ".") {
    return "Empty";
  }

  const color =
    colorByToken.get(
      token as Exclude<MapToken, ".">
    );

  return color ?? null;
}