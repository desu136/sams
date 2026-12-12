import ModulePlaceholderPage from '../../../components/common/ModulePlaceholderPage';

export default function AcademicPage() {
  return (
    <ModulePlaceholderPage
      title="Academic Structure Management"
      subtitle="Manage colleges, departments, academic years, semesters, batches, and sections."
      owner="Member 2"
      branch="feature/academic"
      tables={['Colleges', 'Departments', 'AcademicYears', 'Semesters', 'Batches', 'Sections']}
    />
  );
}

