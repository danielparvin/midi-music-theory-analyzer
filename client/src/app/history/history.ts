import { DatePipe } from "@angular/common";
import { Component, inject } from "@angular/core";
import { RouterLink } from "@angular/router";
import { HistoryService } from "../core/history.service";
import { ANALYSIS_LABELS } from "../core/analysis.models";

/** Every analysis saved in this browser, newest first. */
@Component({
    selector: 'app-history',
    imports: [DatePipe, RouterLink],
    templateUrl: './history.html',
    styleUrl: './history.css',
})
export class History {
    protected readonly history = inject(HistoryService);
    protected readonly labels = ANALYSIS_LABELS;
}