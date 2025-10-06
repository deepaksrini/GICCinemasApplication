import axios from './../../config/api'; // Your custom axios instance

// --- TYPES ---
export interface MovieDetails {
    movieId: string;
    title: string;
    rows: number;
    columns: number;
    // bookedSeats are retrieved separately or handled by the store
}

export interface BookingSelectionResponse {
    selectedSeats: string[]; // e.g., ['A01', 'A02']
    blockedSeats: string[];  // temporarily blocked seats by other users
    bookedSeats: string[];   // permanently booked seats
    expiry: string;          // reservation expiry
}

export interface BookingConfirmationResponse {
    bookingId: string;
}

export interface BookingDetailsResponse {
    bookingId: string;
    movieId: string;
    seatNumbers: string[];
    status: 'Booked' | 'Cancelled' | 'Expired';
    bookedAt: string; // ISO timestamp
}

// --- API FUNCTIONS ---

/**
 * Request seat selection (temporary block)
 * Optional startSeat can be provided, e.g., 'B03'
 */
export const selectSeats = (data: {
    movieId: string;
    numberOfSeats: number;
    startSeat?: string;
}) =>
    axios.post<BookingSelectionResponse>('booking/select-seats', data);

/**
 * Confirm the booking
 */
export const confirmBooking = (data: {
    movieId: string;
    seatNumbers: string[];
}) =>
    axios.post<BookingConfirmationResponse>('booking/book-tickets', data);

/**
 * Get booking details by bookingId
 */
export const checkBooking = (bookingId: string) =>
    axios.get<BookingDetailsResponse>(`booking/${bookingId}`);
