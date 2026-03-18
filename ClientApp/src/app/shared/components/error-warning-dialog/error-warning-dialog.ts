import {Component, inject, input} from '@angular/core';
import {MAT_DIALOG_DATA, MatDialogActions, MatDialogContent, MatDialogTitle} from '@angular/material/dialog';

@Component({
  selector: 'app-error-warning-dialog',
  imports: [
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle
  ],
  templateUrl: './error-warning-dialog.html',
  styleUrl: './error-warning-dialog.css',
})
export class ErrorWarningDialog {
  data = inject(MAT_DIALOG_DATA) as { errorType: string; errorMessage: string };
}
