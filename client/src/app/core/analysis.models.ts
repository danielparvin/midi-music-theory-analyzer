// These interfaces mirror the records that the API returns.
// Keep them in step with the C# models.
export interface MotionTotals {
  contrary: number;
  similar: number;
  oblique: number;
}

export interface HistogramBin extends MotionTotals {
  start: number;
  end: number;
}

export interface CounterpointSummary {
  fileNames: string[];
  warnings: string[];
  totals: MotionTotals;
  histogram: HistogramBin[];
}

/** How long each characteristic lasts, in MIDI ticks. */
export interface DissonanceTotals {
  silence: number;
  unison: number;
  consonance: number;
  dissonance: number;
}

export interface DissonanceBin extends DissonanceTotals {
  start: number;
  end: number;
}

export interface DissonanceSummary {
  fileNames: string[];
  warnings: string[];
  totals: DissonanceTotals;
  histogram: DissonanceBin[];
}

/** One of the things a chart, legend, or table column shows. */
export interface Series<K extends string = string> {
  key: K;
  label: string;
  color: string;
}

/** Fixed order and colors, so that a motion type looks the same in every chart. */
export const MOTION_SERIES: readonly Series<keyof MotionTotals>[] = [
  { key: 'contrary', label: 'Contrary Motion Events', color: '#ff6347' },
  { key: 'similar', label: 'Similar Motion Events', color: '#227bff' },
  { key: 'oblique', label: 'Oblique Motion Events', color: '#00d084' },
];

export const DISSONANCE_SERIES: readonly Series<keyof DissonanceTotals>[] = [
  {key: 'dissonance', label: 'Dissonance', color: '#ff6347'},
  {key: 'consonance', label: 'Consonance', color: '#227bff' },
  {key: 'unison', label: 'Unison', color: '#00d084' },
  {key: 'silence', label: 'Silence', color: '#b8c0cc'},
];

/** The kinds of analysis. Each is also the last part of its API URL and of its page's URL. */
export type AnalysisKind = 'counterpoint' | 'dissonance';

export const ANALYSIS_LABELS: Record<AnalysisKind, string> = {
  counterpoint: 'Counterpoint',
  dissonance: 'Dissonance',
}

export type AnalysisSummary = CounterpointSummary | DissonanceSummary;

interface SavedBase {
  id: string;
  /** ISO-8601 */
  savedAt: string;
}

export interface SavedCounterpoint extends SavedBase {
  kind: 'counterpoint';
  summary: CounterpointSummary;
}

export interface SavedDissonance extends SavedBase {
  kind: 'dissonance';
  summary: DissonanceSummary;
}

export type SavedAnalysis = SavedCounterpoint | SavedDissonance;