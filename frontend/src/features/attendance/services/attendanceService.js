import apiClient from '../../../services/apiClient';

export async function getAttendanceSessions() {
  const response = await apiClient.get('/attendance-sessions');
  return response.data;
}

