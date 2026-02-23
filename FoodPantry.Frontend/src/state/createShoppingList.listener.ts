import { createListenerMiddleware } from "@reduxjs/toolkit";
import { createShoppingList, neededItemList, uncheckAll } from "./neededItemList.slice";
import { shoppingListSlice } from "./shoppingList.slice";

type SourceStateSlice = {
	[neededItemList.name]: ReturnType<typeof neededItemList.reducer>;
};

export const createShoppingListListener = createListenerMiddleware<SourceStateSlice>();

createShoppingListListener.startListening({
	actionCreator: createShoppingList,
	effect: async (_action, listenerApi) => {
		const state = listenerApi.getState();
		const checkedItems = state.neededItemList.flatMap(pantry =>
			pantry.neededItems.filter(item => item.checked).map(item => ({
				id: item.id,
				text: item.text
			}))
		);

		listenerApi.dispatch(shoppingListSlice.actions.new(checkedItems));
		listenerApi.dispatch(uncheckAll());
	}
});
