import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { FormsModule } from '@angular/forms';
import { firstValueFrom } from 'rxjs';

interface StudyModule {
  name: string;
  guide: string;
  task: string;
  video: string;
  documentation: string;
  interview: string;
  starterCode: string;
  quiz?: Record<QuizField, string>;
}

type QuizField = 'question' | 'correct' | 'incorrect' | 'prompt' | 'answer' | 'hint';

interface PublishedPlan {
  id: number;
  name: string;
  version: number | null;
  active: boolean;
}

interface StudyDay {
  name: string;
  modules: StudyModule[];
}

interface PlanContent {
  name: string;
  days: StudyDay[];
}

interface PlanDraft {
  id: string;
  version: number;
  archived: boolean;
  content: PlanContent;
}

@Component({
  selector: 'app-plan-drafts',
  imports: [FormsModule],
  templateUrl: './plan-drafts.html',
  styleUrl: './plan-drafts.css',
})
export class PlanDrafts {
  private readonly http = inject(HttpClient);
  private readonly store = inject(StudyStore);
  private readonly publishedUrl = '/api/v1/published-plans';
  readonly published = signal<PublishedPlan[]>([]);
  readonly quizFields: { key: QuizField; label: string }[] = [
    { key: 'question', label: 'Pergunta de múltipla escolha' },
    { key: 'correct', label: 'Alternativa correta' },
    { key: 'incorrect', label: 'Alternativa incorreta' },
    { key: 'prompt', label: 'Pergunta de resposta curta' },
    { key: 'answer', label: 'Resposta esperada' },
    { key: 'hint', label: 'Dica' },
  ];
  private readonly url = '/api/v1/plan-drafts';
  readonly drafts = signal<PlanDraft[]>([]);
  readonly busy = signal(false);
  readonly error = signal('');
  readonly notice = signal('');
  showArchived = false;
  selected: PlanDraft | null = null;
  content: PlanContent | null = null;

  constructor() {
    void this.load();
  }

  async load() {
    await this.request(async () => {
      const [drafts, published] = await Promise.all([
        firstValueFrom(this.http.get<PlanDraft[]>(this.url)),
        firstValueFrom(this.http.get<PublishedPlan[]>(this.publishedUrl)),
      ]);
      this.drafts.set(drafts);
      this.published.set(published);
    });
  }

  open(draft: PlanDraft | null) {
    this.error.set('');
    this.notice.set('');
    this.selected = draft;
    this.content = draft ? structuredClone(draft.content) : { name: '', days: [] };
  }

  get savedDraft() {
    return this.selected && JSON.stringify(this.selected.content) === JSON.stringify(this.content);
  }

  addQuiz(module: StudyModule) {
    module.quiz = { question: '', correct: '', incorrect: '', prompt: '', answer: '', hint: '' };
  }

  async publish() {
    const draft = this.selected;
    if (!draft || !this.savedDraft) return;
    await this.request(async () => {
      const plan = await firstValueFrom(
        this.http.post<PublishedPlan>(
          this.publishedUrl + '/' + draft.id + '/' + draft.version,
          null,
        ),
      );
      this.published.update((items) =>
        items.some((item) => item.id === plan.id) ? items : [...items, plan],
      );
      this.notice.set('Versão publicada. Selecione Estudar para ativar a trilha.');
    });
  }

  async activate(plan: PublishedPlan) {
    await this.request(async () => {
      await firstValueFrom(this.http.put(this.publishedUrl + '/' + plan.id + '/active', null));
      await this.store.load();
      this.published.update((items) =>
        items.map((item) => ({ ...item, active: item.id === plan.id })),
      );
      this.notice.set('Trilha ativa. Abra Minha trilha para estudar.');
    });
  }

  addDay(content: PlanContent) {
    content.days.push({ name: 'Dia ' + (content.days.length + 1), modules: [] });
  }

  addModule(day: StudyDay) {
    day.modules.push({
      name: '',
      guide: '',
      task: '',
      video: '',
      documentation: '',
      interview: '',
      starterCode: '',
    });
  }

  move<T>(items: T[], index: number, direction: -1 | 1) {
    const destination = index + direction;
    if (destination < 0 || destination >= items.length) return;
    [items[destination], items[index]] = [items[index], items[destination]];
  }

  async save(archived = this.selected?.archived ?? false) {
    const content = this.content;
    if (!content?.name.trim()) {
      this.error.set('Informe o nome da trilha.');
      return;
    }
    const current = this.selected;
    await this.request(async () => {
      const saved = await firstValueFrom(
        current
          ? this.http.put<PlanDraft>(this.url + '/' + current.id, {
              version: current.version,
              content,
              archived,
            })
          : this.http.post<PlanDraft>(this.url, content),
      );
      this.drafts.update((items) => [saved, ...items.filter((item) => item.id !== saved.id)]);
      this.open(saved);
      this.notice.set(saved.archived ? 'Trilha arquivada.' : 'Rascunho salvo.');
    });
  }

  private async request(action: () => Promise<void>) {
    if (this.busy()) return;
    this.busy.set(true);
    this.error.set('');
    this.notice.set('');
    try {
      await action();
    } catch (error) {
      this.error.set(
        error instanceof HttpErrorResponse && error.error?.error
          ? error.error.error
          : 'Falha ao acessar os rascunhos. Tente novamente.',
      );
    } finally {
      this.busy.set(false);
    }
  }
}
