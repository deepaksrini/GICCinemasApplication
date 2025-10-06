import React, { useState } from 'react';
import axios from './../../config/api'
import SeatMap from '../../components/SeatMap';
import { useNavigate } from "react-router-dom";

interface BookingDetails {
  bookingId: string;
  movieId: string;
  movieName: string;
  rows: number;
  columns: number;
  currentBookingSeats: string[];
  allBookedSeats: string[];
  status: string;
}

const BookingHistory: React.FC = () => {
  
  const navigate = useNavigate();
  const [bookingId, setBookingId] = useState('');
  const [booking, setBooking] = useState<BookingDetails | null>(null);
  const [error, setError] = useState('');

  const handleSearch = async () => {
    if (!bookingId.trim()) return;

    try {
      const res = await axios.get<BookingDetails>(`booking/${bookingId}`);
      setBooking(res.data);
      setError('');
    } catch (err: any) {
      setError(err.response?.data?.message || 'Booking not found');
      setBooking(null);
    }
  };

  return (
    <div className="space-y-4">
      <h2 className="text-xl font-bold">Check Booking</h2>

      <div className="flex items-center space-x-2">
        <input
          type="text"
          placeholder="Enter Booking ID (e.g., A001)"
          value={bookingId}
          onChange={(e) => setBookingId(e.target.value.toUpperCase())}
          className="border px-2 py-1 rounded w-48"
        />
        <button
          className="bg-blue-500 text-white px-3 py-1 rounded"
          onClick={handleSearch}
        >
          Search
        </button>
      </div>
       <button
          onClick={() => navigate("/")}
          className="mt-6 px-6 py-2 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700"
        >
          Back to Home
        </button>

      {error && <div className="text-red-600">{error}</div>}

      {booking && (
        <div>
          <div className="mb-2 font-semibold">
            Booking ID: {booking.bookingId} <br />
            Movie: {booking.movieName} <br />
            Status: {booking.status}
          </div>

          <SeatMap
            rows={booking.rows}
            columns={booking.columns}
            bookedSeats={booking.allBookedSeats}
            selectedSeats={booking.currentBookingSeats}
          />
        </div>
      )}
    </div>
  );
};

export default BookingHistory;