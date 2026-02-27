'use client';
import { useEffect, useState } from 'react';
import { api, Category, Article } from '@/lib/api';
import { Bot, Plus, Trash2, Loader2, CheckCircle, ExternalLink } from 'lucide-react';

const PRESET_SOURCES = [
  { label: 'BBC News RSS', url: 'https://feeds.bbci.co.uk/news/rss.xml' },
  { label: 'Reuters Top News', url: 'https://feeds.reuters.com/reuters/topNews' },
  { label: 'AP News', url: 'https://apnews.com/rss' },
  { label: 'Al Jazeera', url: 'https://www.aljazeera.com/xml/rss/all.xml' },
  { label: 'The Guardian World', url: 'https://www.theguardian.com/world/rss' },
];

export default function AgentPage() {
  const [categories, setCategories] = useState<Category[]>([]);
  const [sources, setSources] = useState<string[]>(['']);
  const [categoryId, setCategoryId] = useState('');
  const [topicHint, setTopicHint] = useState('');
  const [editorialStyle, setEditorialStyle] = useState('neutral, informative');
  const [running, setRunning] = useState(false);
  const [result, setResult] = useState<Article | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    api.categories.list().then(cats => {
      setCategories(cats);
      if (cats.length > 0) setCategoryId(cats[0].id);
    }).catch(() => {});
  }, []);

  function addSource() { setSources(s => [...s, '']); }
  function removeSource(i: number) { setSources(s => s.filter((_, idx) => idx !== i)); }
  function setSource(i: number, val: string) { setSources(s => s.map((v, idx) => idx === i ? val : v)); }
  function addPreset(url: string) {
    setSources(s => s.includes(url) ? s : [...s.filter(Boolean), url]);
  }

  async function run() {
    const validSources = sources.filter(Boolean);
    if (validSources.length === 0) { setError('Add at least one source URL'); return; }
    if (!categoryId) { setError('Select a category'); return; }
    setRunning(true); setError(''); setResult(null);
    try {
      const token = localStorage.getItem('token');
      const res = await fetch('http://localhost:5147/api/cms/agent/run', {
        method: 'POST',
        headers: { 'Content-Type': 'application/json', Authorization: `Bearer ${token}` },
        body: JSON.stringify({
          sourceUrls: validSources,
          topicHint: topicHint || null,
          categoryId,
          editorialStyle: editorialStyle || null,
        }),
      });
      if (!res.ok) {
        const msg = await res.text();
        throw new Error(msg || `HTTP ${res.status}`);
      }
      const data = await res.json();
      setResult(data);
    } catch (e: unknown) {
      setError(e instanceof Error ? e.message : 'Agent failed');
    } finally {
      setRunning(false);
    }
  }

  return (
    <div className="p-8 max-w-4xl">
      <div className="flex items-center gap-3 mb-2">
        <Bot className="w-6 h-6 text-purple-600" />
        <h1 className="text-2xl font-bold text-gray-900">AI News Agent</h1>
      </div>
      <p className="text-sm text-gray-500 mb-6">
        The agent crawls source URLs, synthesizes the content using OpenAI, and creates a <strong>draft</strong> in the CMS. You review and publish manually.
      </p>

      {error && <div className="mb-4 p-3 bg-red-50 border border-red-200 rounded-lg text-red-700 text-sm">{error}</div>}
      {result && (
        <div className="mb-6 p-4 bg-green-50 border border-green-200 rounded-xl">
          <div className="flex items-center gap-2 mb-2">
            <CheckCircle className="w-5 h-5 text-green-600" />
            <span className="font-semibold text-green-800">Draft created!</span>
          </div>
          <p className="text-sm text-green-700 mb-1"><strong>{result.title}</strong></p>
          <p className="text-xs text-green-600 mb-2">SEO Score: {result.seoScore}/100</p>
          <a href={`/articles/${result.id}`} className="inline-flex items-center gap-1 text-sm text-green-700 underline hover:text-green-900">
            Open in editor <ExternalLink className="w-3 h-3" />
          </a>
        </div>
      )}

      <div className="bg-white rounded-xl border border-gray-200 p-6 space-y-5">
        <div>
          <label className="block text-sm font-medium text-gray-700 mb-2">Quick presets</label>
          <div className="flex flex-wrap gap-2">
            {PRESET_SOURCES.map(p => (
              <button key={p.url} onClick={() => addPreset(p.url)}
                className="text-xs px-3 py-1.5 rounded-full border border-gray-200 hover:border-purple-400 hover:text-purple-700 transition-colors">
                {p.label}
              </button>
            ))}
          </div>
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-2">Source URLs</label>
          <div className="space-y-2">
            {sources.map((src, i) => (
              <div key={i} className="flex gap-2">
                <input
                  value={src}
                  onChange={e => setSource(i, e.target.value)}
                  placeholder="https://example.com/feed.rss"
                  className="flex-1 border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-purple-500"
                />
                {sources.length > 1 && (
                  <button onClick={() => removeSource(i)} className="text-gray-400 hover:text-red-500 transition-colors">
                    <Trash2 className="w-4 h-4" />
                  </button>
                )}
              </div>
            ))}
          </div>
          <button onClick={addSource} className="mt-2 flex items-center gap-1 text-sm text-purple-600 hover:text-purple-800 transition-colors">
            <Plus className="w-4 h-4" /> Add source
          </button>
        </div>

        <div className="grid grid-cols-2 gap-4">
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Category</label>
            <select value={categoryId} onChange={e => setCategoryId(e.target.value)}
              className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-purple-500">
              {categories.map(c => <option key={c.id} value={c.id}>{c.name}</option>)}
            </select>
          </div>
          <div>
            <label className="block text-sm font-medium text-gray-700 mb-1">Topic hint (optional)</label>
            <input value={topicHint} onChange={e => setTopicHint(e.target.value)}
              placeholder="e.g. AI regulation, climate summit"
              className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-purple-500" />
          </div>
        </div>

        <div>
          <label className="block text-sm font-medium text-gray-700 mb-1">Editorial style</label>
          <input value={editorialStyle} onChange={e => setEditorialStyle(e.target.value)}
            placeholder="neutral, informative"
            className="w-full border border-gray-200 rounded-lg px-3 py-2 text-sm focus:outline-none focus:ring-2 focus:ring-purple-500" />
        </div>

        <button onClick={run} disabled={running}
          className="flex items-center justify-center gap-2 w-full bg-purple-600 text-white py-2.5 rounded-lg font-medium hover:bg-purple-700 disabled:opacity-50 transition-colors">
          {running ? <><Loader2 className="w-4 h-4 animate-spin" /> Running agent...</> : <><Bot className="w-4 h-4" /> Run AI Agent</>}
        </button>

        <p className="text-xs text-gray-400 text-center">
          Requires OpenAI API key in <code>appsettings.json</code> → <code>OpenAI:ApiKey</code>
        </p>
      </div>
    </div>
  );
}
