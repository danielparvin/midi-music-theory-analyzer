import { TestBed } from '@angular/core/testing';

import { SavedAnalysis } from './analysis.models';
import {HISTORY_STORAGE_KEY, HistoryService, MAX_SAVED_ANALYSES} from './history.service';
import {COUNTERPOINT, DISSONANCE } from './testing';

describe('HistoryService', () => {
    const stored = (): SavedAnalysis[] => JSON.parse(localStorage.getItem(HISTORY_STORAGE_KEY) ?? 'null');

    beforeEach(() => localStorage.clear());

    it('starts empty in a browser that has saved nothing', () => {
        expect(TestBed.inject(HistoryService).entries()).toEqual([]);
    });

    it('puts the newest analysis first', () => {
        const history = TestBed.inject(HistoryService);

        const first = history.add('counterpoint', COUNTERPOINT);
        const second = history.add('dissonance', DISSONANCE);

        expect(history.entries()).toEqual([second, first]);
        expect(second).toMatchObject({kind: 'dissonance', summary: DISSONANCE });
        expect(second.id).not.toBe(first.id);
    });

    it('writes every change to localStorage', () => {
        const history = TestBed.inject(HistoryService);

        const saved = history.add('counterpoint', COUNTERPOINT);
        TestBed.tick();
        expect(stored()).toEqual([saved]);

        history.remove(saved.id);
        TestBed.tick();
        expect(stored()).toEqual([]);
    });

    it('reads what an earlier visit saved', () => {
        const saved: SavedAnalysis = {id: 'x', savedAt: '2026-01-02T03:04:05.000Z', kind: 'dissonance', summary: DISSONANCE};
        localStorage.setItem(HISTORY_STORAGE_KEY, JSON.stringify([saved]));

        const history = TestBed.inject(HistoryService);

        expect(history.entries()).toEqual([saved]);
        expect(history.find('x')).toEqual(saved);
        expect(history.find('y')).toBeUndefined();
    });

    it.each(['not json', '{"an":"object"}'])('starts empty when localStorage holds %s', (content) => {
        localStorage.setItem(HISTORY_STORAGE_KEY, content);

        expect(TestBed.inject(HistoryService).entries()).toEqual([]);
    });

    it('keeps working when localStorage refuses to save', () => {
        const history = TestBed.inject(HistoryService);
        const setItem = vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
            throw new DOMException('Full', 'QuotaExceededError');
        });

        const saved = history.add('counterpoint', COUNTERPOINT);
        TestBed.tick();

        expect(history.entries()).toEqual([saved]);
        setItem.mockRestore();
    });

    it('drops the oldest analyses beyond the limit', () => {
        const history = TestBed.inject(HistoryService);
        const oldest = history.add('counterpoint', COUNTERPOINT);
        for (let i = 0; i < MAX_SAVED_ANALYSES; i++) {
            history.add('dissonance', DISSONANCE);
        }

        expect(history.entries()).toHaveLength(MAX_SAVED_ANALYSES);
        expect(history.find(oldest.id)).toBeUndefined();
    });

    it('removes everything', () => {
        const history = TestBed.inject(HistoryService);
        history.add('counterpoint', COUNTERPOINT);

        history.clear();

        expect(history.entries()).toEqual([]);
    });
});