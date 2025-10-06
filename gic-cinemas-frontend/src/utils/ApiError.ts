// src/utils/apiError.ts
export interface ApiError {
    status?: number;
    error?: string;
    messages?: { field: string; message: string; severity: string }[];
}

export const parseApiError = (error: any): string => {
    if (!error) return 'Unknown error occurred';

    // Axios error with response
    if (error.response?.data) {
        const data: ApiError = error.response.data;
        if (data.messages && Array.isArray(data.messages)) {
            return data.messages.map(m => m.message).join('\n');
        }
        if (data.error) return data.error;
    }

    // Fallback: error.message
    return error.message || 'An unexpected error occurred';
};
