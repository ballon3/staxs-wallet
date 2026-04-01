# Staxs Wallet Frontend

A modern React frontend for the Staxs Wallet application built with Vite, TypeScript, and Tailwind CSS.

## Tech Stack

- **React 18** - UI framework
- **TypeScript** - Type safety
- **Vite** - Build tool and dev server
- **Tailwind CSS** - Styling
- **shadcn/ui** - UI component library
- **React Router** - Client-side routing
- **TanStack Query** - Server state management
- **React Hook Form** - Form handling with validation
- **Zod** - Schema validation
- **Lucide React** - Icons

## Features

- ✅ **User authentication** (login/register with form validation)
- ✅ **Protected routing** (automatic redirect based on auth state)
- ✅ **Dashboard** with wallet balances (BTC, USD, EUR)
- ✅ **Exchange rates** display with real-time data
- ✅ **Transaction history** with status indicators
- ✅ **Responsive design** (mobile-first with Tailwind CSS)
- ✅ **Form validation** (Zod schemas + React Hook Form)
- ✅ **Loading and error states** throughout the app
- ✅ **JWT token management** with automatic 401 handling
- ✅ **CORS configured** for seamless API integration

## Getting Started

### Prerequisites

- **Node.js 18+** (for frontend)
- **npm or pnpm** (package manager)
- **.NET 8 SDK** (for backend API)
- **PostgreSQL** (for database)

> **Note**: The frontend requires the backend API to be running for full functionality.

### Installation

1. Install dependencies:
```bash
npm install
```

2. Configure environment variables:
```bash
cp .env.example .env
```

Update `.env` with your API base URL:
```
VITE_API_BASE_URL=http://localhost:5200
```

### Development

1. **Start the backend API first**:
```bash
# In apps/api/Staxs.Wallet.Api directory
dotnet run
```
The API will be available at http://localhost:5200

2. **Start the frontend development server**:
```bash
npm run dev
```

The app will be available at http://localhost:5174 (or next available port)

### Building

Build for production:
```bash
npm run build
```

Preview production build:
```bash
npm run preview
```

## Project Structure

```
src/
├── components/          # Reusable UI components
│   └── ui/             # shadcn/ui components
├── contexts/           # React contexts (auth, etc.)
├── lib/                # Utility functions and API client
├── pages/              # Page components
├── types/              # TypeScript type definitions
└── App.tsx             # Main application component
```

## API Integration

The frontend integrates with the Staxs Wallet API using:

- **Base URL**: `http://localhost:5200` (configured via `VITE_API_BASE_URL`)
- **Authentication**: JWT tokens stored in localStorage with auto-refresh
- **Error Handling**: Automatic 401 redirect to login page
- **Type Safety**: Full TypeScript interfaces matching API contracts
- **CORS**: Configured for development (ports 5173, 5174 → 5200)

### Available API Endpoints

- `POST /api/auth/register` - User registration with email/username/password
- `POST /api/auth/login` - User login with email/password
- `GET /api/auth/me` - Get current user profile (protected)
- `GET /api/dashboard` - Dashboard data with balances, rates, transactions (protected)
- `GET /health` - Health check endpoint

### API Client Features

- **Automatic auth headers**: JWT token included in requests
- **401 handling**: Automatic logout and redirect on token expiry
- **TanStack Query integration**: Caching, background refetch, loading states
- **TypeScript interfaces**: Full type safety matching backend contracts

## UI Components

Built with shadcn/ui components for consistency:

- Button
- Card
- Input
- Label
- Form validation
- Loading spinners

## Routing

- `/` - Redirects to dashboard
- `/login` - Login page (public)
- `/register` - Registration page (public)
- `/dashboard` - Main dashboard (protected)

## State Management

- **Authentication**: React Context + localStorage
- **Server State**: TanStack Query
- **Form State**: React Hook Form
- **Local UI State**: React useState

## Testing the Application

### Test Accounts

The backend includes seeded test accounts:

**Admin Account:**
- Email: `admin@staxs.dev`
- Password: `Admin123!`
- Balances: 1 BTC, $100,000 USD, €50,000 EUR

**Demo Users:**
- Email: `ryan@example.com` / Password: `Password123!`
- Email: `miles@example.com` / Password: `Password123!` 
- Email: `alex@example.com` / Password: `Password123!`

### Test Flow

1. Navigate to http://localhost:5174
2. Try registering a new account or login with existing ones
3. View dashboard with wallet balances and exchange rates
4. Check transaction history (seeded with sample data)
5. Test logout functionality

## Troubleshooting

### Common Issues

**CORS Errors**: Ensure backend is running on port 5200 and frontend on 5174
```bash
# Check if backend is running
curl http://localhost:5200/health
# Should return: Healthy
```

**Build Errors**: Ensure you're using Tailwind CSS v3.4.x (not v4)
```bash
npm list tailwindcss
# Should show: tailwindcss@3.4.x
```

**TypeScript Errors**: Make sure all imports use `type` prefix for type-only imports
```typescript
import type { User } from '../types/api';
```

## Development Notes

- **TypeScript strict mode** enabled with full type safety
- **Tailwind CSS v3.4.x** (avoid v4 for compatibility)
- **Hot module replacement** enabled for fast development
- **Automatic API type checking** prevents runtime errors
- **Responsive design** with mobile-first approach
- **CORS configured** for ports 5173, 5174 (frontend) and 5200 (backend)
