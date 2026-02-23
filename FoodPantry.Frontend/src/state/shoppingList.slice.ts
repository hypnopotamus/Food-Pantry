import { createSlice, type PayloadAction } from "@reduxjs/toolkit";

export interface ShoppingItem {
    readonly id: string;
    readonly text: string;
    readonly checked: boolean;
    readonly editing: boolean;
}

interface ItemEdit<T> {
    readonly id: string;
    readonly value: T;
}

const initialState: ShoppingItem[] = [];

const editItem = <T>(
    state: ShoppingItem[],
    action: PayloadAction<ItemEdit<T>>,
    edit: (item: ShoppingItem, value: T) => ShoppingItem
) => {
    const index = state.findIndex(i => i.id === action.payload.id);
    if (index === -1) return state;

    const editied = edit(state[index], action.payload.value);

    return [
        ...state.slice(0, index),
        ...(editied.text.length > 0 ? [editied] : []),
        ...state.slice(index + 1)
    ]
}

export const shoppingListSlice = createSlice({
    name: "shoppingList",
    initialState,
    reducers: {
        new: (_state, action: PayloadAction<Pick<ShoppingItem, 'id' | 'text'>[]>) =>
            action.payload.map(i => ({
                ...i,
                checked: false,
                editing: false
            })),
        add: (state) => [
            ...state.map(i => ({ ...i, editing: false })),
            {
                id: crypto.randomUUID(),
                text: "",
                checked: false,
                editing: true
            }
        ],
        startEdit: (state, action: PayloadAction<string>) =>
            editItem(state, {
                payload: {
                    id: action.payload,
                    value: true
                },
                type: action.type
            }, (item, editing) => ({ ...item, editing })),
        abandonEdit: (state, action: PayloadAction<string>) =>
            editItem(state, {
                payload: {
                    id: action.payload,
                    value: false
                },
                type: action.type
            }, (item, editing) => ({ ...item, editing })),
        saveEdit: (state, action: PayloadAction<ItemEdit<string>>) =>
            editItem(state, action, (item, text) => ({ ...item, text, editing: false })),
        check: (state, action: PayloadAction<ItemEdit<boolean>>) =>
            editItem(state, action, (item, checked) => ({ ...item, checked })),
        remove: (state, action: PayloadAction<string>) =>
            state.filter(i => i.id !== action.payload),
    },
});

export const { add, startEdit, abandonEdit, saveEdit, check, remove } = shoppingListSlice.actions