import { all } from 'redux-saga/effects';
import { movieSaga } from '../features/movie/movieSaga';
import { bookingSaga } from '../features/booking/bookingSaga';

export default function* rootSaga() {
  yield all([
    movieSaga(),
    bookingSaga(),
  ]);
}
