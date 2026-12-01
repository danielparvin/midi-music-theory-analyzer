import { TestBed } from "@angular/core/testing";
import { provideRouter } from "@angular/router";
import { HistoryService } from "../core/history.service";
import { COUNTERPOINT, DISSONANCE } from "../core/testing";
import { History } from './history';

describe('History', () => {
    async function setup() {
        localStorage.clear();
        TestBed.configureTestingModule({providers: [provideRouter([])]});
        const history = TestBed.inject(HistoryService);
        const first = history.add('counterpoint', COUNTERPOINT);
        const second = history.add('dissonance', DISSONANCE);
        const fixture = TestBed.createComponent(History);
        await fixture.whenStable();
        return {fixture, element: fixture.nativeElement as HTMLElement, history, first, second};
    }

    it('links to each saved analysis, newest first', async () => {
        const {element, first, second } = await setup();
        const links = [...element.querySelectorAll('.entry a')];
        expect(links.map((link) => link.getAttribute('href'))).toEqual([`/history/${second.id}`, `/history/${first.id}`]);
        expect(links.map((link) => link.textContent)).toEqual(['b.mid', 'a.mid']);
    });

    it('removes one analysis', async () => {
        const {fixture, element, history, first } = await setup();

        element.querySelector<HTMLButtonElement>('.entry button')!.click();
        await fixture.whenStable();

        expect(history.entries()).toEqual([first]);
        expect(element.querySelectorAll('.entry')).toHaveLength(1);
    });

    it('says so when nothing is saved', async () => {
        const {fixture, element, history} = await setup();

        history.clear();
        await fixture.whenStable();

        expect(element.querySelector('.empty')?.textContent).toContain('Nothing is saved yet');
    });
});