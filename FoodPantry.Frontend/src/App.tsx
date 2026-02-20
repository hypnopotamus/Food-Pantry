import { Routes, Route, Navigate } from 'react-router-dom';
import { Layout } from './pages/Layout';
import { ListPage } from './pages/ListPage';

export const App = () => {
  return (
    <Routes>
      <Route path="/" element={<Layout />}>
        <Route index element={<Navigate to="/list" replace />} />
        <Route path="list" element={<ListPage />} />
      </Route>
    </Routes>
  );
};
