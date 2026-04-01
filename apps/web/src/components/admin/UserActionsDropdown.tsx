import { useState } from 'react';
import { useMutation, useQueryClient } from '@tanstack/react-query';
import { toast } from 'sonner';
import { useTheme } from '../../contexts/ThemeContext';
import { 
  DropdownMenu, 
  DropdownMenuContent, 
  DropdownMenuItem, 
  DropdownMenuSeparator, 
  DropdownMenuTrigger 
} from '../ui/dropdown-menu';
import { Button } from '../ui/button';
import { 
  AlertDialog, 
  AlertDialogAction, 
  AlertDialogCancel, 
  AlertDialogContent, 
  AlertDialogDescription, 
  AlertDialogFooter, 
  AlertDialogHeader, 
  AlertDialogTitle 
} from '../ui/alert-dialog';
import { MoreHorizontal, Ban, Snowflake, Unlock, DollarSign, UserCheck } from 'lucide-react';
import { adminApi } from '../../lib/api';
import { isAdmin } from '../../constants/roles';
import type { AdminUser } from '../../types/api';

interface UserActionsDropdownProps {
  user: AdminUser;
  onTopUpClick: (user: AdminUser) => void;
}

export default function UserActionsDropdown({ user, onTopUpClick }: UserActionsDropdownProps) {
  const { theme } = useTheme();
  const [actionDialog, setActionDialog] = useState<{ type: string; isOpen: boolean }>({ type: '', isOpen: false });
  const queryClient = useQueryClient();

  const banMutation = useMutation({
    mutationFn: () => adminApi.banUser(user.id),
    onSuccess: (response) => {
      toast.success('User banned successfully', { description: response.message });
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
    },
    onError: (error: any) => {
      toast.error('Failed to ban user', { description: error.message });
    },
  });

  const unbanMutation = useMutation({
    mutationFn: () => adminApi.unbanUser(user.id),
    onSuccess: (response) => {
      toast.success('User unbanned successfully', { description: response.message });
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
    },
    onError: (error: any) => {
      toast.error('Failed to unban user', { description: error.message });
    },
  });

  const freezeMutation = useMutation({
    mutationFn: () => adminApi.freezeUser(user.id),
    onSuccess: (response) => {
      toast.success('User frozen successfully', { description: response.message });
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
    },
    onError: (error: any) => {
      toast.error('Failed to freeze user', { description: error.message });
    },
  });

  const unfreezeMutation = useMutation({
    mutationFn: () => adminApi.unfreezeUser(user.id),
    onSuccess: (response) => {
      toast.success('User unfrozen successfully', { description: response.message });
      queryClient.invalidateQueries({ queryKey: ['admin-users'] });
    },
    onError: (error: any) => {
      toast.error('Failed to unfreeze user', { description: error.message });
    },
  });

  const handleActionConfirm = () => {
    switch (actionDialog.type) {
      case 'ban':
        banMutation.mutate();
        break;
      case 'unban':
        unbanMutation.mutate();
        break;
      case 'freeze':
        freezeMutation.mutate();
        break;
      case 'unfreeze':
        unfreezeMutation.mutate();
        break;
    }
    setActionDialog({ type: '', isOpen: false });
  };

  const userIsAdmin = isAdmin(user.role);
  const isBanned = user.status === 'Banned';
  const isFrozen = user.isFrozen;

  return (
    <>
      <DropdownMenu>
        <DropdownMenuTrigger asChild>
          <Button 
            variant="ghost" 
            className={`h-8 w-8 p-0 ${
              theme === 'dark' 
                ? 'text-white hover:bg-neutral-800 hover:text-white' 
                : 'text-gray-700 hover:bg-gray-100'
            }`}
          >
            <span className="sr-only">Open menu</span>
            <MoreHorizontal className="h-4 w-4" />
          </Button>
        </DropdownMenuTrigger>
        <DropdownMenuContent 
          align="end"
          className={
            theme === 'dark' 
              ? 'bg-neutral-900/95 border-neutral-800 backdrop-blur-sm' 
              : 'bg-white/95 border-gray-200 backdrop-blur-sm'
          }
        >
          <DropdownMenuItem 
            onClick={() => onTopUpClick(user)}
            className={
              theme === 'dark'
                ? 'text-white hover:bg-neutral-800 focus:bg-neutral-800'
                : 'text-gray-900 hover:bg-gray-100 focus:bg-gray-100'
            }
          >
            <DollarSign className="mr-2 h-4 w-4" />
            Top-Up Account
          </DropdownMenuItem>
          
          <DropdownMenuSeparator />
          
          {!userIsAdmin && (
            <>
              {!isBanned && (
                <DropdownMenuItem 
                  onClick={() => setActionDialog({ type: 'ban', isOpen: true })}
                  className={
                    theme === 'dark'
                      ? 'text-red-400 hover:bg-neutral-800 focus:bg-neutral-800'
                      : 'text-red-600 hover:bg-gray-100 focus:bg-gray-100'
                  }
                >
                  <Ban className="mr-2 h-4 w-4" />
                  Ban User
                </DropdownMenuItem>
              )}

              {isBanned && (
                <DropdownMenuItem 
                  onClick={() => setActionDialog({ type: 'unban', isOpen: true })}
                  className={
                    theme === 'dark'
                      ? 'text-green-400 hover:bg-neutral-800 focus:bg-neutral-800'
                      : 'text-green-600 hover:bg-gray-100 focus:bg-gray-100'
                  }
                >
                  <UserCheck className="mr-2 h-4 w-4" />
                  Unban User
                </DropdownMenuItem>
              )}
              
              {!isBanned && !isFrozen && (
                <DropdownMenuItem 
                  onClick={() => setActionDialog({ type: 'freeze', isOpen: true })}
                  className={
                    theme === 'dark'
                      ? 'text-orange-400 hover:bg-neutral-800 focus:bg-neutral-800'
                      : 'text-orange-600 hover:bg-gray-100 focus:bg-gray-100'
                  }
                >
                  <Snowflake className="mr-2 h-4 w-4" />
                  Freeze Account
                </DropdownMenuItem>
              )}
              
              {isFrozen && (
                <DropdownMenuItem 
                  onClick={() => setActionDialog({ type: 'unfreeze', isOpen: true })}
                  className={
                    theme === 'dark'
                      ? 'text-green-400 hover:bg-neutral-800 focus:bg-neutral-800'
                      : 'text-green-600 hover:bg-gray-100 focus:bg-gray-100'
                  }
                >
                  <Unlock className="mr-2 h-4 w-4" />
                  Unfreeze Account
                </DropdownMenuItem>
              )}
            </>
          )}
          
          {userIsAdmin && (
            <DropdownMenuItem 
              disabled 
              className={
                theme === 'dark'
                  ? 'text-gray-500'
                  : 'text-gray-400'
              }
            >
              Cannot modify admin accounts
            </DropdownMenuItem>
          )}
        </DropdownMenuContent>
      </DropdownMenu>

      {/* Confirmation Dialog */}
      <AlertDialog open={actionDialog.isOpen} onOpenChange={(open: boolean) => setActionDialog({ type: '', isOpen: open })}>
        <AlertDialogContent className={
          theme === 'dark' 
            ? 'bg-neutral-900/95 border-neutral-800 backdrop-blur-sm text-white' 
            : 'bg-white/95 border-gray-200 backdrop-blur-sm'
        }>
          <AlertDialogHeader>
            <AlertDialogTitle>
              {actionDialog.type === 'ban' && 'Ban User'}
              {actionDialog.type === 'unban' && 'Unban User'}
              {actionDialog.type === 'freeze' && 'Freeze Account'}
              {actionDialog.type === 'unfreeze' && 'Unfreeze Account'}
            </AlertDialogTitle>
            <AlertDialogDescription className={theme === 'dark' ? 'text-gray-200' : ''}>
              {actionDialog.type === 'ban' && (
                <>
                  Are you sure you want to ban <strong>{user.username}</strong>? 
                  They will not be able to log in until unbanned.
                </>
              )}
              {actionDialog.type === 'unban' && (
                <>
                  Are you sure you want to unban <strong>{user.username}</strong>? 
                  They will be able to log in again.
                </>
              )}
              {actionDialog.type === 'freeze' && (
                <>
                  Are you sure you want to freeze <strong>{user.username}</strong>'s account? 
                  They will not be able to make transactions until unfrozen.
                </>
              )}
              {actionDialog.type === 'unfreeze' && (
                <>
                  Are you sure you want to unfreeze <strong>{user.username}</strong>'s account? 
                  They will be able to make transactions again.
                </>
              )}
            </AlertDialogDescription>
          </AlertDialogHeader>
          <AlertDialogFooter>
            <AlertDialogCancel 
              className={
                theme === 'dark'
                  ? 'bg-neutral-800 text-white border-neutral-700 hover:bg-neutral-700'
                  : 'bg-white text-gray-900 border-gray-300 hover:bg-gray-50'
              }
            >
              Cancel
            </AlertDialogCancel>
            <AlertDialogAction 
              onClick={handleActionConfirm}
              className={
                actionDialog.type === 'ban' ? 'bg-red-600 hover:bg-red-700' :
                actionDialog.type === 'unban' ? 'bg-green-600 hover:bg-green-700' :
                actionDialog.type === 'freeze' ? 'bg-orange-600 hover:bg-orange-700' :
                'bg-green-600 hover:bg-green-700'
              }
            >
              {actionDialog.type === 'ban' && 'Ban User'}
              {actionDialog.type === 'unban' && 'Unban User'}
              {actionDialog.type === 'freeze' && 'Freeze Account'}  
              {actionDialog.type === 'unfreeze' && 'Unfreeze Account'}
            </AlertDialogAction>
          </AlertDialogFooter>
        </AlertDialogContent>
      </AlertDialog>
    </>
  );
}