import React, { useState, useEffect, useCallback } from 'react';
import { useSelector, useDispatch } from 'react-redux';
import { useNavigate } from 'react-router-dom';
import SeatMap from '../../components/SeatMap';
import CustomModal from '../../components/CustomModal';
import { RootState, AppDispatch } from '../../app/store';
import { clearError, selectSeatsRequest } from '../../features/booking/bookingSlice';

const SeatSelection: React.FC = () => {
  const dispatch = useDispatch<AppDispatch>();
  const navigate = useNavigate();

  // Movie info from Redux
  const { movieId, title, rows, columns } = useSelector((state: RootState) => state.movie);

  // Booking state from Redux
  const { selection, loading, error } = useSelector((state: RootState) => state.booking);

  // Local state
  const [ticketCount, setTicketCount] = useState<number>(1);
  const [hasCheckedAvailability, setHasCheckedAvailability] = useState(false);
  const [startSeat, setStartSeat] = useState<string>(''); // optional
  const [showErrorModal, setShowErrorModal] = useState<string | null>(null);

  // Redirect if no movie
  useEffect(() => {
    if (!movieId) navigate('/');
  }, [movieId, navigate]);

  // Refresh seats from backend
  const handleRefresh = useCallback(() => {
    if (!movieId) return;

    if (ticketCount < 1) {
      setShowErrorModal('Please select at least 1 ticket.');
      return;
    }

    setHasCheckedAvailability(true);

    dispatch(selectSeatsRequest({
      movieId,
      numberOfSeats: ticketCount,
      startSeat: startSeat || undefined
    }));
  }, [dispatch, movieId, ticketCount, startSeat]);

  // Confirm selection
  const handleConfirm = useCallback(() => {
    if (!movieId || !selection) return;

    if (selection.selectedSeats.length !== ticketCount) {
      setShowErrorModal(`Please select exactly ${ticketCount} seats before confirming.`);
      return;
    }

    dispatch({
      type: 'booking/bookSeatsRequest',
      payload: {
        movieId,
        seatNumbers: selection.selectedSeats,
      },
      meta: {
        onSuccess: () => {
          navigate(`/book`);
        },
        onError: (message: string) => {
          setShowErrorModal(message);
        },
      },
    } as any); // TS ignore for meta
  }, [selection, ticketCount, navigate, movieId, dispatch]);
  // Seats from Redux
  const selectedSeats = selection?.selectedSeats || [];
  const bookedSeatIds = selection?.bookedSeats || [];
  const blockedSeatIds = selection?.blockedSeats || [];

  return (
    <div className="p-6 bg-white rounded-3xl shadow-xl border border-gray-100 max-w-3xl mx-auto">
      <CustomModal
        isOpen={!!showErrorModal || !!error}
        title="Seat Selection Issue"
        message={showErrorModal || error || ''}
        onClose={() => {
          setShowErrorModal(null);
          dispatch(clearError());
        }}
      />
      <h3 className="text-2xl font-bold text-gray-800 text-center mb-6">
        Select Seats for {title}
      </h3>

      <div className="mb-4 flex justify-center gap-4 items-center">
        <label className="font-medium text-gray-700">Number of Tickets:</label>
        <input
          type="number"
          min={1}
          max={rows * columns - bookedSeatIds.length - blockedSeatIds.length}
          value={ticketCount}
          onChange={e => setTicketCount(Number(e.target.value))}
          className="w-20 border border-gray-300 rounded px-2 py-1"
        />

        <label className="font-medium text-gray-700">Start Seat (optional):</label>
        <input
          type="text"
          placeholder="e.g., A01"
          value={startSeat}
          onChange={e => setStartSeat(e.target.value.toUpperCase())}
          className="w-20 border border-gray-300 rounded px-2 py-1"
        />

        <button
          onClick={handleRefresh}
          className="px-4 py-2 bg-blue-600 text-white rounded-xl font-semibold hover:bg-blue-700 transition"
          disabled={loading}
        >
          Check Availability
        </button>
      </div>


      {hasCheckedAvailability && (
        <SeatMap
          rows={rows}
          columns={columns}
          bookedSeats={bookedSeatIds}
          blockedSeats={blockedSeatIds}
          selectedSeats={selectedSeats}
        />
      )}


      <div className="mt-6 p-4 border-t border-gray-200">
        {hasCheckedAvailability &&
          (<div className="flex justify-between items-center mb-4">
            <p className="text-md font-semibold text-gray-700">
              Selected: <span className="text-blue-600 font-extrabold">{selectedSeats.length}</span>
              {selectedSeats.length > 0 &&
                <span className="ml-2 text-sm text-gray-500">({selectedSeats.join(', ')})</span>
              }
            </p>
            <p className="text-md font-semibold text-gray-700">
              Required: <span className="font-extrabold text-blue-600">{ticketCount}</span>
            </p>
          </div>
          )}
        <button
          onClick={handleConfirm}
          className="w-full bg-green-600 text-white px-6 py-3 rounded-xl font-bold text-lg hover:bg-green-700 transition duration-200 shadow-lg disabled:opacity-50"
          disabled={!hasCheckedAvailability || selectedSeats.length !== ticketCount || loading}
        >
          Confirm Booking
        </button>
      </div>
    </div>
  );
};

export default SeatSelection;
