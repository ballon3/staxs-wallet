import { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useQuery } from '@tanstack/react-query';
import { useAuth } from '../contexts/AuthContext';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { Input } from '../components/ui/input';
import { Badge } from '../components/ui/badge';
import { ArrowLeft, AlertTriangle, Users, Search } from 'lucide-react';
import { adminApi } from '../lib/api';
import { isAdmin } from '../constants/roles';
import TopUpModal from '../components/admin/TopUpModal';
import UserActionsDropdown from '../components/admin/UserActionsDropdown';
import type { AdminUser } from '../types/api';
import { useTheme } from '../contexts/ThemeContext';

export default function AdminPage() {
  const navigate = useNavigate();
  const { user } = useAuth();
  const { theme } = useTheme();
  const [searchQuery, setSearchQuery] = useState('');
  const [selectedUser, setSelectedUser] = useState<AdminUser | null>(null);
  const [isTopUpModalOpen, setIsTopUpModalOpen] = useState(false);

  // Check if user has admin role
  const userIsAdmin = isAdmin(user?.role);

  // Fetch all users for admin management
  const { data: users, isLoading } = useQuery({
    queryKey: ['admin-users'],
    queryFn: adminApi.getAllUsers,
    enabled: userIsAdmin,
  });

  // Filter users based on search query
  const filteredUsers = users?.filter(u => 
    u.username.toLowerCase().includes(searchQuery.toLowerCase()) ||
    u.email.toLowerCase().includes(searchQuery.toLowerCase())
  ) || [];

  const handleTopUpClick = (targetUser: AdminUser) => {
    setSelectedUser(targetUser);
    setIsTopUpModalOpen(true);
  };

  if (!userIsAdmin) {
    return (
      <div className="min-h-screen flex items-center justify-center">
        {/* Navigation */}
        <div className="absolute top-4 left-4 z-10">
          <Button
            variant="ghost"
            onClick={() => navigate('/dashboard')}
            className={`flex items-center gap-2 ${
              theme === 'dark' 
                ? 'text-white hover:bg-gray-800' 
                : 'text-gray-700 hover:bg-gray-100'
            }`}
          >
            <ArrowLeft className="h-4 w-4" />
            Back to Dashboard
          </Button>
        </div>

        <Card 
          className={`max-w-md mx-auto ${
            theme === 'dark' 
              ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
              : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
          }`}
        >
          <CardHeader className="text-center">
            <div className={`mx-auto mb-4 flex h-16 w-16 items-center justify-center rounded-full ${
              theme === 'dark' ? 'bg-neutral-800' : 'bg-red-100'
            }`}>
              <AlertTriangle className="h-8 w-8 text-red-600" />
            </div>
            <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
              Access Denied
            </CardTitle>
            <CardDescription className={theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}>
              You don't have permission to access the admin panel
            </CardDescription>
          </CardHeader>
          <CardContent className="text-center">
            <div className={`text-sm mb-4 ${
              theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
            }`}>
              Only administrators can access this page. Please contact your system administrator if you believe this is an error.
            </div>
            <Button 
              onClick={() => navigate('/dashboard')} 
              className="w-full"
            >
              Return to Dashboard
            </Button>
          </CardContent>
        </Card>
      </div>
    );
  }

  return (
    <div
      className="min-h-screen"
    >
      {/* Navigation */}
      <div className="absolute top-4 left-4 z-10">
        <Button
          variant="ghost"
          onClick={() => navigate('/dashboard')}
          className={`flex items-center gap-2 ${
            theme === 'dark' 
              ? 'text-white hover:bg-gray-800' 
              : 'text-gray-700 hover:bg-gray-100'
          }`}
        >
          <ArrowLeft className="h-4 w-4" />
          Back to Dashboard
        </Button>
      </div>

      {/* Main Content */}
      <div className="min-h-screen pt-20 pb-8 px-4">
        <div className="max-w-4xl mx-auto">
          <Card 
            className={`${
              theme === 'dark' 
                ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
                : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
            }`}
          >
            <CardHeader>
              <div className="flex flex-col gap-4 sm:flex-row sm:items-center sm:justify-between">
                <div className="flex items-center gap-3">
                  <div className={`flex h-10 w-10 items-center justify-center rounded-full ${
                    theme === 'dark' ? 'bg-neutral-800' : 'bg-blue-100'
                  }`}>
                    <Users className="h-5 w-5 text-blue-600" />
                  </div>
                  <div>
                    <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
                      User Management
                    </CardTitle>
                    <CardDescription className={theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}>
                      Manage user accounts, balances, and permissions
                    </CardDescription>
                  </div>
                </div>
                
                <div className="flex items-center gap-2 w-full sm:w-auto">
                  <div className="relative w-full sm:w-64">
                    <Search className={`absolute left-3 top-1/2 transform -translate-y-1/2 h-4 w-4 ${
                      theme === 'dark' ? 'text-gray-400' : 'text-gray-400'
                    }`} />
                    <Input
                      placeholder="Search users..."
                      value={searchQuery}
                      onChange={(e) => setSearchQuery(e.target.value)}
                      className={`pl-10 w-full ${
                        theme === 'dark' 
                          ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
                          : 'bg-white border-gray-300'
                      }`}
                    />
                  </div>
                </div>
              </div>
            </CardHeader>

            <CardContent>
              {isLoading ? (
                <div className="text-center py-8">
                  <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-blue-600 mx-auto"></div>
                  <p className={`text-sm mt-2 ${
                    theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                  }`}>
                    Loading users...
                  </p>
                </div>
              ) : !users || filteredUsers.length === 0 ? (
                <div className="text-center py-8">
                  <Users className={`h-12 w-12 mx-auto mb-4 ${
                    theme === 'dark' ? 'text-gray-500' : 'text-gray-400'
                  }`} />
                  <p className={`text-sm ${
                    theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                  }`}>
                    No users found
                  </p>
                </div>
              ) : (
                <div className="space-y-4">
                  {filteredUsers.map((targetUser) => (
                    <div 
                      key={targetUser.id} 
                      className={`flex items-center justify-between p-4 border rounded-lg ${
                        theme === 'dark' 
                          ? 'border-neutral-800 hover:bg-neutral-800/60' 
                          : 'border-gray-200 hover:bg-gray-50'
                      }`}
                    >
                      <div className="flex items-center gap-4">
                        <div className="h-10 w-10 rounded-full bg-gradient-to-r from-blue-500 to-purple-600 flex items-center justify-center text-white font-medium">
                          {targetUser.username.charAt(0).toUpperCase()}
                        </div>
                        <div>
                          <div className="flex items-center gap-2">
                            <h3 className={`font-medium ${
                              theme === 'dark' ? 'text-white' : 'text-gray-900'
                            }`}>
                              {targetUser.username}
                            </h3>
                            <Badge 
                              variant={isAdmin(targetUser.role) ? 'destructive' : 'secondary'}
                              className={isAdmin(targetUser.role) ? '' : 
                                theme === 'dark' 
                                  ? 'bg-neutral-700 text-gray-200 border-neutral-600' 
                                  : ''
                              }
                            >
                              {targetUser.role}
                            </Badge>
                            {targetUser.status === 'Banned' && (
                              <Badge 
                                variant="destructive"
                                className={theme === 'dark' ? 'bg-red-900 text-red-200 border-red-700' : ''}
                              >
                                Banned
                              </Badge>
                            )}
                            {targetUser.isFrozen && (
                              <Badge 
                                variant="outline" 
                                className={
                                  theme === 'dark'
                                    ? 'border-orange-400 text-orange-300 bg-orange-900/20'
                                    : 'border-orange-500 text-orange-600'
                                }
                              >
                                Frozen
                              </Badge>
                            )}
                          </div>
                          <p className={`text-sm ${
                            theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                          }`}>
                            {targetUser.email}
                          </p>
                          <p className={`text-xs ${
                            theme === 'dark' ? 'text-gray-400' : 'text-gray-500'
                          }`}>
                            Joined {new Date(targetUser.createdAt).toLocaleDateString()}
                          </p>
                        </div>
                      </div>
                      
                      <UserActionsDropdown 
                        user={targetUser} 
                        onTopUpClick={handleTopUpClick}
                      />
                    </div>
                  ))}
                </div>
              )}
            </CardContent>
          </Card>
        </div>
      </div>

      {/* Top-Up Modal */}
      {selectedUser && (
        <TopUpModal
          isOpen={isTopUpModalOpen}
          onClose={() => {
            setIsTopUpModalOpen(false);
            setSelectedUser(null);
          }}
          user={selectedUser}
        />
      )}
    </div>
  );
}
