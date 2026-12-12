import apiClient from '../../../services/apiClient';

export async function getStudents() {
  const response = await apiClient.get('/students');
  return response.data;
}

