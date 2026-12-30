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
  pages = ['Minha trilha', 'Recompensas', 'Histórico', 'Trilhas'];
  paths = ['/trilha', '/recompensas', '/historico', '/trilhas'];
  symbols = ['Map', 'Gift', 'History', 'Map'];
  constructor() {
    void this.store.load();
  }
}
