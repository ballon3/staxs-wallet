import React from 'react';
import { useQuery } from '@tanstack/react-query';
import { useNavigate } from 'react-router-dom';
import { dashboardApi } from '../lib/api';
import { useAuth } from '../contexts/AuthContext';
import { useTheme } from '../contexts/ThemeContext';
import { isAdmin } from '../constants/roles';
import { Button } from '../components/ui/button';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import { LogOut, Send, ArrowUpDown, History, Shield, Trophy, Moon, Sun, ChevronDown, User, Menu, X } from 'lucide-react';
import { BitcoinPriceChart } from '../components/BitcoinPriceChart';


const DashboardPage: React.FC = () => {
  const { user, logout } = useAuth();
  const { theme, toggleTheme } = useTheme();
  const navigate = useNavigate();
  const [isMenuOpen, setIsMenuOpen] = React.useState(false);
  const menuRef = React.useRef<HTMLDivElement>(null);

  // Close menu when clicking outside
  React.useEffect(() => {
    const handleClickOutside = (event: MouseEvent) => {
      if (menuRef.current && !menuRef.current.contains(event.target as Node)) {
        setIsMenuOpen(false);
      }
    };

    if (isMenuOpen) {
      document.addEventListener('mousedown', handleClickOutside);
    }

    return () => {
      document.removeEventListener('mousedown', handleClickOutside);
    };
  }, [isMenuOpen]);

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

  const getCurrencySymbolWithColor = (currency: string) => {
    switch (currency) {
      case 'BTC':
        return <span className="text-yellow-500">₿</span>;
      case 'USD':
        return <span className="text-green-600">$</span>;
      case 'EUR':
        return <span className="text-blue-600">€</span>;
      default:
        return currency;
    }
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
    <div 
      className="min-h-screen" 
      style={{
        backgroundColor: theme === 'dark' ? '#1f1f1f' : '#fafafa',
        backgroundImage: theme === 'dark' 
          ? 'radial-gradient(circle, #374151 1.2px, transparent 1.2px)'
          : 'radial-gradient(circle, #d1d5db 1.2px, transparent 1.2px)',
        backgroundSize: '20px 20px'
      }}
    >
      {/* Header */}
      <header className="relative">
        <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
          <div className="flex justify-between items-center py-6">
            <div className="space-y-1">
              <h1 className={`text-3xl font-bold ${theme === 'dark' ? 'text-white' : 'text-gray-900'}`}>
                wallet.staxs.dev //
              </h1>
              <p className={`text-sm ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>
                Welcome back, {user?.username}
              </p>
            </div>
            {/* Desktop Navigation */}
            <div className="hidden lg:flex items-center gap-3">
              {/* Glass Action Buttons */}
              <button 
                onClick={() => navigate('/send')} 
                className={`flex items-center gap-2 px-4 py-2 rounded-lg border ${
                  theme === 'dark' ? 'border-white/10 text-white hover:bg-white/10' : 'border-white/20 text-gray-800 hover:bg-white/20'
                } transition-all font-medium text-sm`}
                style={{
                  background: theme === 'dark' ? 'rgba(255, 255, 255, 0.05)' : 'rgba(255, 255, 255, 0.15)',
                  backdropFilter: 'blur(12px)',
                  WebkitBackdropFilter: 'blur(12px)',
                }}
              >
                <Send className="h-4 w-4" />
                Send Money
              </button>
              <button 
                onClick={() => navigate('/convert')} 
                className={`flex items-center gap-2 px-4 py-2 rounded-lg border ${
                  theme === 'dark' ? 'border-white/10 text-white hover:bg-white/10' : 'border-white/20 text-gray-800 hover:bg-white/20'
                } transition-all font-medium text-sm`}
                style={{
                  background: theme === 'dark' ? 'rgba(255, 255, 255, 0.05)' : 'rgba(255, 255, 255, 0.15)',
                  backdropFilter: 'blur(12px)',
                  WebkitBackdropFilter: 'blur(12px)',
                }}
              >
                <ArrowUpDown className="h-4 w-4" />
                Convert
              </button>

              {/* Simple Icon Buttons */}
              <button
                onClick={() => navigate('/bounties')}
                className={`w-10 h-10 rounded-lg flex items-center justify-center transition-all ${
                  theme === 'dark' 
                    ? 'text-orange-400 hover:bg-white/10' 
                    : 'text-orange-600 hover:bg-white/20'
                }`}
                title="Bounties"
              >
                <Trophy className="h-4 w-4" />
              </button>

              <button
                onClick={toggleTheme}
                className={`w-10 h-10 rounded-lg flex items-center justify-center transition-all ${
                  theme === 'dark' 
                    ? 'text-gray-300 hover:bg-white/10' 
                    : 'text-gray-700 hover:bg-white/20'
                }`}
                title={theme === 'dark' ? 'Switch to Light Mode' : 'Switch to Dark Mode'}
              >
                {theme === 'dark' ? <Sun className="h-4 w-4" /> : <Moon className="h-4 w-4" />}
              </button>

              {isAdmin(user?.role) && (
                <button
                  onClick={() => navigate('/admin')}
                  className={`w-10 h-10 rounded-lg flex items-center justify-center transition-all ${
                    theme === 'dark'
                      ? 'text-gray-300 hover:bg-white/10'
                      : 'text-gray-700 hover:bg-white/20'
                  }`}
                  title="Admin"
                >
                  <Shield className="h-4 w-4" />
                </button>
              )}

              <button
                onClick={logout}
                className={`w-10 h-10 rounded-lg flex items-center justify-center transition-all ${
                  theme === 'dark' 
                    ? 'text-red-400 hover:bg-white/10' 
                    : 'text-red-600 hover:bg-white/20'
                }`}
                title="Logout"
              >
                <LogOut className="h-4 w-4" />
              </button>
            </div>

            {/* Mobile Hamburger Button */}
            <div className="lg:hidden">
              <button
                onClick={() => setIsMenuOpen(!isMenuOpen)}
                className={`w-10 h-10 rounded-lg flex items-center justify-center transition-all ${
                  theme === 'dark' 
                    ? 'text-white hover:bg-white/10' 
                    : 'text-gray-700 hover:bg-white/20'
                }`}
                aria-label="Toggle menu"
              >
                {isMenuOpen ? <X className="h-5 w-5" /> : <Menu className="h-5 w-5" />}
              </button>
            </div>
          </div>
        </div>

        {/* Mobile Menu Dropdown */}
        {isMenuOpen && (
          <div className="lg:hidden absolute top-full left-0 right-0 z-20">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
              <div 
                ref={menuRef}
                className={`backdrop-blur-md border rounded-lg mt-2 p-4 ${
                  theme === 'dark' ? 'border-neutral-800/60' : 'border-white/20'
                }`}
                style={{
                  background: theme === 'dark' 
                    ? 'rgba(23, 23, 23, 0.95)' 
                    : 'rgba(255, 255, 255, 0.95)',
                  backdropFilter: 'blur(25px)',
                  WebkitBackdropFilter: 'blur(25px)',
                }}
              >
                <div className="space-y-3">
                  {/* Action Buttons */}
                  <button 
                    onClick={() => {
                      navigate('/send');
                      setIsMenuOpen(false);
                    }}
                    className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg border text-left ${
                      theme === 'dark' ? 'border-white/10 text-white hover:bg-white/10' : 'border-gray-200 text-gray-800 hover:bg-gray-50'
                    } transition-all`}
                  >
                    <Send className="h-5 w-5" />
                    <span className="font-medium">Send Money</span>
                  </button>
                  
                  <button 
                    onClick={() => {
                      navigate('/convert');
                      setIsMenuOpen(false);
                    }}
                    className={`w-full flex items-center gap-3 px-4 py-3 rounded-lg border text-left ${
                      theme === 'dark' ? 'border-white/10 text-white hover:bg-white/10' : 'border-gray-200 text-gray-800 hover:bg-gray-50'
                    } transition-all`}
                  >
                    <ArrowUpDown className="h-5 w-5" />
                    <span className="font-medium">Convert Currency</span>
                  </button>

                  {/* Divider */}
                  <div className={`border-t ${theme === 'dark' ? 'border-neutral-800' : 'border-gray-200'}`}></div>
                  
                  {/* Icon Actions */}
                  <div className="flex items-center justify-between">
                    <button
                      onClick={() => {
                        navigate('/bounties');
                        setIsMenuOpen(false);
                      }}
                      className={`flex items-center gap-3 px-3 py-2 rounded-lg transition-all ${
                        theme === 'dark' 
                          ? 'text-orange-400 hover:bg-white/10' 
                          : 'text-orange-600 hover:bg-gray-50'
                      }`}
                    >
                      <Trophy className="h-5 w-5" />
                      <span className="text-sm font-medium">Bounties</span>
                    </button>

                    <button
                      onClick={() => {
                        toggleTheme();
                        setIsMenuOpen(false);
                      }}
                      className={`flex items-center gap-3 px-3 py-2 rounded-lg transition-all ${
                        theme === 'dark' 
                          ? 'text-gray-300 hover:bg-white/10' 
                          : 'text-gray-700 hover:bg-gray-50'
                      }`}
                    >
                      {theme === 'dark' ? <Sun className="h-5 w-5" /> : <Moon className="h-5 w-5" />}
                      <span className="text-sm font-medium">
                        {theme === 'dark' ? 'Light Mode' : 'Dark Mode'}
                      </span>
                    </button>
                  </div>

                  {/* Admin & Logout */}
                  <div className="flex items-center justify-between">
                    {isAdmin(user?.role) && (
                      <button
                        onClick={() => {
                          navigate('/admin');
                          setIsMenuOpen(false);
                        }}
                        className={`flex items-center gap-3 px-3 py-2 rounded-lg transition-all ${
                          theme === 'dark'
                            ? 'text-gray-300 hover:bg-white/10'
                            : 'text-gray-700 hover:bg-gray-50'
                        }`}
                      >
                        <Shield className="h-5 w-5" />
                        <span className="text-sm font-medium">Admin</span>
                      </button>
                    )}

                    <button
                      onClick={() => {
                        logout();
                        setIsMenuOpen(false);
                      }}
                      className={`flex items-center gap-3 px-3 py-2 rounded-lg transition-all ${
                        theme === 'dark' 
                          ? 'text-red-400 hover:bg-white/10' 
                          : 'text-red-600 hover:bg-gray-50'
                      }`}
                    >
                      <LogOut className="h-5 w-5" />
                      <span className="text-sm font-medium">Logout</span>
                    </button>
                  </div>
                </div>
              </div>
            </div>
          </div>
        )}

        {/* Glass-style Live Rates Dossier Note - Full Width */}
        {data?.rates && (
          <div className="absolute top-full left-0 right-0 mt-2 z-10">
            <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
              <div 
                className={`backdrop-blur-md border rounded-lg p-3 ${
                  theme === 'dark' ? 'border-white/5' : 'border-white/10'
                }`}
                style={{
                  background: theme === 'dark' 
                    ? 'rgba(23, 23, 23, 0.15)' 
                    : 'rgba(255, 255, 255, 0.03)',
                  backdropFilter: 'blur(25px)',
                  WebkitBackdropFilter: 'blur(25px)',
                  boxShadow: theme === 'dark' 
                    ? '0 8px 32px rgba(0, 0, 0, 0.5)' 
                    : '0 8px 32px rgba(0, 0, 0, 0.1)',
                }}
              >
                 <div className="flex items-center justify-between">
                   <div className="flex items-center gap-1">
                     <h3 className={`text-xs font-medium uppercase tracking-wide ${
                       theme === 'dark' ? 'text-white' : 'text-gray-800'
                     }`}>
                       Live Rates
                     </h3>
                     <div className="w-1.5 h-1.5 bg-green-500 rounded-full animate-pulse ml-2"></div>
                     <span className={`text-xs ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>
                       Live
                     </span>
                   </div>
                  
                   <div className="flex items-center gap-6">
                     <div className="flex items-center gap-2">
                       <span className={`text-xs font-medium ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>
                         <span className="text-yellow-500">₿</span>/<span className="text-green-600">$</span>
                       </span>
                       <span className="font-semibold text-green-600 text-xs">
                         ${data.rates.BTC_USD.toLocaleString()}
                       </span>
                     </div>
                     <div className="flex items-center gap-2">
                       <span className={`text-xs font-medium ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>
                         <span className="text-yellow-500">₿</span>/<span className="text-blue-600">€</span>
                       </span>
                       <span className="font-semibold text-blue-600 text-xs">
                         €{data.rates.BTC_EUR.toLocaleString()}
                       </span>
                     </div>
                     <div className="flex items-center gap-2">
                       <span className={`text-xs font-medium ${theme === 'dark' ? 'text-gray-300' : 'text-gray-600'}`}>
                         <span className="text-green-600">$</span>/<span className="text-blue-600">€</span>
                       </span>
                       <span className={`font-semibold text-xs ${theme === 'dark' ? 'text-white' : 'text-gray-800'}`}>
                         {data.rates.USD_EUR.toFixed(4)}
                       </span>
                     </div>
                   </div>
                </div>
              </div>
            </div>
          </div>
        )}
      </header>



      {/* Main Content */}
      <main className="max-w-7xl mx-auto pt-20 pb-6 sm:px-6 lg:px-8">
        {/* Balance Cards */}
        <div className="px-4 py-6 sm:px-0">
          <div className="grid grid-cols-1 md:grid-cols-3 gap-6 mb-8">
             {data?.balances.map((balance) => (
                <Card 
                  key={balance.currency}
                  className={`${
                    theme === 'dark' 
                      ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
                      : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
                  }`}
                >
                   <CardHeader className="flex flex-row items-center justify-between space-y-0 pb-2">
                     <CardTitle className={`text-sm font-medium ${
                       theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
                     }`}>
                       {balance.currency} Balance
                     </CardTitle>
                    <div className="text-2xl font-bold">
                      {getCurrencySymbolWithColor(balance.currency)}
                    </div>
                  </CardHeader>
                  <CardContent>
                    <div className={`text-2xl font-bold mb-1 ${
                      theme === 'dark' ? 'text-white' : 'text-gray-900'
                    }`}>
                      {formatCurrency(balance.balance, balance.currency)}
                    </div>
                     {balance.currency === 'BTC' && data?.rates && (
                       <p className={`text-xs ${
                         theme === 'dark' ? 'text-gray-300' : 'text-muted-foreground'
                       }`}>
                         ≈ ${(balance.balance * data.rates.BTC_USD).toFixed(2)} USD
                       </p>
                    )}
                  </CardContent>
               </Card>
             ))}
          </div>

          {/* Bitcoin Price Chart */}
          <div className="mb-8">
            <BitcoinPriceChart />
          </div>

          {/* Recent Transactions */}
          <Card 
            className={`${
              theme === 'dark' 
                ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
                : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
            }`}
          >
            <CardHeader className="flex flex-row items-center justify-between space-y-0">
              <div>
                <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
                  Recent Transactions
                </CardTitle>
                <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
                  Your latest wallet activity
                </CardDescription>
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
                      className={`flex items-center justify-between p-4 border rounded-lg ${
                        theme === 'dark' 
                          ? 'border-neutral-800 bg-neutral-800/60' 
                          : 'border-gray-200 bg-white/50'
                      }`}
                    >
                      <div className="flex-1">
                        <div className="flex items-center gap-2">
                          <span className={`font-medium ${
                            theme === 'dark' ? 'text-white' : 'text-gray-900'
                          }`}>
                            {transaction.type}
                          </span>
                          <span className={`px-2 py-1 rounded-full text-xs ${
                            transaction.status === 'completed' 
                              ? theme === 'dark'
                                ? 'bg-neutral-800/60 text-green-400 border border-neutral-700'
                                : 'bg-green-100 text-green-800'
                              : theme === 'dark'
                                ? 'bg-neutral-800/60 text-yellow-400 border border-neutral-700'
                                : 'bg-yellow-100 text-yellow-800'
                          }`}>
                            {transaction.status}
                          </span>
                        </div>
                        <div className={`text-sm ${
                          theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                        }`}>
                          {transaction.description}
                        </div>
                        <div className={`text-xs ${
                          theme === 'dark' ? 'text-gray-300' : 'text-gray-600'
                        }`}>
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
                          <div className={`text-xs ${
                            theme === 'dark' ? 'text-gray-300' : 'text-gray-600'
                          }`}>
                            {transaction.direction === 'credit' ? 'from' : 'to'} @{transaction.counterpartyUsername}
                          </div>
                        )}
                      </div>
                    </div>
                  ))}
                </div>
              ) : (
                <div className={`text-center py-8 ${
                  theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                }`}>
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