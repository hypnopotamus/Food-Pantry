import { useMemo } from 'react';
import type { Decorator } from '@storybook/react';
import { ThemeProvider, CssBaseline, createTheme } from '@mui/material';
import { useDarkMode } from '@vueless/storybook-dark-mode';
import { theme as appTheme } from '../../src/theme';

/**
built-in theme decorator exists
but doesn't automatically integrate '@vueless/storybook-dark-mode' to mui theme
```ts
withThemeFromJSXProvider({
    themes: { theme: theme },
    Provider: ThemeProvider,
    GlobalStyles: CssBaseline,
})
```
*/

export const withTheme: Decorator = (Story) => {
    const mode = useDarkMode() ? 'light' : 'dark';

    const theme = useMemo(() =>
        createTheme(appTheme, {
            palette: { mode },
        }),
        [mode]
    );

    return (
        <ThemeProvider theme={theme}>
            <CssBaseline />
            <Story />
        </ThemeProvider>
    );
};