import { Component, inject } from '@angular/core';
import { RouterOutlet, RouterLink, RouterLinkActive } from '@angular/router';
import { Icon } from './shared/icon';
import { StudyStore } from './core/study-store';
@Component({
  selector: 'app-root',
  imports: [RouterOutlet, RouterLink, RouterLinkActive, Icon],
  templateUrl: './app.html',
})
export class App {
  store = inject(StudyStore);
  pages = ['Minha trilha', 'Recompensas', 'Histórico'];
  paths = ['/trilha', '/recompensas', '/historico'];
  symbols = ['Map', 'Gift', 'History'];
  constructor() {
    void this.store.load();
  }
}
