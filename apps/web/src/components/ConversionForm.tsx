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
import { ArrowUpDown, ArrowRight } from 'lucide-react';
import { useTheme } from '../contexts/ThemeContext';

// Form validation schema
const conversionSchema = z.object({
  fromCurrency: z.string().min(1, 'Please select a currency to convert from'),
  toCurrency: z.string().min(1, 'Please select a currency to convert to'),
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
  const { theme } = useTheme();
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
        .catch(error => {
          console.error('Error fetching exchange rate:', error);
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
    <Card className={`p-6 max-w-md mx-auto ${
      theme === 'dark' 
        ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
        : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
    }`}>
      <h2 className={`text-xl font-semibold mb-6 ${
        theme === 'dark' ? 'text-white' : 'text-gray-900'
      }`}>
        Convert Currency
      </h2>
      
      <form onSubmit={handleSubmit((data) => {
        console.log('Form submitted with handleSubmit wrapper');
        onSubmit(data);
      })} className="space-y-6">
        {/* From Currency */}
        <div className="space-y-2">
          <Label 
            htmlFor="fromCurrency" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            From
          </Label>
          <select
            {...register('fromCurrency')}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
              theme === 'dark' 
                ? 'bg-neutral-800/60 border-neutral-700 text-white' 
                : 'border-gray-300 bg-white'
            }`}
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
            <div className={`text-sm ${
              theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
            }`}>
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
          <Label 
            htmlFor="toCurrency" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            To
          </Label>
          <select
            {...register('toCurrency')}
            className={`w-full px-3 py-2 border rounded-md focus:outline-none focus:ring-2 focus:ring-blue-500 ${
              theme === 'dark' 
                ? 'bg-neutral-800/60 border-neutral-700 text-white' 
                : 'border-gray-300 bg-white'
            }`}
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
          <Label 
            htmlFor="amount"
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            Amount{watchedFromCurrency ? ` (${watchedFromCurrency})` : ''}
          </Label>
          <div className="relative">
            <Input
              id="amount"
              type="number"
              step="any"
              placeholder={`0.00${watchedFromCurrency ? ` ${watchedFromCurrency}` : ''}`}
              disabled={isSubmitting}
              {...register('amount', { valueAsNumber: true })}
              className={`pr-16 ${
                theme === 'dark'
                  ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400'
                  : 'bg-white border-gray-300'
              }`}
            />
            {watchedFromCurrency && (
              <div className={`absolute right-3 top-1/2 transform -translate-y-1/2 text-sm font-medium ${
                theme === 'dark' ? 'text-gray-300' : 'text-gray-500'
              }`}>
                {watchedFromCurrency}
              </div>
            )}
          </div>
          {errors.amount && (
            <div className="text-red-500 text-sm">{errors.amount.message}</div>
          )}
          {watchedAmount && watchedFromCurrency && (
            <div className="text-sm text-gray-600">
              Converting: {formatCurrency(watchedAmount, watchedFromCurrency)}
              {watchedAmount > (getBalanceForCurrency(watchedFromCurrency) || 0) && (
                <span className="text-red-600 ml-2">
                  (Exceeds available balance)
                </span>
              )}
            </div>
          )}
        </div>

        {/* Exchange Rate & Preview */}
        {currentRate && watchedFromCurrency && watchedToCurrency && (
          <div className={`border rounded-lg p-4 ${
            theme === 'dark'
              ? 'bg-neutral-800/60 border-neutral-700'
              : 'bg-blue-50 border-blue-200'
          }`}>
            <div className={`text-sm mb-3 ${theme === 'dark' ? 'text-gray-200' : 'text-blue-800'}`}>
              <strong>Exchange Rate:</strong> 1 {watchedFromCurrency} = {currentRate.toLocaleString()} {watchedToCurrency}
            </div>
            {estimatedAmount !== null && watchedAmount && watchedAmount > 0 && (
              <div className={`pt-3 border-t ${theme === 'dark' ? 'border-neutral-700' : 'border-blue-200'}`}>
                <div className="text-center">
                  <div className={`flex items-center justify-center space-x-3 text-sm mb-2 ${
                    theme === 'dark' ? 'text-gray-200' : 'text-blue-800'
                  }`}>
                    <span className={`font-medium px-2 py-1 rounded ${
                      theme === 'dark' ? 'bg-neutral-900/95' : 'bg-white'
                    }`}>
                      {formatCurrency(watchedAmount, watchedFromCurrency)}
                    </span>
                    <ArrowRight className={`h-4 w-4 ${theme === 'dark' ? 'text-gray-300' : 'text-blue-600'}`} />
                    <span className={`font-semibold px-2 py-1 rounded ${
                      theme === 'dark' ? 'bg-neutral-800 text-white' : 'bg-blue-100 text-blue-900'
                    }`}>
                      {formatCurrency(estimatedAmount, watchedToCurrency)}
                    </span>
                  </div>
                  <div className={`text-xs ${theme === 'dark' ? 'text-gray-400' : 'text-blue-600'}`}>
                    Conversion Preview
                  </div>
                </div>
              </div>
            )}
          </div>
        )}

        {/* Error Message */}
        {submitError && (
          <div className={`text-red-500 text-sm p-3 rounded-md ${
            theme === 'dark' ? 'bg-neutral-800/60 border border-neutral-700' : 'bg-red-50'
          }`}>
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
              className={`flex-1 ${theme === 'dark' ? 'border-neutral-700 bg-neutral-900/60 text-gray-200 hover:bg-neutral-800/70' : ''}`}
            >
              Cancel
            </Button>
          )}
          <Button
            type="submit"
            disabled={isSubmitting || !watchedFromCurrency || !watchedToCurrency || !currentRate}
            className="flex-1"
          >
            {isSubmitting 
              ? 'Converting...' 
              : watchedFromCurrency && watchedToCurrency 
                ? `Convert ${watchedFromCurrency} to ${watchedToCurrency}`
                : 'Convert'
            }
          </Button>
        </div>
      </form>
    </Card>
  );
}
