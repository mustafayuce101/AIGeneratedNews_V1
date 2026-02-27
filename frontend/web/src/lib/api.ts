const API_BASE = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5147';

export async function fetchPublic<T>(path: string): Promise<T> {
  const res = await fetch(`${API_BASE}${path}`, { next: { revalidate: 300 } });
  if (!res.ok) throw new Error(`API error ${res.status}`);
  return res.json();
}
