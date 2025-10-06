import React from "react";

interface SeatMapProps {
  rows: number;
  columns: number;
  bookedSeats: string[];
  blockedSeats?: string[];
  selectedSeats?: string[];
  onSeatClick?: (seatId: string) => void;
}

const SeatMap: React.FC<SeatMapProps> = ({
  rows,
  columns,
  bookedSeats,
  blockedSeats = [],
  selectedSeats = [],
  onSeatClick,
}) => {
  // Row labels: Z (nearest to screen) → A (farthest)
  const rowLabels = Array.from({ length: rows }, (_, i) =>
    String.fromCharCode(65 + i)
  ).reverse();

  const colLabels = Array.from({ length: columns }, (_, i) =>
    (i + 1).toString().padStart(2, "0")
  );

  const normalizeSeatId = (seatId: string) => {
    const row = seatId.charAt(0).toUpperCase();
    const col = seatId.slice(1).padStart(2, "0");
    return `${row}${col}`;
  };

  const isBooked = (seat: string) =>
    bookedSeats.some((bs) => normalizeSeatId(bs) === normalizeSeatId(seat));
  const isSelected = (seat: string) =>
    selectedSeats.some((ss) => normalizeSeatId(ss) === normalizeSeatId(seat));
  const isBlocked = (seat: string) =>
    blockedSeats.some((bs) => normalizeSeatId(bs) === normalizeSeatId(seat));

  const getSeatStatus = (seatId: string) => {
    if (isSelected(seatId))
      return {
        symbol: "o",
        colorClass: "bg-blue-500 text-white ring-2 ring-blue-700",
        status: "selected",
      };
    if (isBooked(seatId))
      return {
        symbol: "#",
        colorClass: "bg-red-500 text-white cursor-not-allowed opacity-70",
        status: "booked",
      };
    if (isBlocked(seatId))
      return {
        symbol: "x",
        colorClass:
          "bg-yellow-400 text-gray-800 cursor-not-allowed ring-1 ring-yellow-600",
        status: "blocked",
      };
    return {
      symbol: ".",
      colorClass:
        "bg-white text-gray-800 border border-gray-300 hover:bg-gray-100 cursor-pointer transition",
      status: "available",
    };
  };

  return (
    <div className="flex flex-col items-center mt-4">
      {/* Screen at top */}
      <div className="bg-gray-800 h-3 w-3/4 rounded-b-lg shadow-inner text-center text-xs text-white mb-2">
        SCREEN
      </div>
      <div className="mb-4 text-gray-700 text-sm font-medium">
        👆 Screen this way (Z nearest)
      </div>

      {/* Seat layout */}
      <div className="flex flex-col items-center p-4 bg-gray-50 rounded-lg shadow-inner">
        {rowLabels.map((row) => (
          <div key={row} className="flex justify-center gap-1 mb-1">
            <div className="w-6 h-6 flex items-center justify-center font-bold text-sm text-gray-600 mr-2">
              {row}
            </div>

            {colLabels.map((col) => {
              const seatId = `${row}${col}`;
              const { symbol, colorClass, status } = getSeatStatus(seatId);
              const clickable = status === "available" || status === "selected";

              return (
                <button
                  key={seatId}
                  onClick={() => clickable && onSeatClick?.(seatId)}
                  className={`w-6 h-6 flex items-center justify-center rounded text-xs font-semibold transform hover:scale-105 ${colorClass}`}
                  title={`${seatId} (${status})`}
                  disabled={!clickable}
                >
                  {symbol}
                </button>
              );
            })}

            <div className="w-6 h-6 flex items-center justify-center font-bold text-sm text-gray-600 ml-2">
              {row}
            </div>
          </div>
        ))}

        {/* Column numbers at bottom */}
        <div className="flex justify-center gap-1 mt-2">
          <div className="w-6 h-6 mr-2"></div>
          {colLabels.map((col) => (
            <div
              key={col}
              className="w-6 h-6 flex items-center justify-center text-xs font-semibold text-gray-600"
            >
              {col}
            </div>
          ))}
          <div className="w-6 h-6 ml-2"></div>
        </div>
      </div>

      {/* Legend */}
      <div className="flex gap-4 mt-6 text-sm text-gray-700 p-2 bg-gray-100 rounded-lg shadow-sm">
        <div className="flex items-center gap-1">
          <div className="w-4 h-4 bg-white border border-gray-300 rounded"></div>
          <span>Available (.)</span>
        </div>
        <div className="flex items-center gap-1">
          <div className="w-4 h-4 bg-blue-500 rounded"></div>
          <span>Selected (o)</span>
        </div>
        <div className="flex items-center gap-1">
          <div className="w-4 h-4 bg-yellow-400 rounded"></div>
          <span>Blocked (x)</span>
        </div>
        <div className="flex items-center gap-1">
          <div className="w-4 h-4 bg-red-500 rounded"></div>
          <span>Booked (#)</span>
        </div>
      </div>
    </div>
  );
};

export default SeatMap;
