import { IconButton, InputAdornment, TextField } from "@mui/material";
import { useEffect, useMemo, useState } from "react";
import LocationSearchingIcon from '@mui/icons-material/LocationSearching';
import GpsFixedIcon from '@mui/icons-material/GpsFixed';
import GpsOffIcon from '@mui/icons-material/GpsOff';
import { useLocation } from "../hooks/useLocation";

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

export const isAddressLocation = (location: PhysicalLocation): location is AddressLocation =>
    'city' in location && 'state' in location && 'country' in location;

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
    const { location: browserLocation, retryLocation } = useLocation();
    const [manualLocation, setManualLocation] = useState("");
    const location = useMemo(() => browserLocation ?? parseLocation(manualLocation), [browserLocation, manualLocation]);

    useEffect(() => {
        if (location) {
            setLocation(location);
        }
    }, [location, setLocation]);

    return (
        <TextField
            label="Location"
            placeholder="City, State, Country"
            value={browserLocation ? "Current Location" : manualLocation}
            onChange={(e) => setManualLocation(e.target.value)}
            error={browserLocation !== undefined ? location == null : false}
            disabled={browserLocation === undefined || browserLocation != null}
            required
            autoFocus
            variant="outlined"
            slotProps={{
                input: {
                    endAdornment: (
                        <InputAdornment position="end">
                            <IconButton onClick={retryLocation} edge="end">
                                <GpsIcon location={browserLocation} />
                            </IconButton>
                        </InputAdornment>
                    )
                }
            }}
        />
    );
}