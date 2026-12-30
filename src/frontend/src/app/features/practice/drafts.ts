import { Injectable, signal, inject, WritableSignal } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { firstValueFrom } from 'rxjs';
type Field = 'code' | 'interview';
interface Draft {
  code: string | null;
  interview: string | null;
  starter: string | null;
}

@Injectable()
export class Drafts {
  private http = inject(HttpClient);
  private url = '';
  private id = 0;
  private queue = Promise.resolve();
  private timers = new Map<Field, ReturnType<typeof setTimeout>>();
  private versions = { code: 0, interview: 0 };
  private values = { code: '', interview: '' };
  ready = signal(false);
  starter = '';
  codeStatus = signal('Código inicial');
  interviewStatus = signal('Rascunho local');
  get code() {
    return this.values.code;
  }
  get interview() {
    return this.values.interview;
  }

  async load(id: number) {
    this.id = id;
    this.url = '/api/v1/practice/drafts/' + id;
    let remote: Draft | null = null;
    try {
      remote = await firstValueFrom(this.http.get<Draft>(this.url));
    } catch {
      /* Use the local cache while offline. */
    }
    this.starter = remote?.starter ?? '';
    this.restore('interview', remote, this.interviewStatus);
    if (id === 0 || remote?.starter != null) this.restore('code', remote, this.codeStatus);
    this.ready.set(true);
  }

  private key(field: Field) {
    return 'devquest:v1:' + (field === 'code' ? 'solid' : 'interview') + ':' + this.id;
  }
  private restore(field: Field, remote: Draft | null, status: WritableSignal<string>) {
    const key = this.key(field);
    let local: string | null = null;
    let pending = false;
    try {
      local = localStorage.getItem(key);
      pending = localStorage.getItem(key + ':pending') === '1';
    } catch {
      local = null;
    }
    const saved = remote?.[field];
    if (local !== null && (pending || saved == null)) {
      this.save(field, local);
      return;
    }
    this.values[field] = saved ?? (field === 'code' ? (remote?.starter ?? '') : '');
    if (saved != null) {
      status.set('Salvo no SQL Server');
      try {
        localStorage.setItem(key, saved);
      } catch {
        return;
      }
    } else if (!remote)
      status.set('Sem conexão com o banco. Confira seu rascunho antes de editar.');
  }

  save(field: Field, value: string) {
    const key = this.key(field);
    const version = ++this.versions[field];
    const status = field === 'code' ? this.codeStatus : this.interviewStatus;
    this.values[field] = value;
    let local = false;
    try {
      localStorage.setItem(key, value);
      localStorage.setItem(key + ':pending', '1');
      local = true;
    } catch {
      local = false;
    }
    clearTimeout(this.timers.get(field));
    if (value.length > (field === 'code' ? 16000 : 20000)) {
      status.set(
        (local ? 'Salvo só neste navegador. ' : 'Não salvo. ') + 'Limite de caracteres excedido.',
      );
      return;
    }
    status.set('Salvando…');
    this.timers.set(
      field,
      setTimeout(() => {
        this.queue = this.queue.then(async () => {
          if (version !== this.versions[field]) return;
          try {
            await firstValueFrom(this.http.put(this.url, { [field]: value }));
            if (version !== this.versions[field]) return;
            status.set('Salvo no SQL Server');
            if (local)
              try {
                localStorage.removeItem(key + ':pending');
              } catch {
                return;
              }
          } catch {
            if (version === this.versions[field])
              status.set(
                local
                  ? 'Salvo só neste navegador. Sincronização pendente.'
                  : 'Não foi possível salvar. Copie o texto antes de sair.',
              );
          }
        });
      }, 350),
    );
  }
}
