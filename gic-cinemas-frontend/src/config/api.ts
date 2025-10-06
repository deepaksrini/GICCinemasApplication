import axios from 'axios';

const api = axios.create({
  baseURL: 'http://localhost:5000/api/',
  headers: {
    'Content-Type': 'application/json',
  },
});

api.interceptors.response.use(
    (response) => response, // directly return data
    (error) => {
        if (error.response && error.response.data) {
            const data = error.response.data;
            // Map FluentValidation or API messages into single string
            if (data.messages && Array.isArray(data.messages)) {
                const messages = data.messages.map((m: any) => m.message).join(', ');
                return Promise.reject(new Error(messages));
            }
            return Promise.reject(new Error(data.error || 'Unknown error occurred'));
        }
        return Promise.reject(new Error(error.message || 'Network error'));
    }
);

export default api;
