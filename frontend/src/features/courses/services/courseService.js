import apiClient from '../../../services/apiClient';

export async function getCourses() {
  const response = await apiClient.get('/courses');
  return response.data;
}

