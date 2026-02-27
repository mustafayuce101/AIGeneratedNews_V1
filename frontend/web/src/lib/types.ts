export interface Article {
  id: string;
  title: string;
  slug: string;
  subtitle?: string;
  summary?: string;
  bodyHtml: string;
  metaTitle?: string;
  metaDescription?: string;
  canonicalUrl?: string;
  categoryName?: string;
  featuredImageUrl?: string;
  publishedAt?: string;
  tags: string[];
}

export interface Category {
  id: string;
  name: string;
  slug: string;
  description?: string;
  metaTitle?: string;
  metaDescription?: string;
  subCategories: Category[];
}
