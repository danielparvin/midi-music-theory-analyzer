import {CounterpointSummary, DissonanceSummary } from './analysis.models';

// Sample data for the specs. Nothing outside a *.spec.ts file imports this, so it stays out of the app.

export const COUNTERPOINT: CounterpointSummary = {
    fileNames: ['a.mid'],
    warnings: [],
    totals: { contrary: 0, similar: 0, oblique: 0},
    histogram: [],
};

export const DISSONANCE: DissonanceSummary = {
    fileNames: ['b.mid'],
    warnings: [],
    totals: { silence: 0, unison: 0, consonance: 0, dissonance: 0 },
    histogram: [],
}