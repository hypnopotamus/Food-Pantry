import { Paper, List, Divider, ListItem, ListSubheader, Checkbox, ListItemIcon, ListItemText, Typography, Stack } from "@mui/material";
import type { FoodPantry as BaseFoodPantry, NeededItem as BaseNeededItem } from "../state/neededItemList.slice";
import { Fragment } from "react/jsx-runtime";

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
    <ListItem>
        <ListItemIcon>
            <Checkbox
                edge="start"
                checked={item.checked}
                onChange={(_e, checked) => item.check(checked)}
            />
        </ListItemIcon>
        <ListItemText
            primary={
                <Typography>
                    {item.text}
                </Typography>
            }
        />
    </ListItem>
);

const FoodPantryList = ({ pantry }: { pantry: FoodPantry }) => {
    return (
        <ListItem>
            <Stack>
                <ListSubheader component="div">
                    {pantry.name}
                </ListSubheader>
                <List>
                    {pantry.neededItems.map(item => <NeededItem key={item.id} item={item} />)}
                </List>
            </Stack>
        </ListItem>
    );
}

export const MostNeededItemsList = ({ foodPantries }: MostNeededItemListProps) => {
    if (foodPantries.length === 0) return null;

    return (
        <Paper>
            <List>
                {foodPantries.map((pantry, index) => (
                    <Fragment key={pantry.name}>
                        <FoodPantryList pantry={pantry} />
                        {index < foodPantries.length - 1 ? <Divider /> : null}
                    </Fragment>
                ))}
            </List>
        </Paper>
    );
}