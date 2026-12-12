import { createContext, useCallback, useEffect, useState } from 'react';
import { TOKEN_STORAGE_KEY } from '../services/apiClient';
import { fetchCurrentUser, loginUser } from '../features/authentication/services/authService';

export const AuthContext = createContext(null);

const USER_STORAGE_KEY = 'sams_user_profile';

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => {
    try {
      const saved = localStorage.getItem(USER_STORAGE_KEY);
      return saved ? JSON.parse(saved) : null;
    } catch {
      return null;
    }
  });
  const [isLoading, setIsLoading] = useState(false);

  const logout = useCallback(() => {
    localStorage.removeItem(TOKEN_STORAGE_KEY);
    localStorage.removeItem(USER_STORAGE_KEY);
    setUser(null);
  }, []);

  useEffect(() => {
    const token = localStorage.getItem(TOKEN_STORAGE_KEY);
    if (!token || user) {
      return;
    }

    let cancelled = false;
    setIsLoading(true);
    fetchCurrentUser()
      .then((profile) => {
        if (!cancelled && profile) {
          setUser(profile);
          localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(profile));
        }
      })
      .catch(() => {
        if (!cancelled) {
          logout();
        }
      })
      .finally(() => {
        if (!cancelled) {
          setIsLoading(false);
        }
      });

    return () => {
      cancelled = true;
    };
  }, [logout, user]);

  const login = useCallback(async (credentials) => {
    setIsLoading(true);
    try {
      const response = await loginUser(credentials);
      const { accessToken, user: authenticatedUser } = response.data;
      localStorage.setItem(TOKEN_STORAGE_KEY, accessToken);
      localStorage.setItem(USER_STORAGE_KEY, JSON.stringify(authenticatedUser));
      setUser(authenticatedUser);
      return authenticatedUser;
    } finally {
      setIsLoading(false);
    }
  }, []);

  return (
    <AuthContext.Provider
      value={{
        user,
        isAuthenticated: Boolean(user),
        isLoading,
        login,
        logout,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

