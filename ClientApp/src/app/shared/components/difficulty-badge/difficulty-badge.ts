import {Component, computed, input} from '@angular/core';
import {NgClass} from '@angular/common';

type Difficulty = 1 | 2 | 3 | 4 | 5;
interface DifficultyProperties {
  stars: string;
  cssClass: string;
}
@Component({
  selector: 'app-difficulty-badge',
  imports: [
    NgClass
  ],
  templateUrl: './difficulty-badge.html',
  styleUrl: './difficulty-badge.css',
})
export class DifficultyBadge {
  readonly difficulty = input.required<Difficulty>();

  protected readonly config = computed<DifficultyProperties>(()=> {
      const configs: Record<Difficulty, DifficultyProperties> = {
        1: { stars: '★', cssClass: 'very-easy' },
        2: { stars: '★★', cssClass: 'easy' },
        3: { stars: '★★★', cssClass: 'medium' },
        4: { stars: '★★★★', cssClass: 'hard' },
        5: { stars: '★★★★★', cssClass: 'very-hard' },
      };
      return configs[this.difficulty()]
  }
  )
}
