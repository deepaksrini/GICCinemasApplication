import { createSlice, PayloadAction } from '@reduxjs/toolkit';
import { RootState } from '../../app/store';

// Pre-booking selection structure
export interface BookingSelection {
    movieId: string;
    selectedSeats: string[];
    blockedSeats: string[]; 
    bookedSeats: string[];    
    bookedTicket: number;  
}

export interface SeatSelectionState {
    selection: BookingSelection | null;
    bookingId: string | null; // Final booking ID
    loading: boolean;
    error: string | null;
}

const initialState: SeatSelectionState = {
    selection: null,
    bookingId: null,
    loading: false,
    error: null,
};

const bookingSlice = createSlice({
    name: 'booking',
    initialState,
    reducers: {
        // --- SEAT SELECTION (PRE-RESERVATION) ---
        selectSeatsRequest: (
            state,
            action: PayloadAction<{ movieId: string; numberOfSeats: number; startSeat?: string }>
        ) => {
            state.loading = true;
            state.error = null;
            state.selection = null; // Clear previous selection
            state.bookingId = null; // Clear previous booking
        },
        selectSeatsSuccess: (state, action: PayloadAction<BookingSelection>) => {
            state.loading = false;
            state.selection = action.payload;
            state.error = null;
        },
        selectSeatsFailure: (state, action: PayloadAction<string>) => {
            state.loading = false;
            state.error = action.payload;
            state.selection = null;
        },
        clearSelection: (state) => {
            state.selection = null;
            state.error = null;
        },

        // --- SEAT BOOKING (CONFIRMATION) ---
        bookSeatsRequest: (state, action: PayloadAction<{ movieId: string; seatNumbers: string[] }>) => {
            state.loading = true;
            state.error = null;
        },
        bookSeatsSuccess: (
            state,
            action: PayloadAction<{ bookingId: string; bookedSeats: string[]; movieId: string }>
        ) => {
            state.loading = false;
            state.bookingId = action.payload.bookingId;

            if (state.selection) {
                state.selection.bookedSeats = action.payload.bookedSeats;
                state.selection.bookedTicket = action.payload.bookedSeats.length;
            }

            state.error = null;
        },
        bookSeatsFailure: (state, action: PayloadAction<string>) => {
            state.loading = false;
            state.error = action.payload;
        },
        clearError: (state) => {
            state.error = null;
        }

    },
});

export const {
    selectSeatsRequest,
    selectSeatsSuccess,
    selectSeatsFailure,
    clearSelection,
    bookSeatsRequest,
    bookSeatsSuccess,
    bookSeatsFailure,
    clearError
} = bookingSlice.actions;

// Selector for the full booking state
export const selectBookingState = (state: RootState) => state.booking;

export default bookingSlice.reducer;
