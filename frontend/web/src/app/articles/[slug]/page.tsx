import { fetchPublic } from '@/lib/api';
import { Article } from '@/lib/types';
import Header from '@/components/layout/Header';
import { notFound } from 'next/navigation';
import type { Metadata } from 'next';

interface Props { params: Promise<{ slug: string }> }

export async function generateMetadata({ params }: Props): Promise<Metadata> {
  const { slug } = await params;
  try {
    const data = await fetchPublic<{ title: string; metaTitle?: string; metaDescription?: string }>(`/api/v1/articles/${slug}`);
    return { title: data.metaTitle || data.title, description: data.metaDescription };
  } catch {
    return { title: 'Article' };
  }
}

export default async function ArticlePage({ params }: Props) {
  const { slug } = await params;
  let article: Article;
  try {
    const data = await fetchPublic<{ article?: Article } & Article>(`/api/v1/articles/${slug}`);
    article = (data as { article: Article }).article || data as Article;
  } catch {
    notFound();
  }

  const jsonLd = {
    '@context': 'https://schema.org',
    '@type': 'NewsArticle',
    headline: article.title,
    description: article.summary,
    datePublished: article.publishedAt,
    image: article.featuredImageUrl,
  };

  return (
    <>
      <Header />
      <script type="application/ld+json" dangerouslySetInnerHTML={{ __html: JSON.stringify(jsonLd) }} />
      <main className="max-w-3xl mx-auto px-4 py-10">
        {article.categoryName && <span className="text-xs font-semibold text-blue-600 uppercase tracking-wide">{article.categoryName}</span>}
        <h1 className="text-4xl font-bold text-gray-900 mt-2 mb-3 leading-tight">{article.title}</h1>
        {article.subtitle && <p className="text-xl text-gray-500 mb-4">{article.subtitle}</p>}
        {article.summary && <p className="text-lg text-gray-600 border-l-4 border-blue-200 pl-4 mb-6 italic">{article.summary}</p>}
        <div className="flex items-center gap-3 text-sm text-gray-400 mb-8">
          {article.publishedAt && <time>{new Date(article.publishedAt).toLocaleDateString('en-US', { year: 'numeric', month: 'long', day: 'numeric' })}</time>}
          {article.tags?.length > 0 && (
            <div className="flex gap-1">
              {article.tags.map(t => <span key={t} className="bg-gray-100 text-gray-500 px-2 py-0.5 rounded text-xs">{t}</span>)}
            </div>
          )}
        </div>
        {article.featuredImageUrl && (
          <img src={article.featuredImageUrl} alt={article.title} className="w-full rounded-xl mb-8 aspect-video object-cover" />
        )}
        <article
          className="prose prose-lg max-w-none"
          dangerouslySetInnerHTML={{ __html: article.bodyHtml }}
        />
      </main>
    </>
  );
}
