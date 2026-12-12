import { useState } from 'react';
import AlertBanner from '../../../components/common/AlertBanner';
import Button from '../../../components/common/Button';
import FormField from '../../../components/common/FormField';
import LoadingSpinner from '../../../components/common/LoadingSpinner';

export default function LoginForm({ onSubmit, isLoading, error }) {
  const [email, setEmail] = useState('');
  const [password, setPassword] = useState('');

  function handleSubmit(event) {
    event.preventDefault();
    onSubmit(email, password);
  }

  return (
    <form onSubmit={handleSubmit}>
      {error && (
        <div style={{ marginBottom: '1rem' }}>
          <AlertBanner type="error" message={error} />
        </div>
      )}

      <FormField
        id="email"
        label="University Email"
        type="email"
        value={email}
        onChange={(e) => setEmail(e.target.value)}
        placeholder="name@haramaya.edu.et"
        autoComplete="email"
        required
      />

      <FormField
        id="password"
        label="Password"
        type="password"
        value={password}
        onChange={(e) => setPassword(e.target.value)}
        placeholder="Enter your password"
        autoComplete="current-password"
        required
      />

      {isLoading ? (
        <LoadingSpinner label="Signing in..." />
      ) : (
        <Button type="submit" className="btn-primary" style={{ width: '100%' }}>
          Sign In to SAMS
        </Button>
      )}
    </form>
  );
}

