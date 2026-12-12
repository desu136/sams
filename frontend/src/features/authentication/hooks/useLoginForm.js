import { useState } from 'react';
import { useAuth } from '../../../hooks/useAuth';
import { useNotification } from '../../../hooks/useNotification';

export function useLoginForm(onSuccess) {
  const { login, isLoading } = useAuth();
  const { showNotification } = useNotification();
  const [error, setError] = useState('');

  async function submitLogin(email, password) {
    setError('');
    try {
      const user = await login({ email, password });
      showNotification('success', `Welcome back, ${user.firstName || user.email}.`);
      onSuccess?.();
    } catch (err) {
      setError(err.message || 'Sign in failed.');
    }
  }

  return {
    submitLogin,
    isLoading,
    error,
  };
}

