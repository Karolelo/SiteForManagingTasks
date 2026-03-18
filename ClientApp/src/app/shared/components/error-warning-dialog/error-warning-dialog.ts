import {Component, inject} from '@angular/core';
import {
  MAT_DIALOG_DATA,
  MatDialogActions,
  MatDialogClose,
  MatDialogContent,
  MatDialogTitle
} from '@angular/material/dialog';
import {MatButton} from '@angular/material/button';

@Component({
  selector: 'app-error-warning-dialog',
  imports: [
    MatDialogActions,
    MatDialogContent,
    MatDialogTitle,
    MatDialogClose,
    MatButton
  ],
  templateUrl: './error-warning-dialog.html',
  styleUrl: './error-warning-dialog.css',
})
export class ErrorWarningDialog {
  data = inject(MAT_DIALOG_DATA) as { errorType: string; errorMessage: string };
}
