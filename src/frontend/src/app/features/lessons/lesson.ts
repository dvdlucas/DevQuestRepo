import { Drafts } from '../practice/drafts';
import { Practice } from '../practice/practice';
import { Interview } from '../practice/interview';
import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { Icon } from '../../shared/icon';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { Assessment } from '../assessments/assessment';
@Component({
  selector: 'app-lesson',
  providers: [Drafts],
  imports: [Icon, RouterLink, Assessment, Practice, Interview],
  templateUrl: './lesson.html',
})
export class LessonPage {
  store = inject(StudyStore);
  route = inject(ActivatedRoute);
  drafts = inject(Drafts);
  constructor() {
    if (this.selected >= 0 && this.selected <= this.store.done())
      void this.drafts.load(this.store.lessons()[this.selected].id);
  }
  get selected() {
    const id = Number(this.route.snapshot.paramMap.get('id'));
    return this.store.lessons().findIndex((lesson) => lesson.id === id);
  }
}
