import { useEffect, useState } from "react";
import { useLazyGetApiFoodPantryNeededItemsQuery, type GetApiFoodPantryNeededItemsApiArg, type GetApiFoodPantryNeededItemsApiResponse } from "../api/foodPantryApi"
import { GetLocation, isAddressLocation, isGeoLocation, isPostCodeLocation, type PhysicalLocation } from "../components/GetLocation";
import { Box, CircularProgress, Container, Fab, Stack } from "@mui/material";
import { MostNeededItemsList } from "../components/MostNeededList";
import { useAppDispatch } from "../state/hooks/useAppDispatch ";
import { check, createShoppingList, dataLoaded, type FoodPantry } from "../state/neededItemList.slice";
import { useAppSelector } from "../state/hooks/useAppSelector";
import NoteAddIcon from '@mui/icons-material/NoteAdd';
import { useNavigate } from "react-router-dom";

const physicalLocationToApiContract = (location: PhysicalLocation): GetApiFoodPantryNeededItemsApiArg => {
    if (isGeoLocation(location)) return {
        location: {
            $type: "geo",
            latitude: location.latitude,
            longitude: location.longitude
        }
    }

    if (isPostCodeLocation(location)) return {
        location: {
            $type: "postcode",
            postalCode: location.postalCode
        }
    }

    if (isAddressLocation(location)) return {
        location: {
            $type: "address",
            city: location.city,
            state: location.state,
            country: location.country
        }
    }

    throw Error(`invalid location ${JSON.stringify(location)}`);
}

const apiContractToItemList = (contractList: GetApiFoodPantryNeededItemsApiResponse): FoodPantry[] => {
    const pantries = new Map<string, FoodPantry>();

    for (const item of contractList) {
        for (const source of item.sources) {
            pantries.set(source.name, {
                name: source.name,
                neededItems: (pantries.get(source.name)?.neededItems ?? [])
                    .concat({
                        id: crypto.randomUUID(),
                        text: item.name,
                        checked: false
                    })
            })
        }
    }

    return [...pantries.values()];
}

export const FoodPantryNeeded = () => {
    const [location, setLocation] = useState<PhysicalLocation>();
    const [getMostNeededItems, { data, isFetching, isLoading }] = useLazyGetApiFoodPantryNeededItemsQuery();
    const dispatch = useAppDispatch();
    const foodPantries = useAppSelector(s => s.neededItemList);
    const navigate = useNavigate();

    useEffect(() => {
        if (location) {
            getMostNeededItems(physicalLocationToApiContract(location), true);
        }
    }, [location, getMostNeededItems]);

    useEffect(() => {
        if (data) {
            dispatch(dataLoaded(apiContractToItemList(data)));
        }
    }, [data])

    return (
        <Container>
            <Stack>
                <GetLocation setLocation={setLocation} />
                {!data && (isFetching || isLoading) && (
                    <Box
                        sx={{
                            minHeight: "50vh",
                            display: "flex",
                            alignItems: "center",
                            justifyContent: "center",
                        }}
                    >
                        <CircularProgress size={60} />
                    </Box>
                )}
                <MostNeededItemsList foodPantries={foodPantries.map(pantry => ({
                    ...pantry,
                    neededItems: pantry.neededItems.map(item => ({
                        ...item,
                        check: (checked) => dispatch(check({ id: item.id, value: checked })),
                    }))
                }))} />
            </Stack>
            <Fab
                color="primary"
                aria-label="Add item"
                sx={{ position: 'fixed', right: 24, bottom: 24 }}
                onClick={() => {
                    dispatch(createShoppingList());
                    navigate("/list");
                }}
            >
                <NoteAddIcon />
            </Fab>
        </Container>
    );
}