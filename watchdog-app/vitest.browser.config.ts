import { defineConfig } from 'vitest/config'
import { playwright } from '@vitest/browser-playwright'
import react from '@vitejs/plugin-react'
import path from 'path'

export default defineConfig({
  plugins: [react()],
  test: {
    browser: {
      enabled: true,
      provider: playwright(),
      // https://vitest.dev/config/browser/playwright
      instances: [
        { browser: 'chromium' },
      ],
    },
    coverage: {
      enabled: true, // Enable coverage collection
      provider: 'v8', // 'v8' is the default and faster
      reporter: ['text', 'html', 'json'], // Specify desired reporters
      include: ['**/*.{ts,tsx}']
    },
  },
  resolve: {
    alias: {
      "@": path.resolve(__dirname, "./src"),
    },
  },
  
})
