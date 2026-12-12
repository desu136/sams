import apiClient from './apiClient';

export async function getApiHealth() {
  const response = await apiClient.get('/health');
  return response.data;
}

