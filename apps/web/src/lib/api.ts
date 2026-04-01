import type {
  LoginRequest,
  RegisterRequest,
  AuthResponse,
  User,
  DashboardResponse,
  UserSearchResult,
  SendMoneyRequest,
  SendMoneyResponse,
  PaymentHistoryItem,
  ConversionRequest,
  ConversionResponse,
  TopUpRequest,
  TopUpResponse,
  UserActionResponse,
  AdminUser
} from '../types/api';

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5200';

// Get auth token from localStorage
const getAuthToken = (): string | null => {
  return localStorage.getItem('auth_token');
};

// Set auth token in localStorage
export const setAuthToken = (token: string): void => {
  localStorage.setItem('auth_token', token);
};

// Remove auth token from localStorage
export const removeAuthToken = (): void => {
  localStorage.removeItem('auth_token');
};

// Base fetch wrapper with auth
const fetchApi = async <T = any>(
  endpoint: string,
  options: RequestInit = {}
): Promise<T> => {
  const token = getAuthToken();
  
  const config: RequestInit = {
    headers: {
      'Content-Type': 'application/json',
      ...(token && { Authorization: `Bearer ${token}` }),
      ...options.headers,
    },
    ...options,
  };

  const response = await fetch(`${API_BASE_URL}${endpoint}`, config);

  if (response.status === 401) {
    // Token expired or invalid, remove it
    removeAuthToken();
    window.location.href = '/login';
    throw new Error('Unauthorized');
  }

  if (!response.ok) {
    const errorData = await response.json().catch(() => ({}));
    throw new Error(errorData.message || `HTTP ${response.status}: ${response.statusText}`);
  }

  return response.json();
};

// Auth API
export const authApi = {
  register: async (data: RegisterRequest): Promise<AuthResponse> => {
    return fetchApi('/api/auth/register', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  login: async (data: LoginRequest): Promise<AuthResponse> => {
    return fetchApi('/api/auth/login', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  googleLogin: async (idToken: string): Promise<AuthResponse> => {
    return fetchApi('/api/auth/google', {
      method: 'POST',
      body: JSON.stringify({ idToken }),
    });
  },

  me: async (): Promise<User> => {
    return fetchApi('/api/auth/me');
  },
};

// Dashboard API
export const dashboardApi = {
  getDashboard: async (): Promise<DashboardResponse> => {
    return fetchApi('/api/dashboard');
  },
};

// P2P Transfer API
export const p2pApi = {
  searchUsers: async (query: string): Promise<UserSearchResult[]> => {
    const encodedQuery = encodeURIComponent(query);
    return fetchApi(`/api/users/search?q=${encodedQuery}`);
  },

  sendMoney: async (data: SendMoneyRequest): Promise<SendMoneyResponse> => {
    return fetchApi('/api/payments/send', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  getPaymentHistory: async (): Promise<PaymentHistoryItem[]> => {
    return fetchApi('/api/payments/history');
  },
};

// Currency Conversion API
export const conversionApi = {
  convertCurrency: async (data: ConversionRequest): Promise<ConversionResponse> => {
    return fetchApi('/api/conversions', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  getExchangeRate: async (fromCurrency: string, toCurrency: string): Promise<number> => {
    const encodedFrom = encodeURIComponent(fromCurrency);
    const encodedTo = encodeURIComponent(toCurrency);
    return fetchApi(`/api/conversions/rate?fromCurrency=${encodedFrom}&toCurrency=${encodedTo}`);
  },
};

// Admin API functions
export const adminApi = {
  topUpUser: async (data: TopUpRequest): Promise<TopUpResponse> => {
    return fetchApi('/api/admin/topups', {
      method: 'POST',
      body: JSON.stringify(data),
    });
  },

  banUser: async (userId: string): Promise<UserActionResponse> => {
    return fetchApi(`/api/admin/users/${userId}/ban`, {
      method: 'POST',
    });
  },

  unbanUser: async (userId: string): Promise<UserActionResponse> => {
    return fetchApi(`/api/admin/users/${userId}/unban`, {
      method: 'POST',
    });
  },

  freezeUser: async (userId: string): Promise<UserActionResponse> => {
    return fetchApi(`/api/admin/users/${userId}/freeze`, {
      method: 'POST',
    });
  },

  unfreezeUser: async (userId: string): Promise<UserActionResponse> => {
    return fetchApi(`/api/admin/users/${userId}/unfreeze`, {
      method: 'POST',
    });
  },

  // Get all users for admin management
  getAllUsers: async (): Promise<AdminUser[]> => {
    return fetchApi('/api/admin/users');
  },
};

// Export API base for direct use if needed
export { API_BASE_URL };
