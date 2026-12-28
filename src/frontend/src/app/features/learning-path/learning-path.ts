import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { Icon } from '../../shared/icon';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-learning-path',
  imports: [RouterLink, Icon],
  templateUrl: './learning-path.html',
})
export class LearningPath {
  store = inject(StudyStore);
  expanded = Math.floor(this.store.current() / 2);
  badges = [
    'CodeXml',
    'Castle',
    'Shield',
    'Network',
    'Cloud',
    'Database',
    'Braces',
    'ShieldCheck',
    'Terminal',
  ];
}
