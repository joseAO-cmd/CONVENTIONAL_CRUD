import Link from "next/link";
export default function Login() {
  return <main className="access"><section className="panel"><p className="eyebrow">Casa · Gestión</p>
    <h1>Acceso</h1><p>El acceso de usuarios está pendiente de tratamiento especializado.</p>
    <div className="links"><Link href="/signup">Registro</Link><Link href="/dashboard">Ir al panel</Link></div>
  </section></main>;
}
