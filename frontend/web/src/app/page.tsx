import { fetchPublic } from '@/lib/api';
import { Article } from '@/lib/types';
import Header from '@/components/layout/Header';
import Link from 'next/link';

export default async function HomePage() {
  let articles: Article[] = [];
  try {
    articles = await fetchPublic<Article[]>('/api/v1/articles?limit=20');
  } catch {
    /* show empty state */
  }

  const featured = articles[0];
  const rest = articles.slice(1);

  return (
    <>
      <Header />
      <main className="max-w-6xl mx-auto px-4 py-8">
        {featured ? (
          <>
            <section className="mb-10">
              <Link href={`/articles/${featured.slug}`} className="group block">
                <div className="rounded-2xl overflow-hidden bg-gray-100 aspect-[16/7] mb-4 flex items-center justify-center">
                  {featured.featuredImageUrl ? (
                    <img src={featured.featuredImageUrl} alt={featured.title} className="w-full h-full object-cover" />
                  ) : (
                    <div className="w-full h-full flex items-center justify-center bg-gradient-to-br from-blue-50 to-gray-100">
                      <svg className="w-16 h-16 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1} d="M19 20H5a2 2 0 01-2-2V6a2 2 0 012-2h10a2 2 0 012 2v1m2 13a2 2 0 01-2-2V7m2 13a2 2 0 002-2V9a2 2 0 00-2-2h-2m-4-3H9M7 16h6M7 12h6m-6-4h6" /></svg>
                    </div>
                  )}
                </div>
                <div className="max-w-3xl">
                  {featured.categoryName && <span className="text-xs font-semibold text-blue-600 uppercase tracking-wide">{featured.categoryName}</span>}
                  <h1 className="text-3xl font-bold text-gray-900 mt-1 group-hover:text-blue-700 transition-colors">{featured.title}</h1>
                  {featured.summary && <p className="text-gray-500 mt-2 text-lg">{featured.summary}</p>}
                  <p className="text-xs text-gray-400 mt-2">{featured.publishedAt ? new Date(featured.publishedAt).toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' }) : ''}</p>
                </div>
              </Link>
            </section>

            {rest.length > 0 && (
              <section>
                <h2 className="text-lg font-semibold text-gray-800 mb-4">More Stories</h2>
                <div className="grid grid-cols-1 md:grid-cols-2 lg:grid-cols-3 gap-6">
                  {rest.map(a => (
                    <Link key={a.id} href={`/articles/${a.slug}`} className="group block">
                      <div className="rounded-xl overflow-hidden bg-gray-100 aspect-video mb-3 flex items-center justify-center">
                        {a.featuredImageUrl ? (
                          <img src={a.featuredImageUrl} alt={a.title} className="w-full h-full object-cover" />
                        ) : (
                          <div className="w-full h-full flex items-center justify-center bg-gradient-to-br from-blue-50 to-gray-100">
                            <svg className="w-8 h-8 text-gray-300" fill="none" stroke="currentColor" viewBox="0 0 24 24"><path strokeLinecap="round" strokeLinejoin="round" strokeWidth={1} d="M19 20H5a2 2 0 01-2-2V6a2 2 0 012-2h10a2 2 0 012 2v1m2 13a2 2 0 01-2-2V7m2 13a2 2 0 002-2V9a2 2 0 00-2-2h-2m-4-3H9M7 16h6M7 12h6m-6-4h6" /></svg>
                          </div>
                        )}
                      </div>
                      {a.categoryName && <span className="text-xs font-semibold text-blue-600 uppercase tracking-wide">{a.categoryName}</span>}
                      <h3 className="font-semibold text-gray-900 mt-1 group-hover:text-blue-700 transition-colors">{a.title}</h3>
                      {a.summary && <p className="text-sm text-gray-500 mt-1 line-clamp-2">{a.summary}</p>}
                      <p className="text-xs text-gray-400 mt-1">{a.publishedAt ? new Date(a.publishedAt).toLocaleDateString() : ''}</p>
                    </Link>
                  ))}
                </div>
              </section>
            )}
          </>
        ) : (
          <div className="text-center py-20">
            <p className="text-4xl mb-4">📰</p>
            <h1 className="text-2xl font-bold text-gray-800 mb-2">No articles yet</h1>
            <p className="text-gray-500">Publish your first article from the <a href="http://localhost:3000" className="text-blue-600 underline">CMS dashboard</a>.</p>
          </div>
        )}
      </main>
    </>
  );
}
