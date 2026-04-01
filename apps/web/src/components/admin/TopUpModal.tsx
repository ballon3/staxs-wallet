import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';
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
      <DialogContent className="sm:max-w-[425px]">
        <DialogHeader>
          <DialogTitle>Top-Up User Account</DialogTitle>
          <DialogDescription>
            Add funds to <strong>{user.username}</strong>'s account ({user.email})
          </DialogDescription>
        </DialogHeader>

        <form onSubmit={handleSubmit}>
          <div className="grid gap-4 py-4">
            <div className="grid grid-cols-4 items-center gap-4">
              <Label htmlFor="currency" className="text-right">
                Currency
              </Label>
              <Select value={currency} onValueChange={setCurrency}>
                <SelectTrigger className="col-span-3">
                  <SelectValue />
                </SelectTrigger>
                <SelectContent>
                  <SelectItem value="USD">USD</SelectItem>
                  <SelectItem value="EUR">EUR</SelectItem>
                  <SelectItem value="BTC">BTC</SelectItem>
                </SelectContent>
              </Select>
            </div>

            <div className="grid grid-cols-4 items-center gap-4">
              <Label htmlFor="amount" className="text-right">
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
                className="col-span-3"
                required
              />
            </div>

            <div className="grid grid-cols-4 items-center gap-4">
              <Label htmlFor="description" className="text-right">
                Description
              </Label>
              <Textarea
                id="description"
                placeholder="Optional description for this top-up"
                value={description}
                onChange={(e) => setDescription(e.target.value)}
                className="col-span-3"
                rows={2}
              />
            </div>
          </div>

          <DialogFooter>
            <Button type="button" variant="outline" onClick={handleClose}>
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