import { notFound } from "next/navigation";
import { Shell } from "../../components/Shell";
import { Workspace } from "../../components/Workspace";
import { modules } from "../../lib/modules";
export default async function Section({ params }: { params: Promise<{ section: string }> }) {
  const { section } = await params;
  const module = modules.find(item => item.slug === section);
  if (!module) notFound();
  return <Shell current={section}><p className="eyebrow">Casa · Gestión</p><h1>{module.title}</h1>
    <p className="intro">{module.description}</p><Workspace section={section} /></Shell>;
}
