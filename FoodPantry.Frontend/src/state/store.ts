import { configureStore } from '@reduxjs/toolkit'
import { shoppingListSlice } from './shoppingList.slice';

export const store = configureStore({
    reducer: {
        [shoppingListSlice.name]: shoppingListSlice.reducer,
    },
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;