'use client';
import { useState } from 'react';
import { Upload, Image as ImageIcon } from 'lucide-react';

const API_BASE = process.env.NEXT_PUBLIC_API_URL || 'http://localhost:5147';

export default function MediaPage() {
  const [uploading, setUploading] = useState(false);
  const [message, setMessage] = useState('');
  const [uploaded, setUploaded] = useState<{ url: string; fileName: string }[]>([]);

  async function handleUpload(e: React.ChangeEvent<HTMLInputElement>) {
    const file = e.target.files?.[0];
    if (!file) return;
    setUploading(true); setMessage('');
    try {
      const token = localStorage.getItem('token');
      const fd = new FormData();
      fd.append('file', file);
      const res = await fetch(`${API_BASE}/api/cms/media/upload`, {
        method: 'POST',
        headers: { Authorization: `Bearer ${token}` },
        body: fd,
      });
      if (!res.ok) throw new Error(await res.text());
      const data = await res.json();
      setUploaded(u => [...u, data]);
      setMessage('Uploaded successfully');
    } catch (e: unknown) {
      setMessage(e instanceof Error ? e.message : 'Upload failed');
    } finally { setUploading(false); }
  }

  return (
    <div className="p-8">
      <h1 className="text-2xl font-bold text-gray-900 mb-6">Media</h1>
      <div className="bg-white rounded-xl border border-gray-200 p-8 mb-6 text-center">
        <ImageIcon className="w-12 h-12 text-gray-300 mx-auto mb-3" />
        <p className="text-gray-500 mb-4">Upload images, videos or PDFs (max 50 MB)</p>
        <label className={`inline-flex items-center gap-2 bg-blue-600 text-white px-4 py-2 rounded-lg text-sm font-medium cursor-pointer hover:bg-blue-700 transition-colors ${uploading ? 'opacity-50 pointer-events-none' : ''}`}>
          <Upload className="w-4 h-4" />
          {uploading ? 'Uploading...' : 'Choose File'}
          <input type="file" className="hidden" onChange={handleUpload} accept="image/*,video/mp4,video/webm,application/pdf" />
        </label>
        {message && <p className="mt-3 text-sm text-gray-500">{message}</p>}
      </div>
      {uploaded.length > 0 && (
        <div className="grid grid-cols-3 gap-4">
          {uploaded.map((f, i) => (
            <div key={i} className="bg-white rounded-xl border border-gray-200 p-4">
              <p className="text-sm font-medium text-gray-800 truncate">{f.fileName}</p>
              <p className="text-xs text-gray-400 mt-1 break-all">{f.url}</p>
            </div>
          ))}
        </div>
      )}
    </div>
  );
}
