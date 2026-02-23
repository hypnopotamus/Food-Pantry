import { configureStore } from '@reduxjs/toolkit'
import { shoppingListSlice } from './shoppingList.slice';
import { foodPantryApi } from '../api/foodPantryApi';
import { neededItemList } from './neededItemList.slice';
import { createShoppingListListener } from './createShoppingList.listener';

export const store = configureStore({
    reducer: {
        [shoppingListSlice.name]: shoppingListSlice.reducer,
        [foodPantryApi.reducerPath]: foodPantryApi.reducer,
        [neededItemList.name]: neededItemList.reducer
    },
    middleware: (getDefaultMiddleware) =>
        getDefaultMiddleware().concat(
            createShoppingListListener.middleware,
            foodPantryApi.middleware
        ),
});

export type RootState = ReturnType<typeof store.getState>;
export type AppDispatch = typeof store.dispatch;