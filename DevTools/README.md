# DevTools

This folder contains development utility scripts for the Baker's Mate project.

## generate-ingredient-guids.js

### Purpose
Generates the frontend ingredient data file (`src/BakersMate.Angular/src/app/data/ingredients.data.ts`) from the CSV seed data with deterministic GUIDs that match the backend database.

### When to Use
Run this script whenever you:
- Add new ingredients to `src/BakersMate.Data/SeedData/ingredients.csv`
- Modify existing ingredient names in the CSV
- Need to regenerate the frontend ingredient list to match the database

### How to Run
From the project root directory:
```bash
node DevTools/generate-ingredient-guids.js
```

### What It Does
1. Reads `src/BakersMate.Data/SeedData/ingredients.csv`
2. Generates deterministic GUIDs using MD5 hash (matching C# migration logic)
3. Creates/overwrites `src/BakersMate.Angular/src/app/data/ingredients.data.ts`
4. Ensures frontend and backend ingredient GUIDs stay synchronized

### After Running
You must rebuild the Angular application:
```bash
cd src/BakersMate.Angular
npm run build
```

### Important Notes
- The GUID generation logic matches the C# `Guid(byte[])` constructor byte ordering
- Frontend and backend must have matching GUIDs for ingredients to work correctly
- This is a one-time generation tool - the Angular app does not need this script to run
