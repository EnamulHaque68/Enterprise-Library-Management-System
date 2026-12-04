# FRONTEND DEPLOYMENT GUIDE (ANGULAR 22+)
## Enterprise Multi-Tenant Library Management System (SaaS)
### Phase 26 — Production Deployment & Handover

---

## 1. Prerequisites & Build Configuration

- **Node.js**: v20.x or v22.x LTS.
- **Package Manager**: npm v10.x.
- **Build Engine**: Angular CLI (Standalone Components, Ahead-of-Time / AOT compilation).

### 1.1 Executing Production Build
From the workspace root directory:
```bash
# Clean install exact dependencies
npm ci

# Execute optimized production build with tree-shaking
npm run build
```
The compiled, tree-shaken, and fingerprinted distribution is generated in:
`dist/lms-frontend`

---

## 2. Option A: Containerized Nginx Deployment (Recommended)

### 2.1 Building Frontend Docker Image
```bash
docker build -t lms-ui:latest -f Dockerfile.frontend .
```

### 2.2 Running Frontend Container
```bash
docker run -d \
  --name lms-ui-prod \
  --restart always \
  -p 80:80 \
  lms-ui:latest
```

---

## 3. Option B: Azure Static Web Apps Deployment

1. **Configuration File (`staticwebapp.config.json`)**:
   Place in the project root:
   ```json
   {
     "navigationFallback": {
       "rewrite": "/index.html",
       "exclude": ["/assets/*", "/*.{css,js,png,jpg,svg,ico}"]
     },
     "globalHeaders": {
       "X-Frame-Options": "SAMEORIGIN",
       "X-Content-Type-Options": "nosniff",
       "Referrer-Policy": "strict-origin-when-cross-origin"
     },
     "mimeTypes": {
       ".json": "application/json"
     }
   }
   ```
2. **Deploy via SWA CLI**:
   ```bash
   swa deploy dist/lms-frontend --env production --deployment-token $AZURE_SWA_TOKEN
   ```

---

## 4. Option C: AWS S3 + CloudFront CDN Deployment

1. **Upload Assets to S3**:
   ```bash
   aws s3 sync dist/lms-frontend s3://lms-frontend-prod-bucket --delete \
     --cache-control "public, max-age=31536000, immutable" \
     --exclude "index.html"

   aws s3 cp dist/lms-frontend/index.html s3://lms-frontend-prod-bucket/index.html \
     --cache-control "no-store, no-cache, must-revalidate, max-age=0"
   ```
2. **Configure CloudFront Error Responses**:
   Add custom error response:
   - HTTP Error Code: `403: Forbidden` or `404: Not Found`
   - Response Page Path: `/index.html`
   - HTTP Response Code: `200: OK`
3. **Invalidate CloudFront Cache**:
   ```bash
   aws cloudfront create-invalidation --distribution-id $DIST_ID --paths "/*"
   ```

---

## 5. Web Server Configuration & SPA Fallback (Nginx)

When deploying to standard Linux Nginx servers, ensure the following critical blocks are configured:
```nginx
# 1. Handle HTML5 PushState routing
location / {
    try_files $uri $uri/ /index.html;
}

# 2. Immutable cache for fingerprinted chunk bundles
location ~* \.(?:css|js|woff2?|svg|png|jpg)$ {
    expires 1y;
    add_header Cache-Control "public, max-age=31536000, immutable";
}

# 3. Prevent caching of index.html to guarantee instantaneous software updates
location = /index.html {
    expires -1;
    add_header Cache-Control "no-store, no-cache, must-revalidate, max-age=0";
}
```

---

## 6. Frontend Production Smoke Tests

1. Navigate to `https://app.yourdomain.com`: Verify initial shell loads without console JavaScript errors.
2. Verify that lazy chunks are loaded on demand when clicking `/books`, `/members`, or `/circulation`.
3. Hard-refresh on a sub-route (e.g., `https://app.yourdomain.com/books/catalog`): Verify that Nginx rewrites correctly to `index.html` without serving a 404 error.
4. Verify HTTP Response Headers: Confirm presence of `X-Frame-Options: SAMEORIGIN` and `X-Content-Type-Options: nosniff`.
