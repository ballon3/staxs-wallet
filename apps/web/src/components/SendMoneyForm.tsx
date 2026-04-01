import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { p2pApi } from '../lib/api';
import type { UserSearchResult, SendMoneyRequest } from '../types/api';
import { Card } from './ui/card';
import { Button } from './ui/button';
import { Input } from './ui/input';
import { Label } from './ui/label';
import UserSearch from './UserSearch';
import { useTheme } from '../contexts/ThemeContext';

// Form validation schema
const sendMoneySchema = z.object({
  currency: z.enum(['BTC', 'USD', 'EUR']).refine((val) => val, {
    message: 'Please select a currency',
  }),
  amount: z
    .number()
    .min(0.00000001, 'Amount must be greater than 0'),
  description: z.string().optional(),
});

type SendMoneyFormData = z.infer<typeof sendMoneySchema>;

interface SendMoneyFormProps {
  onSuccess?: () => void;
  onCancel?: () => void;
}

export default function SendMoneyForm({ onSuccess, onCancel }: SendMoneyFormProps) {
  const { theme } = useTheme();
  const [selectedUser, setSelectedUser] = useState<UserSearchResult | null>(null);
  const [submitError, setSubmitError] = useState<string>('');
  const queryClient = useQueryClient();

  const {
    register,
    handleSubmit,
    reset,
    formState: { errors, isSubmitting },
  } = useForm<SendMoneyFormData>({
    resolver: zodResolver(sendMoneySchema),
  });

  const sendMoneyMutation = useMutation({
    mutationFn: (data: SendMoneyRequest) => p2pApi.sendMoney(data),
    onSuccess: () => {
      // Invalidate dashboard and payment history queries to refresh data
      queryClient.invalidateQueries({ queryKey: ['dashboard'] });
      queryClient.invalidateQueries({ queryKey: ['paymentHistory'] });
      
      // Reset form and state
      reset();
      setSelectedUser(null);
      setSubmitError('');
      
      // Call success callback
      onSuccess?.();
    },
    onError: (error: Error) => {
      setSubmitError(error.message || 'Failed to send money');
    },
  });

  const onSubmit = async (data: SendMoneyFormData) => {
    if (!selectedUser) {
      setSubmitError('Please select a recipient');
      return;
    }

    setSubmitError('');

    const request: SendMoneyRequest = {
      recipientUserId: selectedUser.id,
      currency: data.currency,
      amount: data.amount,
      description: data.description || undefined,
    };

    sendMoneyMutation.mutate(request);
  };

  const handleUserSelect = (user: UserSearchResult | null) => {
    setSelectedUser(user);
    setSubmitError(''); // Clear any previous errors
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
        Send Money
      </h2>
      
      <form onSubmit={handleSubmit(onSubmit)} className="space-y-6">
        {/* User Search */}
        <div className="space-y-2">
          <Label 
            htmlFor="recipient" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            Recipient
          </Label>
          <UserSearch
            onUserSelect={handleUserSelect}
            selectedUser={selectedUser}
            placeholder="Search for a user to send money to..."
          />
          {!selectedUser && submitError.includes('recipient') && (
            <div className="text-red-500 text-sm">{submitError}</div>
          )}
        </div>

        {/* Currency Selection */}
        <div className="space-y-2">
          <Label 
            htmlFor="currency" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            Currency
          </Label>
          <select
            {...register('currency')}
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
          {errors.currency && (
            <div className="text-red-500 text-sm">{errors.currency.message}</div>
          )}
        </div>

        {/* Amount Input */}
        <div className="space-y-2">
          <Label 
            htmlFor="amount" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            Amount
          </Label>
          <Input
            id="amount"
            type="number"
            step="any"
            placeholder="0.00"
            disabled={isSubmitting}
            {...register('amount', { valueAsNumber: true })}
            className={theme === 'dark' 
              ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
              : 'bg-white border-gray-300'
            }
          />
          {errors.amount && (
            <div className="text-red-500 text-sm">{errors.amount.message}</div>
          )}
        </div>

        {/* Description Input */}
        <div className="space-y-2">
          <Label 
            htmlFor="description" 
            className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
          >
            Description (Optional)
          </Label>
          <Input
            id="description"
            type="text"
            placeholder="What's this payment for?"
            disabled={isSubmitting}
            {...register('description')}
            className={theme === 'dark' 
              ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
              : 'bg-white border-gray-300'
            }
          />
          {errors.description && (
            <div className="text-red-500 text-sm">{errors.description.message}</div>
          )}
        </div>

        {/* Error Message */}
        {submitError && !submitError.includes('recipient') && (
          <div className={`text-red-500 text-sm p-3 rounded-md ${
            theme === 'dark' ? 'bg-neutral-800/60' : 'bg-red-50'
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
            disabled={isSubmitting || !selectedUser}
            className="flex-1"
          >
            {isSubmitting ? 'Sending...' : 'Send Money'}
          </Button>
        </div>
      </form>
    </Card>
  );
}
