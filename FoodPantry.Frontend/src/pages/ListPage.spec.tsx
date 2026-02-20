import { render as renderComponent, within } from '@testing-library/react';
import { Provider } from 'react-redux';
import { configureStore } from '@reduxjs/toolkit';
import { ListPage } from './ListPage';
import { shoppingListSlice, type ShoppingItem } from '../state/shoppingList.slice';
import { ShoppingList } from '../components/ShoppingList';
import userEvent from '@testing-library/user-event';

const shoppingList: ShoppingItem[] = [
  { id: '1', text: 'Apples', checked: false },
  { id: '2', text: 'Milk', checked: true },
  { id: '3', text: 'Cheese', checked: true },
];

const store = configureStore({
  reducer: {
    shoppingList: shoppingListSlice.reducer,
  },
  preloadedState: {
    shoppingList,
  },
});

const edit = (item: ShoppingItem) => item.text.split('').reverse().join('');
const check = (item: ShoppingItem) => !item.checked;

vitest.mock('./components/ShoppingList');
vi.mocked(ShoppingList).mockImplementation(({ items }) => {
  return <ol>
    {items.map(i => (
      <li key={i.id} aria-label={i.id}>
        {Object.entries(i)
          .filter(([k]) => typeof k !== "function")
          .map(([k, v]) => <div key={k}>{`${k}: ${v}`}</div>)}
        <button name={"edit"} onClick={() => i.edit(edit(i))}>edit</button>
        <button name={"check"} onClick={() => i.check(check(i))}>check</button>
        <button name={"delete"} onClick={() => i.delete()}>delete</button>
      </li>
    ))}
  </ol>;
});

const render = () => renderComponent(
  <Provider store={store}>
    <ListPage />
  </Provider>
);

describe('<ListPage />', () => {
  it('renders a shopping list with the app state data', () => {
    const { getByLabelText } = render();

    for (const item of shoppingList) {
      const { getByText } = within(getByLabelText(item.id));
      expect(getByText(`id: ${item.id}`)).toBeVisible();
      expect(getByText(`text: ${item.text}`)).toBeVisible();
      expect(getByText(`checked: ${item.checked}`)).toBeVisible();
    }
  });

  describe.each([shoppingList])("the rendered shopping list", (item) => {
    it("has items' `edit` bound to state", async () => {
      const { getByLabelText } = render();
      const { getByRole } = within(getByLabelText(item.id));
      const button = getByRole("button", { name: "edit" });

      await userEvent.click(button);

      const editedItem = store.getState().shoppingList.find(i => i.id === item.id);
      expect(editedItem?.text).toBe(edit(item));
    });

    it("has items' `check` bound to state", async () => {
      const { getByLabelText } = render();
      const { getByRole } = within(getByLabelText(item.id));
      const button = getByRole("button", { name: "check" });

      await userEvent.click(button);

      const editedItem = store.getState().shoppingList.find(i => i.id === item.id);
      expect(editedItem?.checked).toBe(check(item));
    });

    it("has items' `delete` bound to state", async () => {
      const { getByLabelText } = render();
      const { getByRole } = within(getByLabelText(item.id));
      const button = getByRole("button", { name: "delete" });

      await userEvent.click(button);

      expect(store.getState().shoppingList).not.toContainEqual({ id: item.id });
    });
  });
})

