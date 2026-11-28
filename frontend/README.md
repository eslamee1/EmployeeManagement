# Employee Management — frontend

React 19 + TypeScript + Vite dashboard for the Employee Management & Payroll API.

## Run

```powershell
npm install
npm run dev      # http://localhost:5173
```

The API is expected at `http://localhost:5080`. Override it by copying `.env.example` to
`.env.local` and editing `VITE_API_BASE_URL`.

## Scripts

| Script | Purpose |
|---|---|
| `npm run dev` | Vite dev server with HMR |
| `npm run build` | Type-check (`tsc -b`) and build the production bundle |
| `npm run preview` | Serve the built bundle |
| `npm run lint` | Lint with oxlint |

## Structure

```
src/
├─ api/          # typed fetch client + employee/payroll endpoints
├─ components/   # layout, modal, table, pagination, states, icons
├─ features/     # employee form/table/delete dialog, payslip view
├─ hooks/        # debounced value
├─ pages/        # employees, payroll
├─ styles/       # global CSS (design tokens + layout)
├─ types/        # API contracts
└─ utils/        # formatting helpers
```

All payroll figures are rendered directly from the API response; the UI performs no payroll
calculations.
