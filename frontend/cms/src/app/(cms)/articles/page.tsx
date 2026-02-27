'use client';
import { useEffect, useState } from 'react';
import { api, Article, StatusLabel, StatusColor } from '@/lib/api';
import { Plus, Search } from 'lucide-react';
import Link from 'next/link';

export default function ArticlesPage() {
  const [articles, setArticles] = useState<Article[]>([]);
  const [search, setSearch] = useState('');

  useEffect(() => { api.articles.list().then(setArticles).catch(() => {}); }, []);

  const filtered = articles.filter(a =>
    a.title.toLowerCase().includes(search.toLowerCase()) ||
    (a.categoryName || '').toLowerCase().includes(search.toLowerCase())
  );

  return (
    <div className="p-8">
      <div className="flex items-center justify-between mb-6">
        <h1 className="text-2xl font-bold text-gray-900">Articles</h1>
        <Link href="/articles/new" className="flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-blue-700 transition-colors">
          <Plus className="w-4 h-4" /> New Article
        </Link>
      </div>
      <div className="relative mb-4">
        <Search className="absolute left-3 top-2.5 w-4 h-4 text-gray-400" />
        <input
          value={search}
          onChange={e => setSearch(e.target.value)}
          placeholder="Search articles..."
          className="w-full pl-9 pr-4 py-2 border border-gray-200 rounded-lg text-sm focus:outline-none focus:ring-2 focus:ring-blue-500"
        />
      </div>
      <div className="bg-white rounded-xl border border-gray-200 overflow-hidden">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-gray-100 bg-gray-50">
              <th className="text-left px-5 py-3 font-medium text-gray-600">Title</th>
              <th className="text-left px-5 py-3 font-medium text-gray-600">Category</th>
              <th className="text-left px-5 py-3 font-medium text-gray-600">Status</th>
              <th className="text-left px-5 py-3 font-medium text-gray-600">SEO</th>
              <th className="text-left px-5 py-3 font-medium text-gray-600">Date</th>
            </tr>
          </thead>
          <tbody className="divide-y divide-gray-50">
            {filtered.map(a => (
              <tr key={a.id} className="hover:bg-gray-50 transition-colors cursor-pointer" onClick={() => window.location.href = `/articles/${a.id}`}>
                <td className="px-5 py-3">
                  <span className="font-medium text-gray-900">{a.title}</span>
                  {a.isAiGenerated && <span className="ml-2 text-xs bg-purple-100 text-purple-600 px-1.5 py-0.5 rounded">AI</span>}
                </td>
                <td className="px-5 py-3 text-gray-500">{a.categoryName || '—'}</td>
                <td className="px-5 py-3">
                  <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${StatusColor[a.status]}`}>
                    {StatusLabel[a.status]}
                  </span>
                </td>
                <td className="px-5 py-3">
                  <span className={`font-medium ${a.seoScore >= 70 ? 'text-green-600' : a.seoScore >= 40 ? 'text-yellow-600' : 'text-red-600'}`}>
                    {a.seoScore}
                  </span>
                </td>
                <td className="px-5 py-3 text-gray-400">{new Date(a.createdAt).toLocaleDateString()}</td>
              </tr>
            ))}
            {filtered.length === 0 && (
              <tr><td colSpan={5} className="px-5 py-10 text-center text-gray-400">No articles found.</td></tr>
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
