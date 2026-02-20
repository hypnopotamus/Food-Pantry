import { Container } from '@mui/material';
import { ShoppingList } from '../components/ShoppingList';
import { useAppDispatch } from '../state/hooks/useAppDispatch ';
import { useAppSelector } from '../state/hooks/useAppSelector';
import { edit, check, remove } from '../state/shoppingList.slice';

export const ListPage = () => {
  const shoppingList = useAppSelector(s => s.shoppingList);
  const dispatch = useAppDispatch();

  return (
    <Container>
      <ShoppingList items={shoppingList.map(i => ({
        ...i,
        edit: (text) => dispatch(edit({ id: i.id, value: text })),
        check: (checked) => dispatch(check({ id: i.id, value: checked })),
        delete: () => dispatch(remove(i.id)),
      }))} />
    </Container>
  );
};
