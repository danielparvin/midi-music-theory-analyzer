import { TestBed } from "@angular/core/testing";
import { HistoryService } from "../core/history.service";
import { DISSONANCE } from "../core/testing";
import { AnalyzeCard } from './analyze-card';
import { provideHttpClient } from "@angular/common/http";
import { HttpTestingController, provideHttpClientTesting } from "@angular/common/http/testing";
import { provideRouter, Router } from "@angular/router";

describe('AnalyzeCard', () => {
    async function setup() {
        localStorage.clear();
        TestBed.configureTestingModule({
            providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([{path: '**', children: []}])],
        });
        const fixture = TestBed.createComponent(AnalyzeCard);
        fixture.componentRef.setInput('kind', 'dissonance');
        await fixture.whenStable();
        const element: HTMLElement = fixture.nativeElement;
        const navigate = vi.spyOn(TestBed.inject(Router), 'navigate');
        return {fixture, element, navigate, http: TestBed.inject(HttpTestingController)};
    }

    function chooseFile(element: HTMLElement, file: File): void {
        const picker = element.querySelector<HTMLInputElement>('input[type=file]')!;
        Object.defineProperty(picker, 'files', {value: [file], configurable: true});
        picker.dispatchEvent(new Event('change'));
    }

    it('names its kind of analysis in the heading', async () => {
        const {element} = await setup();

        expect(element.querySelector('h2')?.textContent).toContain('for dissonance analysis');
    });

    it('goes to the saved analysis after a succesful upload', async () => {
        const {element, navigate, http} = await setup();

        chooseFile(element, new File(['x'], 'b.mid'));
        http.expectOne('/api/dissonance/upload').flush(DISSONANCE);

        await vi.waitFor(() => expect(navigate).toHaveBeenCalled());
        const [saved] = TestBed.inject(HistoryService).entries();
        expect(navigate).toHaveBeenCalledWith(['/history', saved.id]);
    });

    it('goes to the saved analysis after the demo', async () => {
        const {element, navigate, http} = await setup();

        element.querySelector<HTMLButtonElement>('.demo button')!.click();
        http.expectOne('/api/dissonance/demo').flush(DISSONANCE);

        await vi.waitFor(() => expect(navigate).toHaveBeenCalled());
    });

    it('shows why an upload failed and stays on the page', async () => {
        const {fixture, element, navigate, http} = await setup();

        chooseFile(element, new File(['x'], 'a.txt'));
        http.expectOne('/api/dissonance/upload').flush({detail: 'Nope!'}, {status: 400, statusText: 'Bad Request'});
        
        await vi.waitFor(() => {
            fixture.detectChanges();

            expect(element.querySelector('[role=alert]')?.textContent).toContain('Nope!');
        });
        expect(navigate).not.toHaveBeenCalled();
    });
});