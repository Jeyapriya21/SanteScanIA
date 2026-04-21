import axios from 'axios';

const API_URL = 'https://localhost:7009/api'; // Vérifie le port de ton API .NET

export interface AnalysisResponse {
  id: string;
  status: string;
  summary: string;
}

export const analysisService = {
  // Envoi du fichier au workflow backend
  uploadAnalysis: async (file: File, userId?: string): Promise<AnalysisResponse> => {
    const formData = new FormData();
    formData.append('file', file);
    
    const url = userId ? `${API_URL}/analyses/upload?userId=${userId}` : `${API_URL}/analyses/upload`;
    
    const response = await axios.post<AnalysisResponse>(url, formData, {
      headers: { 'Content-Type': 'multipart/form-data' }
    });
    return response.data;
  }
};