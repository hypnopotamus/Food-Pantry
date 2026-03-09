import type { Decorator } from '@storybook/react';
import { Provider } from 'react-redux';
import { store } from '../../src/state/store'; 

export const withRedux: Decorator = (Story) => (
  <Provider store={store}>
    <Story />
  </Provider>
);