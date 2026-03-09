import type { Preview } from '@storybook/react-vite'
import { sb } from 'storybook/test';
import { withRedux } from './decorators/withRedux';
import { withTheme } from './decorators/withTheme';
import { initialize, mswLoader } from 'msw-storybook-addon';
import { withRouting } from './decorators/withRouting.tsx';

sb.mock(import('../src/hooks/useLocation.ts'), { spy: true });

initialize();

const preview: Preview = {
  parameters: {
    controls: {
      matchers: {
        color: /(background|color)$/i,
        date: /Date$/i,
      },
    },

    a11y: {
      // 'todo' - show a11y violations in the test UI only
      // 'error' - fail CI on a11y violations
      // 'off' - skip a11y checks entirely
      test: 'todo'
    }
  },

  loaders: [
    mswLoader
  ],
  decorators: [
    withTheme,
    withRedux,
    withRouting,
  ]
};

export default preview;