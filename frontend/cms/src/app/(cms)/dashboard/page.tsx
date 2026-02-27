'use client';
import { useEffect, useState } from 'react';
import { api, Article } from '@/lib/api';
import { FileText, CheckCircle, Clock, AlertCircle } from 'lucide-react';

export default function DashboardPage() {
  const [articles, setArticles] = useState<Article[]>([]);
  const [queueStatus, setQueueStatus] = useState<{ pendingJobs: number; status: string } | null>(null);

  useEffect(() => {
    api.articles.list().then(setArticles).catch(() => {});
    api.queue.status().then(setQueueStatus).catch(() => {});
  }, []);

  const stats = [
    { label: 'Total Articles', value: articles.length, icon: FileText, color: 'text-blue-600 bg-blue-50' },
    { label: 'Published', value: articles.filter(a => a.status === 3).length, icon: CheckCircle, color: 'text-green-600 bg-green-50' },
    { label: 'Drafts', value: articles.filter(a => a.status === 0).length, icon: Clock, color: 'text-gray-600 bg-gray-50' },
    { label: 'Pending Review', value: articles.filter(a => a.status === 1).length, icon: AlertCircle, color: 'text-yellow-600 bg-yellow-50' },
  ];

  return (
    <div className="p-8">
      <h1 className="text-2xl font-bold text-gray-900 mb-6">Dashboard</h1>
      <div className="grid grid-cols-2 lg:grid-cols-4 gap-4 mb-8">
        {stats.map(({ label, value, icon: Icon, color }) => (
          <div key={label} className="bg-white rounded-xl border border-gray-200 p-5">
            <div className={`w-10 h-10 rounded-lg flex items-center justify-center mb-3 ${color}`}>
              <Icon className="w-5 h-5" />
            </div>
            <div className="text-2xl font-bold text-gray-900">{value}</div>
            <div className="text-sm text-gray-500 mt-0.5">{label}</div>
          </div>
        ))}
      </div>

      {queueStatus && (
        <div className="bg-white rounded-xl border border-gray-200 p-5 mb-8">
          <h2 className="font-semibold text-gray-800 mb-2">Background Queue</h2>
          <p className="text-sm text-gray-500">
            Status: <span className="font-medium text-green-600">{queueStatus.status}</span> &nbsp;·&nbsp;
            Pending jobs: <span className="font-medium">{queueStatus.pendingJobs}</span>
          </p>
        </div>
      )}

      <div className="bg-white rounded-xl border border-gray-200">
        <div className="p-5 border-b border-gray-100">
          <h2 className="font-semibold text-gray-800">Recent Articles</h2>
        </div>
        <div className="divide-y divide-gray-50">
          {articles.slice(0, 10).map(a => (
            <a key={a.id} href={`/articles/${a.id}`} className="flex items-center gap-4 px-5 py-3 hover:bg-gray-50 transition-colors">
              <div className="flex-1 min-w-0">
                <p className="text-sm font-medium text-gray-900 truncate">{a.title}</p>
                <p className="text-xs text-gray-400">{a.categoryName} · {new Date(a.createdAt).toLocaleDateString()}</p>
              </div>
              <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${
                a.status === 3 ? 'bg-green-100 text-green-700' :
                a.status === 1 ? 'bg-yellow-100 text-yellow-700' :
                'bg-gray-100 text-gray-600'
              }`}>
                {a.status === 0 ? 'Draft' : a.status === 1 ? 'Review' : a.status === 2 ? 'Scheduled' : a.status === 3 ? 'Published' : 'Archived'}
              </span>
              <span className="text-xs text-gray-400">SEO {a.seoScore}</span>
            </a>
          ))}
          {articles.length === 0 && (
            <p className="px-5 py-8 text-center text-sm text-gray-400">No articles yet. <a href="/articles/new" className="text-blue-600">Create one.</a></p>
          )}
        </div>
      </div>
    </div>
  );
}
