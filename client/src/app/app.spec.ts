import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';

import { App } from './app';

describe('App', () => {
  async function setup() {
    TestBed.configureTestingModule({providers: [provideRouter([])]});
    const fixture = TestBed.createComponent(App);
    await fixture.whenStable();
    return fixture.nativeElement as HTMLElement;
  }

  it('links the title back to the home page', async () => {
    const link = (await setup()).querySelector<HTMLAnchorElement>('h1 a')!;
    expect(link.textContent).toContain('MIDI Music Theory Analyzer');
    expect(link.getAttribute('href')).toBe('/');
  });

  it('links to each analysis and to the history', async () => {
    const links = [...(await setup()).querySelectorAll('nav a')].map((link) => link.getAttribute('href'));

    expect(links).toEqual(['/counterpoint', '/dissonance', '/history']);
  });
});
