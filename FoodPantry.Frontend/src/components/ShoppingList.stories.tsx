import { ShoppingList } from './ShoppingList';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { fn } from 'storybook/test';

const meta = {
    title: 'Shopping List',
    component: ShoppingList,
    parameters: {
        layout: 'centered',
    },
    tags: ['autodocs']
} satisfies Meta<typeof ShoppingList>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Empty: Story = {
    args: {
        items: []
    },
};

export const Filled: Story = {
    args: {
        items: [
            {
                id: '1',
                text: 'Apples',
                checked: true,
                editing: false,
                startEdit: fn(),
                abandonEdit: fn(),
                saveEdit: fn(),
                check: fn(),
                delete: fn(),
            },
            {
                id: '2',
                text: 'Bananas',
                checked: false,
                editing: false,
                startEdit: fn(),
                abandonEdit: fn(),
                saveEdit: fn(),
                check: fn(),
                delete: fn(),
            },
            {
                id: '3',
                text: 'Carrots',
                checked: true,
                editing: false,
                startEdit: fn(),
                abandonEdit: fn(),
                saveEdit: fn(),
                check: fn(),
                delete: fn(),
            }
        ]
    },
};
