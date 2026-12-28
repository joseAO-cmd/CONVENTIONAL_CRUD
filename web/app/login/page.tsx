import Link from "next/link";
export default function Login() {
  return <main className="access"><section className="panel"><p className="eyebrow">Casa · Gestión</p>
    <h1>Iniciar sesión</h1><p>Acceso en preparación.</p>
    <div className="links"><Link href="/signup">Crear cuenta</Link><Link href="/dashboard">Ver panel</Link></div>
  </section></main>;
}