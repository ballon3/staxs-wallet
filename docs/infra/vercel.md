# Vercel (Frontend)

## Project Settings

- Root directory: `apps/web`
- Build: `npm run build`
- Output: `dist`

## Environment Variables

- `VITE_API_BASE_URL=https://<your-api-domain>`
- Firebase variables: see [`google-oauth.md`](./google-oauth.md)

## Vercel (Docs Site via VitePress)

You can host the developer docs (`/docs`) as a separate Vercel project.

### Project Settings

- Root directory: `docs`
- Install command: `npm install`
- Build command: `npm run docs:build`
- Output directory: `.vitepress/dist`

### Local Preview

```bash
npm -C docs run docs:build
npm -C docs run docs:preview
```

### Suggested Domain

- `docs.staxs.dev` (optional)
