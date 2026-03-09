import type { Decorator } from '@storybook/react';
import { BrowserRouter } from 'react-router-dom';
import { store } from '../../src/state/store'; 

export const withRouting: Decorator = (Story) => (
  <BrowserRouter>
    <Story />
  </BrowserRouter>
);