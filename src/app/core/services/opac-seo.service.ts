import { Injectable, Inject } from '@angular/core';
import { Title, Meta } from '@angular/platform-browser';
import { DOCUMENT } from '@angular/common';
import { PublicBookDetail } from '../models/public-opac.models';

export interface OpacSeoConfig {
  title?: string;
  description?: string;
  keywords?: string;
  image?: string;
  type?: string;
  url?: string;
}

@Injectable({
  providedIn: 'root'
})
export class OpacSeoService {
  private readonly defaultTitle = 'Enterprise Library Management System | Public OPAC';
  private readonly defaultDescription = 'Explore our comprehensive library catalog. Search books, verify real-time copy availability, and discover authors and collections.';
  private jsonLdScript: HTMLScriptElement | null = null;

  constructor(
    private titleService: Title,
    private metaService: Meta,
    @Inject(DOCUMENT) private document: Document
  ) {}

  updateSeo(config: OpacSeoConfig): void {
    const title = config.title ? `${config.title} | Public Library OPAC` : this.defaultTitle;
    const description = config.description || this.defaultDescription;
    const type = config.type || 'website';
    const currentUrl = config.url || (typeof window !== 'undefined' ? window.location.href : '');

    this.titleService.setTitle(title);

    // Standard Meta Tags
    this.metaService.updateTag({ name: 'description', content: description });
    if (config.keywords) {
      this.metaService.updateTag({ name: 'keywords', content: config.keywords });
    }

    // Open Graph Tags
    this.metaService.updateTag({ property: 'og:title', content: title });
    this.metaService.updateTag({ property: 'og:description', content: description });
    this.metaService.updateTag({ property: 'og:type', content: type });
    if (currentUrl) {
      this.metaService.updateTag({ property: 'og:url', content: currentUrl });
    }
    if (config.image) {
      this.metaService.updateTag({ property: 'og:image', content: config.image });
    }

    // Twitter Card Tags
    this.metaService.updateTag({ name: 'twitter:card', content: config.image ? 'summary_large_image' : 'summary' });
    this.metaService.updateTag({ name: 'twitter:title', content: title });
    this.metaService.updateTag({ name: 'twitter:description', content: description });
    if (config.image) {
      this.metaService.updateTag({ name: 'twitter:image', content: config.image });
    }
  }

  setBookJsonLd(book: PublicBookDetail): void {
    const authors = book.authors.map(a => ({
      '@type': 'Person',
      name: a.authorName
    }));

    const schema = {
      '@context': 'https://schema.org',
      '@type': 'Book',
      name: book.title,
      description: book.description || book.subtitle || `Book by ${book.authors.map(a => a.authorName).join(', ')}`,
      isbn: book.isbn13 || book.isbn10,
      inLanguage: book.language,
      datePublished: book.publicationYear?.toString(),
      author: authors.length > 0 ? authors : undefined,
      publisher: book.publisherName ? {
        '@type': 'Organization',
        name: book.publisherName
      } : undefined,
      image: book.coverImageUrl || undefined,
      offers: {
        '@type': 'Offer',
        availability: book.availableCopies > 0 ? 'https://schema.org/InStock' : 'https://schema.org/OutOfStock',
        itemOffered: {
          '@type': 'Book',
          name: book.title
        }
      }
    };

    this.injectJsonLd(schema);
  }

  resetSeo(): void {
    this.updateSeo({
      title: 'Public Catalog Discovery',
      description: this.defaultDescription
    });
    this.removeJsonLd();
  }

  private injectJsonLd(schema: object): void {
    this.removeJsonLd();
    try {
      this.jsonLdScript = this.document.createElement('script');
      this.jsonLdScript.type = 'application/ld+json';
      this.jsonLdScript.text = JSON.stringify(schema);
      this.document.head.appendChild(this.jsonLdScript);
    } catch {
      // Safe fallback if document/head is unavailable
    }
  }

  private removeJsonLd(): void {
    if (this.jsonLdScript && this.jsonLdScript.parentNode) {
      this.jsonLdScript.parentNode.removeChild(this.jsonLdScript);
      this.jsonLdScript = null;
    }
  }
}
