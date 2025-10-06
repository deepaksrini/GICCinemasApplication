import { createSlice, PayloadAction } from '@reduxjs/toolkit';

// Seat structure used in client and saga
export interface Seat {
    row: string; // e.g., 'A', 'B'
    column: number; // e.g., 1, 2, 3
    status: 'available' | 'booked' | 'blocked'; // Added 'blocked'
}

export interface MovieState {
    movieId: string | null;
    title: string;
    rows: number;
    columns: number;
    seats: Seat[];
    loading: boolean;
    error: string | null;
}

const initialState: MovieState = {
    movieId: null,
    title: '',
    rows: 0,
    columns: 0,
    seats: [],
    loading: false,
    error: null,
};

const movieSlice = createSlice({
    name: 'movie',
    initialState,
    reducers: {
        // --- Movie creation ---
        createMovieRequest: (state, action: PayloadAction<{ title: string; rows: number; columns: number }>) => {
            state.loading = true;
            state.error = null;
        },
        createMovieSuccess: (state, action: PayloadAction<MovieState>) => {
            state.loading = false;
            state.error = null;
            state.movieId = action.payload.movieId;
            state.title = action.payload.title;
            state.rows = action.payload.rows;
            state.columns = action.payload.columns;
            state.seats = action.payload.seats;
        },
        createMovieFailure: (state, action: PayloadAction<string>) => {
            state.loading = false;
            state.error = action.payload;
            state.movieId = null;
        },
        markSeatsBooked: (state, action: PayloadAction<string[]>) => {
            const bookedSeatIds = new Set(action.payload);
            state.seats = state.seats.map(seat => {
                const paddedId = `${seat.row}${seat.column.toString().padStart(2, '0')}`;
                const unpaddedId = `${seat.row}${seat.column}`;
                if (bookedSeatIds.has(paddedId) || bookedSeatIds.has(unpaddedId)) {
                    return { ...seat, status: 'booked' };
                }
                return seat;
            });
        },

    },
});

export const {
    createMovieRequest,
    createMovieSuccess,
    createMovieFailure,
    markSeatsBooked
} = movieSlice.actions;

export default movieSlice.reducer;
