import { HttpTestingController, provideHttpClientTesting } from "@angular/common/http/testing";
import { HistoryService } from "./history.service";
import { TestBed } from "@angular/core/testing";
import { provideHttpClient } from "@angular/common/http";

import {AnalysisService} from './analysis.service';
import { COUNTERPOINT, DISSONANCE } from "./testing";

describe('AnalysisService', () => {
    let service: AnalysisService;
    let history: HistoryService;
    let http: HttpTestingController;

    beforeEach(() => {
        localStorage.clear();
        TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()]});
        service = TestBed.inject(AnalysisService);
        history = TestBed.inject(HistoryService);
        http = TestBed.inject(HttpTestingController);
    });

    afterEach(() => http.verify());

    it('posts the file to the chosen analysis and saves the result', async () => {
        const result = service.upload('dissonance', new File(['x'], 'b.mid'));

        expect(service.busy()).toBe(true);
        const request = http.expectOne({method: 'POST', url: '/api/dissonance/upload'});
        expect((request.request.body as FormData).get('file')).toBeInstanceOf(File);
        request.flush(DISSONANCE);

        const saved = await result;
        expect(saved).toMatchObject({kind: 'dissonance', summary: DISSONANCE});
        expect(history.entries()).toEqual([saved]);
        expect(service.busy()).toBe(false);
    });

    it('runs the demo', async () => {
        const result = service.analyzeDemo('counterpoint');
        http.expectOne({method: 'POST', url: '/api/counterpoint/demo'}).flush(COUNTERPOINT);

        expect(await result).toMatchObject({kind: 'counterpoint', summary: COUNTERPOINT});
    });

    it('shows the reason for a rejected upload and saves nothing', async () => {
        const result = service.upload('counterpoint', new File(['x'], 'a.txt'));
        http.expectOne('/api/counterpoint/upload').flush({detail: 'Uploaded file must be a .MID, .MIDI, or .ZIP file!'}, {status: 400, statusText: 'Bad Request'});

        expect(await result).toBeNull();
        expect(service.error()).toBe('Uploaded file must be a .MID, .MIDI, or .ZIP file!');
        expect(history.entries()).toEqual([]);
    });

    it('falls back to a generic message when the failure has no detail', async () => {
        const result = service.upload('counterpoint', new File(['x'], 'a.mid'));
        http.expectOne('/api/counterpoint/upload').flush('', {status: 500, statusText: 'Server Error'});

        expect(await result).toBeNull();
        expect(service.error()).toBe('Upload failed!');
    });

    it('rejects oversized files without sending them', async () => {
        const result = await service.upload('counterpoint', new File([new Uint8Array(128 * 1024 + 1)], 'big.mid'));

        expect(result).toBeNull();
        expect(service.error()).toBe('The file exceeds the maximum file size of 128KB!');
        http.expectNone('/api/counterpoint/upload');
    });

    it('clears the last error when the next analysis starts', async () => {
        service.error.set('Old news');

        const result = service.analyzeDemo('dissonance');
        expect(service.error()).toBeNull();
        http.expectOne('/api/dissonance/demo').flush(DISSONANCE);
        await result;
    });
});