import { Component, inject } from '@angular/core';
import { StudyStore } from '../../core/study-store';
import { Icon } from '../../shared/icon';

@Component({ selector: 'app-rewards', imports: [Icon], templateUrl: './rewards.html' })
export class Rewards {
  store = inject(StudyStore);
  gifts = ['Moon', 'Pizza', 'Utensils', 'Footprints', 'Gamepad2'];
  confirm = -1;
  async buy(i: number) {
    const data = await this.store.buy(i);
    this.confirm = -1;
    if (data) this.store.message.set(data.shop[i].name + ' • resgate registrado!');
  }
}
