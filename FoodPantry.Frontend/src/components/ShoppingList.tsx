import { useRef, useState } from 'react';
import {
  List,
  ListItem,
  ListItemIcon,
  ListItemText,
  Checkbox,
  TextField,
  IconButton,
  Paper,
  Typography,
} from '@mui/material';
import DeleteIcon from '@mui/icons-material/Delete';
import type { ShoppingItem as BaseShoppingItem } from "../state/shoppingList.slice";

interface ShoppingItem extends BaseShoppingItem {
  readonly edit: (text: string) => void;
  readonly check: (checked: boolean) => void;
  readonly delete: () => void;
}

interface ShoppingListProps {
  items: ShoppingItem[]
}

interface ShoppingListeItemProps {
  readonly item: ShoppingItem;

}

const ShoppingListItem = ({ item }: ShoppingListeItemProps) => {
  const [editing, setEditing] = useState<boolean>();
  const input = useRef<HTMLInputElement>(null);

  const startEditing = () => setEditing(true);
  const stopEditing = () => setEditing(false);
  const saveEdits = () => {
    stopEditing();
    if (input.current) {
      item.edit(input.current.value);
    }
  }

  return (
    <ListItem aria-label={item.text}>
      <ListItemIcon>
        <Checkbox
          edge="start"
          checked={item.checked}
          onChange={(_e, checked) => item.check(checked)}
        />
      </ListItemIcon>
      <ListItemText
        sx={{
          textDecoration: item.checked ? 'line-through' : 'none',
          opacity: item.checked ? 0.6 : 1,
          transition: 'all 0.2s',
        }}
        primary={
          editing ?
            <TextField
              fullWidth
              autoFocus
              size="small"
              variant="outlined"
              defaultValue={item.text}
              inputRef={input}
              onBlur={() => saveEdits()}
              onKeyDown={(e) => {
                if (e.key === 'Enter') {
                  saveEdits();
                }
                if (e.key === 'Escape') {
                  stopEditing();
                }
              }}
            /> : <Typography onClick={startEditing}>
              {item.text}
            </Typography>
        }
      />
      <IconButton
        edge="end"
        onClick={item.delete}
        title="Delete item"
      >
        <DeleteIcon />
      </IconButton>
    </ListItem>
  );
}

//todo: orderable by dragging
//todo: checked hideable
//todo: FAB to add
//todo: groupable
//  group name editable
//  groups orderable by dragging
//  once groups are added then dragging an item from one group to another needs to move it
//    ideally it would "resist" slightly on the boundary
//todo: most needed list
//  not editable
//  not reorderable
//  FAB creates a new shopping list from the checked items or adds them to an existing list
//  grouped by source
export const ShoppingList = ({ items }: ShoppingListProps) => (
  <Paper>
    <List>
      {items.map((item) => <ShoppingListItem key={item.id} item={item} />)}
    </List>
  </Paper>
);
