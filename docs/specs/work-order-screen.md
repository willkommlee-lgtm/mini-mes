# Spec: Work Order screen — completing the vertical slice

The browser half of the slice. When this is done, data goes from SQL Server to a
table a person can look at, and the pattern for the remaining eight modules is
fixed.

Covers plan tasks: React page calling the API, CORS, Ant Design, TanStack Query.

## Build the shell, not just a page

Nine modules are coming. Build the application shell now — a sidebar layout with
routing — so every later module adds a route and a page and nothing else. The
same reasoning as the backend: establish the pattern once, in the slice.

Only Work Orders is implemented. The other eight menu entries exist and render a
simple "not built yet" placeholder.

## Libraries to add

| Package | For |
|---------|-----|
| `antd` | Layout, Menu, Table, Tag, Select |
| `@tanstack/react-query` | Server state: fetching, caching, loading and error states |
| `react-router-dom` | Routing |

Nothing else. Use the built-in `fetch`; an HTTP client library is not needed for
two endpoints.

## CORS

The front end runs on `http://localhost:5173`, the API on its own HTTPS port, so
the browser blocks the call until the API allows that origin.

Configure a named CORS policy in `Program.cs` allowing the Vite dev origin, and
call `UseCors` **before** `MapControllers`. Read the allowed origin from
configuration rather than hard-coding it, so deployment can change it.

## Front-end structure

```
web/src/
├─ api/
│  ├─ client.ts              fetch wrapper, base URL, error handling
│  └─ workOrders.ts          typed calls to the two endpoints
├─ types/
│  └─ workOrder.ts           WorkOrder DTO type, WorkOrderStatus union
├─ layout/
│  └─ AppLayout.tsx          sidebar + header, renders the routed page
├─ pages/
│  ├─ WorkOrdersPage.tsx
│  └─ PlaceholderPage.tsx    used by the eight unbuilt modules
├─ App.tsx                   routes
└─ main.tsx                  QueryClientProvider, BrowserRouter, antd config
```

The API base URL comes from `VITE_API_BASE_URL` in `web/.env.development`. That
file holds a URL, not a secret, and should be committed — check it is not caught
by the root `.gitignore`.

## Sidebar

| Menu entry | Route | State |
|------------|-------|-------|
| Work Orders | `/work-orders` | implemented |
| Master Data | `/master-data` | placeholder |
| Inventory | `/inventory` | placeholder |
| Production | `/production` | placeholder |
| Inspection | `/inspection` | placeholder |
| Traceability | `/traceability` | placeholder |
| Equipment | `/equipment` | placeholder |
| Recipes | `/recipes` | placeholder |
| Dashboard | `/dashboard` | placeholder |

`/` redirects to `/work-orders`.

## Work Orders page

An Ant Design `Table` fed by `useQuery`.

| Column | Rendering |
|--------|-----------|
| Work order no | plain text |
| Item | plain text |
| Planned qty | right-aligned, three decimals |
| Status | `Tag` — Draft grey, Released blue, InProgress orange, Completed green, Cancelled red |
| Priority | right-aligned |
| Equipment | plain text, dash when null |
| Planned start | local time `YYYY-MM-DD HH:mm`, dash when null |
| Planned end | same |

Dates arrive as UTC with a `Z`. Display them in the browser's local time — a
plant operator reads wall-clock time, not UTC.

Above the table, a `Select` filtering by status (including an "All" option) that
drives the query. Changing it refetches; TanStack Query caches per status value.

Loading state uses the Table's own `loading` prop. On error, show an Ant Design
`Alert` with a retry button rather than an empty table.

## Done when

1. `npm run dev` and `dotnet watch` both running, the page lists six work orders
2. Order is priority, then planned start, with the unscheduled order last within
   priority 100
3. The status filter narrows the list and the URL of the API call changes
4. Stopping the API shows the error state, not a blank page
5. No CORS errors in the browser console
6. `npm run build` passes with no TypeScript errors

## Out of scope

Creating or editing work orders, authentication, pagination, and any real
content behind the eight placeholder routes.
