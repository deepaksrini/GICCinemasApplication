import { takeLatest, call, put, SagaReturnType } from 'redux-saga/effects';
import { selectSeats, confirmBooking } from './bookingApi';
import {
  selectSeatsRequest,
  selectSeatsSuccess,
  selectSeatsFailure,
  bookSeatsRequest,
  bookSeatsSuccess,
  bookSeatsFailure
} from './bookingSlice';
import { markSeatsBooked } from '../movie/movieSlice';

type SelectSeatsApiReturnType = SagaReturnType<typeof selectSeats>;

function* handleSelectSeats(
  action: ReturnType<typeof selectSeatsRequest>
): Generator<any, void, SelectSeatsApiReturnType> {
  try {
    const payload = action.payload;
    const res = yield call(selectSeats, payload);
    const bookingData = res.data;

    yield put(selectSeatsSuccess({
      movieId: payload.movieId,
      selectedSeats: bookingData.selectedSeats || [],
      blockedSeats: bookingData.blockedSeats || [],
      bookedSeats: bookingData.bookedSeats || [],
      bookedTicket : bookingData.selectedSeats.length
    }));

  } catch (err: any) {
    const errorMessage =
      err.response?.data?.messages?.[0]?.message ||
      err.message ||
      'Failed to select seats.';
    yield put(selectSeatsFailure(errorMessage));
  }
}

function* handleBookSeats(action: any): Generator<any, void, any> {
  try {
    const { movieId, seatNumbers } = action.payload;

    const res = yield call(confirmBooking, { movieId, seatNumbers });

    yield put(bookSeatsSuccess({
      bookingId: res.data.bookingId,
      bookedSeats: res.data.seatNumbers,  // the seats actually booked
      movieId: movieId
    }));
    yield put(markSeatsBooked(seatNumbers));
    // Call success callback if provided
    if (action.meta?.onSuccess) {
      action.meta.onSuccess();
    }
  } catch (err: any) {
    const errorMessage = err.message || 'Failed to confirm booking.';
    yield put(bookSeatsFailure(errorMessage));

    // Call error callback if provided
    if (action.meta?.onError) {
      action.meta.onError(errorMessage);
    }
  }
}


export function* bookingSaga() {
  yield takeLatest(selectSeatsRequest.type, handleSelectSeats);
  yield takeLatest(bookSeatsRequest.type, handleBookSeats);
}
