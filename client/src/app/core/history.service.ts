import { effect, Injectable, signal } from "@angular/core";
import { AnalysisKind, AnalysisSummary, SavedAnalysis } from "./analysis.models";

export const HISTORY_STORAGE_KEY = 'midi-analyzer.history.v1';
export const MAX_SAVED_ANALYSES = 50;

@Injectable({ providedIn: 'root' })
export class HistoryService {
    private readonly saved = signal<SavedAnalysis[]>(readSaved());
    readonly entries = this.saved.asReadonly();

    constructor() {
        effect(() => writeSaved(this.saved()));
    }

    add(kind: AnalysisKind, summary: AnalysisSummary): SavedAnalysis {
        const entry = {id: newId(), savedAt: new Date().toISOString(), kind, summary } as SavedAnalysis;
        this.saved.update((entries) => [entry, ...entries].slice(0, MAX_SAVED_ANALYSES));
        return entry;
    }

    find(id: string): SavedAnalysis | undefined {
        return this.saved().find((entry) => entry.id === id);
    }

    remove(id: string): void {
        this.saved.update((entries) => entries.filter((entry) => entry.id !== id));
    }

    clear(): void {
        this.saved.set([]);
    }
}

function readSaved(): SavedAnalysis[] {
    try {
        const parsed: unknown = JSON.parse(localStorage.getItem(HISTORY_STORAGE_KEY) ?? '[]');
        return Array.isArray(parsed) ? parsed: [];
    } catch {
        // Storage is blocked or holds something that isn't JSON. Either way there is no history to show.
        return [];
    }
}

function writeSaved(entries: SavedAnalysis[] ): void {
        try {
            localStorage.setItem(HISTORY_STORAGE_KEY, JSON.stringify(entries));
        } catch {
            // Storage is full or blocked. The history still works until the page is closed.
        }
    }

    /** Unique enough for one browser's history. */
    function newId(): string {
        return `${Date.now().toString(36)}-${Math.random().toString(36).slice(2, 8)}`;
    }