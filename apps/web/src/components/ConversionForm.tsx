import { useState, useEffect } from 'react';
import { useMutation, useQueryClient, useQuery } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { conversionApi, dashboardApi } from '../lib/api';
import type { ConversionRequest } from '../types/api';
import { Card } from './ui/card';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Label } from './ui/label';
import { ArrowUpDown } from 'lucide-react';

// Form validation schema
const conversionSchema = z.object({
  fromCurrency: z.enum(['BTC', 'USD', 'EUR']).refine((val) => val, {
    message: 'Please select a currency to convert from',
  }),
  toCurrency: z.enum(['BTC', 'USD', 'EUR']).refine((val) => val, {
    message: 'Please select a currency to convert to',
  }),
  amount: z
    .number()
    .min(0.00000001, 'Amount must be greater than 0'),
}).refine((data) => data.fromCurrency !== data.toCurrency, {
  message: 'From and To currencies must be different',
  path: ['toCurrency'],
});

type ConversionFormData = z.infer<typeof conversionSchema>;

interface ConversionFormProps {
  onSuccess?: () => void;
  onCancel?: () => void;
}

export default function ConversionForm({ onSuccess, onCancel }: ConversionFormProps) {
  const [submitError, setSubmitError] = useState<string>('');
  const [currentRate, setCurrentRate] = useState<number | null>(null);
  const [estimatedAmount, setEstimatedAmount] = useState<number | null>(null);
  const queryClient = useQueryClient();

  // Get user's dashboard data to show current balances
  const { data: dashboardData } = useQuery({
    queryKey: ['dashboard'],
    queryFn: dashboardApi.getDashboard,
  });

  const {
    register,
    handleSubmit,
    watch,
    reset,
    setValue,
    formState: { errors, isSubmitting },
  } = useForm<ConversionFormData>({
    resolver: zodResolver(conversionSchema),
  });

  const watchedFromCurrency = watch('fromCurrency');
  const watchedToCurrency = watch('toCurrency');
  const watchedAmount = watch('amount');

  // Get exchange rate when currencies change
  useEffect(() => {
    if (watchedFromCurrency && watchedToCurrency && watchedFromCurrency !== watchedToCurrency) {
      conversionApi.getExchangeRate(watchedFromCurrency, watchedToCurrency)
        .then(rate => {
          setCurrentRate(rate);
          if (watchedAmount && watchedAmount > 0) {
            setEstimatedAmount(watchedAmount * rate);
          }
        })
        .catch(() => {
          setCurrentRate(null);
          setEstimatedAmount(null);
        });
    } else {
      setCurrentRate(null);
      setEstimatedAmount(null);
    }
  }, [watchedFromCurrency, watchedToCurrency, watchedAmount]);

  const conversionMutation = useMutation({
    mutationFn: (data: ConversionRequest) => conversionApi.convertCurrency(data),
    onSuccess: () => {
      // Invalidate dashboard and payment history queries to refresh data
      queryClient.invalidateQueries({ queryKey: ['dashboard'] });
      queryClient.invalidateQueries({ queryKey: ['paymentHistory'] });
      
      // Reset form and state
      reset();
      setCurrentRate(null);
      setEstimatedAmount(null);
      setSubmitError('');
      
      // Call success callback
      onSuccess?.();
    },
    onError: (error: Error) => {
      setSubmitError(error.message || 'Failed to convert currency');
    },
  });

  const onSubmit = async (data: ConversionFormData) => {
    setSubmitError('');

    const request: ConversionRequest = {
      fromCurrency: data.fromCurrency,
      toCurrency: data.toCurrency,
      amount: data.amount,
    };

    conversionMutation.mutate(request);
  };

  const handleSwapCurrencies = () => {
    const currentFrom = watchedFromCurrency;
    const currentTo = watchedToCurrency;
    
    if (currentFrom && currentTo) {
      setValue('fromCurrency', currentTo);
      setValue('toCurrency', currentFrom);
    }
  };

  const getBalanceForCurrency = (currency: string) => {
    if (!dashboardData?.balances) return null;
    const balance = dashboardData.balances.find(b => b.currency === currency);
    return balance?.balance || 0;
  };

  const formatCurrency = (amount: number, currency: string) => {
    if (currency === 'BTC') {
      return `₿${amount.toFixed(8)}`;
    }
    return new Intl.NumberFormat('en-US', {
      style: 'currency',
      currency: currency,
    }).format(amount);
  };

  return (
    <Card className="p-6 max-w-md mx-auto">
      <h2 className="text-xl font-semibold mb-6">Convert Currency</h2>
      
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        {/* From Currency */}
        <div className="space-y-2">
          <Label htmlFor="fromCurrency">From</Label>
          <select
            {...register('fromCurrency')}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
            disabled={isSubmitting}
          >
            <option value="">Select currency</option>
            <option value="USD">USD</option>
            <option value="EUR">EUR</option>
            <option value="BTC">BTC</option>
          </select>
          {errors.fromCurrency && (
            <div className="text-red-500 text-sm">{errors.fromCurrency.message}</div>
          )}
          {watchedFromCurrency && (
            <div className="text-sm text-gray-600">
              Available: {formatCurrency(getBalanceForCurrency(watchedFromCurrency) || 0, watchedFromCurrency)}
            </div>
          )}
        </div>

        {/* Swap Button */}
        <div className="flex justify-center">
          <Button
            type="button"
            variant="outline"
            size="sm"
            onClick={handleSwapCurrencies}
            disabled={isSubmitting || !watchedFromCurrency || !watchedToCurrency}
            className="flex items-center gap-2"
          >
            <ArrowUpDown className="h-4 w-4" />
            Swap
          </Button>
        </div>

        {/* To Currency */}
        <div className="space-y-2">
          <Label htmlFor="toCurrency">To</Label>
          <select
            {...register('toCurrency')}
            className="w-full px-3 py-2 border border-gray-300 rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500"
            disabled={isSubmitting}
          >
            <option value="">Select currency</option>
            <option value="USD">USD</option>
            <option value="EUR">EUR</option>
            <option value="BTC">BTC</option>
          </select>
          {errors.toCurrency && (
            <div className="text-red-500 text-sm">{errors.toCurrency.message}</div>
          )}
        </div>

        {/* Amount Input */}
        <div className="space-y-2">
          <Label htmlFor="amount">Amount</Label>
          <Input
            id="amount"
            type="number"
            step="any"
            placeholder="0.00"
            disabled={isSubmitting}
            {...register('amount', { valueAsNumber: true })}
          />
          {errors.amount && (
            <div className="text-red-500 text-sm">{errors.amount.message}</div>
          )}
        </div>

        {/* Exchange Rate & Preview */}
        {currentRate && watchedFromCurrency && watchedToCurrency && (
          <div className="bg-blue-50 border border-blue-200 rounded-lg p-4">
            <div className="text-sm text-blue-800 mb-2">
              <strong>Exchange Rate:</strong> 1 {watchedFromCurrency} = {currentRate.toLocaleString()} {watchedToCurrency}
            </div>
            {estimatedAmount !== null && watchedAmount && watchedAmount > 0 && (
              <div className="text-sm text-blue-800">
                <strong>You will receive:</strong> {formatCurrency(estimatedAmount, watchedToCurrency)}
              </div>
            )}
          </div>
        )}

        {/* Error Message */}
        {submitError && (
          <div className="text-red-500 text-sm p-3 bg-red-50 rounded-md">
            {submitError}
          </div>
        )}

        {/* Action Buttons */}
        <div className="flex space-x-3">
          {onCancel && (
            <Button
              type="button"
              variant="outline"
              onClick={onCancel}
              disabled={isSubmitting}
              className="flex-1"
            >
              Cancel
            </Button>
          )}
          <Button
            type="submit"
            disabled={isSubmitting || !watchedFromCurrency || !watchedToCurrency || !currentRate}
            className="flex-1"
          >
            {isSubmitting ? 'Converting...' : 'Convert'}
          </Button>
        </div>
      </form>
    </Card>
  );
}