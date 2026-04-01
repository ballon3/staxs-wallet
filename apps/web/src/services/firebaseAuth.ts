import { 
  signInWithPopup, 
  signOut as firebaseSignOut,
  onAuthStateChanged
} from 'firebase/auth';
import type { User, AuthError, UserCredential } from 'firebase/auth';
import { auth, googleProvider } from '../lib/firebase';
import { authApi } from '../lib/api';

export interface FirebaseAuthUser {
  uid: string;
  email: string | null;
  displayName: string | null;
  photoURL: string | null;
  emailVerified: boolean;
}

export interface GoogleAuthResult {
  success: boolean;
  user?: FirebaseAuthUser;
  token?: string;
  error?: string;
}

/**
 * Sign in with Google using Firebase Auth
 */
export async function signInWithGoogle(): Promise<GoogleAuthResult> {
  try {
    const result: UserCredential = await signInWithPopup(auth, googleProvider);
    const user = result.user;
    
    if (!user) {
      return {
        success: false,
        error: 'No user data received from Google'
      };
    }

    // Get Firebase ID token
    const idToken = await user.getIdToken();
    
    // Send token to backend for verification and user creation/login
    try {
      const backendResponse = await authApi.googleLogin(idToken);
      
      return {
        success: true,
        user: {
          uid: user.uid,
          email: user.email,
          displayName: user.displayName,
          photoURL: user.photoURL,
          emailVerified: user.emailVerified,
        },
        token: backendResponse.token
      };
    } catch (backendError) {
      // If backend fails, still sign out of Firebase
      await firebaseSignOut(auth);
      throw backendError;
    }
    
  } catch (error) {
    console.error('Google sign-in error:', error);
    
    let errorMessage = 'Failed to sign in with Google';
    if (error instanceof Error) {
      const authError = error as AuthError;
      switch (authError.code) {
        case 'auth/popup-blocked':
          errorMessage = 'Popup was blocked. Please allow popups for this site.';
          break;
        case 'auth/popup-closed-by-user':
          errorMessage = 'Sign-in was cancelled.';
          break;
        case 'auth/cancelled-popup-request':
          errorMessage = 'Sign-in was cancelled.';
          break;
        case 'auth/network-request-failed':
          errorMessage = 'Network error. Please check your connection.';
          break;
        default:
          errorMessage = authError.message || errorMessage;
      }
    }
    
    return {
      success: false,
      error: errorMessage
    };
  }
}

/**
 * Sign out from Firebase
 */
export async function signOut(): Promise<void> {
  try {
    await firebaseSignOut(auth);
  } catch (error) {
    console.error('Sign out error:', error);
    throw error;
  }
}

/**
 * Listen to authentication state changes
 */
export function onAuthStateChange(callback: (user: User | null) => void) {
  return onAuthStateChanged(auth, callback);
}

/**
 * Get current Firebase user
 */
export function getCurrentUser(): User | null {
  return auth.currentUser;
}

/**
 * Get Firebase ID token for current user
 */
export async function getCurrentUserToken(): Promise<string | null> {
  const user = auth.currentUser;
  if (!user) return null;
  
  try {
    return await user.getIdToken();
  } catch (error) {
    console.error('Error getting user token:', error);
    return null;
  }
}