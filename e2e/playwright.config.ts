import { defineConfig } from '@playwright/test';

export default defineConfig({
  testDir: './tests',
  timeout: 30_000,
  use: {
    baseURL: 'http://localhost:4200',
    headless: true,
  },
  webServer: [
    {
      command: 'dotnet run --project ../api/src/FleetHr.Api/FleetHr.Api.csproj --urls http://localhost:5255',
      url: 'http://localhost:5255/swagger/v1/swagger.json',
      reuseExistingServer: true,
      timeout: 60_000,
    },
    {
      command: 'npm --prefix ../web start -- --port 4200',
      url: 'http://localhost:4200',
      reuseExistingServer: true,
      timeout: 90_000,
    },
  ],
});
