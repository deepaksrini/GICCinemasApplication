import axios from './../../config/api'; 
// --- TYPES ---
export interface CreateMovieRequest {
    title: string;
    rows: number;
    seatsPerRow: number;
}

export interface CreateMovieResponse {
    movieId: string;
    title: string;
    totalSeats: number;
}

// --- API FUNCTION ---
/**
 * Create a new movie with seating arrangement.
 * Uses the global axios instance which handles errors automatically.
 * @param data - Movie details (title, rows, seatsPerRow)
 * @returns Promise resolving to CreateMovieResponse
 */
export const createMovie = (data: CreateMovieRequest) =>
    axios.post<CreateMovieResponse>('/movie', data);
