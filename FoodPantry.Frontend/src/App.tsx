import { Routes, Route, Navigate } from 'react-router-dom';
import { Layout } from './pages/Layout';
import { ListPage } from './pages/ListPage';
import { FoodPantryNeeded } from './pages/FoodPantryNeeded';

export const App = () => {
  return (
    <Routes>
      <Route path="/" element={<Layout />}>
        <Route index element={<Navigate to="/list" replace />} />
        <Route path="list" element={<ListPage />} />
        <Route path="needed" element={<FoodPantryNeeded />} />
      </Route>
    </Routes>
  );
};
