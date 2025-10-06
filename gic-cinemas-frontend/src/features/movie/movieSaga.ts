import { takeLatest, put, call, SagaReturnType } from 'redux-saga/effects';
import { AxiosResponse } from 'axios';
import { createMovieRequest, createMovieSuccess, createMovieFailure, MovieState, Seat } from './movieSlice';
import { createMovie, CreateMovieResponse } from './movieApi'; // Import the dedicated API function

// Helper function to build the initial seat map for client state
function buildSeats(rows: number, columns: number): Seat[] {
    const seats: Seat[] = [];
    for (let r = 0; r < rows; r++) {
        const rowChar = String.fromCharCode(65 + r); // A, B, C...
        for (let c = 1; c <= columns; c++) {
            seats.push({ row: rowChar, column: c, status: 'available' });
        }
    }
    return seats;
}

// Define the return type of the API call using SagaReturnType for safety
type CreateMovieApiReturnType = SagaReturnType<typeof createMovie>;

/**
 * Handles the creation of a new movie and updates the Redux state.
 */
function* createMovieSaga(
    action: ReturnType<typeof createMovieRequest>
): Generator<any, void, CreateMovieApiReturnType> { // Use the specific API return type
    try {
        const { title, rows, columns } = action.payload;

        const requestBody = { title, rows, seatsPerRow: columns }; 

        const response = yield call(
            createMovie,
            requestBody
        );

        // 2. Prepare the final state object by combining API response and local data
        const movieState: MovieState = {
            movieId: response.data.movieId,
            title: response.data.title,
            rows,
            columns,
            seats: buildSeats(rows, columns), // client-generated seat map
            loading: false,
            error: null,
        };

        // 3. Dispatch success
        yield put(createMovieSuccess(movieState));
    } catch (err: any) {
        // Handle common axios error structure
        const errorMessage = err.response?.data?.message || err.message || 'An unknown error occurred during movie creation.';
        yield put(createMovieFailure(errorMessage));
    }
}

export function* movieSaga() {
    yield takeLatest(createMovieRequest.type, createMovieSaga);
}
