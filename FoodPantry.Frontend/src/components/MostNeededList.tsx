import { Paper, List, Divider, ListItem, ListSubheader, Checkbox, ListItemIcon, ListItemText, Typography, Stack, ListItemButton, Collapse } from "@mui/material";
import type { FoodPantry as BaseFoodPantry, NeededItem as BaseNeededItem } from "../state/neededItemList.slice";
import { Fragment } from "react/jsx-runtime";
import { useState } from "react";
import ExpandLess from '@mui/icons-material/ExpandLess';
import ExpandMore from '@mui/icons-material/ExpandMore';

interface NeededItem extends BaseNeededItem {
    readonly check: (checked: boolean) => void;
}

interface FoodPantry extends Omit<BaseFoodPantry, "NeededItems"> {
    readonly neededItems: readonly NeededItem[];
};

interface MostNeededItemListProps {
    readonly foodPantries: readonly FoodPantry[]
}

const NeededItem = ({ item }: { item: NeededItem }) => (
    <ListItem dense sx={{ paddingLeft: 5 }}>
        <Checkbox sx={{ py: 0 }}
            edge="start"
            checked={item.checked}
            onChange={(_e, checked) => item.check(checked)}
        />
        <ListItemText primary={item.text} />
    </ListItem>
);

const FoodPantryList = ({ pantry }: { pantry: FoodPantry }) => {
    const [open, setOpen] = useState(false);

    return (
        <ListItem>
            <List sx={{ width: "100%" }} subheader={
                <ListItemButton sx={{ padding: 0 }} onClick={() => setOpen(!open)}>
                    <ListSubheader sx={{ width: "100%" }} component="div">
                        <Stack direction="row" justifyContent="space-between">
                            <ListItemText primary={pantry.name} />
                            {open ? <ExpandLess /> : <ExpandMore />}
                        </Stack>
                    </ListSubheader>
                </ListItemButton>
            }>
                <Collapse in={open} timeout="auto">
                    {pantry.neededItems.map(item => <NeededItem key={item.text} item={item} />)}
                </Collapse>
            </List>
        </ListItem>
    );
}

export const MostNeededItemsList = ({ foodPantries }: MostNeededItemListProps) => {
    if (foodPantries.length === 0) return null;

    return (
        <List>
            {foodPantries.map((pantry, index) => (
                <Fragment key={pantry.name}>
                    <FoodPantryList pantry={pantry} />
                    {index < foodPantries.length - 1 ? <Divider /> : null}
                </Fragment>
            ))}
        </List>
    );
}