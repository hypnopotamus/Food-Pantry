import { createApi, fetchBaseQuery } from '@reduxjs/toolkit/query/react'

export const apiTemplate = createApi({
    baseQuery: fetchBaseQuery({ baseUrl: '/' }),
    endpoints: () => ({}),
})