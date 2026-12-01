import { Component, input, output } from '@angular/core';

/**
 * A file picker and drop target. It knows nothing about analyses: it reports the chosen file to its parent,
 * and the parent tells it what to show.
 */
@Component({
    selector: 'app-upload-form',
    templateUrl: './upload-form.html',
    styleUrl: './upload-form.css',
})
export class UploadForm {
    readonly heading = input.required<string>();
    readonly busy = input(false);
    readonly error = input<string | null>(null);

    readonly fileChosen = output<File>();

    protected onFileChosen(event: Event): void {
        const picker = event.target as HTMLInputElement;
        const file = picker.files?.[0];
        if (file) {
            this.fileChosen.emit(file);
        }

        picker.value = '';
    }
}