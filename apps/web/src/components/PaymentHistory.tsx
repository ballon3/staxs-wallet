import { useQuery } from '@tanstack/react-query';
import { p2pApi } from '../lib/api';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';
import { useTheme } from '../contexts/ThemeContext';

interface PaymentHistoryProps {
  limit?: number;
}

export default function PaymentHistory({ limit }: PaymentHistoryProps) {
  const { theme } = useTheme();
  const { data: payments = [], isLoading, error } = useQuery({
    queryKey: ['paymentHistory'],
    queryFn: p2pApi.getPaymentHistory,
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

  const displayPayments = limit ? payments.slice(0, limit) : payments;

  if (isLoading) {
    return (
      <Card className={`${
        theme === 'dark' 
          ? 'bg-gray-900/90 border-gray-700/50 backdrop-blur-sm' 
          : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
      }`}>
        <CardHeader>
          <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
            Payment History
          </CardTitle>
          <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
            Loading your payment history...
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center justify-center py-8">
            <div className={`animate-spin rounded-full h-8 w-8 border-b-2 ${
              theme === 'dark' ? 'border-white' : 'border-gray-900'
            }`}></div>
          </div>
        </CardContent>
      </Card>
    );
  }

  if (error) {
    return (
      <Card className={`${
        theme === 'dark' 
          ? 'bg-gray-900/90 border-gray-700/50 backdrop-blur-sm' 
          : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
      }`}>
        <CardHeader>
          <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
            Payment History
          </CardTitle>
          <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
            Error loading payment history
          </CardDescription>
        </CardHeader>
        <CardContent>
          <div className="text-red-500 text-center py-8">
            {error instanceof Error ? error.message : 'Unknown error occurred'}
          </div>
        </CardContent>
      </Card>
    );
  }

    return (
      <Card className={`${
        theme === 'dark' 
          ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
          : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
      }`}>
      <CardHeader>
        <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
          Payment History
        </CardTitle>
        <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
          {limit ? `Your ${limit} most recent payments` : 'All your payments and transfers'}
        </CardDescription>
      </CardHeader>
      <CardContent>
        {displayPayments.length > 0 ? (
          <div className="space-y-4">
            {displayPayments.map((payment) => (
              <div
                key={payment.id}
                className={`flex items-center justify-between p-4 border rounded-lg transition-colors ${
                  theme === 'dark' 
                    ? 'border-neutral-800 hover:bg-neutral-800/60' 
                    : 'border-gray-200 hover:bg-gray-50'
                }`}
              >
                <div className="flex-1">
                  <div className="flex items-center gap-2">
                    <span className={`font-medium capitalize ${
                      theme === 'dark' ? 'text-white' : 'text-gray-900'
                    }`}>
                      {payment.type}
                    </span>
                    <span className={`px-2 py-1 rounded-full text-xs ${
                      payment.status === 'completed' 
                        ? theme === 'dark'
                          ? 'bg-neutral-800/60 text-green-400 border border-neutral-700'
                          : 'bg-green-100 text-green-800'
                        : payment.status === 'pending'
                        ? theme === 'dark'
                          ? 'bg-neutral-800/60 text-yellow-400 border border-neutral-700'
                          : 'bg-yellow-100 text-yellow-800'
                        : theme === 'dark'
                          ? 'bg-neutral-800/60 text-red-400 border border-neutral-700'
                          : 'bg-red-100 text-red-800'
                    }`}>
                      {payment.status}
                    </span>
                  </div>
                  {payment.description && (
                    <div className={`text-sm mt-1 ${
                      theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
                    }`}>
                      {payment.description}
                    </div>
                  )}
                  <div className={`text-xs mt-1 ${
                    theme === 'dark' ? 'text-gray-300' : 'text-gray-500'
                  }`}>
                    {formatDate(payment.createdAt)}
                  </div>
                </div>
                <div className="text-right">
                  <div className={`font-medium ${
                    payment.direction === 'credit' ? 'text-green-600' : 'text-red-600'
                  }`}>
                    {payment.direction === 'credit' ? '+' : '-'}
                    {formatCurrency(payment.amount, payment.currency)}
                  </div>
                  {payment.type === 'conversion' ? (
                    <div className={`text-xs ${
                      theme === 'dark' ? 'text-gray-300' : 'text-gray-500'
                    }`}>
                      Currency Conversion
                    </div>
                  ) : payment.counterpartyUsername ? (
                    <div className={`text-xs ${
                      theme === 'dark' ? 'text-gray-300' : 'text-gray-500'
                    }`}>
                      {payment.direction === 'credit' ? 'from' : 'to'} @{payment.counterpartyUsername}
                    </div>
                  ) : null}
                </div>
              </div>
            ))}
          </div>
        ) : (
          <div className={`text-center py-8 ${
            theme === 'dark' ? 'text-gray-200' : 'text-gray-500'
          }`}>
            <div className={`mb-2 ${
              theme === 'dark' ? 'text-gray-400' : 'text-gray-400'
            }`}>
              💸
            </div>
            <div>No payments yet</div>
            <div className={`text-sm ${
              theme === 'dark' ? 'text-gray-300' : 'text-gray-600'
            }`}>
              Your payment history will appear here
            </div>
          </div>
        )}
      </CardContent>
    </Card>
  );
}