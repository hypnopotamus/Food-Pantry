import { apiTemplate as api } from "./api.template";
const injectedRtkApi = api.injectEndpoints({
  endpoints: (build) => ({
    getApiFoodPantryNeededItems: build.query<
      GetApiFoodPantryNeededItemsApiResponse,
      GetApiFoodPantryNeededItemsApiArg
    >({
      query: (queryArg) => ({
        url: `/api/FoodPantryNeededItems`,
        params: {
          location: JSON.stringify(queryArg.location),
        },
      }),
    }),
  }),
  overrideExisting: false,
});
export { injectedRtkApi as foodPantryApi };
export type GetApiFoodPantryNeededItemsApiResponse =
  /** status 200 OK */ FoodPantryNeededItem[];
export type GetApiFoodPantryNeededItemsApiArg = {
  location?: Location;
};
export type FoodPantry = {
  name: string;
  website: string;
};
export type FoodPantryNeededItem = {
  name: string;
  sources: FoodPantry[];
};
export type LocationGeoLocation = {
  $type?: "geo";
  latitude: number | string;
  longitude: number | string;
};
export type LocationPostCodeLocation = {
  $type?: "postcode";
  postalCode: number | string;
};
export type LocationAddressLocation = {
  $type?: "address";
  city: string;
  state: string;
  country: string;
};
export type Location =
  | LocationGeoLocation
  | LocationPostCodeLocation
  | LocationAddressLocation;
export const {
  useGetApiFoodPantryNeededItemsQuery,
  useLazyGetApiFoodPantryNeededItemsQuery,
} = injectedRtkApi;
