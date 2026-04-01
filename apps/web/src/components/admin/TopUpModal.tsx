import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';
import { useTheme } from '../../contexts/ThemeContext';
import { Dialog, DialogContent, DialogDescription, DialogFooter, DialogHeader, DialogTitle } from '../ui/dialog';
import { Button } from '../ui/button';
import { Input } from '../ui/input';
import { Label } from '../ui/label';
import { Select, SelectContent, SelectItem, SelectTrigger, SelectValue } from '../ui/select';
import { Textarea } from '../ui/textarea';
import { adminApi } from '../../lib/api';
import type { AdminUser, TopUpRequest } from '../../types/api';

interface TopUpModalProps {
  isOpen: boolean;
  onClose: () => void;
  user: AdminUser;
}

export default function TopUpModal({ isOpen, onClose, user }: TopUpModalProps) {
  const { theme } = useTheme();
  const [amount, setAmount] = useState('');
  const [currency, setCurrency] = useState('USD');
  const [description, setDescription] = useState('');
  const queryClient = useQueryClient();

  const topUpMutation = useMutation({
    mutationFn: (data: TopUpRequest) => adminApi.topUpUser(data),
    onSuccess: (response) => {
      toast.success(`Successfully topped up ${user.username}`, {
        description: `Added ${amount} ${currency}. New balance: ${response.newBalance.toLocaleString()} ${currency}`,
      });
      queryClient.invalidateQueries({ queryKey: ['users'] });
      handleClose();
    },
    onError: (error: any) => {
      toast.error('Top-up failed', {
        description: error.message || 'An unexpected error occurred',
      });
    },
  });

  const handleSubmit = (e: React.FormEvent) => {
    e.preventDefault();
    
    const amountNum = parseFloat(amount);
    if (isNaN(amountNum) || amountNum <= 0) {
      toast.error('Please enter a valid amount');
      return;
    }

    topUpMutation.mutate({
      userId: user.id,
      currency,
      amount: amountNum,
      description: description || `Admin top-up: ${amountNum} ${currency}`,
    });
  };

  const handleClose = () => {
    setAmount('');
    setCurrency('USD');
    setDescription('');
    onClose();
  };

  return (
    <Dialog open={isOpen} onOpenChange={handleClose}>
      <DialogContent className={`sm:max-w-[425px] ${
        theme === 'dark' 
          ? 'bg-neutral-900/95 border-neutral-800 backdrop-blur-sm text-white' 
          : 'bg-white/95 border-gray-200 backdrop-blur-sm'
      }`}>
        <DialogHeader>
          <DialogTitle>Top-Up User Account</DialogTitle>
          <DialogDescription className={theme === 'dark' ? 'text-gray-200' : ''}>
            Add funds to <strong>{user.username}</strong>'s account ({user.email})
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit}>
          <div className="grid gap-4 py-4">
            <div className="grid grid-cols-4 items-center gap-4">
              <Label 
                htmlFor="currency" 
                className={`text-right ${theme === 'dark' ? 'text-gray-200' : ''}`}
              >
                Currency
              </Label>
              <Select value={currency} onValueChange={setCurrency}>
                <SelectTrigger className={`col-span-3 ${
                  theme === 'dark' 
                    ? 'bg-neutral-800 border-neutral-700 text-white' 
                    : 'bg-white border-gray-300'
                }`}>
                  <SelectValue />
                </SelectTrigger>
                <SelectContent className={
                  theme === 'dark' 
                    ? 'bg-neutral-800 border-neutral-700' 
                    : 'bg-white border-gray-300'
                }>
                  <SelectItem value="USD" className={theme === 'dark' ? 'text-white hover:bg-neutral-700' : ''}>USD</SelectItem>
                  <SelectItem value="EUR" className={theme === 'dark' ? 'text-white hover:bg-neutral-700' : ''}>EUR</SelectItem>
                  <SelectItem value="BTC" className={theme === 'dark' ? 'text-white hover:bg-neutral-700' : ''}>BTC</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div className="grid grid-cols-4 items-center gap-4">
              <Label 
                htmlFor="amount" 
                className={`text-right ${theme === 'dark' ? 'text-gray-200' : ''}`}
              >
                Amount
              </Label>
              <Input
                id="amount"
                type="number"
                step={currency === 'BTC' ? '0.00000001' : '0.01'}
                min="0"
                placeholder={currency === 'BTC' ? '0.00000000' : '0.00'}
                value={amount}
                onChange={(e) => setAmount(e.target.value)}
                className={`col-span-3 ${
                  theme === 'dark' 
                    ? 'bg-neutral-800 border-neutral-700 text-white placeholder-gray-400' 
                    : 'bg-white border-gray-300'
                }`}
                required
              />
            </div>

            <div className="grid grid-cols-4 items-center gap-4">
              <Label 
                htmlFor="description" 
                className={`text-right ${theme === 'dark' ? 'text-gray-200' : ''}`}
              >
                Description
              </Label>
              <Textarea
                id="description"
                placeholder="Optional description for this top-up"
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                className={`col-span-3 ${
                  theme === 'dark' 
                    ? 'bg-neutral-800 border-neutral-700 text-white placeholder-gray-400' 
                    : 'bg-white border-gray-300'
                }`}
                rows={2}
              />
            </div>
          </div>

          <DialogFooter>
            <Button 
              type="button" 
              variant="outline" 
              onClick={handleClose}
              className={
                theme === 'dark'
                  ? 'bg-neutral-800 text-white border-neutral-700 hover:bg-neutral-700'
                  : 'bg-white text-gray-900 border-gray-300 hover:bg-gray-50'
              }
            >
              Cancel
            </Button>
            <Button 
              type="submit" 
              disabled={topUpMutation.isPending}
              className="bg-green-600 hover:bg-green-700"
            >
              {topUpMutation.isPending ? 'Processing...' : `Top-Up ${currency}`}
            </Button>
          </DialogFooter>
        </form>
      </DialogContent>
    </Dialog>
  );
}