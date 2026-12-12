import ModulePlaceholderPage from '../../../components/common/ModulePlaceholderPage';

export default function CoursesPage() {
  return (
    <ModulePlaceholderPage
      title="Courses & Class Schedules"
      subtitle="Manage instructors, courses, course offerings, instructor assignments, and class schedules."
      owner="Member 4"
      branch="feature/courses"
      tables={[
        'Instructors',
        'Courses',
        'CourseOfferings',
        'CourseOfferingInstructors',
        'ClassSchedules',
      ]}
    />
  );
}

