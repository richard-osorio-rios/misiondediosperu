import type { NextConfig } from "next";

const nextConfig: NextConfig = {
  // Imagen Docker mínima (F2.17): solo los archivos necesarios para ejecutar.
  output: "standalone",
  // OWASP A02: no anunciar la tecnología del servidor (cabecera X-Powered-By).
  poweredByHeader: false,
  reactStrictMode: true,
};

export default nextConfig;
