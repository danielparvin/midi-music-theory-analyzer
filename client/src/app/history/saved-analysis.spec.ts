import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { HistoryService } from '../core/history.service';
import { COUNTERPOINT, DISSONANCE } from '../core/testing';
import { SavedAnalysisPage } from './saved-analysis';

describe('SavedAnalysisPage', () => {
  async function setup(id: (history: HistoryService) => string) {
    localStorage.clear();
    TestBed.configureTestingModule({ providers: [provideRouter([])] });
    const fixture = TestBed.createComponent(SavedAnalysisPage);
    fixture.componentRef.setInput('id', id(TestBed.inject(HistoryService)));
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('shows a saved counterpoint analysis', async () => {
    const element = await setup((history) => history.add('counterpoint', COUNTERPOINT).id);

    expect(element.querySelector('h2')?.textContent).toContain('Counterpoint Analysis');
    expect(element.querySelector('app-counterpoint-results')?.textContent).toContain('a.mid');
    expect(element.querySelector('app-dissonance-results')).toBeNull();
  });

  it('shows a saved dissonance analysis', async () => {
    const element = await setup((history) => history.add('dissonance', DISSONANCE).id);

    expect(element.querySelector('h2')?.textContent).toContain('Dissonance Analysis');
    expect(element.querySelector('app-dissonance-results')?.textContent).toContain('b.mid');
  });

  it('explains that an unknown analysis is not saved in this browser', async () => {
    const element = await setup(() => 'missing');

    expect(element.querySelector('h2')?.textContent).toContain("isn't saved in this browser");
  });
});
