import { chromium } from 'playwright-core';
import { readFileSync } from 'node:fs';
import assert from 'node:assert/strict';
if (process.env.DEVQUEST_TEST !== 'isolated') throw Error('Requer banco de teste isolado.');
const lessons = JSON.parse(
  readFileSync('../backend/Core/DevQuest.Repository/Seeds/curso.json'),
).flatMap((t) => t.Lessons);
const browser = await chromium.launch({ channel: 'msedge' });
try {
  const p = await browser.newPage({ viewport: { width: 1280, height: 860 } });
  p.setDefaultTimeout(15000);
  p.on('console', (m) => console.log(m.text().slice(0, 450)));
  p.on('pageerror', (e) => console.log(e.message));
  await p.goto('http://localhost:5198');
  await p.waitForTimeout(800);
  console.log((await p.locator('body').innerText()).slice(0, 300));
  await p.locator('.hero').waitFor();
  const { xp } = await (await p.request.get('http://localhost:5198/api/v1/journey')).json();
  assert((await p.locator('.hero').innerText()).includes('+' + xp.module + ' XP'));
  const profile = await p.locator('app-profile').innerText();
  assert(profile.includes('+' + xp.review + ' XP'));
  assert(profile.includes('até ' + xp.dailyPenalty + ' XP'));
  for (let i = 0; i < 4; i++) {
    const l = lessons[i];
    await p.locator('.hero button').click();
    await p.getByText(l.Options[0], { exact: true }).click();
    if (!i) {
      await p.locator('app-assessment input').fill('errada');
      await p.getByRole('button', { name: 'Verificar respostas' }).click();
      await p.getByText(/Dica •/).waitFor();
    }
    await p.locator('app-assessment input').fill(l.Answers[0]);
    await p.getByRole('button', { name: 'Verificar respostas' }).click();
    await p.locator('.hero').waitFor();
  }
  await p.getByText('Recompensas', { exact: true }).click();
  await p.getByText('Resgatar', { exact: true }).first().click();
  await p.getByText('Confirmar', { exact: true }).click();
  await p.getByText(/resgate registrado/).waitFor();
  await p.getByText('Histórico', { exact: true }).click();
  await p
    .locator('app-history .row')
    .filter({ hasText: 'Pedir um lanche' })
    .getByText('-400 XP')
    .waitFor();
  await p.reload();
  await p.getByText('Minha trilha', { exact: true }).click();
  await p.locator('.hero').waitFor();
  assert.equal(await p.locator('.stats .gold').innerText(), 4 * xp.module - 400 + ' XP');
  await p.setViewportSize({ width: 375, height: 810 });
  assert(await p.evaluate(() => document.documentElement.scrollWidth <= 375));
  console.log('OK navegador');
} finally {
  await browser.close();
}
