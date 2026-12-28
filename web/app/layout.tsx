import type { Metadata } from "next";
import "./styles.css";
export const metadata: Metadata = { title: "CRUD Convencional", description: "Gestión de casas y partes" };
export default function RootLayout({ children }: Readonly<{ children: React.ReactNode }>) {
  return <html lang="es"><body>{children}</body></html>;
}
