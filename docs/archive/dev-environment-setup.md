# Development Environment Setup

## Overview
The development environment uses `dev.staxs.dev` for the frontend and the same API endpoint as production for now.

## DNS Configuration (Squarespace)

### Add dev.staxs.dev subdomain:
1. Go to Squarespace → Settings → Domains → staxs.dev → DNS Settings
2. Add new DNS record:
   - **Record Type**: `A`
   - **Host**: `dev`
   - **Points To**: `76.76.21.21`
   - **TTL**: Default (3600)

### Alternative CNAME setup:
- **Record Type**: `CNAME`
- **Host**: `dev`
- **Points To**: `cname.vercel-dns.com`

## Environment Configuration

### Vercel Environments:
- **Production** (main branch) → wallet.staxs.dev
- **Development** (dev branch) → dev.staxs.dev

### API Endpoints:
- **Production**: https://api.staxs.dev
- **Development**: https://api.staxs.dev (shared for now)

## Deployment Workflow

### Branch Strategy:
- `main` branch → Production deployment (wallet.staxs.dev)
- `dev` branch → Development deployment (dev.staxs.dev)

### GitHub Actions:
- Tests run on both branches
- Automatic deployment based on branch
- Environment-specific configurations

## Verification

After DNS setup, verify:
1. https://dev.staxs.dev resolves
2. SSL certificate is active
3. Environment variables are correct
4. API connectivity works

## Future Enhancements

Consider setting up:
- Separate Railway service for dev API (api-dev.staxs.dev)
- Staging database for development
- Different Firebase project for dev environment
