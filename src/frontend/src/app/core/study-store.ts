import { Injectable, inject, signal, computed } from '@angular/core';
import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
import { State } from './models';

@Injectable({ providedIn: 'root' })
export class StudyStore {
  private http = inject(HttpClient);
  private data = signal<State | null>(null);
  readonly state = this.data.asReadonly();
  readonly message = signal('');
  readonly busy = signal(false);
  readonly lessons = computed(() => this.state()?.topics.flatMap((t) => t.lessons) ?? []);
  readonly current = computed(() => this.state()!.passed % this.lessons().length);
  readonly done = computed(() => Math.min(this.state()!.passed, this.lessons().length));
  readonly wait = computed(
    () => this.state()!.passed >= this.lessons().length && this.state()!.today > 0,
  );
  readonly dayOffsets = computed(() => {
    let position = 0;
    return (this.state()?.topics ?? []).map((day) => {
      const offset = position;
      position += day.lessons.length;
      return offset;
    });
  });
  readonly currentDay = computed(
    () => this.dayOffsets().filter((offset) => offset <= this.current()).length - 1,
  );
  load() {
    return this.send();
  }
  buy(id: number) {
    return this.send('/redeem', { id });
  }
  submit(id: number, choice: string, answer: string) {
    return this.send('/submit', { id, choice, answer });
  }
  private async send(path = '', body?: object) {
    if (this.busy()) return;
    this.busy.set(true);
    this.message.set('');
    try {
      const value = await firstValueFrom(
        body
          ? this.http.post<State>('/api/v1/journey' + path, {
              ...body,
              version: this.state()!.version,
            })
          : this.http.get<State>('/api/v1/journey'),
      );
      this.data.set(value);
      return value;
    } catch (error) {
      this.message.set(
        (error instanceof HttpErrorResponse && error.error?.error) ||
          'Servidor indisponível. Confira a API.',
      );
      return undefined;
    } finally {
      this.busy.set(false);
    }
  }
}
