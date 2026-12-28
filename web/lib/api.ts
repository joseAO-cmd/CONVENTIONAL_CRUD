export type Choice = { id: string; name: string };
export type House = { id: string; name: string; address: string; userId: string; owner: string; partCount: number };
export type Part = { id: string; houseId: string; name: string; location: string; size: number };
export type Page<T> = { items: T[]; total: number; pageNumber: number; pageSize: number };
export type Metric = { label: string; value: number };
export type Report = {
  users: Choice[]; houses: Choice[]; parts: Choice[];
  rows: { id: string; house: string; address: string; owner: string; parts: number; area: number }[];
  houseCount: number; partCount: number; totalArea: number;
  housesByOwner: Metric[]; partsByHouse: Metric[]; areaByHouse: Metric[];
};
export async function api<T>(path: string, method = "GET", body?: unknown): Promise<T> {
  const response = await fetch("/api/" + path, {
    method, headers: { "Content-Type": "application/json" },
    body: body === undefined ? undefined : JSON.stringify(body), cache: "no-store",
  });
  if (!response.ok) {
    const error = await response.json().catch(() => ({}));
    throw new Error(error.message ?? "No se pudo completar la operación.");
  }
  return (response.status === 204 ? undefined : await response.json()) as T;
}
export function message(error: unknown) {
  return error instanceof Error ? error.message : "Ocurrió un error.";
}
export function confirmDelete(label: string) {
  return window.confirm("¿Desea eliminar " + label + "?") &&
    window.confirm("Confirme nuevamente la eliminación de " + label + ".");
}
