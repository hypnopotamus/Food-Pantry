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
    postApiFoodPantryNeededItemsPagesCitiesByCityAndPantryName: build.mutation<
      PostApiFoodPantryNeededItemsPagesCitiesByCityAndPantryNameApiResponse,
      PostApiFoodPantryNeededItemsPagesCitiesByCityAndPantryNameApiArg
    >({
      query: (queryArg) => ({
        url: `/api/FoodPantryNeededItems/pages/cities/${queryArg.city}/${queryArg.pantryName}`,
        method: "POST",
        body: queryArg.body,
      }),
    }),
    postApiFoodPantryNeededItemsPagesStatesByStateAndPantryName: build.mutation<
      PostApiFoodPantryNeededItemsPagesStatesByStateAndPantryNameApiResponse,
      PostApiFoodPantryNeededItemsPagesStatesByStateAndPantryNameApiArg
    >({
      query: (queryArg) => ({
        url: `/api/FoodPantryNeededItems/pages/states/${queryArg.state}/${queryArg.pantryName}`,
        method: "POST",
        body: queryArg.body,
      }),
    }),
    postApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryName:
      build.mutation<
        PostApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryNameApiResponse,
        PostApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryNameApiArg
      >({
        query: (queryArg) => ({
          url: `/api/FoodPantryNeededItems/pages/countries/${queryArg.country}/${queryArg.pantryName}`,
          method: "POST",
          body: queryArg.body,
        }),
      }),
    getApiFoodPantryNeededItemsPagesByPantryNameAndAddressItems: build.query<
      GetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiResponse,
      GetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiArg
    >({
      query: (queryArg) => ({
        url: `/api/FoodPantryNeededItems/pages/${queryArg.pantryName}/${queryArg.address}/items`,
      }),
    }),
    postApiFoodPantryNeededItemsPagesByPantryNameAndAddressItems:
      build.mutation<
        PostApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiResponse,
        PostApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiArg
      >({
        query: (queryArg) => ({
          url: `/api/FoodPantryNeededItems/pages/${queryArg.pantryName}/${queryArg.address}/items`,
          method: "POST",
          body: queryArg.body,
        }),
      }),
    deleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsName:
      build.mutation<
        DeleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsNameApiResponse,
        DeleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsNameApiArg
      >({
        query: (queryArg) => ({
          url: `/api/FoodPantryNeededItems/pages/${queryArg.pantryName}/${queryArg.address}/items/${queryArg.name}`,
          method: "DELETE",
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
export type PostApiFoodPantryNeededItemsPagesCitiesByCityAndPantryNameApiResponse =
  unknown;
export type PostApiFoodPantryNeededItemsPagesCitiesByCityAndPantryNameApiArg = {
  pantryName: string;
  city: string;
  body: string;
};
export type PostApiFoodPantryNeededItemsPagesStatesByStateAndPantryNameApiResponse =
  unknown;
export type PostApiFoodPantryNeededItemsPagesStatesByStateAndPantryNameApiArg =
  {
    pantryName: string;
    state: string;
    body: string;
  };
export type PostApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryNameApiResponse =
  unknown;
export type PostApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryNameApiArg =
  {
    pantryName: string;
    country: string;
    body: string;
  };
export type GetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiResponse =
  /** status 200 OK */ string[];
export type GetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiArg =
  {
    pantryName: string;
    address: string;
  };
export type PostApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiResponse =
  unknown;
export type PostApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsApiArg =
  {
    pantryName: string;
    address: string;
    body: string;
  };
export type DeleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsNameApiResponse =
  unknown;
export type DeleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsNameApiArg =
  {
    pantryName: string;
    address: string;
    name: string;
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
export type LocationAddressLocation = {
  $type?: "address";
  city: string;
  state: string;
  country: string;
};
export type Location = LocationGeoLocation | LocationAddressLocation;
export const {
  useGetApiFoodPantryNeededItemsQuery,
  useLazyGetApiFoodPantryNeededItemsQuery,
  usePostApiFoodPantryNeededItemsPagesCitiesByCityAndPantryNameMutation,
  usePostApiFoodPantryNeededItemsPagesStatesByStateAndPantryNameMutation,
  usePostApiFoodPantryNeededItemsPagesCountriesByCountryAndPantryNameMutation,
  useGetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsQuery,
  useLazyGetApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsQuery,
  usePostApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsMutation,
  useDeleteApiFoodPantryNeededItemsPagesByPantryNameAndAddressItemsNameMutation,
} = injectedRtkApi;
