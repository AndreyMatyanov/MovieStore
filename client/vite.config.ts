import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

const target = 'https://localhost:7162'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    proxy: {
      '/api': {target, secure: false},
      '/clips': {target, secure: false},
    }
  },
  build: {
    outDir: '../MovieStore/wwwroot',
    emptyOutDir: false,
  },
})
