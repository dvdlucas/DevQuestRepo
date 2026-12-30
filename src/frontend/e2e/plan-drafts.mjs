import { chromium } from 'playwright-core';
import assert from 'node:assert/strict';

if (process.env.DEVQUEST_TEST !== 'isolated') throw Error('Requer banco de teste isolado.');

const browser = await chromium.launch({ channel: 'msedge' });
try {
  const page = await browser.newPage({ viewport: { width: 375, height: 810 } });
  page.setDefaultTimeout(15000);
  await page.goto('http://localhost:5198');
  await page.getByRole('button', { name: 'Trilhas', exact: true }).click();
  await page.getByRole('button', { name: 'Nova trilha' }).click();
  await page.getByLabel('Nome da trilha').fill('Preparação SQL');
  const addDay = page.getByRole('button', { name: 'Adicionar dia' });
  await addDay.click();
  await addDay.click();
  await page.getByLabel('Título do dia').first().fill('Consultas');
  await page.getByLabel('Título do dia').last().fill('Índices');
  await page.getByRole('button', { name: 'Adicionar módulo' }).last().click();
  await page.locator('summary').click();
  await page.getByLabel('Título do módulo').fill('Índices compostos');
  await page.getByLabel('Código inicial').fill('SELECT id FROM pedidos;');
  await page.getByRole('button', { name: 'Subir dia' }).last().click();
  await page.getByRole('button', { name: 'Salvar rascunho' }).click();
  await page.getByText('Rascunho salvo.').waitFor();
  assert(await page.evaluate(() => document.documentElement.scrollWidth <= 375));

  await page.reload();
  const item = page.getByRole('button', { name: /Preparação SQL/ });
  await item.click();
  assert.deepEqual(
    await page
      .getByLabel('Título do dia')
      .evaluateAll((inputs) => inputs.map((input) => input.value)),
    ['Índices', 'Consultas'],
  );
  await page.locator('summary').click();
  assert.equal(await page.getByLabel('Código inicial').inputValue(), 'SELECT id FROM pedidos;');

  await page.getByRole('button', { name: 'Arquivar trilha' }).click();
  await page.getByText('Trilha arquivada.').waitFor();
  assert.equal(await item.count(), 0);
  await page.getByLabel('Mostrar arquivadas').check();
  await item.click();
  await page.getByRole('button', { name: 'Restaurar trilha' }).click();
  await page.getByText('Rascunho salvo.').waitFor();
  await page.getByLabel('Mostrar arquivadas').uncheck();
  await item.waitFor();
  console.log(
    'OK editor de trilhas, persistência, ordem, arquivamento, restauração e largura móvel',
  );
} finally {
  await browser.close();
}
