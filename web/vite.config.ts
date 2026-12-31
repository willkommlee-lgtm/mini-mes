import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

// https://vite.dev/config/
export default defineConfig({
  plugins: [react()],
  server: {
    // Forward /api requests from the web page (5173) to the ASP.NET Core server (5273).
    proxy: { '/api': 'http://localhost:5273' },
  },
})
