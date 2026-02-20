import { Container, Fab } from '@mui/material';
import { ShoppingList } from '../components/ShoppingList';
import { useAppDispatch } from '../state/hooks/useAppDispatch ';
import { useAppSelector } from '../state/hooks/useAppSelector';
import { add, startEdit, abandonEdit, saveEdit, check, remove } from '../state/shoppingList.slice';
import AddIcon from '@mui/icons-material/Add';

export const ListPage = () => {
  const shoppingList = useAppSelector(s => s.shoppingList);
  const dispatch = useAppDispatch();

  return (
    <Container>
      <ShoppingList items={shoppingList.map(i => ({
        ...i,
        startEdit: () => dispatch(startEdit(i.id)),
        abandonEdit: () => dispatch(abandonEdit(i.id)),
        saveEdit: (text) => dispatch(saveEdit({ id: i.id, value: text })),
        check: (checked) => dispatch(check({ id: i.id, value: checked })),
        delete: () => dispatch(remove(i.id)),
      }))} />
      <Fab
        color="primary"
        aria-label="Add item"
        sx={{ position: 'fixed', right: 24, bottom: 24 }}
        onClick={() => dispatch(add())}
      >
        <AddIcon />
      </Fab>
    </Container>
  );
};
