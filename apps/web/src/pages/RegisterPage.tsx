import React, { useState, useEffect } from 'react';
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
  email: z.string()
    .min(1, 'Email is required')
    .email('Please enter a valid email address')
    .max(254, 'Email address is too long'),
  username: z.string()
    .min(1, 'Username is required')
    .min(3, 'Username must be at least 3 characters')
    .max(20, 'Username must be no more than 20 characters')
    .regex(/^[a-zA-Z0-9_-]+$/, 'Username can only contain letters, numbers, hyphens, and underscores')
    .refine((val) => !val.startsWith('-') && !val.endsWith('-'), 'Username cannot start or end with a hyphen')
    .refine((val) => !val.startsWith('_') && !val.endsWith('_'), 'Username cannot start or end with an underscore'),
  password: z.string()
    .min(1, 'Password is required')
    .min(8, 'Password must be at least 8 characters')
    .max(128, 'Password must be no more than 128 characters')
    .regex(/[A-Z]/, 'Password must contain at least one uppercase letter')
    .regex(/[a-z]/, 'Password must contain at least one lowercase letter')
    .regex(/[0-9]/, 'Password must contain at least one number')
    .regex(/[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/, 'Password must contain at least one special character'),
  confirmPassword: z.string()
    .min(1, 'Please confirm your password'),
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
    watch,
    formState: { errors },
  } = useForm<RegisterForm>({
    resolver: zodResolver(registerSchema),
    mode: 'onChange', // Enable real-time validation
  });

  // Watch field values for real-time validation
  const watchedUsername = watch('username');
  const watchedPassword = watch('password');
  const watchedEmail = watch('email');

  // Real-time validation helpers
  const getEmailValidation = (email: string) => {
    if (!email) return [];
    
    const checks = [
      { test: email.length >= 1, message: 'Email is required' },
      { test: email.includes('@'), message: 'Must contain @ symbol' },
      { test: email.includes('.'), message: 'Must contain a domain' },
      { test: /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email), message: 'Valid email format' },
      { test: email.length <= 254, message: 'Must be under 254 characters' },
    ];
    
    return checks;
  };

  const getPasswordValidation = (password: string) => {
    if (!password) return [];
    
    const checks = [
      { test: password.length >= 8, message: 'At least 8 characters' },
      { test: /[A-Z]/.test(password), message: 'One uppercase letter' },
      { test: /[a-z]/.test(password), message: 'One lowercase letter' },
      { test: /[0-9]/.test(password), message: 'One number' },
      { test: /[!@#$%^&*()_+\-=[\]{};':"\\|,.<>/?]/.test(password), message: 'One special character' },
    ];
    
    return checks;
  };

  const getUsernameValidation = (username: string) => {
    if (!username) return [];
    
    const checks = [
      { test: username.length >= 3, message: 'At least 3 characters' },
      { test: username.length <= 20, message: 'No more than 20 characters' },
      { test: /^[a-zA-Z0-9_-]+$/.test(username), message: 'Only letters, numbers, hyphens, underscores' },
      { test: !username.startsWith('-') && !username.endsWith('-'), message: 'Cannot start/end with hyphen' },
      { test: !username.startsWith('_') && !username.endsWith('_'), message: 'Cannot start/end with underscore' },
    ];
    
    return checks;
  };

  const emailChecks = getEmailValidation(watchedEmail || '');
  const passwordChecks = getPasswordValidation(watchedPassword || '');
  const usernameChecks = getUsernameValidation(watchedUsername || '');

  // Check if validations are complete
  const isEmailValid = emailChecks.length > 0 && emailChecks.every(check => check.test);
  const isUsernameValid = usernameChecks.length > 0 && usernameChecks.every(check => check.test);
  const isPasswordValid = passwordChecks.length > 0 && passwordChecks.every(check => check.test);

  // State to control showing success messages
  const [showEmailSuccess, setShowEmailSuccess] = useState(false);
  const [showUsernameSuccess, setShowUsernameSuccess] = useState(false);
  const [showPasswordSuccess, setShowPasswordSuccess] = useState(false);

  // Show success messages briefly when validation completes
  useEffect(() => {
    if (isEmailValid && !showEmailSuccess) {
      setShowEmailSuccess(true);
      const timeout = setTimeout(() => setShowEmailSuccess(false), 2000);
      return () => clearTimeout(timeout);
    }
  }, [isEmailValid, showEmailSuccess]);

  useEffect(() => {
    if (isUsernameValid && !showUsernameSuccess) {
      setShowUsernameSuccess(true);
      const timeout = setTimeout(() => setShowUsernameSuccess(false), 2000);
      return () => clearTimeout(timeout);
    }
  }, [isUsernameValid, showUsernameSuccess]);

  useEffect(() => {
    if (isPasswordValid && !showPasswordSuccess) {
      setShowPasswordSuccess(true);
      const timeout = setTimeout(() => setShowPasswordSuccess(false), 2000);
      return () => clearTimeout(timeout);
    }
  }, [isPasswordValid, showPasswordSuccess]);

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
    <div className="min-h-screen flex items-center justify-center py-12 px-4 sm:px-6 lg:px-8">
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
                  placeholder="Enter your email address"
                  {...register('email')}
                  className={errors.email ? 'border-red-500' : ''}
                />
                {errors.email && (
                  <div className={`text-sm p-2 rounded ${
                    theme === 'dark'
                      ? 'text-red-400 bg-red-900/20 border border-red-800/50'
                      : 'text-red-600 bg-red-50 border border-red-200'
                  }`}>
                    {errors.email.message}
                  </div>
                )}
                
                {/* Real-time email validation */}
                {watchedEmail && watchedEmail.length > 0 && !isEmailValid && (
                  <div className={`text-xs space-y-1 p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-neutral-800/60 border border-neutral-700'
                      : 'bg-gray-50 border border-gray-200'
                  }`}>
                    {emailChecks.map((check, index) => (
                      <div key={index} className={`flex items-center gap-2 ${
                        check.test 
                          ? 'text-green-500' 
                          : theme === 'dark' ? 'text-gray-400' : 'text-gray-500'
                      }`}>
                        <span>{check.test ? '✓' : '○'}</span>
                        <span>{check.message}</span>
                      </div>
                    ))}
                  </div>
                )}
                
                {/* Show success state briefly for email */}
                {showEmailSuccess && (
                  <div className={`text-xs p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-green-900/20 border border-green-800/50'
                      : 'bg-green-50 border border-green-200'
                  }`}>
                    <div className="flex items-center gap-2 text-green-500">
                      <span>✓</span>
                      <span>Email looks good!</span>
                    </div>
                  </div>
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
                  placeholder="Choose a username"
                  {...register('username')}
                  className={errors.username ? 'border-red-500' : ''}
                />
                {errors.username && (
                  <div className={`text-sm p-2 rounded ${
                    theme === 'dark'
                      ? 'text-red-400 bg-red-900/20 border border-red-800/50'
                      : 'text-red-600 bg-red-50 border border-red-200'
                  }`}>
                    {errors.username.message}
                  </div>
                )}
                
                {/* Real-time username validation */}
                {watchedUsername && watchedUsername.length > 0 && !isUsernameValid && (
                  <div className={`text-xs space-y-1 p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-neutral-800/60 border border-neutral-700'
                      : 'bg-gray-50 border border-gray-200'
                  }`}>
                    {usernameChecks.map((check, index) => (
                      <div key={index} className={`flex items-center gap-2 ${
                        check.test 
                          ? 'text-green-500' 
                          : theme === 'dark' ? 'text-gray-400' : 'text-gray-500'
                      }`}>
                        <span>{check.test ? '✓' : '○'}</span>
                        <span>{check.message}</span>
                      </div>
                    ))}
                  </div>
                )}
                
                {/* Show success state briefly for username */}
                {showUsernameSuccess && (
                  <div className={`text-xs p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-green-900/20 border border-green-800/50'
                      : 'bg-green-50 border border-green-200'
                  }`}>
                    <div className="flex items-center gap-2 text-green-500">
                      <span>✓</span>
                      <span>Username is available!</span>
                    </div>
                  </div>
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
                  placeholder="Create a strong password"
                  {...register('password')}
                  className={errors.password ? 'border-red-500' : ''}
                />
                {errors.password && (
                  <div className={`text-sm p-2 rounded ${
                    theme === 'dark'
                      ? 'text-red-400 bg-red-900/20 border border-red-800/50'
                      : 'text-red-600 bg-red-50 border border-red-200'
                  }`}>
                    {errors.password.message}
                  </div>
                )}
                
                {/* Real-time password validation */}
                {watchedPassword && watchedPassword.length > 0 && !isPasswordValid && (
                  <div className={`text-xs space-y-1 p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-neutral-800/60 border border-neutral-700'
                      : 'bg-gray-50 border border-gray-200'
                  }`}>
                    <div className={`font-medium mb-1 ${
                      theme === 'dark' ? 'text-gray-200' : 'text-gray-700'
                    }`}>
                      Password requirements:
                    </div>
                    {passwordChecks.map((check, index) => (
                      <div key={index} className={`flex items-center gap-2 ${
                        check.test 
                          ? 'text-green-500' 
                          : theme === 'dark' ? 'text-gray-400' : 'text-gray-500'
                      }`}>
                        <span>{check.test ? '✓' : '○'}</span>
                        <span>{check.message}</span>
                      </div>
                    ))}
                  </div>
                )}
                
                {/* Show success state briefly for password */}
                {showPasswordSuccess && (
                  <div className={`text-xs p-2 rounded transition-all duration-200 ${
                    theme === 'dark'
                      ? 'bg-green-900/20 border border-green-800/50'
                      : 'bg-green-50 border border-green-200'
                  }`}>
                    <div className="flex items-center gap-2 text-green-500">
                      <span>✓</span>
                      <span>Strong password created!</span>
                    </div>
                  </div>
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
                  placeholder="Confirm your password"
                  {...register('confirmPassword')}
                  className={errors.confirmPassword ? 'border-red-500' : ''}
                />
                {errors.confirmPassword && (
                  <div className={`text-sm p-2 rounded ${
                    theme === 'dark'
                      ? 'text-red-400 bg-red-900/20 border border-red-800/50'
                      : 'text-red-600 bg-red-50 border border-red-200'
                  }`}>
                    {errors.confirmPassword.message}
                  </div>
                )}
              </div>

              <Button
                type="submit"
                className={`w-full ${
                  theme === 'dark'
                    ? 'bg-neutral-800 text-white border-neutral-700 hover:bg-neutral-700'
                    : 'bg-blue-600 text-white hover:bg-blue-700'
                }`}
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