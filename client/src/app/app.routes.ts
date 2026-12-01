import { Routes } from '@angular/router';

const APP_NAME = 'MIDI Music Theory Analyzer';

export const routes: Routes = [
    {path: '', pathMatch: 'full', title: APP_NAME, loadComponent: () => import('./home/home').then((m) => m.Home)},
    {   
        path: 'counterpoint',
        title: `Counterpoint - ${APP_NAME}`,
        loadComponent: () => import('./counterpoint/counterpoint-page').then((m) => m.CounterpointPage),
    },
    {
        path: 'dissonance',
        title: `Dissonance - ${APP_NAME}`,
        loadComponent: () => import('./dissonance/dissonance-page').then((m) => m.DissonancePage),
    },
    {
        path: 'history',
        title: `History - ${APP_NAME}`,
        loadComponent: () => import('./history/history').then((m) => m.History),
    },
    {
        path: 'history/:id',
        title: `Saved analysis - ${APP_NAME}`,
        loadComponent: () => import('./history/saved-analysis').then((m) => m.SavedAnalysisPage),
    },
    { path: 'analysis', redirectTo: 'history'},
    { path: '**', redirectTo: ''},
];
