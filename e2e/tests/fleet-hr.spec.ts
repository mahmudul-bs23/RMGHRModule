import { expect, test } from '@playwright/test';

test('Angular_Sidebar_Disables_Other_HR_Menus_And_Opens_Fleet_And_Letters', async ({ page }) => {
  await page.goto('/');

  for (const label of ['Employees', 'Attendance', 'Payroll']) {
    const btn = page.getByRole('button', { name: label });
    await expect(btn).toBeVisible();
    await expect(btn).toBeDisabled();
  }

  const active = page.getByRole('button', { name: 'Fleet & HR Letters' });
  await expect(active).toBeVisible();
  await expect(active).toBeEnabled();

  await page.getByLabel('Email').fill('hr.alpha@acmelogistics.local');
  await page.getByLabel('Password').fill('ChangeMe123!');
  await page.getByRole('button', { name: 'Sign in' }).click();

  await expect(page.getByText('7-Day Licence Expiry Warning')).toBeVisible();
  await page.getByRole('button', { name: 'Dry Run' }).first().click();
  await expect(page.getByText(/Dry Run Preview:/)).toBeVisible();
});
