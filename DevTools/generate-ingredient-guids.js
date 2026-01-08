const crypto = require('crypto');
const fs = require('fs');
const path = require('path');

// Generate deterministic GUID using MD5 (same as C# migration)
// C# Guid constructor interprets bytes as little-endian for first 3 components
function generateDeterministicGuid(input) {
    const hash = crypto.createHash('md5').update(input).digest();

    // Match C# Guid(byte[]) byte ordering:
    // First 4 bytes: little-endian (reverse)
    // Next 2 bytes: little-endian (reverse)
    // Next 2 bytes: little-endian (reverse)
    // Last 8 bytes: big-endian (no reverse)

    const part1 = hash.slice(0, 4).reverse().toString('hex');
    const part2 = hash.slice(4, 6).reverse().toString('hex');
    const part3 = hash.slice(6, 8).reverse().toString('hex');
    const part4 = hash.slice(8, 10).toString('hex');
    const part5 = hash.slice(10, 16).toString('hex');

    return `${part1}-${part2}-${part3}-${part4}-${part5}`;
}

// Read CSV file
const csvPath = path.join(__dirname, 'src', 'BakersMate.Data', 'SeedData', 'ingredients.csv');
const csvContent = fs.readFileSync(csvPath, 'utf8');
const lines = csvContent.split('\n');

const ingredients = [];

// Skip header row
for (let i = 1; i < lines.length; i++) {
    const line = lines[i].trim();
    if (!line) continue;

    const parts = line.split(',');
    if (parts.length !== 4) continue;

    const ingredientName = parts[0].trim();
    const category = parts[1].trim();
    const defaultUnit = parts[2].trim();

    const id = generateDeterministicGuid(ingredientName);

    ingredients.push({
        id,
        ingredientName,
        category,
        defaultUnit
    });
}

// Generate TypeScript file content
const tsContent = `import { Ingredient } from '../models/product.model';

/**
 * Comprehensive list of system ingredients
 * Auto-generated from ingredients.csv
 * GUIDs are deterministic based on MD5 hash of ingredient name
 * Synchronized with database seed migration
 */
export const SYSTEM_INGREDIENTS: Ingredient[] = [
${ingredients.map(ing => `  { id: '${ing.id}', ingredientName: '${ing.ingredientName}', category: '${ing.category}', defaultUnit: '${ing.defaultUnit}' }`).join(',\n')}
];
`;

// Write to TypeScript file
const tsPath = path.join(__dirname, 'src', 'BakersMate.Angular', 'src', 'app', 'data', 'ingredients.data.ts');
fs.writeFileSync(tsPath, tsContent, 'utf8');

console.log(`Generated ${ingredients.length} ingredients with deterministic GUIDs`);
console.log(`Written to: ${tsPath}`);
