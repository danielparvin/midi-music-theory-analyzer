import { HttpClient, HttpErrorResponse } from "@angular/common/http";
import { inject, Injectable, signal } from "@angular/core";
import { HistoryService } from "./history.service";
import { AnalysisKind, AnalysisSummary, SavedAnalysis } from "./analysis.models";
import { firstValueFrom, Observable } from "rxjs";

const MAX_UPLOAD_BYTES = 128 * 1024;

/** Asks the server for an analysis and saves the answer to the history. */
@Injectable({providedIn: 'root'})
export class AnalysisService {
    private readonly http = inject(HttpClient);
    private readonly history = inject(HistoryService);

    readonly busy = signal(false);
    readonly error = signal<string | null>(null);

    /** @returns The saved analysis, or null if there is an error to show instead. */
    async upload(kind: AnalysisKind, file: File): Promise<SavedAnalysis | null> {
        if (file.size > MAX_UPLOAD_BYTES) {
            this.error.set('The file exceeds the maximum file size of 128KB!');
            return null;
        }

        const form = new FormData();
        form.append('file', file);
        return this.analyze(kind, this.http.post<AnalysisSummary>(`/api/${kind}/upload`, form));
    }

    /** @returns The saved analysis, or null if there is an error to show instead. */
    analyzeDemo(kind: AnalysisKind): Promise<SavedAnalysis | null> {
        return this.analyze(kind, this.http.post<AnalysisSummary>(`/api/${kind}/demo`, null));
    }

    clearError(): void {
        this.error.set(null);
    }

    private async analyze(kind: AnalysisKind, request: Observable<AnalysisSummary>): Promise<SavedAnalysis | null> {
        this.busy.set(true);
        this.error.set(null);
        try {
            return this.history.add(kind, await firstValueFrom(request));
        } catch (failure) {
            this.error.set((failure as HttpErrorResponse).error?.detail ?? 'Upload failed!');
            return null;
        } finally {
            this.busy.set(false);
        }
    }
}