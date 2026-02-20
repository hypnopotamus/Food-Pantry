import '@testing-library/jest-dom/vitest';
import { beforeEach } from 'vitest';
import userEvent from '@testing-library/user-event';

beforeEach(() => {
    userEvent.setup();
})