import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

export interface FoodPantry {
    readonly name: string;
    readonly neededItems: readonly NeededItem[];
}

export interface NeededItem {
    readonly id: string;
    readonly text: string;
    readonly checked: boolean;
}

interface ItemEdit<T> {
    readonly id: string;
    readonly value: T;
}

const initialState: FoodPantry[] = [];

const editItem = <T>(
    state: FoodPantry[],
    action: PayloadAction<ItemEdit<T>>,
    edit: (item: NeededItem, value: T) => NeededItem
) => {
    return state.map(pantry => ({
        ...pantry,
        neededItems: pantry.neededItems.map(
            item => item.id === action.payload.id
                ? edit(item, action.payload.value)
                : item
        )
    }));
}

export const neededItemList = createSlice({
    name: "neededItemList",
    initialState,
    reducers: {
        dataLoaded: (_state, action: PayloadAction<FoodPantry[]>) =>
            action.payload,
        check: (state, action: PayloadAction<ItemEdit<boolean>>) =>
            editItem(state, action, (item, checked) => ({ ...item, checked })),
        uncheckAll: (state) =>
            state.map(pantry => ({
                ...pantry,
                NeededItems: pantry.neededItems.map(item => ({ ...item, checked: false }))
            })),
        createShoppingList: (_state) => { }
    }
});

export const { dataLoaded, check, uncheckAll, createShoppingList } = neededItemList.actions