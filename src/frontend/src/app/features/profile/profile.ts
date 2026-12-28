import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { Icon } from '../../shared/icon';

@Component({ selector: 'app-profile', imports: [Icon], templateUrl: './profile.html' })
export class Profile {
  store = inject(StudyStore);
}
