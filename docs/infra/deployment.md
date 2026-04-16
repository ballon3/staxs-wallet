# Deployment

This repo deploys as:

- Frontend (`apps/web`): Vercel
- Backend (`apps/api`): Railway or AWS ECS Fargate
- Database: Railway Postgres or Amazon RDS Postgres

Optional:

- Docs (`docs/`): Vercel (VitePress)

## High-Level Checklist

1. Configure backend hosting:
   - Railway: see [`railway.md`](./railway.md)
   - AWS ECS Fargate: see [`aws-ecs-fargate.md`](./aws-ecs-fargate.md)
2. Configure Vercel project: see [`vercel.md`](./vercel.md)
3. Configure DNS (optional custom domains): see [`dns-squarespace.md`](./dns-squarespace.md)
4. Configure Google OAuth/Firebase: see [`google-oauth.md`](./google-oauth.md)
