import ModulePlaceholderPage from '../../../components/common/ModulePlaceholderPage';

export default function AttendancePage() {
  return (
    <ModulePlaceholderPage
      title="Attendance Management"
      subtitle="Manage attendance sessions, student marking, audit-tracked corrections, and reports."
      owner="Member 5"
      branch="feature/attendance"
      tables={['AttendanceSessions', 'AttendanceRecords', 'AttendanceChanges']}
    />
  );
}

