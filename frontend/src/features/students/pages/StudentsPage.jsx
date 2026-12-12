import ModulePlaceholderPage from '../../../components/common/ModulePlaceholderPage';

export default function StudentsPage() {
  return (
    <ModulePlaceholderPage
      title="Students & Enrollments Management"
      subtitle="Manage student registrations, section assignments, and course enrollments."
      owner="Member 3"
      branch="feature/students"
      tables={['Students', 'Enrollments']}
    />
  );
}

