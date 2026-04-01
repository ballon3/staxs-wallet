import { useQuery } from '@tanstack/react-query';
import { p2pApi } from '../lib/api';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from './ui/card';

interface PaymentHistoryProps {
  limit?: number;
}

export default function PaymentHistory({ limit }: PaymentHistoryProps) {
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
      <Card>
        <CardHeader>
          <CardTitle>Payment History</CardTitle>
          <CardDescription>Loading your payment history...</CardDescription>
        </CardHeader>
        <CardContent>
          <div className="flex items-center justify-center py-8">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-gray-900"></div>
          </div>
        </CardContent>
      </Card>
    );
  }

  if (error) {
    return (
      <Card>
        <CardHeader>
          <CardTitle>Payment History</CardTitle>
          <CardDescription>Error loading payment history</CardDescription>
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
    <Card>
      <CardHeader>
        <CardTitle>Payment History</CardTitle>
        <CardDescription>
          {limit ? `Your ${limit} most recent payments` : 'All your payments and transfers'}
        </CardDescription>
      </CardHeader>
      <CardContent>
        {displayPayments.length > 0 ? (
          <div className="space-y-4">
            {displayPayments.map((payment) => (
              <div
                key={payment.id}
                className="flex items-center justify-between p-4 border rounded-lg hover:bg-gray-50 transition-colors"
              >
                <div className="flex-1">
                  <div className="flex items-center gap-2">
                    <span className="font-medium capitalize">{payment.type}</span>
                    <span className={`px-2 py-1 rounded-full text-xs ${
                      payment.status === 'completed' 
                        ? 'bg-green-100 text-green-800' 
                        : payment.status === 'pending'
                        ? 'bg-yellow-100 text-yellow-800'
                        : 'bg-red-100 text-red-800'
                    }`}>
                      {payment.status}
                    </span>
                  </div>
                  {payment.description && (
                    <div className="text-sm text-gray-600 mt-1">
                      {payment.description}
                    </div>
                  )}
                  <div className="text-xs text-gray-500 mt-1">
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
                    <div className="text-xs text-gray-500">
                      Currency Conversion
                    </div>
                  ) : payment.counterpartyUsername ? (
                    <div className="text-xs text-gray-500">
                      {payment.direction === 'credit' ? 'from' : 'to'} @{payment.counterpartyUsername}
                    </div>
                  ) : null}
                </div>
              </div>
            ))}
          </div>
        ) : (
          <div className="text-center py-8 text-gray-500">
            <div className="text-gray-400 mb-2">💸</div>
            <div>No payments yet</div>
            <div className="text-sm">Your payment history will appear here</div>
          </div>
        )}
      </CardContent>
    </Card>
  );
}