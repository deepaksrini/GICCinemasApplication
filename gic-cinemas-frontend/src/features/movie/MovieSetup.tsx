import React, { useState, useCallback, useEffect, FormEvent } from 'react';
import { useDispatch, useSelector } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import { createMovieRequest } from '../../features/movie/movieSlice';
import { RootState } from './../../app/store';

// Define the shape of the form data for better type safety
interface FormData {
    title: string;
    rows: number;
    columns: number;
}

const MovieSetup: React.FC = () => {
    const dispatch = useDispatch();
    const navigate = useNavigate();
    
    // Extract state properties directly from the slice
    const { movieId, loading, error } = useSelector((state: RootState) => state.movie);

    // Local state for controlled inputs
    const [formData, setFormData] = useState<FormData>({
        title: '',
        rows: 0,
        columns: 0,
    });

    const handleChange = useCallback((e: React.ChangeEvent<HTMLInputElement>) => {
        const { name, value, type } = e.target;
        setFormData(prev => ({
            ...prev,
            [name]: type === 'number' ? Number(value) : value,
        }));
    }, []);

    const handleSubmit = useCallback((e: FormEvent) => {
        e.preventDefault();
        const { title, rows, columns } = formData;
        
        // Dispatch the request action to the saga
        dispatch(createMovieRequest({ title, rows, columns }));
    }, [dispatch, formData]);

    // ✅ FIX: Navigate after successful creation to the /menu route
    useEffect(() => {
        if (movieId) {
            // The movie is created and its ID is in the Redux store.
            // Navigate to the Main Menu route, which is '/menu' in App.tsx.
            navigate('/menu');
        }
    }, [movieId, navigate]);

    return (
        <div className="flex items-center justify-center min-h-[80vh] font-inter">
            <div className="w-full max-w-lg bg-white rounded-3xl shadow-2xl p-8 border border-gray-100">
                <h2 className="text-3xl font-extrabold text-gray-900 mb-6 text-center">Setup New Screening</h2>
                
                <form onSubmit={handleSubmit} className="space-y-6">
                    <div>
                        <label htmlFor="title" className="block text-sm font-medium text-gray-700 mb-1">Movie Title</label>
                        <input 
                            name="title" 
                            id="title"
                            placeholder="e.g., Inception" 
                            type="text"
                            value={formData.title}
                            onChange={handleChange}
                            className="w-full border border-gray-300 px-4 py-2 rounded-xl focus:ring-blue-500 focus:border-blue-500 transition duration-150" 
                            required 
                            disabled={loading}
                        />
                    </div>

                    <div className="grid grid-cols-2 gap-4">
                        <div>
                            <label htmlFor="rows" className="block text-sm font-medium text-gray-700 mb-1">Number of Rows</label>
                            <input 
                                name="rows" 
                                id="rows"
                                placeholder="e.g., 8" 
                                type="number" 
                                value={formData.rows || ''}
                                onChange={handleChange}
                                className="w-full border border-gray-300 px-4 py-2 rounded-xl focus:ring-blue-500 focus:border-blue-500 transition duration-150" 
                                required 
                                min="1"
                                disabled={loading}
                            />
                        </div>
                        <div>
                            <label htmlFor="columns" className="block text-sm font-medium text-gray-700 mb-1">Seats per Row</label>
                            <input 
                                name="columns" 
                                id="columns"
                                placeholder="e.g., 10" 
                                type="number" 
                                value={formData.columns || ''}
                                onChange={handleChange}
                                className="w-full border border-gray-300 px-4 py-2 rounded-xl focus:ring-blue-500 focus:border-blue-500 transition duration-150" 
                                required 
                                min="1"
                                disabled={loading}
                            />
                        </div>
                    </div>

                    <button 
                        type="submit" 
                        className={`w-full py-3 rounded-xl font-bold transition duration-200 shadow-lg transform hover:scale-[1.01] ${
                            loading ? 'bg-blue-300 cursor-not-allowed' : 'bg-blue-600 text-white hover:bg-blue-700'
                        }`}
                        disabled={loading}
                    >
                        {loading ? (
                            <div className="flex items-center justify-center">
                                <svg className="animate-spin -ml-1 mr-3 h-5 w-5 text-white" xmlns="http://www.w3.org/2000/svg" fill="none" viewBox="0 0 24 24">
                                    <circle className="opacity-25" cx="12" cy="12" r="10" stroke="currentColor" strokeWidth="4"></circle>
                                    <path className="opacity-75" fill="currentColor" d="M4 12a8 8 0 018-8V0C5.373 0 0 5.373 0 12h4zm2 5.291A7.962 7.962 0 014 12H0c0 3.042 1.135 5.824 3 7.938l3-2.647z"></path>
                                </svg>
                                Creating...
                            </div>
                        ) : "Create Movie & Go to Menu"}
                    </button>
                </form>

                {error && (
                    <div className="text-red-500 mt-4 p-3 bg-red-50 border border-red-200 rounded-lg text-sm text-center">
                        <span className="font-semibold">Error:</span> {error}
                    </div>
                )}
            </div>
        </div>
    );
};

export default MovieSetup;
