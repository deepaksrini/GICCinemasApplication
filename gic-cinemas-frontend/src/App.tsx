import React from 'react';
import { BrowserRouter as Router, Routes, Route } from 'react-router-dom';
import MovieSetup from './features/movie/MovieSetup';
import BookingHistory from './features/booking/BookingHistory';
import MainMenu from './components/MainMenu';
import SeatSelection from './features/booking/SeatSelection';
import BookTicket from './features/booking/BookTicket';

const App: React.FC = () => {
    return (
        <Router>
            <div className="min-h-screen bg-gray-100 p-6">
                <Routes>
                    {/* Path for Movie creation/setup */}
                    <Route path="/" element={<MovieSetup />} />
                    
                    {/* MainMenu: Now correctly without a redundant URL parameter, as it reads the ID from Redux. */}
                    <Route path="/menu" element={<MainMenu />} />
                    
                    {/* BookTickets: Must keep the ID in the URL as it's a specific action. */}
                    <Route path="/seat" element={<SeatSelection />} />
                    <Route path="/book" element={<BookTicket />} />
                    
                    {/* BookingHistory is a global view */}
                    <Route path="/history" element={<BookingHistory />} />
                </Routes>
            </div>
        </Router>
    );
};

export default App;
