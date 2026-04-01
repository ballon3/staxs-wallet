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

const loginSchema = z.object({
  email: z.string()
    .min(1, 'Email is required')
    .email('Please enter a valid email address')
    .max(254, 'Email address is too long'),
  password: z.string()
    .min(1, 'Password is required')
    .max(128, 'Password is too long'),
});

type LoginForm = z.infer<typeof loginSchema>;

const LoginPage: React.FC = () => {
  const navigate = useNavigate();
  const { login } = useAuth();
  const { theme } = useTheme();
  const [error, setError] = useState<string>('');

  const {
    register,
    handleSubmit,
    formState: { errors },
  } = useForm<LoginForm>({
    resolver: zodResolver(loginSchema),
  });

  const loginMutation = useMutation({
    mutationFn: authApi.login,
    onSuccess: (data) => {
      login(data.token, data.user);
      navigate('/dashboard');
    },
    onError: (error: Error) => {
      setError(error.message);
    },
  });

  const onSubmit = (data: LoginForm) => {
    setError('');
    loginMutation.mutate(data);
  };

  return (
    <div className="min-h-screen flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
      <div className="max-w-md w-full space-y-8">
        <div className="text-center">
          <h2 className={`mt-6 text-3xl font-extrabold ${
            theme === 'dark' ? 'text-white' : 'text-gray-900'
          }`}>
            wallet.staxs.dev //
          </h2>
          <p className={`mt-2 text-sm ${
            theme === 'dark' ? 'text-gray-200' : 'text-gray-600'
          }`}>
            Or{' '}
            <Link
              to="/register"
              className={`font-medium ${
                theme === 'dark' 
                  ? 'text-blue-400 hover:text-blue-300' 
                  : 'text-indigo-600 hover:text-indigo-500'
              }`}
            >
              create a new account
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
              Login
            </CardTitle>
            <CardDescription className={theme === 'dark' ? 'text-gray-200' : 'text-gray-600'}>
              Enter your email and password to access your wallet.
            </CardDescription>
          </CardHeader>
          <CardContent>
            <div className="space-y-6">
              {/* Google Sign In */}
              <div className="space-y-3">
                <GoogleSignInButton disabled={loginMutation.isPending} />
                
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
                      Or continue with email
                    </span>
                  </div>
                </div>
              </div>

              {/* Email/Password Form */}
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
                  placeholder="Enter your email"
                  {...register('email')}
                  className={errors.email ? 'border-red-500' : ''}
                />
                {errors.email && (
                  <p className="text-red-600 text-sm">{errors.email.message}</p>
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
                  placeholder="Enter your password"
                  {...register('password')}
                  className={errors.password ? 'border-red-500' : ''}
                />
                {errors.password && (
                  <p className="text-red-600 text-sm">{errors.password.message}</p>
                )}
              </div>

                <Button
                  type="submit"
                  className={`w-full ${
                    theme === 'dark'
                      ? 'bg-neutral-800 text-white border-neutral-700 hover:bg-neutral-700'
                      : 'bg-blue-600 text-white hover:bg-blue-700'
                  }`}
                  disabled={loginMutation.isPending}
                >
                  {loginMutation.isPending ? 'Signing in...' : 'Sign in'}
                </Button>
              </form>
            </div>
          </CardContent>
        </Card>
      </div>
    </div>
  );
};

export default LoginPage;