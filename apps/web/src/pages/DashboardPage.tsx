import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { dashboardApi } from '../lib/api';
import { useAuth } from '../contexts/AuthContext';
import { isAdmin } from '../constants/roles';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { LogOut, Send, ArrowUpDown, History, Shield } from 'lucide-react';
import { BitcoinPriceChart } from '../components/BitcoinPriceChart';

const DashboardPage: React.FC = () => {
  const { user, logout } = useAuth();
  const navigate = useNavigate();

  const { data, isLoading, error } = useQuery({
    queryKey: ['dashboard'],
    queryFn: dashboardApi.getDashboard,
  });

  const formatCurrency = (amount: number, currency: string) => {
    if (currency === 'BTC') {
      return `₿${amount.toFixed(8)}`;
    }
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: currency,
    }).format(amount);
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleDateString('en-US', {
      year: 'numeric',
      month: 'short',
      day: 'numeric',
      hour: '2-digit',
      minute: '2-digit',
    });
  };

  if (isLoading) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="animate-spin rounded-full h-32 w-32 border-b-2 border-primary"></div>
      </div>
    );
  }

  if (error) {
    return (
      <div className="flex items-center justify-center min-h-screen">
        <div className="text-center">
          <h2 className="text-2xl font-bold text-red-600">Error loading dashboard</h2>
          <p className="text-gray-600">{error.message}</p>
        </div>
      </div>
    );
  }

  return (
    <div className="min-h-screen bg-gray-50">
      {/* Header */}
      <header className="bg-white shadow">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-6">
            <div>
              <h1 className="text-3xl font-bold text-gray-900">Staxs Wallet</h1>
              <p className="text-sm text-gray-600">Welcome back, {user?.username}</p>
            </div>
            <div className="flex items-center gap-3">
              {isAdmin(user?.role) && (
                <Button
                  variant="outline"
                  onClick={() => navigate('/admin')}
                  className="flex items-center gap-2 border-blue-200 text-blue-700 hover:bg-blue-50"
                >
                  <Shield className="h-4 w-4" />
                  Admin Panel
                </Button>
              )}
              <Button
                variant="outline"
                onClick={logout}
                className="flex items-center gap-2"
              >
                <LogOut className="h-4 w-4" />
                Logout
              </Button>
            </div>
          </div>
        </div>
      </header>

      {/* Main Content */}
      <main className="max-w-7xl mx-auto py-6 sm:px-6 lg:px-8">
        {/* Balance Cards */}
        <div className="px-4 py-6 sm:px-0">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
            {data?.balances.map((balance) => (
              <Card key={balance.currency}>
                <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
                  <CardTitle className="text-sm font-medium">
                    {balance.currency} Balance
                  </CardTitle>
                  <div className="text-2xl font-bold">
                    {balance.currency === 'BTC' ? '₿' : balance.currency}
                  </div>
                </CardHeader>
                <CardContent>
                  <div className="text-2xl font-bold">
                    {formatCurrency(balance.balance, balance.currency)}
                  </div>
                  {balance.currency === 'BTC' && data?.rates && (
                    <p className="text-xs text-muted-foreground">
                      ≈ ${(balance.balance * data.rates.BTC_USD).toFixed(2)} USD
                    </p>
                  )}
                </CardContent>
              </Card>
            ))}
          </div>

          {/* Quick Actions */}
          <div className="flex gap-4 mb-8">
            <Button 
              onClick={() => navigate('/send')} 
              className="flex items-center gap-2"
            >
              <Send className="h-4 w-4" />
              Send Money
            </Button>
            <Button 
              variant="outline" 
              onClick={() => navigate('/convert')} 
              className="flex items-center gap-2"
            >
              <ArrowUpDown className="h-4 w-4" />
              Convert
            </Button>
          </div>

          {/* Exchange Rates */}
          {data?.rates && (
            <Card className="mb-8">
              <CardHeader>
                <CardTitle>Exchange Rates</CardTitle>
                <CardDescription>Current market rates</CardDescription>
              </CardHeader>
              <CardContent>
                <div className="grid grid-cols-1 md:grid-cols-3 gap-4">
                  <div className="text-center p-4 bg-gray-50 rounded-lg">
                    <div className="text-sm text-gray-600">BTC/USD</div>
                    <div className="text-xl font-bold">${data.rates.BTC_USD.toLocaleString()}</div>
                  </div>
                  <div className="text-center p-4 bg-gray-50 rounded-lg">
                    <div className="text-sm text-gray-600">BTC/EUR</div>
                    <div className="text-xl font-bold">€{data.rates.BTC_EUR.toLocaleString()}</div>
                  </div>
                  <div className="text-center p-4 bg-gray-50 rounded-lg">
                    <div className="text-sm text-gray-600">USD/EUR</div>
                    <div className="text-xl font-bold">{data.rates.USD_EUR.toFixed(4)}</div>
                  </div>
                </div>
              </CardContent>
            </Card>
          )}

          {/* Bitcoin Price Chart */}
          <div className="mb-8">
            <BitcoinPriceChart />
          </div>

          {/* Recent Transactions */}
          <Card>
            <CardHeader className="flex flex-row items-center justify-between space-y-0">
              <div>
                <CardTitle>Recent Transactions</CardTitle>
                <CardDescription>Your latest wallet activity</CardDescription>
              </div>
              <Button
                variant="outline"
                size="sm"
                onClick={() => navigate('/payments')}
                className="flex items-center gap-2"
              >
                <History className="h-4 w-4" />
                View All
              </Button>
            </CardHeader>
            <CardContent>
              {data?.recentTransactions && data.recentTransactions.length > 0 ? (
                <div className="space-y-4">
                  {data.recentTransactions.map((transaction) => (
                    <div
                      key={transaction.id}
                      className="flex items-center justify-between p-4 border rounded-lg"
                    >
                      <div className="flex-1">
                        <div className="flex items-center gap-2">
                          <span className="font-medium">{transaction.type}</span>
                          <span className={`px-2 py-1 rounded-full text-xs ${
                            transaction.status === 'completed' 
                              ? 'bg-green-100 text-green-800' 
                              : 'bg-yellow-100 text-yellow-800'
                          }`}>
                            {transaction.status}
                          </span>
                        </div>
                        <div className="text-sm text-gray-600">
                          {transaction.description}
                        </div>
                        <div className="text-xs text-gray-500">
                          {formatDate(transaction.createdAt)}
                        </div>
                      </div>
                      <div className="text-right">
                        <div className={`font-medium ${
                          transaction.direction === 'credit' ? 'text-green-600' : 'text-red-600'
                        }`}>
                          {transaction.direction === 'credit' ? '+' : '-'}
                          {formatCurrency(transaction.amount, transaction.currency)}
                        </div>
                        {transaction.counterpartyUsername && (
                          <div className="text-xs text-gray-500">
                            {transaction.direction === 'credit' ? 'from' : 'to'} @{transaction.counterpartyUsername}
                          </div>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <div className="text-center py-8 text-gray-500">
                  No transactions yet
                </div>
              )}
            </CardContent>
          </Card>
        </div>
      </main>
    </div>
  );
};

export default DashboardPage;