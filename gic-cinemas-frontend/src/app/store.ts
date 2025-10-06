import { configureStore } from '@reduxjs/toolkit';
import createSagaMiddleware from 'redux-saga';
import movieReducer from './../features/movie/movieSlice';
import bookingReducer from './../features/booking/bookingSlice';
import { movieSaga } from './../features/movie/movieSaga';
import { bookingSaga } from './../features/booking/bookingSaga';

const sagaMiddleware = createSagaMiddleware();

export const store = configureStore({
  reducer: {
    movie: movieReducer,
    booking: bookingReducer, 
  },
  middleware: (getDefaultMiddleware) => getDefaultMiddleware({ thunk: false }).concat(sagaMiddleware),
});

sagaMiddleware.run(movieSaga);
sagaMiddleware.run(bookingSaga);

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;
