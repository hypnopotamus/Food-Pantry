import { Box } from '@mui/material';
import { ListPage } from './ListPage';
import type { Meta, StoryObj } from '@storybook/react-vite';

const meta = {
    title: 'Shopping List Page',
    component: ListPage,
    parameters: {
        layout: 'centered',
    },
    tags: ['autodocs'],
    decorators: [
        (Story) => (
            <Box sx={{ minHeight: '25vh', minWidth: '25vw' }}>
                <Story />
            </Box>
        )
    ]
} satisfies Meta<typeof ListPage>;

export default meta;
type Story = StoryObj<typeof meta>;

export const Default: Story = {};