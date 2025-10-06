import React from "react";
import { useNavigate } from "react-router-dom";
import { useSelector } from "react-redux";
import { RootState } from "../../app/store";

const BookTicket: React.FC = () => {
  const navigate = useNavigate();
  const { title } = useSelector(
    (state: RootState) => state.movie
  );
  const { selection, bookingId } = useSelector(
    (state: RootState) => state.booking
  );

  return (
    <div className="flex flex-col items-center justify-center min-h-[80vh] bg-gray-50">
      <div className="bg-white shadow-xl rounded-3xl p-10 text-center w-[400px]">
        <h2 className="text-2xl font-bold text-green-600 mb-4">
          🎉 Successfully Booked Ticket!
        </h2>

        <p className="text-lg text-gray-800">
          Successfully reserved{" "}
          <span className="font-semibold">{selection?.bookedTicket || 0}</span>{" "}
          { title || "Movie"} tickets.
        </p>

        <p className="mt-2 text-gray-600">
          Booking ID: <span className="font-mono font-semibold">{bookingId}</span>
        </p>

        <button
          onClick={() => navigate("/")}
          className="mt-6 px-6 py-2 bg-blue-600 text-white font-semibold rounded-lg hover:bg-blue-700"
        >
          Back to Home
        </button>
      </div>
    </div>
  );
};

export default BookTicket;
