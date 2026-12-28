import { chromium } from 'playwright-core';
import assert from 'node:assert/strict';

const browser = await chromium.launch({ channel: 'msedge' });
try {
  const page = await browser.newPage({ viewport: { width: 1280, height: 900 } });
  page.setDefaultTimeout(30000);
  page.on('pageerror', (e) => console.log(e.message));
  await page.goto('http://localhost:5198/aula/0');
  const editor = page.locator('.cm-content');
  const interview = page.locator('#interview');
  const review = page.getByRole('button', { name: 'Analisar estrutura' });
  const compile = page.getByRole('button', { name: 'Compilar C#' });
  await editor.waitFor();
  await interview.fill('Minha resposta sobre SRP e OCP.');
  await review.click();
  await page.getByText('0 de 5 critérios atendidos').waitFor();
  await compile.click();
  await page.getByText(/Compilação concluída/).waitFor();
  await editor.click();
  await page.keyboard.press('Control+a');
  await page.keyboard.insertText('class Checkout { decimal Total() => ausente; }');
  await compile.click();
  await page.getByText(/CS0103/).click();
  await page.getByText('Salvo no SQL Server', { exact: false }).first().waitFor();
  await page.waitForFunction(
    () => document.body.innerText.split('Salvo no SQL Server').length >= 3,
  );
  await page.evaluate(() => localStorage.clear());
  await page.reload();
  await editor.waitFor();
  assert.match(await editor.innerText(), /ausente/);
  assert.equal(await interview.inputValue(), 'Minha resposta sobre SRP e OCP.');
  await editor.click();
  await page.keyboard.press('Control+a');
  await page.keyboard.insertText(`using System;
public interface IDesconto { decimal Aplicar(decimal valor); }
public class Vip : IDesconto { public decimal Aplicar(decimal v) => v * 0.9m; }
public class Black : IDesconto { public decimal Aplicar(decimal v) => v * 0.8m; }
public interface IRecibo { void Enviar(decimal total); }
public class Recibo : IRecibo { public void Enviar(decimal t) => Console.WriteLine(t); }
public class Checkout {
 public decimal Finalizar(decimal valor, IDesconto desconto, IRecibo recibo){
  var total = desconto.Aplicar(valor);
  recibo.Enviar(total);
  return total;
 }
}`);
  await review.click();
  await page.getByText('5 de 5 critérios atendidos').waitFor();
  await compile.click();
  await page.getByText(/Compilação concluída/).waitFor();
  await page.getByText('Restaurar inicial').click();
  await page.getByText('Restaurar', { exact: true }).click();
  assert.match(await editor.innerText(), /bool vip/);
  await page.setViewportSize({ width: 375, height: 810 });
  assert(await page.evaluate(() => document.documentElement.scrollWidth <= 375));
  console.log('OK editor, análise, compilação, rascunhos, restauração e largura móvel');
} finally {
  await browser.close();
}
