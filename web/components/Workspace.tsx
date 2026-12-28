"use client";
import { useCallback, useEffect, useState } from "react";
import { api, confirmDelete, message, type House, type Page, type Part, type Report, type Metric } from "../lib/api";

function Notice({ error }: { error: string }) {
  return error ? <p className="notice" role="alert">{error}</p> : null;
}
function HouseForm({ initial, onDone }: { initial?: House; onDone: () => void }) {
  const [name, setName] = useState(initial?.name ?? "");
  const [address, setAddress] = useState(initial?.address ?? "");
  const [userId, setUserId] = useState(initial?.userId ?? "");
  const [users, setUsers] = useState<Report["users"]>([]);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => { api<Report>("report").then(r => setUsers(r.users)).catch(e => setError(message(e))); }, []);
  async function submit(e: React.FormEvent) {
    e.preventDefault(); setError(""); setBusy(true);
    try { await api("houses" + (initial ? "/" + initial.id : ""), initial ? "PUT" : "POST", { name, address, userId }); onDone(); }
    catch (e) { setError(message(e)); } finally { setBusy(false); }
  }
  return <form className="panel form" onSubmit={submit}>
    <label>Nombre de la casa<input required maxLength={160} value={name} onChange={e => setName(e.target.value)} /></label>
    <label>Dirección<input required maxLength={300} value={address} onChange={e => setAddress(e.target.value)} /></label>
    <label>Propietario<select required value={userId} onChange={e => setUserId(e.target.value)}>
      <option value="">Seleccione un usuario</option>{users.map(u => <option key={u.id} value={u.id}>{u.name}</option>)}
    </select></label>
    {!users.length && <p className="muted">No hay usuarios disponibles para asignar.</p>}
    <Notice error={error} /><button disabled={busy || !users.length}>{busy ? "Guardando…" : "Guardar casa"}</button>
  </form>;
}
function PartForm({ initial, houseId: selected, onDone }: { initial?: Part; houseId?: string; onDone: () => void }) {
  const [houseId, setHouseId] = useState(initial?.houseId ?? selected ?? "");
  const [name, setName] = useState(initial?.name ?? "");
  const [location, setLocation] = useState(initial?.location ?? "");
  const [size, setSize] = useState(initial?.size.toString() ?? "");
  const [houses, setHouses] = useState<Report["houses"]>([]);
  const [error, setError] = useState("");
  const [busy, setBusy] = useState(false);
  useEffect(() => { api<Report>("report").then(r => setHouses(r.houses)).catch(e => setError(message(e))); }, []);
  async function submit(e: React.FormEvent) {
    e.preventDefault(); setError(""); setBusy(true);
    try { await api("parts" + (initial ? "/" + initial.id : ""), initial ? "PUT" : "POST",
      { houseId, name, location, size: Number(size) }); onDone(); }
    catch (e) { setError(message(e)); } finally { setBusy(false); }
  }
  return <form className="panel form" onSubmit={submit}>
    <label>Casa<select required value={houseId} onChange={e => setHouseId(e.target.value)}>
      <option value="">Seleccione una casa</option>{houses.map(h => <option key={h.id} value={h.id}>{h.name}</option>)}
    </select></label>
    <label>Nombre de la parte<input required maxLength={160} value={name} onChange={e => setName(e.target.value)} /></label>
    <label>Ubicación<input required maxLength={300} value={location} onChange={e => setLocation(e.target.value)} /></label>
    <label>Superficie (m²)<input required type="number" min="0.01" max="9999999999.99" step="0.01" value={size} onChange={e => setSize(e.target.value)} /></label>
    {!houses.length && <p className="muted">Registre una casa antes de añadir partes.</p>}
    <Notice error={error} /><button disabled={busy || !houses.length}>{busy ? "Guardando…" : "Guardar parte"}</button>
  </form>;
}
function HouseList() {
  const [page, setPage] = useState(1);
  const [ready, setReady] = useState(false);
  const [data, setData] = useState<Page<House>>();
  const [error, setError] = useState("");
  const [editing, setEditing] = useState<House>();
  const [expanded, setExpanded] = useState<string>();
  const [parts, setParts] = useState<Part[]>([]);
  const [partEdit, setPartEdit] = useState<Part>();
  const [partAdd, setPartAdd] = useState(false);
  const [detail, setDetail] = useState<Part>();
  const [version, setVersion] = useState(0);
  useEffect(() => { const n = Number(new URLSearchParams(location.search).get("page") ?? 1);
    if (Number.isInteger(n) && n > 0 && n <= 1000000) setPage(n); setReady(true); }, []);
  useEffect(() => {
    if (!ready) return;
    const controller = new AbortController();
    setData(undefined); setError("");
    fetch("/api/houses?page=" + page + "&size=20", { signal: controller.signal })
      .then(async r => { if (!r.ok) throw new Error("No se pudieron cargar las casas."); return r.json(); })
      .then(setData).catch(e => { if (!controller.signal.aborted) setError(message(e)); });
    return () => controller.abort();
  }, [page, ready, version]);
  useEffect(() => {
    if (!expanded) return;
    const controller = new AbortController();
    setParts([]);
    fetch("/api/houses/" + expanded + "/parts", { signal: controller.signal })
      .then(async r => { if (!r.ok) throw new Error("No se pudieron cargar las partes."); return r.json(); })
      .then(setParts).catch(e => { if (!controller.signal.aborted) setError(message(e)); });
    return () => controller.abort();
  }, [expanded, version]);
  function changePage(n: number) { setPage(n); history.replaceState(null, "", "?page=" + n); setExpanded(undefined); }
  function refresh() { setVersion(v => v + 1); }
  async function removeHouse(h: House) {
    if (!confirmDelete("la casa " + h.name + " y sus partes")) return;
    try { await api("houses/" + h.id, "DELETE"); setExpanded(undefined); refresh(); }
    catch (e) { setError(message(e)); }
  }
  async function removePart(p: Part) {
    if (!confirmDelete("la parte " + p.name)) return;
    try { await api("parts/" + p.id, "DELETE"); setDetail(undefined); refresh(); }
    catch (e) { setError(message(e)); }
  }
  async function showDetail(id: string) {
    try { setDetail(await api<Part>("parts/" + id)); } catch (e) { setError(message(e)); }
  }
  return <section>
    <Notice error={error} />
    {editing && <><h2>Editar casa</h2><HouseForm key={editing.id} initial={editing} onDone={() => { setEditing(undefined); refresh(); }} />
      <button className="secondary" onClick={() => setEditing(undefined)}>Cancelar</button></>}
    {!data && !error && <p role="status">Cargando casas…</p>}
    {data && !data.items.length && <p className="panel">No hay casas en esta página.</p>}
    {data?.items.map(h => <article className="panel record" key={h.id}>
      <h2>{h.name}</h2><p>{h.address}</p><p className="muted">Propietario · {h.owner} · {h.partCount} partes</p>
      <div className="actions">
        <button className="secondary" onClick={() => { setExpanded(expanded === h.id ? undefined : h.id);
          setPartEdit(undefined); setPartAdd(false); setDetail(undefined); }}>{expanded === h.id ? "Ocultar partes" : "Ver partes"}</button>
        <button className="secondary" onClick={() => setEditing(h)}>Editar casa</button>
        <button className="danger" onClick={() => removeHouse(h)}>Eliminar casa</button>
      </div>
      {expanded === h.id && <div className="parts"><h3>Partes de la casa</h3>
        {!parts.length && <p className="muted">Sin partes disponibles.</p>}
        {parts.map(p => <div className="part" key={p.id}><strong>{p.name}</strong>
          <div className="actions"><button className="secondary" onClick={() => showDetail(p.id)}>Detalle</button>
            <button className="secondary" onClick={() => { setPartEdit(p); setPartAdd(false); }}>Editar</button>
            <button className="danger" onClick={() => removePart(p)}>Eliminar</button></div></div>)}
        {detail?.houseId === h.id && <p className="notice">{detail.name} · {detail.location} · {detail.size} m²</p>}
        {(partEdit || partAdd) && <><h3>{partEdit ? "Editar parte" : "Nueva parte"}</h3>
          <PartForm key={partEdit?.id ?? "new"} initial={partEdit} houseId={h.id}
            onDone={() => { setPartEdit(undefined); setPartAdd(false); refresh(); }} />
          <button className="secondary" onClick={() => { setPartEdit(undefined); setPartAdd(false); }}>Cancelar</button></>}
        <button onClick={() => { setPartAdd(true); setPartEdit(undefined); }}>Añadir parte</button>
      </div>}
    </article>)}
    {data && <div className="actions pagination"><button className="secondary" disabled={page <= 1} onClick={() => changePage(page - 1)}>Anterior</button>
      <span>Página {page} · {data.total} casas</span>
      <button className="secondary" disabled={page * data.pageSize >= data.total} onClick={() => changePage(page + 1)}>Siguiente</button></div>}
  </section>;
}
function Chart({ title, values, unit }: { title: string; values: Metric[]; unit: string }) {
  const max = Math.max(1, ...values.map(v => v.value));
  return <section className="panel chart"><h2>{title}</h2>
    {!values.length && <p>Sin datos para mostrar.</p>}
    {values.map((v, i) => <div className="barRow" key={i}><span>{v.label}</span>
      <div className="track"><div className="bar" style={{ width: (v.value / max * 100) + "%" }} /></div>
      <strong>{v.value.toLocaleString("es")} {unit}</strong></div>)}
  </section>;
}
function Reports({ dashboard }: { dashboard: boolean }) {
  const [user, setUser] = useState(""); const [house, setHouse] = useState(""); const [part, setPart] = useState("");
  const [data, setData] = useState<Report>(); const [error, setError] = useState("");
  useEffect(() => {
    let active = true; const q = new URLSearchParams();
    if (user) q.set("user", user); if (house) q.set("house", house); if (part) q.set("part", part);
    setError("");
    api<Report>("report?" + q.toString()).then(r => { if (active) setData(r); })
      .catch(e => { if (active) setError(message(e)); });
    return () => { active = false; };
  }, [user, house, part]);
  return <>
    <section className="panel filters">
      <label>Usuario<select value={user} onChange={e => { setUser(e.target.value); setHouse(""); setPart(""); }}>
        <option value="">Todos</option>{data?.users.map(v => <option key={v.id} value={v.id}>{v.name}</option>)}</select></label>
      <label>Casa<select value={house} onChange={e => { setHouse(e.target.value); setPart(""); }}>
        <option value="">Todas</option>{data?.houses.map(v => <option key={v.id} value={v.id}>{v.name}</option>)}</select></label>
      <label>Parte<select value={part} onChange={e => setPart(e.target.value)}>
        <option value="">Todas</option>{data?.parts.map(v => <option key={v.id} value={v.id}>{v.name}</option>)}</select></label>
    </section>
    <Notice error={error} />{!data && !error && <p role="status">Cargando datos…</p>}
    {data && (dashboard ? <div className="charts">
      <Chart title="Casas por propietario" values={data.housesByOwner} unit="casas" />
      <Chart title="Partes por casa" values={data.partsByHouse} unit="partes" />
      <Chart title="Superficie por casa" values={data.areaByHouse} unit="m²" />
    </div> : <section className="panel"><h2>Resumen</h2>
      <p>{data.houseCount} casas · {data.partCount} partes · {data.totalArea.toLocaleString("es")} m²</p>
      {!data.rows.length && <p>Sin resultados para estos filtros.</p>}
      {data.rows.map(r => <article className="record" key={r.id}><h3>{r.house}</h3>
        <p>{r.address} · {r.owner}</p><p>{r.parts} partes · {r.area.toLocaleString("es")} m²</p></article>)}
    </section>)}
  </>;
}
export function Workspace({ section }: { section: string }) {
  const [saved, setSaved] = useState(false);
  const [formVersion, setFormVersion] = useState(0);
  function savedForm() { setSaved(true); setFormVersion(v => v + 1); }
  if (section === "registrar-casa" || section === "registrar-partes") return <>
    {saved && <p className="notice" role="status">Registro guardado correctamente.</p>}
    {section === "registrar-casa" ? <HouseForm key={"house" + formVersion} onDone={savedForm} />
      : <PartForm key={"part" + formVersion} onDone={savedForm} />}
  </>;
  if (section === "consultar-casas") return <HouseList />;
  return <Reports dashboard={section === "dashboard"} />;
}
