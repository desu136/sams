import { useNavigate } from 'react-router-dom';
import LoginForm from '../components/LoginForm';
import { useLoginForm } from '../hooks/useLoginForm';

export default function LoginPage() {
  const navigate = useNavigate();
  const { submitLogin, isLoading, error } = useLoginForm(() => navigate('/dashboard'));

  return (
    <div className="auth-page">
      <div className="auth-card">
        <div className="auth-header">
          <img src="/sams-crest.svg" alt="SAMS Crest" />
          <h1>Haramaya University SAMS</h1>
          <p>Student Attendance Management System — Sign In</p>
        </div>
        <LoginForm onSubmit={submitLogin} isLoading={isLoading} error={error} />
      </div>
    </div>
  );
}

