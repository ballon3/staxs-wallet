import React, { useState } from 'react';
import { Link, useNavigate } from 'react-router-dom';
import { useForm } from 'react-hook-form';
import { zodResolver } from '@hookform/resolvers/zod';
import { z } from 'zod';
import { useMutation } from '@tanstack/react-query';
import { authApi } from '../lib/api';
import { useAuth } from '../contexts/AuthContext';
import { useTheme } from '../contexts/ThemeContext';
import { Button } from '../components/ui/button';
import { Input } from '../components/ui/input';
import { Label } from '../components/ui/label';
import { Card, CardContent, CardDescription, CardHeader, CardTitle } from '../components/ui/card';
import GoogleSignInButton from '../components/auth/GoogleSignInButton';

const registerSchema = z.object({
  email: z.string().email('Please enter a valid email address'),
  username: z.string().min(3, 'Username must be at least 3 characters'),
  password: z.string().min(8, 'Password must be at least 8 characters'),
  confirmPassword: z.string(),
}).refine((data) => data.password === data.confirmPassword, {
  message: "Passwords don't match",
  path: ["confirmPassword"],
});

type RegisterForm = z.infer<typeof registerSchema>;

const RegisterPage: React.FC = () => {
  const navigate = useNavigate();
  const { login } = useAuth();
  const { theme } = useTheme();
  const [error, setError] = useState<string>('');

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<RegisterForm>({
    resolver: zodResolver(registerSchema),
  });

  const registerMutation = useMutation({
    mutationFn: authApi.register,
    onSuccess: (data) => {
      login(data.token, data.user);
      navigate('/dashboard');
    },
    onError: (error: Error) => {
      setError(error.message);
    },
  });

  const onSubmit = (data: RegisterForm) => {
    setError('');
    const { confirmPassword, ...registerData } = data;
    registerMutation.mutate(registerData);
  };

  return (
    <div className="min-h-screen flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8 dotted-bg">
      <div className="max-w-md w-full space-y-8">
        <div className="text-center">
          <h2 className={`mt-6 text-3xl font-extrabold ${
            theme === 'dark' ? 'text-white' : 'text-gray-900'
          }`}>
            Create your staxs.dev Wallet
          </h2>
          <p className={`mt-2 text-sm ${
            theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
          }`}>
            Or{' '}
            <Link
              to="/login"
              className={`font-medium ${
                theme === 'dark' 
                  ? 'text-blue-400 hover:text-blue-300' 
                  : 'text-indigo-600 hover:text-indigo-500'
              }`}
            >
              sign in to your existing account
            </Link>
          </p>
        </div>

        <Card className={`${
          theme === 'dark' 
            ? 'bg-neutral-900/95 border-neutral-800/60 backdrop-blur-sm' 
            : 'bg-white/80 border-gray-200/50 backdrop-blur-sm'
        }`}>
          <CardHeader>
            <CardTitle className={theme === 'dark' ? 'text-white' : 'text-gray-900'}>
              Register
            </CardTitle>
            <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
              Create a new account to start using staxs.dev's wallet.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-6">
              {/* Google Sign In */}
              <div className="space-y-3">
                <GoogleSignInButton disabled={registerMutation.isPending} />
                
                <div className="relative">
                  <div className="absolute inset-0 flex items-center">
                    <span className="w-full border-t" />
                  </div>
                  <div className="relative flex justify-center text-xs uppercase">
                    <span className={`px-2 ${
                      theme === 'dark' 
                        ? 'bg-neutral-900 text-gray-400' 
                        : 'bg-white text-muted-foreground'
                    }`}>
                      Or create account with email
                    </span>
                  </div>
                </div>
              </div>

              {/* Registration Form */}
              <form onSubmit={handleSubmit(onSubmit)} className="space-y-4">
                {error && (
                  <div className={`text-red-600 text-sm p-3 rounded ${
                    theme === 'dark' ? 'bg-neutral-800/60' : 'bg-red-50'
                  }`}>
                    {error}
                  </div>
                )}

              <div className="space-y-2">
                <Label 
                  htmlFor="email" 
                  className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
                >
                  Email Address
                </Label>
                <Input
                  id="email"
                  type="email"
                  {...register('email')}
                  className={`${errors.email ? 'border-red-500' : ''} ${
                    theme === 'dark' 
                      ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
                      : 'bg-white border-gray-300'
                  }`}
                />
                {errors.email && (
                  <p className="text-red-600 text-sm">{errors.email.message}</p>
                )}
              </div>

              <div className="space-y-2">
                <Label 
                  htmlFor="username" 
                  className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
                >
                  Username
                </Label>
                <Input
                  id="username"
                  type="text"
                  {...register('username')}
                  className={`${errors.username ? 'border-red-500' : ''} ${
                    theme === 'dark' 
                      ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
                      : 'bg-white border-gray-300'
                  }`}
                />
                {errors.username && (
                  <p className="text-red-600 text-sm">{errors.username.message}</p>
                )}
              </div>

              <div className="space-y-2">
                <Label 
                  htmlFor="password" 
                  className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
                >
                  Password
                </Label>
                <Input
                  id="password"
                  type="password"
                  {...register('password')}
                  className={`${errors.password ? 'border-red-500' : ''} ${
                    theme === 'dark' 
                      ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
                      : 'bg-white border-gray-300'
                  }`}
                />
                {errors.password && (
                  <p className="text-red-600 text-sm">{errors.password.message}</p>
                )}
              </div>

              <div className="space-y-2">
                <Label 
                  htmlFor="confirmPassword" 
                  className={theme === 'dark' ? 'text-gray-200' : 'text-gray-900'}
                >
                  Confirm Password
                </Label>
                <Input
                  id="confirmPassword"
                  type="password"
                  {...register('confirmPassword')}
                  className={`${errors.confirmPassword ? 'border-red-500' : ''} ${
                    theme === 'dark' 
                      ? 'bg-neutral-800/60 border-neutral-700 text-white placeholder-gray-400' 
                      : 'bg-white border-gray-300'
                  }`}
                />
                {errors.confirmPassword && (
                  <p className="text-red-600 text-sm">{errors.confirmPassword.message}</p>
                )}
              </div>

              <Button
                type="submit"
                className="w-full"
                disabled={registerMutation.isPending}
              >
                {registerMutation.isPending ? 'Creating account...' : 'Create account'}
              </Button>
            </form>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
};

export default RegisterPage;