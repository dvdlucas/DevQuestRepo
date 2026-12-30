import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';

import { input, signal } from '@angular/core';
import { Router } from '@angular/router';
import { FormControl, ReactiveFormsModule } from '@angular/forms';
import { Lesson } from '../../core/models';
@Component({
  selector: 'app-assessment',
  imports: [ReactiveFormsModule],
  templateUrl: './assessment.html',
})
export class Assessment {
  store = inject(StudyStore);
  router = inject(Router);
  lesson = input.required<Lesson>();
  id = input.required<number>();
  choice = new FormControl('', { nonNullable: true });
  answer = new FormControl('', { nonNullable: true });
  feedback = signal<boolean[]>([]);
  async submit() {
    const result = await this.store.submit(this.id(), this.choice.value, this.answer.value);
    if (!result?.result) return;
    if (result.result.every(Boolean)) {
      const credit = result.entries[result.entries.length - 1].delta;
      const title =
        result.passed > this.store.lessons().length ? 'Revisão concluída' : 'Módulo concluído';
      this.store.message.set(`${title}! 100% de acertos • +${credit} XP`);
      await this.router.navigateByUrl('/trilha');
    } else {
      this.feedback.set(result.result);
    }
  }
}
