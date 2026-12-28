import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';

import { HttpClient } from '@angular/common/http';
import { toSignal } from '@angular/core/rxjs-interop';
import { State } from '../../core/models';
import { catchError, of } from 'rxjs';
@Component({ selector: 'app-history', imports: [], templateUrl: './history.html' })
export class HistoryPage {
  store = inject(StudyStore);
  entries = toSignal(
    inject(HttpClient)
      .get<State['entries']>('/api/v1/journey/history')
      .pipe(catchError(() => of(this.store.state()!.entries.slice().reverse()))),
    { initialValue: [] },
  );
}
