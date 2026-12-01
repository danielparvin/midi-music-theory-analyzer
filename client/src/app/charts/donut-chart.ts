
import { ArcElement, Chart, DoughnutController, Tooltip } from "chart.js";
import { CHART_SURFACE } from "./chart-theme";
import { Component, effect, ElementRef, input, viewChild } from "@angular/core";
import { Series } from "../core/analysis.models";

Chart.register(ArcElement, DoughnutController, Tooltip);

/** The share of each series in a total. The Legend besie it carries the exact numbers. */
@Component({
    selector: 'app-donut-chart',
    template: `<canvas #canvas role="img" [attr.aria-label]="description()"></canvas>`,
    styles: `
        :host {
            display: block;
            height: 180px;
            position: relative;
            width: 180px;
        }
        `,
})
export class DonutChart {
    private readonly canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');

    readonly series = input.required<readonly Series[]>();
    readonly values = input.required<number[]>();
    readonly description = input.required<string>();

    constructor() {
        effect((onCleanup) => {
            const series = this.series();
            const chart = new Chart(this.canvas().nativeElement, {
                type: 'doughnut',
                data: {
                    labels: series.map((item) => item.label),
                    datasets: [
                        {
                            data: this.values(),
                            backgroundColor: series.map((item) => item.color),
                            borderColor: CHART_SURFACE,
                            borderWidth: 2,
                            hoverOffset: 4,
                        },
                    ],
                },
                options: {
                    animation: false,
                    cutout: '58%',
                    maintainAspectRatio: false,
                    plugins: {legend: {display: false}},
                },
            });
            onCleanup(() => chart.destroy());
        });
    }
}