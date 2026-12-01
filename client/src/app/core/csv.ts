import { formatPercent } from "@angular/common";
import { Series } from "./analysis.models";

/**
 * Writes a histogram as an Excel-style CSV report: one row for each bin, and for each series its amount and its
 * share of the bin.
 * @param unit What the amounts count, for the column headings.
 */
export function histogramCsv<K extends string>(
    series: readonly Series<K>[],
    bins: readonly (Record<K, number> & { start: number; end: number})[],
    unit: string,
): string {
    const header = ['Bin', ...series.flatMap((item) => [`${item.label} (${unit})`, `${item.label} (%)`])];
    const rows = bins.map((bin) => {
        const total = series.reduce((sum, item) => sum + bin[item.key], 0);
        return [
            `${bin.start.toFixed(1)}-${bin.end.toFixed(1)}%`,
            ...series.flatMap((item) => [String(bin[item.key]), formatPercentage(bin[item.key], total)]),

        ];
    });
    return [header, ...rows].map((row) => row.join(',') + '\r\n').join('');
}

/** Saves text as a file by clicking a temporary link to it, which is the only way a page can start a download. */
export function downloadCsv(filename: string, csv: string): void {
    const url = URL.createObjectURL(new Blob([csv], {type: 'text/csv'}));
    const link = document.createElement('a');
    link.href = url;
    link.download = filename;
    link.click();
    URL.revokeObjectURL(url);
}

function formatPercentage(amount: number, total: number): string {
    const percentage = total === 0 ? 0 : (amount / total) * 100;
    return (roundHalfToEven(percentage * 100) / 100).toFixed(2);
}

function roundHalfToEven(value: number): number {
    const floor = Math.floor(value);
    if (value - floor !== 0.5) {
        return Math.round(value);
    }

    return floor % 2 === 0 ? floor : floor + 1;
}