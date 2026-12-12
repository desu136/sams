import ModulePlaceholderPage from '../../../components/common/ModulePlaceholderPage';

export default function UsersManagementPage() {
  return (
    <ModulePlaceholderPage
      title="Users & Roles Administration"
      subtitle="Manage system users, role assignments, and account status."
      owner="Member 1 — Team Lead"
      branch="feature/authentication"
      tables={['Users', 'Roles', 'UserRoles']}
    />
  );
}

