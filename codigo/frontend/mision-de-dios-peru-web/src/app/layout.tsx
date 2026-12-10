import type { Metadata } from "next";
import { Plus_Jakarta_Sans } from "next/font/google";
import "@/styles/globals.css";

// next/font descarga la fuente en el build y la sirve desde el propio sitio:
// el navegador del visitante nunca llama a fonts.googleapis.com.
const fuentePrincipal = Plus_Jakarta_Sans({
  subsets: ["latin"],
  weight: ["400", "700", "800"],
  display: "swap",
  variable: "--font-principal",
});

export const metadata: Metadata = {
  title: {
    default: "Misión de Dios Perú",
    template: "%s | Misión de Dios Perú",
  },
  description:
    "Organización social sin fines de lucro en Independencia, Lima, desde 2011: campañas médicas, talleres de oficios y becas técnicas en SENATI.",
};

export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return (
    <html lang="es" className={fuentePrincipal.variable}>
      <body>
        <a href="#main-content" className="skip-link">
          Saltar al contenido principal
        </a>
        {children}
      </body>
    </html>
  );
}
