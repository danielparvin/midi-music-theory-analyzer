import { DISSONANCE_SERIES, HistogramBin, MOTION_SERIES } from "./analysis.models";
import { histogramCsv } from './csv';

describe('histogramCsv', () => {
    const bin = (start: number, contrary: number, similar: number, oblique: number): HistogramBin => ({
        start,
        end: start + 10,
        contrary,
        similar,
        oblique,
    });

    it('matches the reference report for the demo piece', () => {
        const histogram = [
            bin(0, 0, 0, 0),
            bin(10, 0, 0, 2),
            bin(20, 3, 0, 11),
            bin(30, 8, 5, 15),
            bin(40, 5, 5, 17),
            bin(50, 8, 6, 15),
            bin(60, 2, 0, 20),
            bin(70, 12, 3, 10),
            bin(80, 0, 8, 5),
            bin(90, 0, 0, 0),
        ];

        expect(histogramCsv(MOTION_SERIES, histogram, 'total')).toBe([
            'Bin,Contrary Motion Events (total),Contrary Motion Events (%),Similar Motion Events (total),Similar Motion Events (%),Oblique Motion Events (total),Oblique Motion Events (%)',
        '0.0-10.0%,0,0.00,0,0.00,0,0.00',
        '10.0-20.0%,0,0.00,0,0.00,2,100.00',
        '20.0-30.0%,3,21.43,0,0.00,11,78.57',
        '30.0-40.0%,8,28.57,5,17.86,15,53.57',
        '40.0-50.0%,5,18.52,5,18.52,17,62.96',
        '50.0-60.0%,8,27.59,6,20.69,15,51.72',
        '60.0-70.0%,2,9.09,0,0.00,20,90.91',
        '70.0-80.0%,12,48.00,3,12.00,10,40.00',
        '80.0-90.0%,0,0.00,8,61.54,5,38.46',
        '90.0-100.0%,0,0.00,0,0.00,0,0.00',
        '',
        ].join('\r\n'),)
    });

    it('rounds exact ties to the even neighbor', () => {
        // 97 of 800 is 12.125%, and 99 of 800 is 12.375%.
        const csv = histogramCsv(MOTION_SERIES, [bin(0, 97, 99, 604)], 'total');

        expect(csv.split('\r\n')[1]).toBe('0.0-10.0%,97,12.12,99,12.38,604,75.50');
    });

    it('names the columsn after the series it is given', () => {
        const histogram = [{start: 0, end: 10, silence: 0.5, unison: 0, consonance: 1.5, dissonance: 2}];

        expect(histogramCsv(DISSONANCE_SERIES, histogram, 'ticks')).toBe('Bin,Dissonance (ticks),Dissonance (%),Consonance (ticks),Consonance (%),Unison (ticks),Unison (%),Silence (ticks),Silence (%)\r\n' +
        '0.0-10.0%,2,50.00,1.5,37.50,0,0.00,0.5,12.50\r\n',);
    });
});
