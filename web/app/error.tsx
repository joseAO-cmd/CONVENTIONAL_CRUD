"use client";
export default function ErrorPage({ reset }: { error: Error; reset: () => void }) {
  return <main className="access"><section className="panel"><h1>No se pudo cargar la pantalla</h1>
    <button onClick={reset}>Reintentar</button></section></main>;
}
