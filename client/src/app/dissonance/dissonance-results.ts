import { Component, computed, input } from "@angular/core";
import { BarChart } from "../charts/bar-chart";
import { DecimalPipe } from "@angular/common";
import { DonutChart } from "../charts/donut-chart";
import { DISSONANCE_SERIES, DissonanceSummary } from "../core/analysis.models";
import { downloadCsv, histogramCsv } from "../core/csv";

/** Shows one dissonance analysis. */
@Component({
    selector: 'app-dissonance-results',
    imports: [BarChart, DecimalPipe, DonutChart],
    templateUrl: './dissonance-results.html',
})
export class DissonanceResults {
    readonly summary = input.required<DissonanceSummary>();

    protected readonly series = DISSONANCE_SERIES;

    // The server reports ticks.
    // A tick's length differs from file to file, so the page shows shares of the total instead.
    protected readonly totals = computed(() => this.series.map((item => this.summary().totals[item.key])));
    protected readonly totalTicks = computed(() => this.totals().reduce((sum, ticks) => sum + ticks, 0));
    protected readonly binLabels = computed(() => this.summary().histogram.map((bin) => `${bin.start}-${bin.end}`));
    /** For each series, its share of each bin, as a percentage. */
    protected readonly binShares = computed(() => {
        const histogram = this.summary().histogram;
        const binTicks = histogram.map((bin) => this.series.reduce((sum, item) => sum + bin[item.key], 0));
        return this.series.map((item) => 
            histogram.map((bin, index) => 
                (binTicks[index] === 0 ? 0 : (bin[item.key] / binTicks[index]) * 100)
            ),
        );
    });

    protected percentage(ticks: number): number {
        return this.totalTicks() === 0 ? 0 : (ticks / this.totalTicks()) * 100;
    }

    protected downloadCsv(): void {
        downloadCsv('dissonance-histogram.csv', histogramCsv(this.series, this.summary().histogram, 'ticks'));
    }
}