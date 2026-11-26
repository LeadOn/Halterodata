import {describe, expect, it} from "vitest";
import {
  buildBarChart,
  buildHoverBands,
  buildLineChart,
  niceTicks,
} from "~/lib/utils/chart";
import type {ChartBox} from "~/lib/utils/chart";

const box: ChartBox = {
  width: 100,
  height: 100,
  left: 0,
  right: 0,
  top: 0,
  bottom: 0,
};

describe("niceTicks", () => {
  it("choisit des pas ronds couvrant les valeurs", () => {
    expect(niceTicks(255, 300)).toEqual([240, 260, 280, 300]);
    expect(niceTicks(0, 790)).toEqual([0, 200, 400, 600, 800]);
  });
});

describe("buildLineChart", () => {
  it("place les points et saute les valeurs absentes", () => {
    const chart = buildLineChart(
      [
        {label: "a", value: 0},
        {label: "b", value: null},
        {label: "c", value: 10},
      ],
      box,
    );

    expect(chart.points.map(({x, y}) => [x, y])).toEqual([
      [0, 100],
      [100, 0],
    ]);
    expect(chart.path).toBe("M0 100 L100 0");
  });

  it("ne trace rien sans valeur", () => {
    expect(buildLineChart([{label: "a", value: null}], box).path).toBe("");
  });
});

describe("buildBarChart", () => {
  it("fait partir les barres de zéro", () => {
    const {bars} = buildBarChart(
      [
        {label: "a", value: 5},
        {label: "b", value: 10},
      ],
      box,
    );

    expect(bars[1]?.height).toBe(100);
    expect(bars[0]?.height).toBe(50);
  });
});

describe("buildHoverBands", () => {
  it("partage le tracé entre les points, à mi-chemin", () => {
    expect(buildHoverBands([10, 50, 90], box)).toEqual([
      {x: 0, width: 30},
      {x: 30, width: 40},
      {x: 70, width: 30},
    ]);
  });

  it("donne tout le tracé à un point seul", () => {
    expect(buildHoverBands([40], box)).toEqual([{x: 0, width: 100}]);
  });
});
