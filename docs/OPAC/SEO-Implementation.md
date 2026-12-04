# SEO Implementation Guide for Public OPAC
## Search Engine Optimization, Open Graph & Schema.org JSON-LD

---

## 1. SEO Architecture Overview

Public library catalogs must be indexable by major search engines (Google, Bing) and discoverable across academic web crawlers (Google Scholar). The `OpacSeoService` dynamically manages document titles, standard meta tags, Open Graph cards, Twitter summary cards, and Schema.org structured data.

```mermaid
flowchart LR
    subgraph AngularComponent ["Angular Component (OpacBookDetail / OpacHome)"]
        BookData["PublicBookDetail DTO"]
    end

    subgraph SeoService ["OpacSeoService"]
        SetTitle["titleService.setTitle(...)"]
        UpdateMeta["metaService.updateTag(...)"]
        InjectSchema["injectJsonLd(Schema.org Book)"]
    end

    subgraph BrowserDocument ["DOM / Head"]
        TitleTag["<title>Title | Public Library OPAC</title>"]
        MetaDesc["<meta name='description'>"]
        OgTags["<meta property='og:title|image|type'>"]
        JsonLd["<script type='application/ld+json'>"]
    end

    BookData --> SetTitle --> TitleTag
    BookData --> UpdateMeta --> MetaDesc & OgTags
    BookData --> InjectSchema --> JsonLd
```

---

## 2. Dynamic Title and Meta Tags Matrix

| Page Type | Dynamic Title Format | Meta Description | Open Graph Type |
| :--- | :--- | :--- | :---: |
| **Catalog Home** | `Catalog Discovery \| Public Library OPAC` | Overview of collections, published titles, and branch locations | `website` |
| **Search Results** | `Search: "{term}" \| Public Library OPAC` | Count of matching results and faceted filtering preview | `website` |
| **Book Detail** | `{Title} \| Public Library OPAC` | Bibliographic synopsis, author attribution, and availability summary | `book` |
| **Author Profile** | `Author: {FullName} \| Public Library OPAC` | Biography snippet and list of published titles in collection | `profile` |
| **Publisher Profile**| `Publisher: {Name} \| Public Library OPAC` | Publishing house location and catalog titles | `profile` |

---

## 3. Schema.org JSON-LD Structured Data

When a book detail page loads, `OpacSeoService.setBookJsonLd(book)` injects a `<script type="application/ld+json">` tag into `<head>`:

```json
{
  "@context": "https://schema.org",
  "@type": "Book",
  "name": "Designing Data-Intensive Applications",
  "description": "The big ideas behind reliable, scalable, and maintainable systems",
  "isbn": "978-1449373320",
  "inLanguage": "English",
  "datePublished": "2017",
  "author": [
    {
      "@type": "Person",
      "name": "Martin Kleppmann"
    }
  ],
  "publisher": {
    "@type": "Organization",
    "name": "O'Reilly Media"
  },
  "image": "https://assets.library.org/covers/ddia.jpg",
  "offers": {
    "@type": "Offer",
    "availability": "https://schema.org/InStock",
    "itemOffered": {
      "@type": "Book",
      "name": "Designing Data-Intensive Applications"
    }
  }
}
```

---

## 4. Lifecycle Cleanliness & Rehydration

When the user navigates away from a book detail page, `ngOnDestroy()` invokes `OpacSeoService.resetSeo()`. This cleans up injected `<script type="application/ld+json">` elements to prevent DOM bloat or outdated search engine snippets.
