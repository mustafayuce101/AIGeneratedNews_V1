const API_BASE = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5147';

export async function apiFetch<T>(path: string, options?: RequestInit): Promise<T> {
  const token = typeof window !== 'undefined' ? localStorage.getItem('token') : null;
  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { Authorization: `Bearer ${token}` } : {}),
      ...options?.headers,
    },
  });
  if (res.status === 401) {
    if (typeof window !== 'undefined') {
      localStorage.removeItem('token');
      window.location.href = '/login';
    }
    throw new Error('Unauthorized');
  }
  if (!res.ok) {
    const err = await res.text();
    throw new Error(err || `HTTP ${res.status}`);
  }
  if (res.status === 204) return undefined as T;
  return res.json();
}

interface PagedResult<T> {
  items: T[];
  totalCount: number;
  page: number;
  pageSize: number;
  totalPages: number;
}

export const api = {
  login: (email: string, password: string) =>
    apiFetch<{ accessToken: string; user: { id: string; email: string; firstName: string; roles: string[] } }>(
      '/api/auth/login', { method: 'POST', body: JSON.stringify({ email, password }) }
    ),
  articles: {
    list: async (params?: string): Promise<Article[]> => {
      const res = await apiFetch<PagedResult<Article> | Article[]>(`/api/cms/articles${params ? '?' + params : ''}`);
      return Array.isArray(res) ? res : res.items;
    },
    get: (id: string) => apiFetch<Article>(`/api/cms/articles/${id}`),
    create: (data: Partial<Article>) => apiFetch<Article>('/api/cms/articles', { method: 'POST', body: JSON.stringify(data) }),
    update: (id: string, data: Partial<Article>) => apiFetch<Article>(`/api/cms/articles/${id}`, { method: 'PUT', body: JSON.stringify({ ...data, id }) }),
    delete: (id: string) => apiFetch<void>(`/api/cms/articles/${id}`, { method: 'DELETE' }),
    submitReview: (id: string) => apiFetch<void>(`/api/cms/articles/${id}/submit-review`, { method: 'POST' }),
    publish: (id: string) => apiFetch<void>(`/api/cms/articles/${id}/publish`, { method: 'POST' }),
    reject: (id: string, reason: string) => apiFetch<void>(`/api/cms/articles/${id}/reject`, { method: 'POST', body: JSON.stringify({ reason }) }),
    schedule: (id: string, at: string) => apiFetch<void>(`/api/cms/articles/${id}/schedule`, { method: 'POST', body: JSON.stringify({ articleId: id, publishAt: at }) }),
  },
  categories: {
    list: () => apiFetch<Category[]>('/api/cms/categories'),
    create: (data: { name: string; description?: string; slug: string }) =>
      apiFetch<Category>('/api/cms/categories', { method: 'POST', body: JSON.stringify(data) }),
  },
  users: {
    list: () => apiFetch<User[]>('/api/cms/users'),
    create: (data: { email: string; firstName: string; lastName: string; password: string; role: string }) =>
      apiFetch<User>('/api/cms/users', { method: 'POST', body: JSON.stringify(data) }),
  },
  queue: {
    status: () => apiFetch<{ pendingJobs: number; status: string }>('/api/cms/queue/status'),
  },
};

export interface Article {
  id: string;
  title: string;
  slug: string;
  subtitle?: string;
  summary?: string;
  bodyHtml: string;
  metaTitle?: string;
  metaDescription?: string;
  focusKeyword?: string;
  categoryId?: string;
  categoryName?: string;
  tags: string[];
  status: number;
  contentType: number;
  seoScore: number;
  isAiGenerated: boolean;
  publishedAt?: string;
  createdAt: string;
  authorId: string;
}

export interface Category {
  id: string;
  name: string;
  slug: string;
  description?: string;
}

export interface User {
  id: string;
  email: string;
  firstName: string;
  lastName: string;
  roles: string[];
  isActive: boolean;
}

export const StatusLabel: Record<number, string> = {
  0: 'Draft', 1: 'Pending Review', 2: 'Scheduled', 3: 'Published', 4: 'Archived', 5: 'Rejected',
};
export const StatusColor: Record<number, string> = {
  0: 'bg-gray-100 text-gray-700',
  1: 'bg-yellow-100 text-yellow-700',
  2: 'bg-blue-100 text-blue-700',
  3: 'bg-green-100 text-green-700',
  4: 'bg-gray-100 text-gray-500',
  5: 'bg-red-100 text-red-700',
};
