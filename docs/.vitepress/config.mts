import { defineConfig } from 'vitepress'
import markdownItMermaid from 'markdown-it-mermaid'

export default defineConfig({
  title: 'Staxs Wallet Docs',
  description: 'Developer documentation for Staxs Wallet',
  cleanUrls: true,
  lastUpdated: true,

  markdown: {
    config: (md) => {
      // Render Mermaid diagrams in markdown fenced blocks.
      const plugin: any = (markdownItMermaid as any).default ?? markdownItMermaid
      md.use(plugin)
    },
  },

  themeConfig: {
    nav: [
      { text: 'User Guide', link: '/user/getting-started' },
      { text: 'Developer', link: '/dev/quickstart' },
      { text: 'API', link: '/api/contracts' },
      { text: 'Reference', link: '/backend/architecture' },
    ],

    sidebar: [
      {
        text: 'User Guide',
        items: [
          { text: 'Getting Started', link: '/user/getting-started' },
          { text: 'Wallet Actions', link: '/user/wallet-actions' },
          { text: 'Admin', link: '/user/admin' },
        ],
      },
      {
        text: 'Developer',
        items: [
          { text: 'Quickstart', link: '/dev/quickstart' },
          { text: 'Testing and Review', link: '/dev/testing-and-review' },
        ],
      },
      {
        text: 'Infrastructure',
        items: [
          { text: 'Deployment', link: '/infra/deployment' },
          { text: 'Railway', link: '/infra/railway' },
          { text: 'Vercel', link: '/infra/vercel' },
          { text: 'Squarespace DNS', link: '/infra/dns-squarespace' },
          { text: 'Google OAuth', link: '/infra/google-oauth' },
          { text: 'Environments', link: '/infra/environments' },
        ],
      },
      {
        text: 'API',
        items: [{ text: 'Contracts', link: '/api/contracts' }],
      },
      {
        text: 'Reference',
        items: [
          { text: 'Backend Architecture', link: '/backend/architecture' },
          { text: 'Backend Tour', link: '/backend/tour' },
          { text: 'Archive', link: '/archive/index' },
        ],
      },
    ],

    search: {
      provider: 'local',
    },
  },
})
