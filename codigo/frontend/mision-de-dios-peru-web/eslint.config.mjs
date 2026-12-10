import { defineConfig, globalIgnores } from "eslint/config";
import nextVitals from "eslint-config-next/core-web-vitals";
import nextTs from "eslint-config-next/typescript";
import jsxA11y from "eslint-plugin-jsx-a11y";

// Configuración oficial de Next.js 16.5 (eslint-config-next) + accesibilidad estricta.
// Versiones: las que soporta eslint-config-next 16.5.1 (ESLint 9, TypeScript <6.1). Ver ADR 0005.
export default defineConfig([
  ...nextVitals,
  ...nextTs,
  {
    // eslint-config-next ya registra el plugin "jsx-a11y" con unas pocas reglas.
    // Aquí solo se activan TODAS las reglas del modo estricto (WCAG), sin volver a declarar el plugin.
    // ⚠️ flatConfigs.strict existe desde eslint-plugin-jsx-a11y 6.9.
    files: ["**/*.{jsx,tsx}"],
    rules: {
      ...jsxA11y.flatConfigs.strict.rules,
    },
  },
  {
    // OWASP A02/A04: el código de cliente nunca importa src/server (secretos, API key).
    // Refuerza el paquete server-only, que se agrega en F2.2.
    files: ["src/components/**/*.client.tsx"],
    rules: {
      "no-restricted-imports": [
        "error",
        { patterns: [{ group: ["@/server/*", "**/server/*"], message: "El código de cliente no puede importar src/server." }] },
      ],
    },
  },
  globalIgnores([".next/**", "out/**", "build/**", "next-env.d.ts"]),
]);
