import { TestBed } from "@angular/core/testing";
import {UploadForm} from './upload-form';

describe('UploadForm', () => {
    async function setup() {
        const fixture = TestBed.createComponent(UploadForm);
        fixture.componentRef.setInput('heading', 'Upload!');
        await fixture.whenStable();
        const element: HTMLElement = fixture.nativeElement;
        return {fixture, element, picker: element.querySelector<HTMLInputElement>('input[type=file]')!};
    }

    it('tells its parent which file was chosen', async () => {
        const {fixture, picker } = await setup();
        const chosen: File[] = [];
        fixture.componentInstance.fileChosen.subscribe((file) => chosen.push(file));
        const file = new File(['x'], 'a.mid');

        Object.defineProperty(picker, 'files', {value: [file], configurable: true});
        picker.dispatchEvent(new Event('change'));

        expect(chosen).toEqual([file]);
    });

    it('shows the error it is given', async () => {
        const {fixture, element} = await setup();
        expect(element.querySelector('[role=alert]')).toBeNull();

        fixture.componentRef.setInput('error', 'Nope!');
        await fixture.whenStable();

        expect(element.querySelector('[role=alert]')?.textContent).toContain('Nope!');
    });

    it('stops taking files while busy', async () => {
        const {fixture, element, picker } = await setup();

        fixture.componentRef.setInput('busy', true);
        await fixture.whenStable();

        expect(picker.disabled).toBe(true);
        expect(element.querySelector('.prompt')?.textContent).toContain('Analyzing');
    });
});