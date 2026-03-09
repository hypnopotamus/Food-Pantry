import { useEffect, useState } from "react";

interface GeoLocation {
    readonly latitude: number;
    readonly longitude: number;
}

export const useLocation = (): { location: GeoLocation | null | undefined, retryLocation: () => void } => {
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