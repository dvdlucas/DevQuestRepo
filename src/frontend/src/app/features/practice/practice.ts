import {
  Component,
  ElementRef,
  ViewChild,
  AfterViewInit,
  OnDestroy,
  inject,
  signal,
} from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { EditorView, basicSetup } from 'codemirror';
import { keymap } from '@codemirror/view';
import { indentWithTab } from '@codemirror/commands';
import { StreamLanguage, indentUnit } from '@codemirror/language';
import { csharp } from '@codemirror/legacy-modes/mode/clike';
import { oneDark } from '@codemirror/theme-one-dark';

import { Drafts } from './drafts';
import { firstValueFrom } from 'rxjs';

interface Report {
  checks: { title: string; passed: boolean; hint: string }[];
  errors: { line: number; message: string }[];
}
type Mode = 'compile' | 'review';
@Component({ selector: 'app-practice', templateUrl: './practice.html', styleUrl: './practice.css' })
export class Practice implements AfterViewInit, OnDestroy {
  @ViewChild('editor') host!: ElementRef<HTMLElement>;
  private http = inject(HttpClient);
  private view!: EditorView;
  readonly drafts = inject(Drafts);
  private revision = 0;
  private original = this.drafts.code;
  saved = this.drafts.codeStatus;
  busy = signal<Mode | null>(null);
  report = signal<Report | null>(null);
  error = signal('');
  restoring = signal(false);
  count = signal(0);
  ngAfterViewInit() {
    this.view = new EditorView({
      parent: this.host.nativeElement,
      doc: this.original,
      extensions: [
        basicSetup,
        oneDark,
        StreamLanguage.define(csharp),
        indentUnit.of('    '),
        keymap.of([indentWithTab]),
        EditorView.contentAttributes.of({
          'aria-label': 'Código C# de Checkout.cs',
          spellcheck: 'false',
        }),
        EditorView.theme({
          '&': { fontSize: '14px', backgroundColor: '#0d1320' },
          '.cm-gutters': { backgroundColor: '#101725', color: '#8192ac' },
          '.cm-scroller': {
            maxHeight: '440px',
            minHeight: '265px',
            lineHeight: '1.65',
            fontFamily: 'Consolas, monospace',
          },
          '.cm-content': { padding: '12px 0' },
        }),
        EditorView.updateListener.of((change) => {
          if (!change.docChanged) return;
          this.revision++;
          this.report.set(null);
          this.error.set('');
          this.restoring.set(false);
          this.drafts.save('code', change.state.doc.toString());
        }),
      ],
    });
  }
  ngOnDestroy() {
    this.view?.destroy();
  }
  reset() {
    this.view.dispatch({
      changes: { from: 0, to: this.view.state.doc.length, insert: this.drafts.starter },
      selection: { anchor: 0 },
      scrollIntoView: true,
    });
    this.restoring.set(false);
    this.view.focus();
  }
  jump(line: number) {
    const doc = this.view.state.doc;
    this.view.dispatch({
      selection: { anchor: doc.line(Math.min(line, doc.lines)).from },
      scrollIntoView: true,
    });
    this.view.focus();
  }
  async evaluate(mode: Mode) {
    if (this.busy()) return;
    this.restoring.set(false);
    this.report.set(null);
    this.error.set('');
    const code = this.view.state.doc.toString();
    if (!code.trim() || code.length > 16000) {
      this.error.set('Escreva de 1 a 16.000 caracteres.');
      return;
    }
    const revision = this.revision;
    this.busy.set(mode);
    try {
      const result = await firstValueFrom(
        this.http.post<Report>('/api/v1/practice/solid/' + mode, { code }),
      );
      if (this.revision !== revision) return;
      this.count.set(result.checks.filter((c) => c.passed).length);
      this.report.set(result);
    } catch {
      if (this.revision === revision)
        this.error.set('A verificação não terminou. Tente novamente em alguns segundos.');
    } finally {
      this.busy.set(null);
    }
  }
}
