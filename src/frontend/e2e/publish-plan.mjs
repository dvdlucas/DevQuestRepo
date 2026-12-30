import { chromium } from 'playwright-core';
import assert from 'node:assert/strict';

if (process.env.DEVQUEST_TEST !== 'isolated') throw Error('Requer banco de teste isolado.');

const browser = await chromium.launch({ channel: 'msedge' });
try {
  const page = await browser.newPage({ viewport: { width: 390, height: 844 } });
  page.setDefaultTimeout(15000);
  await page.goto('http://localhost:5198');
  await page.getByRole('button', { name: 'Trilhas', exact: true }).click();
  await page.getByRole('button', { name: 'Nova trilha' }).click();
  await page.getByLabel('Nome da trilha').fill('Consultas SQL');
  await page.getByRole('button', { name: 'Adicionar dia' }).click();
  await page.getByRole('button', { name: 'Adicionar módulo' }).click();
  await page.locator('summary').click();
  await page.getByLabel('Título do módulo').fill('Consultas básicas');
  await page.getByLabel('Guia de estudo').fill('Aprenda SELECT.');
  await page.getByLabel('Exercício', { exact: true }).fill('Liste os pedidos.');
  await page.getByLabel('Código inicial').fill('SELECT * FROM pedidos;');
  await page.getByRole('button', { name: 'Adicionar questionário' }).click();
  await page.getByLabel('Pergunta de múltipla escolha').fill('Qual comando lê dados?');
  await page.getByLabel('Alternativa correta').fill('SELECT');
  await page.getByLabel('Alternativa incorreta').fill('DELETE');
  await page.getByLabel('Pergunta de resposta curta').fill('Escreva o comando para consultar.');
  await page.getByLabel('Resposta esperada').fill('SELECT');
  await page.getByRole('button', { name: 'Salvar rascunho' }).click();
  await page.getByRole('button', { name: 'Publicar versão salva' }).click();
  await page.getByRole('button', { name: /Consultas SQL.*Estudar/ }).click();
  await page.getByText('Trilha ativa. Abra Minha trilha para estudar.').waitFor();
  await page.getByRole('button', { name: 'Minha trilha', exact: true }).click();
  await page.getByText('1 dia · 1 módulo').waitFor();
  await page.locator('.hero button').click();
  assert.equal(await page.getByLabel('Seu código').inputValue(), 'SELECT * FROM pedidos;');
  await page.getByText('SELECT', { exact: true }).click();
  await page.locator('app-assessment input').fill('SELECT');
  await page.getByRole('button', { name: 'Verificar respostas' }).click();
  await page.getByRole('heading', { name: 'Revisão em dia!' }).waitFor();
  assert(await page.evaluate(() => document.documentElement.scrollWidth <= 390));
  console.log('OK publicação, ativação e aprovação de módulo em nova trilha');
} finally {
  await browser.close();
}
