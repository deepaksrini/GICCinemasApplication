import React, { useEffect, useState } from 'react';

interface CustomModalProps {
    isOpen: boolean;
    title: string;
    message: string;
    onClose: () => void;
    onAction?: () => void;
    actionLabel?: string;
}

const CustomModal: React.FC<CustomModalProps> = ({
    isOpen,
    title,
    message,
    onClose,
    onAction,
    actionLabel = 'Confirm',
}) => {
    const [visible, setVisible] = useState(false);

    // Handle fade-in/out
    useEffect(() => {
        if (isOpen) setVisible(true);
        else {
            const timer = setTimeout(() => setVisible(false), 300); // match transition duration
            return () => clearTimeout(timer);
        }
    }, [isOpen]);

    if (!visible) return null;

    const isError = title.toLowerCase().includes('error') || title.toLowerCase().includes('issue');

    return (
        <div
            className={`fixed inset-0 z-50 flex items-center justify-center p-4 transition-opacity duration-300 ${
                isOpen ? 'opacity-100' : 'opacity-0 pointer-events-none'
            }`}
        >
            {/* Backdrop */}
            <div
                className="absolute inset-0 bg-gray-900 bg-opacity-75"
                onClick={onClose}
            ></div>

            {/* Modal Content */}
            <div
                className={`bg-white p-6 rounded-xl shadow-2xl max-w-sm w-full text-center relative transform transition-transform duration-300 ${
                    isOpen ? 'scale-100' : 'scale-95'
                }`}
                onClick={(e) => e.stopPropagation()} // prevent backdrop click
            >
                {/* Close Button */}
                <button
                    onClick={onClose}
                    className="absolute top-3 right-3 text-gray-400 hover:text-gray-600 transition"
                    aria-label="Close modal"
                >
                    <svg
                        xmlns="http://www.w3.org/2000/svg"
                        className="h-6 w-6"
                        fill="none"
                        viewBox="0 0 24 24"
                        stroke="currentColor"
                        strokeWidth={2}
                    >
                        <path strokeLinecap="round" strokeLinejoin="round" d="M6 18L18 6M6 6l12 12" />
                    </svg>
                </button>

                <h4 className={`text-2xl font-bold mb-3 ${isError ? 'text-red-600' : 'text-blue-600'}`}>
                    {title}
                </h4>
                <p className="mb-6 text-gray-700">{message}</p>

                <div className="flex justify-center space-x-4">
                    {onAction && (
                        <button
                            onClick={onAction}
                            className="bg-blue-600 text-white px-5 py-2 rounded-lg font-semibold hover:bg-blue-700 transition shadow-md"
                        >
                            {actionLabel}
                        </button>
                    )}
                    <button
                        onClick={onClose}
                        className="bg-gray-200 text-gray-800 px-5 py-2 rounded-lg font-semibold hover:bg-gray-300 transition shadow-md"
                    >
                        {onAction ? 'Cancel' : 'Close'}
                    </button>
                </div>
            </div>
        </div>
    );
};

export default CustomModal;
