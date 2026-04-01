// Auth Types
export interface RegisterRequest {
  email: string;
  username: string;
  password: string;
}

export interface LoginRequest {
  email: string;
  password: string;
}

export interface AuthUser {
  id: string;
  email: string;
  username: string;
  role: string;
}

export interface AuthResponse {
  token: string;
  user: AuthUser;
}

export interface User {
  id: string;
  email: string;
  username: string;
  role: string;
  status: string;
  isFrozen: boolean;
}

// Dashboard Types
export interface Balance {
  currency: string;
  balance: number;
}

export interface ExchangeRates {
  BTC_USD: number;
  BTC_EUR: number;
  USD_EUR: number;
}

export interface PriceHistoryPoint {
  date: string;
  usd: number;
  eur: number;
}

export interface Transaction {
  id: string;
  type: string;
  status: string;
  currency: string;
  amount: number;
  direction: "debit" | "credit";
  description: string;
  counterpartyUsername: string;
  createdAt: string;
}

export interface DashboardResponse {
  balances: Balance[];
  rates: ExchangeRates;
  priceHistory: PriceHistoryPoint[];
  recentTransactions: Transaction[];
}

// P2P Transfer Types
export interface UserSearchResult {
  id: string;
  username: string;
  email: string;
}

export interface SendMoneyRequest {
  recipientUserId: string;
  currency: string;
  amount: number;
  description?: string;
}

export interface SendMoneyResponse {
  success: boolean;
  referenceGroupId: string;
}

export interface PaymentHistoryItem {
  id: string;
  type: string;
  status: string;
  currency: string;
  amount: number;
  direction: "debit" | "credit";
  description?: string;
  counterpartyUsername: string;
  createdAt: string;
}

// Currency Conversion Types
export interface ConversionRequest {
  fromCurrency: string;
  toCurrency: string;
  amount: number;
}

export interface ConversionResponse {
  success: boolean;
  referenceGroupId: string;
  rate: number;
  fromAmount: number;
  toAmount: number;
}

// Price API Types
export interface PriceHistoryApiPoint {
  timestamp: string;
  price: number;
}

export interface CurrentPrices {
  usd: number;
  eur: number;
}

// Admin Types
export interface TopUpRequest {
  userId: string;
  currency: string;
  amount: number;
  description: string;
}

export interface TopUpResponse {
  success: boolean;
  transactionId?: string;
  newBalance: number;
}

export interface UserActionResponse {
  success: boolean;
  message: string;
}

// Extended User type for admin operations
export interface AdminUser extends User {
  status: string;
  isFrozen: boolean;
  createdAt: string;
}

// Common API Response wrapper
export interface ApiResponse<T = any> {
  data?: T;
  error?: string;
  success?: boolean;
}