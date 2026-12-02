import tailwindcss from '@tailwindcss/vite'
import react from '@vitejs/plugin-react'
import { defineConfig } from 'vite'

export default defineConfig({
  plugins: [react(), tailwindcss()],
  server: {
    port: 5173,
    // API aynı kökenden sunulur; yenileme çerezi SameSite=Strict kalabilir.
    // xfwd: loglara istemcinin gerçek IP adresi yazılsın.
    proxy: { '/api': { target: 'http://localhost:5080', xfwd: true } },
  },
})
