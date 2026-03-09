import { Box } from '@mui/material';
import { FoodPantryNeeded } from './FoodPantryNeeded';
import type { Meta, StoryObj } from '@storybook/react-vite';
import { mocked } from 'storybook/test';
import { useLocation } from '../hooks/useLocation';
import { createContext, useContext, useEffect, useState } from 'react';
import { http, HttpResponse, delay } from 'msw';
import type { FoodPantry, GetApiFoodPantryNeededItemsApiResponse, Location, LocationAddressLocation, LocationGeoLocation } from '../api/foodPantryApi';

interface GeoLocation {
    readonly latitude: number;
    readonly longitude: number;
};

const isGeoLocation = (location: any): location is LocationGeoLocation => '$type' in location && location.$type === 'geo';
const isAddressLocation = (location: any): location is LocationAddressLocation => '$type' in location && location.$type === 'address';

const LocationContext = createContext<GeoLocation | false>(false);

const meta = {
    title: 'Food Pantry Needed Items Page',
    component: FoodPantryNeeded,
    parameters: {
        layout: 'centered',
    },
    tags: ['autodocs'],
    decorators: [
        (Story) => (
            <Box sx={{ minHeight: '25vh', minWidth: '25vw' }}>
                <Story />
            </Box>
        )
    ],
    beforeEach: () => {
        mocked(useLocation).mockImplementation(() => {
            const location = useContext(LocationContext);
            const [currentLocation, setCurrentLocation] = useState<GeoLocation | null | undefined>(undefined);

            useEffect(() => {
                debugger;

                if (!location) {
                    setCurrentLocation(null);
                    return;
                }

                setTimeout(() => {
                    setCurrentLocation(location);
                }, 2000);
            }, [location]);

            debugger;

            return { location: currentLocation, retryLocation: () => { setCurrentLocation(undefined) } };
        });
    }
} satisfies Meta<typeof FoodPantryNeeded>;

export default meta;
type Story = StoryObj<typeof meta>;

const geoLocationLabel = (location: LocationGeoLocation) =>
    ` [${location.latitude}, ${location.longitude}]`;
const addressLocationLabel = (location: LocationAddressLocation, part: keyof LocationAddressLocation) =>
    `: ${location[part]}`;
const locationLabel = (location: Location, addressPart: keyof LocationAddressLocation) =>
    isAddressLocation(location)
        ? addressLocationLabel(location, addressPart)
        : geoLocationLabel(location);
const cityPantry = (location: Location): FoodPantry => ({
    name: `City${locationLabel(location, 'city')}`,
    website: 'https://example.org/city'
});
const statePantry = (location: Location): FoodPantry => ({
    name: `State${locationLabel(location, 'state')}`,
    website: 'https://example.org/state'
});
const countryPantry = (location: Location): FoodPantry => ({
    name: `Country${locationLabel(location, 'country')}`,
    website: 'https://example.org/country'
});
const testData = (location: Location): GetApiFoodPantryNeededItemsApiResponse => [
    {
        name: 'Peanut Butter',
        sources: [
            cityPantry(location),
        ],
    },
    {
        name: 'Soup',
        sources: [
            statePantry(location),
        ],
    },
    {
        name: 'Rice',
        sources: [
            countryPantry(location),
        ],
    },
    {
        name: "Juice",
        sources: [
            cityPantry(location),
            statePantry(location),
            countryPantry(location),
        ],
    }
];
const geoLocation: GeoLocation = { latitude: 42.3601, longitude: -71.0589 };
export const BrowserLocation: Story = {
    name: "browser location",
    decorators: [
        (Story) => (
            <LocationContext.Provider value={geoLocation}>
                <Story />
            </LocationContext.Provider>
        )
    ],
    parameters: {
        msw: {
            handlers: [
                http.get('/api/FoodPantryNeededItems', async ({ request }) => {
                    const locationParam = JSON.parse(new URL(request.url).searchParams.get('location') ?? '{}');

                    await delay(1000);

                    return isGeoLocation(locationParam)
                        ? HttpResponse.json(testData(locationParam))
                        : HttpResponse.json({ message: 'Invalid location query parameter.' }, { status: 400 });
                }),
            ]
        }
    }
};

export const ManualLocation: Story = {
    name: "manual location",
    decorators: [
        (Story) => (
            <LocationContext.Provider value={false}>
                <Story />
            </LocationContext.Provider>
        )
    ],
    parameters: {
        msw: {
            handlers: [
                http.get('/api/FoodPantryNeededItems', async ({ request }) => {
                    const locationParam = JSON.parse(new URL(request.url).searchParams.get('location') ?? '{}');

                    await delay(1000);

                    return isAddressLocation(locationParam)
                        ? HttpResponse.json(testData(locationParam))
                        : HttpResponse.json({ message: 'Invalid location query parameter.' }, { status: 400 });
                }),
            ]
        }
    }
};