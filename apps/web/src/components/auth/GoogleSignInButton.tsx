import React, { useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { Button } from '../ui/button';
import { signInWithGoogle } from '../../services/firebaseAuth';
import { useAuth } from '../../contexts/AuthContext';
import { useTheme } from '../../contexts/ThemeContext';

interface GoogleSignInButtonProps {
  disabled?: boolean;
  className?: string;
}

const GoogleSignInButton: React.FC<GoogleSignInButtonProps> = ({ 
  disabled = false, 
  className = '' 
}) => {
  const { theme } = useTheme();
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState<string>('');
  const { login } = useAuth();
  const navigate = useNavigate();

  const handleGoogleSignIn = async () => {
    if (disabled || isLoading) return;

    setIsLoading(true);
    setError('');

    try {
      const result = await signInWithGoogle();
      
      if (result.success && result.user && result.token) {
        // Login with the JWT token from backend
        login(result.token, {
          id: result.user.uid,
          email: result.user.email || '',
          username: result.user.displayName || result.user.email?.split('@')[0] || 'User',
          role: 'User' // Default role, backend will set correctly
        });
        
        navigate('/dashboard');
      } else {
        setError(result.error || 'Google sign-in failed');
      }
    } catch (error) {
      console.error('Google sign-in error:', error);
      setError(error instanceof Error ? error.message : 'Google sign-in failed');
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="space-y-2">
      <Button
        type="button"
        variant="outline"
        onClick={handleGoogleSignIn}
        disabled={disabled || isLoading}
        className={`w-full flex items-center justify-center gap-3 ${
          theme === 'dark'
            ? 'bg-neutral-800 border-neutral-700 text-white hover:bg-neutral-700'
            : 'bg-white border-gray-300 text-gray-900 hover:bg-gray-50'
        } ${className}`}
      >
        {isLoading ? (
          <>
            <div className={`w-4 h-4 border-2 rounded-full animate-spin ${
              theme === 'dark'
                ? 'border-neutral-600 border-t-white'
                : 'border-gray-300 border-t-gray-600'
            }`} />
            Signing in with Google...
          </>
        ) : (
          <>
            <svg className="w-4 h-4" viewBox="0 0 24 24">
              <path
                fill="#4285F4"
                d="M22.56 12.25c0-.78-.07-1.53-.2-2.25H12v4.26h5.92c-.26 1.37-1.04 2.53-2.21 3.31v2.77h3.57c2.08-1.92 3.28-4.74 3.28-8.09z"
              />
              <path
                fill="#34A853"
                d="M12 23c2.97 0 5.46-.98 7.28-2.66l-3.57-2.77c-.98.66-2.23 1.06-3.71 1.06-2.86 0-5.29-1.93-6.16-4.53H2.18v2.84C3.99 20.53 7.7 23 12 23z"
              />
              <path
                fill="#FBBC05"
                d="M5.84 14.09c-.22-.66-.35-1.36-.35-2.09s.13-1.43.35-2.09V7.07H2.18C1.43 8.55 1 10.22 1 12s.43 3.45 1.18 4.93l2.85-2.22.81-.62z"
              />
              <path
                fill="#EA4335"
                d="M12 5.38c1.62 0 3.06.56 4.21 1.64l3.15-3.15C17.45 2.09 14.97 1 12 1 7.7 1 3.99 3.47 2.18 7.07l3.66 2.84c.87-2.6 3.3-4.53 6.16-4.53z"
              />
            </svg>
            Continue with Google
          </>
        )}
      </Button>
      
      {error && (
        <div className={`text-sm p-2 rounded text-center ${
          theme === 'dark'
            ? 'text-red-400 bg-red-900/20 border border-red-800'
            : 'text-red-600 bg-red-50'
        }`}>
          {error}
        </div>
      )}
    </div>
  );
};

export default GoogleSignInButton;