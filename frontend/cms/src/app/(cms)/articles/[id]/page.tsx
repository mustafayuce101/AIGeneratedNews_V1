'use client';
import { useEffect, useState } from 'react';
import { useRouter, useParams } from 'next/navigation';
import { api, Article, Category, StatusLabel, StatusColor } from '@/lib/api';
import { ArrowLeft, Save, Send, CheckCircle, XCircle, Trash2, Calendar } from 'lucide-react';

export default function EditArticlePage() {
  const router = useRouter();
  const { id } = useParams<{ id: string }>();
  const [article, setArticle] = useState<Article | null>(null);
  const [categories, setCategories] = useState<Category[]>([]);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [form, setForm] = useState({
    title: '', slug: '', subtitle: '', summary: '', bodyHtml: '',
    metaTitle: '', metaDescription: '', focusKeyword: '', categoryId: '', tags: '',
  });

  useEffect(() => {
    Promise.all([api.articles.get(id), api.categories.list()]).then(([a, cats]) => {
      setArticle(a);
      setCategories(cats);
      setForm({
        title: a.title, slug: a.slug, subtitle: a.subtitle || '',
        summary: a.summary || '', bodyHtml: a.bodyHtml,
        metaTitle: a.metaTitle || '', metaDescription: a.metaDescription || '',
        focusKeyword: a.focusKeyword || '', categoryId: a.categoryId || '',
        tags: a.tags.join(', '),
      });
    }).catch(() => router.push('/articles'));
  }, [id, router]);

  function set(key: string, val: string) { setForm(f => ({ ...f, [key]: val })); }

  async function doAction(action: () => Promise<unknown>, msg: string) {
    setSaving(true); setError(''); setSuccess('');
    try {
      await action();
      setSuccess(msg);
      const updated = await api.articles.get(id);
      setArticle(updated);
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : 'Action failed');
    } finally { setSaving(false); }
  }

  if (!article) return <div className="p-8 text-gray-400">Loading...</div>;

  return (
    <div className="p-8 max-w-4xl">
      <div className="flex items-center gap-3 mb-2">
        <button onClick={() => router.back()} className="text-gray-400 hover:text-gray-600"><ArrowLeft className="w-5 h-5" /></button>
        <h1 className="text-2xl font-bold text-gray-900">Edit Article</h1>
        <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${StatusColor[article.status]}`}>{StatusLabel[article.status]}</span>
      </div>
      <p className="text-sm text-gray-400 mb-4 ml-8">SEO Score: <span className={`font-bold ${article.seoScore >= 70 ? 'text-green-600' : article.seoScore >= 40 ? 'text-yellow-600' : 'text-red-600'}`}>{article.seoScore}/100</span></p>

      {error && <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">{error}</div>}
      {success && <div className="mb-4 p-3 bg-green-50 border border-green-200 rounded-lg text-green-700 text-sm">{success}</div>}

      <div className="grid grid-cols-3 gap-6">
        <div className="col-span-2 space-y-4">
          <input value={form.title} onChange={e => set('title', e.target.value)} placeholder="Title" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-lg font-medium focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <input value={form.slug} onChange={e => set('slug', e.target.value)} placeholder="slug" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm font-mono focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <textarea value={form.summary} onChange={e => set('summary', e.target.value)} placeholder="Summary" rows={3} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm resize-none focus:outline-none focus:ring-2 focus:ring-blue-500" />
          <div>
            <label className="block text-xs font-medium text-gray-500 mb-1">Body (HTML)</label>
            <textarea value={form.bodyHtml} onChange={e => set('bodyHtml', e.target.value)} rows={14} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm font-mono resize-none focus:outline-none focus:ring-2 focus:ring-blue-500" />
          </div>
        </div>
        <div className="space-y-3">
          <div className="flex flex-col gap-2">
            <button onClick={() => doAction(() => api.articles.update(id, { ...form, categoryId: form.categoryId || undefined, tags: form.tags.split(',').map(t => t.trim()).filter(Boolean) }), 'Saved!')} disabled={saving} className="flex items-center justify-center gap-2 bg-blue-600 text-white py-2 rounded-lg text-sm font-medium hover:bg-blue-700 disabled:opacity-50 transition-colors">
              <Save className="w-4 h-4" /> Save
            </button>
            {article.status === 0 && <button onClick={() => doAction(() => api.articles.submitReview(id), 'Submitted for review')} disabled={saving} className="flex items-center justify-center gap-2 bg-yellow-500 text-white py-2 rounded-lg text-sm font-medium hover:bg-yellow-600 disabled:opacity-50 transition-colors"><Send className="w-4 h-4" /> Submit Review</button>}
            {(article.status === 0 || article.status === 1) && <button onClick={() => doAction(() => api.articles.publish(id), 'Published!')} disabled={saving} className="flex items-center justify-center gap-2 bg-green-600 text-white py-2 rounded-lg text-sm font-medium hover:bg-green-700 disabled:opacity-50 transition-colors"><CheckCircle className="w-4 h-4" /> Publish</button>}
            {article.status === 1 && <button onClick={() => { const r = prompt('Rejection reason?'); if (r) doAction(() => api.articles.reject(id, r), 'Rejected'); }} disabled={saving} className="flex items-center justify-center gap-2 bg-red-500 text-white py-2 rounded-lg text-sm font-medium hover:bg-red-600 disabled:opacity-50 transition-colors"><XCircle className="w-4 h-4" /> Reject</button>}
            {(article.status === 0 || article.status === 1) && <button onClick={() => { const d = prompt('Schedule date (ISO):', new Date(Date.now() + 86400000).toISOString()); if (d) doAction(() => api.articles.schedule(id, d), 'Scheduled!'); }} disabled={saving} className="flex items-center justify-center gap-2 border border-gray-200 text-gray-600 py-2 rounded-lg text-sm font-medium hover:bg-gray-50 disabled:opacity-50 transition-colors"><Calendar className="w-4 h-4" /> Schedule</button>}
            <button onClick={() => { if (confirm('Delete?')) doAction(() => api.articles.delete(id).then(() => router.push('/articles')), ''); }} disabled={saving} className="flex items-center justify-center gap-2 border border-red-200 text-red-500 py-2 rounded-lg text-sm font-medium hover:bg-red-50 disabled:opacity-50 transition-colors"><Trash2 className="w-4 h-4" /> Delete</button>
          </div>
          <div className="pt-3 border-t border-gray-100">
            <label className="block text-xs font-medium text-gray-500 mb-1">Category</label>
            <select value={form.categoryId} onChange={e => set('categoryId', e.target.value)} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500">
              <option value="">None</option>
              {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-xs font-medium text-gray-500 mb-1">Tags</label>
            <input value={form.tags} onChange={e => set('tags', e.target.value)} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-blue-500" />
          </div>
          <div className="pt-3 border-t border-gray-100">
            <p className="text-xs font-medium text-gray-500 mb-2">SEO</p>
            <input value={form.metaTitle} onChange={e => set('metaTitle', e.target.value)} placeholder="Meta title" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm mb-2 focus:outline-none" />
            <textarea value={form.metaDescription} onChange={e => set('metaDescription', e.target.value)} placeholder="Meta description" rows={3} className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm mb-2 resize-none focus:outline-none" />
            <input value={form.focusKeyword} onChange={e => set('focusKeyword', e.target.value)} placeholder="Focus keyword" className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none" />
          </div>
        </div>
      </div>
    </div>
  );
}
