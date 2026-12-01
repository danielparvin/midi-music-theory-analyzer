import { Component, computed, inject, input } from "@angular/core";
import { ANALYSIS_LABELS, AnalysisKind, SavedAnalysis } from "../core/analysis.models";
import { AnalysisService } from "../core/analysis.service";
import { UploadForm } from "../upload-form/upload-form";
import { Router } from "@angular/router";

/** Starts one kind of analysis, from an upload or from the demo piece, and then shows the saved result. */
@Component({
    selector: 'app-analyze-card',
    imports: [UploadForm],
    templateUrl: './analyze-card.html',
    styleUrl: './analyze-card.css',
})
export class AnalyzeCard {
    private readonly router = inject(Router);
    protected readonly analysis = inject(AnalysisService);

    readonly kind = input.required<AnalysisKind>();

    protected readonly heading = computed(() => `Upload a .midi, .mid, or .zip file for ${ANALYSIS_LABELS[this.kind()].toLowerCase()} analysis!`,);

    constructor() {
        this.analysis.clearError();
    }

    protected async analyzeFile(file: File): Promise<void> {
        await this.show(await this.analysis.upload(this.kind(), file));
    }

    protected async analyzeDemo(): Promise<void> {
        await this.show(await this.analysis.analyzeDemo(this.kind()));
    }

    private async show(saved: SavedAnalysis | null): Promise<void> {
        if (saved) {
            await this.router.navigate(['/history', saved.id]);
        }
    }
}