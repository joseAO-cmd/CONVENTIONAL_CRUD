import Link from "next/link";
import { modules } from "../lib/modules";
export function Shell({ children, current }: { children: React.ReactNode; current?: string }) {
  return <div className="shell">
    <aside className="sidebar">
      <div className="brand"><span className="brandMark" aria-hidden="true">C</span><span>Casa · Gestión</span></div>
      <nav aria-label="Módulos">{modules.map(m =>
        <Link key={m.slug} href={"/" + m.slug} aria-current={current === m.slug ? "page" : undefined}>{m.title}</Link>
      )}</nav>
    </aside>
    <div className="workspace">
      <header><span>Panel de gestión</span><span className="session">Sesión sin integrar</span></header>
      <main>{children}</main>
      <footer><span>Copyright @JoseAlvarado</span><Link href="/login">Acceso</Link></footer>
    </div>
  </div>;
}
