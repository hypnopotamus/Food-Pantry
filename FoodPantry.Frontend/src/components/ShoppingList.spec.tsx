import { render as renderComponent, within } from '@testing-library/react';
import { ShoppingList } from "./ShoppingList";
import { useState, useMemo } from 'react';
import type { ShoppingItem as ShoppingItemData } from '../state/shoppingList.slice';
import userEvent from '@testing-library/user-event';

const shoppingList: ShoppingItemData[] = [
    { id: '1', text: 'Apples', checked: false, editing: false },
    { id: '2', text: 'Milk', checked: false, editing: false },
    { id: '3', text: 'Cheese', checked: false, editing: false },
];

type ShoppingItem = Parameters<typeof ShoppingList>[0]["items"][number]
const itemFactory = (data: ShoppingItemData, list: Map<string, ShoppingItem>, updated: () => void): [string, ShoppingItem] => [
    data.id,
    {
        ...data,
        startEdit: () => {
            list.set(data.id, { ...list.get(data.id)!, editing: true });
            updated();
        },
        abandonEdit: () => {
            list.set(data.id, { ...list.get(data.id)!, editing: false });
            updated();
        },
        saveEdit: (text) => {
            list.set(data.id, { ...list.get(data.id)!, text, editing: false });
            updated();
        },
        check: (checked) => {
            list.set(data.id, { ...list.get(data.id)!, checked });
            updated();
        },
        delete: () => {
            list.delete(data.id);
            updated();
        }
    }];
const shoppingListFactory = (updated: () => void): Map<string, ShoppingItem> => {
    const list = new Map();

    for (const item of shoppingList) {
        list.set(...itemFactory(item, list, updated));
    }

    return list;
};

const UpdateableShoppingList = ({ updated }: { updated?: (list: ShoppingItem[]) => void }) => {
    const [, setLastUpdate] = useState(new Date());
    const list = useMemo(() => {
        const originalList = shoppingListFactory(() => {
            setLastUpdate(new Date());
            updated?.([...list.values()]);
        });

        updated?.([...originalList.values()]);

        return originalList;
    }, [updated]);

    return <ShoppingList items={[...list.values()]} />
}

const render = (updated?: (list: ShoppingItem[]) => void) =>
    renderComponent(<UpdateableShoppingList updated={updated} />);

describe("<ShoppingList />", () => {
    describe.each(shoppingList)("items in the list", (item) => {
        it("is rendered in the list", () => {
            const { getByLabelText } = render();
            const { getByRole, getByText } = within(getByLabelText(item.text));

            expect(getByRole<HTMLInputElement>("checkbox").checked).toBe(item.checked);
            expect(getByText(item.text)).toBeVisible();
        });

        describe("editing an item", () => {
            it("changes to a text input when clicked", async () => {
                const { getByLabelText } = render();
                const { getByText, getByRole } = within(getByLabelText(item.text));

                await userEvent.click(getByText(item.text));

                expect(getByRole("textbox")).toHaveValue(item.text);
            });

            it("saves changes when pressing enter", async () => {
                const newValue = item.text.split('').reverse().join('');
                let lastRenderedList: readonly ShoppingItem[] = [];
                const { getByLabelText } = render(list => lastRenderedList = list);
                const { getByText, getByRole } = within(getByLabelText(item.text));

                await userEvent.click(getByText(item.text));
                await userEvent.clear(getByRole("textbox"));
                await userEvent.type(getByRole("textbox"), newValue);
                await userEvent.keyboard('{Enter}');

                expect(getByText(newValue)).toBeVisible();
                expect(lastRenderedList.find(i => i.id === item.id)?.text).toBe(newValue);
            });

            it("discards changes when pressing escape", async () => {
                const originalValue = item.text;
                let lastRenderedList: readonly ShoppingItem[] = [];
                const { getByLabelText } = render(list => lastRenderedList = list);
                const { getByText, getByRole } = within(getByLabelText(item.text));

                await userEvent.click(getByText(item.text));
                await userEvent.clear(getByRole("textbox"));
                await userEvent.type(getByRole("textbox"), crypto.randomUUID());
                await userEvent.keyboard('{Escape}');

                expect(getByText(originalValue)).toBeVisible();
                expect(lastRenderedList.find(i => i.id === item.id)?.text).toBe(originalValue);
            });

            it("saves changes when clicking away", async () => {
                const newValue = item.text.split('').reverse().join('');
                let lastRenderedList: readonly ShoppingItem[] = [];
                const { getByLabelText } = render(list => lastRenderedList = list);
                const { getByText, getByRole } = within(getByLabelText(item.text));

                await userEvent.click(getByText(item.text));
                await userEvent.clear(getByRole("textbox"));
                await userEvent.type(getByRole("textbox"), newValue);
                await userEvent.click(document.body);

                expect(getByText(newValue)).toBeVisible();
                expect(lastRenderedList.find(i => i.id === item.id)?.text).toBe(newValue);
            });

            describe.each(shoppingList.filter(i => i !== item))("editing another item", (otherItem) => {
                it("only allows editing one at a time", async () => {
                    const { getByLabelText, getAllByRole, getByRole } = render();
                    const { getByText } = within(getByLabelText(item.text));
                    const { getByText: getOtherByText } = within(getByLabelText(otherItem.text));

                    await userEvent.click(getByText(item.text));
                    await userEvent.click(getOtherByText(otherItem.text));

                    expect(getAllByRole("textbox")).toHaveLength(1);
                    expect(getByRole("textbox")).toHaveValue(otherItem.text);
                })
            })
        });

        describe("checking an item off", () => {
            describe("when checked items are shown", () => {
                it("crosses out the text", async () => {
                    const { getByLabelText, getByRole: getByRoleInPage } = render();
                    const { getByRole, getByText } = within(getByLabelText(item.text));

                    if (!(getByRoleInPage("switch") as HTMLInputElement).checked) {
                        await userEvent.click(getByRoleInPage("switch"));
                    }
                    await userEvent.click(getByRole("checkbox"));

                    expect(getByText(item.text).parentElement).toHaveStyle({ 'text-decoration': 'line-through' });
                });

                describe("unchecking a checked item", () => {
                    it("uncrosses out the text", async () => {
                        const { getByLabelText, getByRole: getByRoleInPage } = render();
                        const { getByRole, getByText } = within(getByLabelText(item.text));

                        if (!(getByRoleInPage("switch") as HTMLInputElement).checked) {
                            await userEvent.click(getByRoleInPage("switch"));
                        }
                        await userEvent.click(getByRole("checkbox"));
                        await userEvent.click(getByRole("checkbox"));

                        expect(getByText(item.text).parentElement).not.toHaveStyle('text-decoration: line-through');
                    });
                });
            });

            describe("when checked items are not shown", () => {
                it("disappears", async () => {
                    const { getByLabelText, getByRole: getByRoleInPage } = render();
                    const { getByRole, queryByText } = within(getByLabelText(item.text));

                    if (!(getByRoleInPage("switch") as HTMLInputElement).checked) {
                        await userEvent.click(getByRoleInPage("switch"));
                    }
                    await userEvent.click(getByRole("checkbox"));
                    await userEvent.click(getByRoleInPage("switch"));

                    expect(queryByText(item.text)).not.toBeVisible();
                });

                describe("when reenabling checked items showing", () => {
                    it("shows checked items crossed out again", async () => {
                        const { getByLabelText, getByRole: getByRoleInPage } = render();
                        const { getByRole, getByText } = within(getByLabelText(item.text));

                        if (!(getByRoleInPage("switch") as HTMLInputElement).checked) {
                            await userEvent.click(getByRoleInPage("switch"));
                        }
                        await userEvent.click(getByRole("checkbox"));
                        await userEvent.click(getByRoleInPage("switch"));
                        await userEvent.click(getByRoleInPage("switch"));

                        expect(getByText(item.text).parentElement).toHaveStyle({ 'text-decoration': 'line-through' });
                    });
                });
            });
        });
    });
});