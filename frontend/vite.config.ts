import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    // API aynı kökenden sunulur; yenileme çerezi SameSite=Strict kalabilir.
    proxy: { '/api': 'http://localhost:5080' },
  },
})
