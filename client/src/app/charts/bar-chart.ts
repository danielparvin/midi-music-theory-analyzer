import { BarController, BarElement, CategoryScale, Chart, LinearScale, Tooltip } from "chart.js";
import { Series } from "../core/analysis.models";
import { CHART_GRID, CHART_SURFACE, CHART_TEXT } from "./chart-theme";
import { Component, effect, ElementRef, input, viewChild } from "@angular/core";

Chart.register(BarController, BarElement, CategoryScale, LinearScale, Tooltip);

/** Each series across the normalized length of the analyzed pieces, as bars side by side or stacked. */
@Component({
    selector: 'app-bar-chart',
    template: `<canvas #canvas role="img" [attr.aria-label]="description()"></canvas>`,
    styles: `
        :host {
            display: block;
            height: clamp(280px, 50vw, 420px);
            position: relative;
        }
        `,
        })
export class BarChart {
    private readonly canvas = viewChild.required<ElementRef<HTMLCanvasElement>>('canvas');
    
    readonly series = input.required<readonly Series[]>();
    readonly labels = input.required<string[]>();
    readonly values = input.required<number[][]>();
    readonly valueTitle = input.required<string>();
    readonly description = input.required<string>();
    readonly stacked = input(false);

    constructor() {
        effect((onCleanup) => {
            const stacked = this.stacked();
            const values = this.values();
            const chart = new Chart(this.canvas().nativeElement, {
                type: 'bar',
                data: {
                    labels: this.labels(),
                    datasets: this.series().map((item, index) => ({
                        label: item.label,
                        data: values[index],
                        backgroundColor: item.color,
                        borderColor: CHART_SURFACE,
                        borderWidth: stacked ? 0 : {left: 1, right: 1},
                        borderRadius: stacked ? 0 : {topLeft: 4, topRight: 4},
                        borderSkipped: 'bottom' as const,
                        barPercentage: 1,
                        categoryPercentage: 0.8,
                    })),
                },
                options: {
                    animation: false,
                    maintainAspectRatio: false,
                    interaction: {mode: 'index', intersect: false},
                    plugins: {
                        legend: {display: false},
                        tooltip: {callbacks: {title: (items) => `${items[0].label}% of total length`}},
                        },
                    scales: {
                        x: {
                            stacked,
                            grid: {display: false},
                            ticks: {color: CHART_TEXT},
                            title: {display: true, text: '% Total Length', color: CHART_TEXT},
                        },
                        y: {
                            stacked,
                            beginAtZero: true,
                            max: stacked ? 100 : undefined,
                            border: {display: false},
                            grid: {color: CHART_GRID},
                            ticks: {color: CHART_TEXT, precision: 0},
                            title: {display: true, text: this.valueTitle(), color: CHART_TEXT},
                        },
                    },
                },
            });
            onCleanup(() => chart.destroy());
        });
    }
}