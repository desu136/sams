import apiClient from '../../../services/apiClient';

export async function getColleges() {
  const response = await apiClient.get('/colleges');
  return response.data;
}

