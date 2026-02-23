import type { ConfigFile } from '@rtk-query/codegen-openapi'

const config: ConfigFile = {
  schemaFile: 'http://localhost:5055/openapi/v1.json',
  apiFile: './src/api/api.template.ts',
  apiImport: 'apiTemplate',
  outputFile: './src/api/foodPantryApi.ts',
  exportName: 'foodPantryApi',
  hooks: {
    queries: true,
    lazyQueries: true,
    mutations: true,
  },
}

export default config