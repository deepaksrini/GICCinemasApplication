import React, {useState, useCallback } from 'react';
import { useNavigate } from 'react-router-dom';
import { useSelector } from 'react-redux';
import { RootState } from './../app/store';
import CustomModal from './CustomModal';

const MainMenu: React.FC = () => {
    const navigate = useNavigate();

    const { movieId, title, rows, columns, seats } = useSelector(
        (state: RootState) => state.movie
    );
    const [showExitModal, setShowExitModal] = useState(false);
    const totalSeats = rows * columns;
    const bookedSeatsCount = seats ? seats.filter(s => s.status === 'booked').length : 0;
    const availableSeats = totalSeats - bookedSeatsCount;

    // Use useCallback for stable navigation handlers
    const handleBookClick = useCallback(() => {
        if (movieId) {
            navigate(`/seat`);
        }
    }, [navigate, movieId]);

    const handleCheckBookingClick = useCallback(() => {
        navigate('/history');
    }, [navigate]);

    const handleExitClick = useCallback(() => {
        // Navigate to the movie creation/setup screen
        navigate('/');
    }, [navigate]);


    // 2. Guard: If no movie is loaded/set up, show a loading or redirect prompt
    if (!movieId) {
        return (
            <div className="max-w-md mx-auto text-center p-8 bg-yellow-100 text-yellow-800 rounded-xl shadow-lg border border-yellow-300">
                <p className="font-semibold mb-3">Movie not yet defined.</p>
                <p>Please navigate back to the setup screen.</p>
                <button
                    onClick={handleExitClick}
                    className="mt-4 px-4 py-2 bg-yellow-500 text-white rounded-lg hover:bg-yellow-600 transition"
                >
                    Go to Setup
                </button>
            </div>
        );
    }

    return (
        <div className="max-w-lg mx-auto text-center bg-white rounded-2xl shadow-2xl p-8 border border-gray-100 font-inter">
            <h1 className="text-3xl font-extrabold text-blue-700 mb-3">Welcome to GIC Cinemas</h1>
            <h2 className="text-xl font-semibold text-gray-800 mb-6 border-b pb-4">
                Now Showing: <span className="text-blue-600">{title}</span>
            </h2>

            <div className="space-y-4">
                <div className="text-md font-medium text-gray-700 p-3 bg-gray-50 rounded-lg border">
                    <p>Total Seats: <span className="font-bold">{totalSeats}</span></p>
                    <p>Available Seats: <span className="font-bold text-green-600">{availableSeats}</span></p>
                </div>

                <button
                    onClick={handleBookClick}
                    disabled={availableSeats === 0}
                    className={`w-full py-3 rounded-xl font-bold transition duration-200 shadow-md transform hover:scale-[1.01] ${availableSeats > 0 ? 'bg-green-600 text-white hover:bg-green-700' : 'bg-gray-300 text-gray-500 cursor-not-allowed'
                        }`}
                >
                    🎟️ Book Tickets for {title} ({availableSeats} seats available)
                </button>

                <button
                    onClick={handleCheckBookingClick}
                    className="w-full bg-blue-600 text-white py-3 rounded-xl font-bold hover:bg-blue-700 transition duration-200 shadow-md transform hover:scale-[1.01]"
                >
                    🔍 Check Booking Status
                </button>

                <button
                    onClick={() => setShowExitModal(true)}
                    className="w-full bg-gray-400 text-white py-3 rounded-xl font-bold hover:bg-gray-500 transition duration-200 shadow-md transform hover:scale-[1.01]"
                >
                    🚪 Exit
                </button>

                <CustomModal
                    isOpen={showExitModal}
                    title="Goodbye!"
                    message="Thank you for using GIC Cinemas system. Bye!"
                    onClose={() => setShowExitModal(false)}
                    onAction={() => {
                        setShowExitModal(false);
                    }}
                    actionLabel="OK"
                />

            </div>
        </div>
    );
};

export default MainMenu;
