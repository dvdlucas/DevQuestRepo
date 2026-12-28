import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { Icon } from '../../shared/icon';
import { LearningPath } from '../learning-path/learning-path';
import { Profile } from '../profile/profile';
import { RouterLink } from '@angular/router';
@Component({
  selector: 'app-dashboard',
  imports: [Icon, RouterLink, LearningPath, Profile],
  templateUrl: './dashboard.html',
})
export class Dashboard {
  store = inject(StudyStore);
}
