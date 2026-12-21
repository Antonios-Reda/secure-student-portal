import { Navigate, Route, Routes } from 'react-router-dom';
import { useAuth } from './auth.jsx';
import Login from './pages/Login.jsx';
import Register from './pages/Register.jsx';
import Profile from './pages/Profile.jsx';
import Admin from './pages/Admin.jsx';
import SecurityDemo from './pages/SecurityDemo.jsx';

function Protected({ children, role }) {
  const { user } = useAuth();
  if (!user) return <Navigate to="/login" replace />;
  if (role && user.role !== role) return <Navigate to={user.role === 'Admin' ? '/admin' : '/'} replace />;
  return children;
}

export default function App() {
  const { user } = useAuth();
  const home = user?.role === 'Admin' ? '/admin' : '/';

  return (
    <Routes>
      <Route path="/login" element={user ? <Navigate to={home} replace /> : <Login />} />
      <Route path="/register" element={user ? <Navigate to={home} replace /> : <Register />} />
      <Route
        path="/"
        element={
          <Protected role="Student">
            <Profile />
          </Protected>
        }
      />
      <Route
        path="/admin"
        element={
          <Protected role="Admin">
            <Admin />
          </Protected>
        }
      />
      <Route
        path="/security-demo"
        element={
          <Protected role="Admin">
            <SecurityDemo />
          </Protected>
        }
      />
      <Route path="*" element={<Navigate to={home} replace />} />
    </Routes>
  );
}
