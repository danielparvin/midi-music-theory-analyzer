import { Component, computed, inject, input } from "@angular/core";
import { CounterpointResults } from "../counterpoint/counterpoint-results";
import { DatePipe } from "@angular/common";
import { DissonanceResults } from "../dissonance/dissonance-results";
import { RouterLink } from "@angular/router";
import { HistoryService } from "../core/history.service";
import { ANALYSIS_LABELS } from "../core/analysis.models";

/** The page for one saved analysis, whether it was made a moment ago or on a past visit. */
@Component({
    selector: 'app-saved-analysis',
    imports: [CounterpointResults, DatePipe, DissonanceResults, RouterLink],
    templateUrl: './saved-analysis.html',
})
export class SavedAnalysisPage {
    private readonly history = inject(HistoryService);

    readonly id = input.required<string>();
    protected readonly labels = ANALYSIS_LABELS;
    protected readonly saved = computed(() => this.history.find(this.id()));
}