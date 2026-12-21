import { createContext, useContext, useMemo, useState } from 'react';
import { clearSession, getStoredUser, getToken, setSession } from './api.js';

const AuthContext = createContext(null);

export function AuthProvider({ children }) {
  const [user, setUser] = useState(() => (getToken() ? getStoredUser() : null));

  const value = useMemo(
    () => ({
      user,
      isAdmin: user?.role === 'Admin',
      signIn(session) {
        const next = {
          role: session.role,
          displayName: session.displayName,
          studentId: session.studentId
        };
        setSession(session.token, next);
        setUser(next);
      },
      signOut() {
        clearSession();
        setUser(null);
      }
    }),
    [user]
  );

  return <AuthContext.Provider value={value}>{children}</AuthContext.Provider>;
}

export function useAuth() {
  const context = useContext(AuthContext);
  if (!context) throw new Error('useAuth must be used inside AuthProvider');
  return context;
}
