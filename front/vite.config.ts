import react from '@vitejs/plugin-react'
import { defineConfig } from 'vitest/config'

export default defineConfig({
  plugins: [react()],
  server: {
    // Le navigateur n'appelle que Vite (même origine, donc pas de CORS) ;
    // Vite relaie /api/... vers l'API .NET en retirant le préfixe /api.
    proxy: {
      '/api': {
        target: 'http://localhost:5202',
        rewrite: (path) => path.replace(/^\/api/, ''),
      },
    },
  },
  test: {
    environment: 'jsdom',
    setupFiles: './src/test/setup.ts',
  },
})
