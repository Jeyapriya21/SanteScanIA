import React, { useState } from 'react';
import { Upload, Camera, CheckCircle, AlertCircle, Loader2 } from 'lucide-react';
import { analysisService } from './services/api';
import type { AnalysisResponse } from './services/api';

const App: React.FC = () => {
  const [file, setFile] = useState<File | null>(null);
  const [result, setResult] = useState<AnalysisResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState<string | null>(null);

  const handleUpload = async (e: React.ChangeEvent<HTMLInputElement>) => {
    const selectedFile = e.target.files?.[0];
    if (!selectedFile) return;

    setFile(selectedFile);
    setLoading(true);
    setError(null);

    try {
      // Pour l'instant, on simule un utilisateur invité (userId non fourni)
      const data = await analysisService.uploadAnalysis(selectedFile);
      setResult(data);
    } catch (err) {
      setError("Erreur lors de l'analyse. Vérifiez qu'Ollama et Tesseract sont prêts.");
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="min-h-screen bg-slate-50 font-sans text-slate-900">
      {/* En-tête (Maquette) */}
      <header className="p-6 flex justify-between items-center bg-white border-b border-slate-200">
        <h1 className="text-2xl font-bold text-blue-600 tracking-tight">Santé Scan</h1>
        <button className="p-2 bg-slate-100 rounded-full hover:bg-slate-200 transition-colors">
          👤
        </button>
      </header>

      <main className="max-w-md mx-auto p-6 space-y-8">
        {/* Zone d'action centrale */}
        <section className="bg-white rounded-3xl shadow-xl p-8 text-center border border-slate-100">
          <div className="mb-6 flex justify-center">
            <div className="p-4 bg-blue-50 rounded-full text-blue-600">
              <Camera size={40} />
            </div>
          </div>
          
          <h2 className="text-xl font-bold mb-2">Scanner mon bilan</h2>
          <p className="text-slate-500 mb-8 text-sm">
            Importez vos résultats pour une analyse instantanée par IA.
          </p>

          <label className={`
            flex items-center justify-center gap-3 w-full py-4 px-6 rounded-2xl font-bold transition-all cursor-pointer
            ${loading ? 'bg-slate-200 text-slate-400' : 'bg-blue-600 text-white hover:bg-blue-700 shadow-lg shadow-blue-100'}
          `}>
            {loading ? <Loader2 className="animate-spin" /> : <Upload size={20} />}
            <span>{loading ? 'Analyse en cours...' : 'Choisir un document'}</span>
            <input type="file" className="hidden" onChange={handleUpload} disabled={loading} accept="image/*,.pdf" />
          </label>
        </section>

        {/* Résumé IA (La Bulle de la maquette) */}
        {result && (
          <section className={`
            p-6 rounded-2xl border-l-4 animate-in fade-in slide-in-from-bottom-4 duration-500
            ${result.status === 'Success' ? 'bg-green-50 border-green-500' : 'bg-orange-50 border-orange-500'}
          `}>
            <div className="flex items-start gap-3">
              {result.status === 'Success' ? 
                <CheckCircle className="text-green-600 shrink-0" size={24} /> : 
                <AlertCircle className="text-orange-600 shrink-0" size={24} />
              }
              <div>
                <h3 className="font-bold text-slate-800 mb-1">Résumé IA</h3>
                <p className="text-slate-700 text-sm leading-relaxed">
                  {result.summary}
                </p>
              </div>
            </div>
          </section>
        )}

        {/* Gestion d'erreur */}
        {error && (
          <div className="p-4 bg-red-50 text-red-700 rounded-xl text-sm flex gap-2">
            <AlertCircle size={18} /> {error}
          </div>
        )}
      </main>
    </div>
  );
};

export default App;