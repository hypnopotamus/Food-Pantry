import { IconButton, InputAdornment, OutlinedInput } from "@mui/material";
import { useEffect, useState } from "react";
import LocationSearchingIcon from '@mui/icons-material/LocationSearching';
import GpsFixedIcon from '@mui/icons-material/GpsFixed';
import GpsOffIcon from '@mui/icons-material/GpsOff';

interface GetLocationProps {
    readonly setLocation: (location: PhysicalLocation) => void
}

export interface PhysicalLocation { }

interface GeoLocation extends PhysicalLocation {
    readonly latitude: number;
    readonly longitude: number;
}

interface PostCodeLocation extends PhysicalLocation {
    postalCode: number;
}

interface AddressLocation extends PhysicalLocation {
    city: string;
    state: string;
    country: string;
}

export const isGeoLocation = (location: PhysicalLocation): location is GeoLocation =>
    'latitude' in location && 'longitude' in location;

export const isPostCodeLocation = (location: PhysicalLocation): location is PostCodeLocation =>
    'postalCode' in location;

export const isAddressLocation = (location: PhysicalLocation): location is AddressLocation =>
    'city' in location && 'state' in location && 'country' in location;

const useGetLocation = (): { location: GeoLocation | null | undefined, retryLocation: () => void } => {
    const [location, setLocation] = useState<GeoLocation | null | undefined>(undefined);

    useEffect(() => {
        if (location === undefined) {
            navigator.geolocation.getCurrentPosition(
                position => {
                    setLocation(position.coords)
                },
                _error => {
                    setLocation(null);
                });
        }
    }, [location])

    return { location, retryLocation: () => { setLocation(undefined) } };
}

const zipCodeExpression = /^\d{5}(-\d{4})?$/;
const addressExpression = /^\w+, ?\w+, ?\w+$/;

const parseLocation = (location: string): PostCodeLocation | AddressLocation | null => {
    if (zipCodeExpression.test(location)) {
        return {
            postalCode: parseInt(location.substring(0, 5))
        };
    }

    if (addressExpression.test(location)) {
        const [city, state, country] = location.split(",").reduce<string[]>((address, part) => address.concat(part.trim()), []);

        return { city, state, country };
    }


    return null;
}

const GpsIcon = ({ location }: { location: GeoLocation | null | undefined }) => {
    const [showSearching, setShowSearching] = useState(true);

    useEffect(() => {
        if (location !== undefined) {
            return;
        }

        const intervalId = setInterval(() => setShowSearching(prev => !prev), 500);

        return () => clearInterval(intervalId);
    }, [location]);

    if (location === null) return <GpsOffIcon />;
    if (location === undefined) return showSearching ? <LocationSearchingIcon /> : <GpsFixedIcon />;
    if (location != null) return <GpsFixedIcon />;

    return <GpsOffIcon />;
};

export const GetLocation = ({ setLocation }: GetLocationProps) => {
    //if null then use GpsOffIcon
    //if undefined then use alternating LocationSearchingIcon and GpsFixedIcon
    const { location, retryLocation } = useGetLocation();
    const [manualLocation, setManualLocation] = useState("");

    const parsedLocation = location ?? parseLocation(manualLocation);

    useEffect(() => {
        if (parsedLocation) {
            setLocation(parsedLocation);
        }
    }, [parsedLocation, setLocation]);

    return (
        <OutlinedInput
            label="Location"
            placeholder="Zip or City, State, Country"
            value={location ? "GPS" : manualLocation}
            onChange={(e) => setManualLocation(e.target.value)}
            error={parsedLocation != null}
            disabled={location === undefined || location != null}
            required
            autoFocus
            endAdornment={
                <InputAdornment position="end">
                    <IconButton onClick={retryLocation} edge="end">
                        <GpsIcon location={location} />
                    </IconButton>
                </InputAdornment>
            }
        />
    );
}