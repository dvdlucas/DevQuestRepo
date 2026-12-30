import { Component, input, inject, signal, computed } from '@angular/core';
import { Drafts } from './drafts';

@Component({
  selector: 'app-interview',
  template: ` <h3>Treino de entrevista</h3>
    <label for="interview">
      @if (prompt()) {
        {{ prompt() }}
      } @else if (lesson() === 0) {
        Como você adicionaria um terceiro desconto sem editar Checkout? Explique o papel de SRP e
        OCP na sua solução e como testaria o envio do recibo.
      } @else {
        Explique sua solução em dois minutos. Que alternativa descartou? Qual é o principal risco?
        Como você testaria esse caso?
      }
    </label>
    <textarea
      #text
      id="interview"
      rows="5"
      [value]="answer()"
      (input)="update(text.value)"
      placeholder="Escreva como se estivesse respondendo ao entrevistador…"
    ></textarea>
    <div>{{ status() }} · {{ words() }} {{ words() === 1 ? 'palavra' : 'palavras' }}</div>`,
  styles: `
    :host {
      display: block;
      border-top: 1px solid var(--line);
      padding-top: 20px;
    }
    label {
      font-weight: 500;
      line-height: 1.6;
      margin: 10px 0;
    }
    textarea {
      display: block;
      width: 100%;
      resize: vertical;
      font: inherit;
      line-height: 1.6;
      padding: 14px;
      color: inherit;
      background: #101625;
      border: 1px solid #38425b;
      border-radius: 10px;
    }
    textarea:focus {
      outline: 1px solid var(--mint);
    }
    div {
      font-size: 12px;
      margin-top: 8px;
      color: var(--dim);
    }
  `,
})
export class Interview {
  prompt = input('');
  lesson = input.required<number>();
  drafts = inject(Drafts);
  answer = signal(this.drafts.interview);
  words = computed(() => this.answer().match(/\S+/g)?.length ?? 0);
  status = this.drafts.interviewStatus;
  update(value: string) {
    this.answer.set(value);
    this.drafts.save('interview', value);
  }
}
