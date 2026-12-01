import { DecimalPipe } from "@angular/common";
import { Component, computed, input } from "@angular/core";

import { BarChart } from "../charts/bar-chart";
import { DonutChart } from "../charts/donut-chart";
import { CounterpointSummary, MOTION_SERIES } from "../core/analysis.models";
import { downloadCsv, histogramCsv } from "../core/csv";

/** Shows one counterpoint analysis. */
@Component({
    selector: 'app-counterpoint-results',
    imports: [BarChart, DecimalPipe, DonutChart],
    templateUrl: './counterpoint-results.html',
})
export class CounterpointResults {
    readonly summary = input.required<CounterpointSummary>();

    protected readonly series = MOTION_SERIES;
    protected readonly totals = computed(() => this.series.map((item) => this.summary().totals[item.key]));
    protected readonly totalEvents = computed(() => this.totals().reduce((sum, count) => sum + count, 0));
    protected readonly binLabels = computed(() => this.summary().histogram.map((bin) => `${bin.start}-${bin.end}`));
    protected readonly binValues = computed(() => this.series.map((item) => this.summary().histogram.map((bin) => bin[item.key])),);

    /** Whether the histogram has anything to draw. It includes parallel events, which the totals don't. */
    protected readonly hasHistogramEvents = computed(() => this.binValues().some((values) => values.some((count) => count > 0)));

    protected percentage(count: number): number {
        return this.totalEvents() === 0 ? 0 : (count / this.totalEvents()) * 100;
    }

    protected downloadCsv(): void {
        downloadCsv('counterpoint-histogram.csv', histogramCsv(this.series, this.summary().histogram, 'total'));
    }
}