import styles from "./page.module.css";

// Server Component (por defecto): se renderiza en el servidor y llega como HTML.
export default function InicioPage() {
  return (
    <main id="main-content" className={`container ${styles.inicio}`}>
      <p className={styles.eyebrow}>Independencia, Lima · Desde 2011</p>
      <h1 className={styles.titulo}>Misión de Dios Perú</h1>
      <p className={styles.lead}>
        Campañas médicas, talleres de oficios y becas técnicas en SENATI para jóvenes de bajos recursos.
      </p>
    </main>
  );
}
