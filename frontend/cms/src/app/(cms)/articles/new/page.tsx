'use client';
import { useEffect, useState } from 'react';
import { useRouter } from 'next/navigation';
import { api, Category } from '@/lib/api';
import { ArrowLeft, Save } from 'lucide-react';

export default function NewArticlePage() {
  const router = useRouter();
  const [categories, setCategories] = useState<Category[]>([]);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [form, setForm] = useState({
    title: '', slug: '', subtitle: '', summary: '', bodyHtml: '',
    metaTitle: '', metaDescription: '', focusKeyword: '', categoryId: '', tags: '',
  });

  useEffect(() => { api.categories.list().then(setCategories).catch(() => {}); }, []);

  function set(key: string, val: string) {
    setForm(f => ({ ...f, [key]: val }));
    if (key === 'title' && !form.slug) {
      setForm(f => ({ ...f, [key]: val, slug: val.toLowerCase().replace(/[^a-z0-9]+/g, '-').replace(/^-|-$/g, '') }));
    }
  }

  async function save() {
    setSaving(true); setError('');
    try {
      const data = {
        ...form,
        categoryId: form.categoryId || undefined,
        tags: form.tags.split(',').map(t => t.trim()).filter(Boolean),
      };
      await api.articles.create(data);
      router.push('/articles');
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : 'Save failed');
    } finally { setSaving(false); }
  }

  return (
    <div className="p-8 max-w-4xl">
      <div className="flex items-center gap-3 mb-6">
        <button onClick={() => router.back()} className="text-gray-400 hover:text-gray-600"><ArrowLeft className="w-5 h-5" /></button>
        <h1 className="text-2xl font-bold text-gray-900">New Article</h1>
      </div>
      {error && <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">{error}</div>}
      <div className="grid grid-cols-3 gap-6">
        <div className="col-span-2 space-y-4">
          <input value={form.title} onChange={e => set('title', e.target.value)} placeholder="Title" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-lg font-medium focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <input value={form.slug} onChange={e => set('slug', e.target.value)} placeholder="slug" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm font-mono focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <input value={form.subtitle} onChange={e => set('subtitle', e.target.value)} placeholder="Subtitle (optional)" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <textarea value={form.summary} onChange={e => set('summary', e.target.value)} placeholder="Summary / excerpt" rows={3} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none" />
          <div>
            <label className="block text-xs font-medium text-gray-500 mb-1">Body (HTML)</label>
            <textarea value={form.bodyHtml} onChange={e => set('bodyHtml', e.target.value)} rows={14} placeholder="<h2>Introduction</h2><p>...</p>" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm font-mono focus:outline-none focus:ring-2 focus:ring-blue-500 resize-none" />
          </div>
        </div>
        <div className="space-y-4">
          <div>
            <label className="block text-xs font-medium text-gray-500 mb-1">Category</label>
            <select value={form.categoryId} onChange={e => set('categoryId', e.target.value)} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500">
              <option value="">None</option>
              {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-500 mb-1">Tags (comma separated)</label>
            <input value={form.tags} onChange={e => set('tags', e.target.value)} placeholder="tech, ai, news" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
          </div>
          <div className="pt-4 border-t border-gray-100">
            <p className="text-xs font-medium text-gray-500 mb-2">SEO</p>
            <input value={form.metaTitle} onChange={e => set('metaTitle', e.target.value)} placeholder="Meta title" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm mb-2 focus:outline-none focus:ring-2 focus:ring-blue-500" />
            <textarea value={form.metaDescription} onChange={e => set('metaDescription', e.target.value)} placeholder="Meta description" rows={3} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm mb-2 resize-none focus:outline-none focus:ring-2 focus:ring-blue-500" />
            <input value={form.focusKeyword} onChange={e => set('focusKeyword', e.target.value)} placeholder="Focus keyword" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
          </div>
          <button onClick={save} disabled={saving} className="w-full flex items-center justify-center gap-2 bg-blue-600 text-white py-2 rounded-lg font-medium text-sm hover:bg-blue-700 disabled:opacity-50 transition-colors mt-4">
            <Save className="w-4 h-4" /> {saving ? 'Saving...' : 'Save Draft'}
          </button>
        </div>
      </div>
    </div>
  );
}
