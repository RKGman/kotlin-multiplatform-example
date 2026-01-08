#!/bin/bash

# This script helps convert the remaining components by identifying
# the subscribe patterns that need to be converted to async/await

echo "=== PRODUCT-LIST COMPONENT ==="
grep -n "\.subscribe(" product-list/product-list.component.ts | head -10

echo ""
echo "=== PRODUCT-DETAIL COMPONENT ==="
grep -n "\.subscribe(" product-detail/product-detail.component.ts | head -10

echo ""
echo "=== PRODUCT-WIZARD COMPONENT ==="
grep -n "\.subscribe(" product-wizard/product-wizard.component.ts | head -10

echo ""
echo "=== SETTINGS COMPONENT ==="
grep -n "\.subscribe(" settings/settings.component.ts | head -10
