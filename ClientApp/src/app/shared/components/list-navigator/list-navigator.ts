import {Component, input, output} from '@angular/core';
import {MatIcon} from '@angular/material/icon';

@Component({
  selector: 'app-list-navigator',
  imports: [
    MatIcon
  ],
  templateUrl: './list-navigator.html',
  styleUrl: './list-navigator.css',
})
export class ListNavigator {
  hasNextPage = input.required<boolean>();
  hasPreviousPage = input.required<boolean>();

  pageNumber = input<number>(0);
  totalPages = input<number>();

  getNextPage = output<void>();
  getPreviousPage = output<void>();


  emitNextPage(): void {
    this.getNextPage.emit();
  }

  emitPreviousPage(): void {
    this.getPreviousPage.emit();
  }
}
