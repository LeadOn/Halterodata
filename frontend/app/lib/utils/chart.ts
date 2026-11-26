/**
 * Géométrie des graphiques SVG du site, calculée hors des templates.
 *
 * Aucune librairie de graphiques : les tracés sont simples (une courbe, des
 * barres) et restent lisibles sans JavaScript, puisque rendus côté serveur.
 */

export interface ChartBox {
  width: number;
  height: number;
  /** Marges intérieures : gauche (axe des valeurs), droite, haut, bas (axe des libellés). */
  left: number;
  right: number;
  top: number;
  bottom: number;
}

export interface Tick {
  label: string;
  /** Position sur l'axe, en unités du `viewBox`. */
  position: number;
}

export interface LinePoint {
  x: number;
  y: number;
  label: string;
  value: number;
}

export interface LineChart {
  /** Tracé SVG (`d`) de la courbe, vide sans point. */
  path: string;
  points: LinePoint[];
  yTicks: Tick[];
}

const round = (value: number): number => Math.round(value * 10) / 10;

/** Graduations « rondes » couvrant `[min, max]`, environ `count` pas. */
export function niceTicks(min: number, max: number, count = 4): number[] {
  if (max <= min) return [min];
  const rawStep = (max - min) / count;
  const magnitude = 10 ** Math.floor(Math.log10(rawStep));
  const step =
    [1, 2, 2.5, 5, 10]
      .map((factor) => factor * magnitude)
      .find((candidate) => candidate >= rawStep) ?? rawStep;
  const ticks: number[] = [];
  for (
    let tick = Math.floor(min / step) * step;
    tick <= max + step / 2;
    tick += step
  ) {
    ticks.push(round(tick));
  }
  return ticks;
}

/**
 * Courbe des valeurs, dans l'ordre. Les points sans valeur sont sautés : la
 * courbe relie les saisons connues.
 */
export function buildLineChart(
  entries: {label: string; value: number | null}[],
  box: ChartBox,
): LineChart {
  const known = entries.filter(
    (entry): entry is {label: string; value: number} => entry.value !== null,
  );
  if (known.length === 0) return {path: "", points: [], yTicks: []};

  const values = known.map((entry) => entry.value);
  const ticks = niceTicks(Math.min(...values), Math.max(...values));
  const low = ticks[0] ?? 0;
  const high = ticks.at(-1) ?? low;
  const span = high - low || 1;
  const innerWidth = box.width - box.left - box.right;
  const innerHeight = box.height - box.top - box.bottom;
  const y = (value: number): number =>
    round(box.top + innerHeight - ((value - low) / span) * innerHeight);
  const step = entries.length > 1 ? innerWidth / (entries.length - 1) : 0;
  const x = (index: number): number =>
    round(box.left + (entries.length > 1 ? index * step : innerWidth / 2));

  const points: LinePoint[] = [];
  entries.forEach((entry, index) => {
    if (entry.value === null) return;
    points.push({
      x: x(index),
      y: y(entry.value),
      label: entry.label,
      value: entry.value,
    });
  });

  return {
    path: points
      .map((point, index) => `${index === 0 ? "M" : "L"}${point.x} ${point.y}`)
      .join(" "),
    points,
    yTicks: ticks.map((tick) => ({label: String(tick), position: y(tick)})),
  };
}

export interface Bar {
  x: number;
  y: number;
  width: number;
  height: number;
  label: string;
  value: number;
}

/** Barres verticales partant de zéro, une par entrée. */
export function buildBarChart(
  entries: {label: string; value: number}[],
  box: ChartBox,
): {bars: Bar[]; yTicks: Tick[]} {
  if (entries.length === 0) return {bars: [], yTicks: []};
  const ticks = niceTicks(0, Math.max(...entries.map((entry) => entry.value)));
  const high = ticks.at(-1) || 1;
  const innerWidth = box.width - box.left - box.right;
  const innerHeight = box.height - box.top - box.bottom;
  const slot = innerWidth / entries.length;
  const width = round(slot * 0.62);
  const y = (value: number): number =>
    round(box.top + innerHeight - (value / high) * innerHeight);
  return {
    bars: entries.map((entry, index) => ({
      x: round(box.left + index * slot + (slot - width) / 2),
      y: y(entry.value),
      width,
      height: round(box.top + innerHeight - y(entry.value)),
      label: entry.label,
      value: entry.value,
    })),
    yTicks: ticks.map((tick) => ({label: String(tick), position: y(tick)})),
  };
}

/** Zone de survol d'un point : bande verticale sur toute la hauteur du tracé. */
export interface HoverBand {
  x: number;
  width: number;
}

/**
 * Bandes de survol autour de points ordonnés de gauche à droite : chaque bande
 * va du milieu avec le point précédent au milieu avec le suivant, les bords du
 * tracé fermant la première et la dernière. Le pointeur n'a pas à viser le
 * point lui-même.
 */
export function buildHoverBands(xs: number[], box: ChartBox): HoverBand[] {
  const left = box.left;
  const right = box.width - box.right;
  return xs.map((x, index) => {
    const previous = xs[index - 1];
    const next = xs[index + 1];
    const start = previous === undefined ? left : (previous + x) / 2;
    const end = next === undefined ? right : (x + next) / 2;
    return {x: round(start), width: round(end - start)};
  });
}
