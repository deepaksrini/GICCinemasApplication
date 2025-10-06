# GIC Cinemas Frontend

A modern React TypeScript application for cinema ticket booking with Redux state management and elegant UI components.

## 🎬 Overview

The GIC Cinemas Frontend is a responsive web application that allows users to book movie tickets through an intuitive interface. Built with React 19 and TypeScript, it features real-time seat selection, booking management, and a clean, modern design using Tailwind CSS.

## 🚀 Features

### Core Functionality
- **Movie Setup**: Create and configure movies with seating arrangements
- **Interactive Seat Selection**: Visual seat map with real-time availability
- **Booking Management**: Complete booking workflow with confirmation
- **Booking History**: View past and current bookings
- **Responsive Design**: Optimized for desktop and mobile devices

### Technical Features
- **State Management**: Redux Toolkit with Redux Saga for side effects
- **TypeScript**: Full type safety and better development experience
- **Modern Routing**: React Router v7 for navigation
- **API Integration**: Axios with interceptors for backend communication
- **Testing**: Comprehensive testing setup with Jest and React Testing Library
- **Styling**: Tailwind CSS for utility-first styling

## 🛠 Technology Stack

### Core Technologies
- **React 19.2.0** - Latest React with improved features
- **TypeScript 4.9.5** - Type-safe JavaScript
- **React Router 7.9.3** - Client-side routing
- **Tailwind CSS 3.4.18** - Utility-first CSS framework

### State Management
- **Redux Toolkit 2.9.0** - Modern Redux with less boilerplate
- **Redux 5.0.1** - Predictable state container
- **React Redux 9.2.0** - React bindings for Redux
- **Redux Saga 1.3.0** - Side effect management

### API & HTTP
- **Axios 1.12.2** - Promise-based HTTP client
- **Custom API Configuration** - Centralized API management

### Testing
- **Jest** - JavaScript testing framework
- **React Testing Library 16.3.0** - Testing utilities for React
- **@testing-library/jest-dom 6.9.1** - Custom Jest matchers
- **@testing-library/user-event 13.5.0** - User interaction simulation

## 📁 Project Structure

```
src/
├── api/                    # API configuration and services
├── app/                    # Redux store configuration
│   ├── store.ts           # Store setup with middleware
│   └── rootSaga.ts        # Root saga configuration
├── components/            # Reusable UI components
│   ├── MainMenu.tsx       # Main navigation menu
│   ├── SeatMap.tsx        # Interactive seat map component
│   └── CustomModal.tsx    # Modal component
├── config/                # Application configuration
│   └── api.ts            # API endpoints and configuration
├── features/              # Feature-based modules
│   ├── movie/            # Movie-related features
│   │   ├── MovieSetup.tsx # Movie creation and setup
│   │   ├── movieSlice.ts # Movie state management
│   │   ├── movieSaga.ts  # Movie side effects
│   │   └── movieApi.ts   # Movie API calls
│   └── booking/          # Booking-related features
│       ├── SeatSelection.tsx    # Seat selection interface
│       ├── BookTicket.tsx       # Booking confirmation
│       ├── BookingHistory.tsx   # Booking history view
│       ├── bookingSlice.ts      # Booking state management
│       ├── bookingSaga.ts       # Booking side effects
│       └── bookingApi.ts        # Booking API calls
├── utils/                 # Utility functions and helpers
│   └── ApiError.ts       # Error handling utilities
├── App.tsx               # Main application component
├── index.tsx             # Application entry point
└── index.css             # Global styles and Tailwind imports
```

## 🔧 Installation & Setup

### Prerequisites
- **Node.js 18+** - JavaScript runtime
- **npm or yarn** - Package manager
- **GIC Cinemas Backend** - API server running on port 5000

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd gic-cinemas-frontend
   ```

2. **Install dependencies**
   ```bash
   npm install
   # or
   yarn install
   ```

3. **Environment Configuration**
   
   Create a `.env` file in the root directory:
   ```env
   REACT_APP_API_URL=http://localhost:5000/api
   REACT_APP_ENV=development
   ```

4. **Start the development server**
   ```bash
   npm start
   # or
   yarn start
   ```

5. **Access the application**
   
   Open [http://localhost:3000](http://localhost:3000) in your browser

## 🎮 Usage Guide

### 1. Movie Setup
- Navigate to the home page (`/`)
- Create a new movie with title, rows, and columns
- Configure the seating arrangement

### 2. Seat Selection
- Go to the seat selection page (`/seat`)
- View the interactive seat map
- Select available seats (highlighted in green)
- Avoid booked seats (shown in red)

### 3. Book Tickets
- After selecting seats, proceed to booking (`/book`)
- Confirm your selection
- Complete the booking process

### 4. Booking History
- View all your bookings at `/history`
- Check booking details and status

### 5. Main Menu
- Access navigation and features from `/menu`
- Quick access to all main functions

## 🧪 Testing

### Run Tests
```bash
# Run all tests
npm test

# Run tests in watch mode
npm run test:watch

# Run tests with coverage
npm run test:coverage
```

### Test Structure
- **Unit Tests**: Individual component testing
- **Integration Tests**: Feature workflow testing
- **API Tests**: Backend integration testing

### Writing Tests
```typescript
// Example test structure
import { render, screen, fireEvent } from '@testing-library/react';
import { Provider } from 'react-redux';
import { store } from '../app/store';
import SeatSelection from '../features/booking/SeatSelection';

test('renders seat selection component', () => {
  render(
    <Provider store={store}>
      <SeatSelection />
    </Provider>
  );
  
  expect(screen.getByText('Select Your Seats')).toBeInTheDocument();
});
```

## 🔧 Development

### Available Scripts

```bash
# Start development server
npm start

# Build for production
npm run build

# Run tests
npm test

# Eject from Create React App (irreversible)
npm run eject
```

### Code Style & Linting

The project follows React and TypeScript best practices:

- **Functional Components** with hooks
- **TypeScript interfaces** for type safety
- **Redux Toolkit** for state management
- **Custom hooks** for reusable logic
- **Error boundaries** for error handling

### API Integration

The application communicates with the backend through:

```typescript
// API configuration
const api = axios.create({
  baseURL: process.env.REACT_APP_API_URL || 'http://localhost:5000/api',
  timeout: 10000,
});

// Automatic token handling
api.interceptors.request.use(config => {
  const token = localStorage.getItem('authToken');
  if (token) {
    config.headers.Authorization = `Bearer ${token}`;
  }
  return config;
});
```

## 🎨 Styling & UI

### Tailwind CSS Configuration

The project uses Tailwind CSS for styling with custom configuration:

```javascript
// tailwind.config.js
module.exports = {
  content: ['./src/**/*.{js,jsx,ts,tsx}'],
  theme: {
    extend: {
      colors: {
        primary: '#1f2937',
        secondary: '#374151',
        accent: '#3b82f6',
      },
    },
  },
  plugins: [],
};
```

### Responsive Design

- **Mobile-first approach** with responsive breakpoints
- **Flexible layouts** using CSS Grid and Flexbox
- **Touch-friendly interfaces** for mobile devices

## 🚀 Deployment

### Production Build

```bash
# Create optimized production build
npm run build

# Serve build locally for testing
npx serve -s build
```

### Environment Variables

Production environment configuration:

```env
REACT_APP_API_URL=https://api.giccinemas.com/api
REACT_APP_ENV=production
```

### Development Tips

- Use **React Developer Tools** for debugging
- Enable **Redux DevTools** for state inspection
- Check **Network tab** for API issues
- Use **TypeScript strict mode** for better error catching

## 📈 Performance Optimization

- **Code Splitting**: Automatic route-based splitting
- **Lazy Loading**: Dynamic imports for heavy components
- **Memoization**: React.memo and useMemo for expensive operations
- **Bundle Analysis**: webpack-bundle-analyzer for optimization

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/amazing-feature`)
3. Commit your changes (`git commit -m 'Add amazing feature'`)
4. Push to the branch (`git push origin feature/amazing-feature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

**Built with ❤️ for GIC Cinemas**
