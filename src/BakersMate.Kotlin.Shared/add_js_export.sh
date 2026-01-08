#!/bin/bash
# Add @JsExport to all DTO files

for file in src/commonMain/kotlin/com/bakersmate/shared/dto/**/*.kt; do
  # Check if file already has JsExport import
  if ! grep -q "import kotlin.js.JsExport" "$file"; then
    # Add import after package declaration
    sed -i '/^package /a\import kotlin.js.JsExport' "$file"
  fi
  
  # Add @JsExport annotation before data class declarations
  sed -i 's/^\(data class \)/@JsExport\n\1/' "$file"
  
  # Add @JsExport annotation before class declarations (non-data classes)
  sed -i 's/^\(class \)/@JsExport\n\1/' "$file"
  
  # Add @JsExport annotation before enum class declarations
  sed -i 's/^\(enum class \)/@JsExport\n\1/' "$file"
done

echo "Added @JsExport to all DTO files"
