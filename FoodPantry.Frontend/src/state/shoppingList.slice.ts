import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

export interface ShoppingItem {
    readonly id: string;
    readonly text: string;
    readonly checked: boolean;
}

interface ItemEdit<T> {
    readonly id: string;
    readonly value: T;
}

const initialState: ShoppingItem[] = [{
    id: '1',
    text: 'q',
    checked: true
}];

const editItem = <T>(
    state: ShoppingItem[],
    action: PayloadAction<ItemEdit<T>>,
    edit: (item: ShoppingItem, value: T) => ShoppingItem
) => {
    const index = state.findIndex(i => i.id === action.payload.id);
    if (index === -1) return state;

    return [
        ...state.slice(0, index),
        edit(state[index], action.payload.value),
        ...state.slice(index + 1)
    ]
}

export const shoppingListSlice = createSlice({
    name: "shoppingList",
    initialState,
    reducers: {
        add: (state, action: PayloadAction<string>) => [
            ...state,
            {
                id: crypto.randomUUID(),
                text: action.payload,
                checked: false
            }
        ],
        edit: (state, action: PayloadAction<ItemEdit<string>>) =>
            editItem(state, action, (item, text) => ({ ...item, text })),
        check: (state, action: PayloadAction<ItemEdit<boolean>>) =>
            editItem(state, action, (item, checked) => ({ ...item, checked })),
        remove: (state, action: PayloadAction<string>) =>
            state.filter(i => i.id !== action.payload),
    }
});

export const { add, edit, check, remove } = shoppingListSlice.actions