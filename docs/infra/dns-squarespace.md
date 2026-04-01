# Squarespace DNS (Custom Domains)

Typical setup:

- `wallet.staxs.dev` -> Vercel
- `api.staxs.dev` -> Railway

Optional:

- `docs.staxs.dev` -> Vercel (VitePress site under `docs/`)

## Records

- `wallet` CNAME -> `cname.vercel-dns.com`
- `api` CNAME -> `<your-railway-service>.railway.app`

Optional docs domain:

- `docs` CNAME -> `cname.vercel-dns.com`

After DNS propagates:

- Frontend: `https://wallet.staxs.dev`
- API: `https://api.staxs.dev/health`
