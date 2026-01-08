package com.bakersmate.shared.data

import com.bakersmate.shared.dto.products.Ingredient

/**
 * System-provided ingredient data
 *
 * This object contains a comprehensive list of common baking ingredients
 * organized by category. These ingredients are available to all users
 * and do not require API calls to retrieve.
 *
 * Total ingredients: ~150
 */
object SystemIngredients {
    /**
     * Complete list of all system ingredients
     */
    val ALL_INGREDIENTS: List<Ingredient> = listOf(
        // FLOURS (20 ingredients)
        Ingredient(
            id = "flour-all-purpose",
            ingredientName = "All-Purpose Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-bread",
            ingredientName = "Bread Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-whole-wheat",
            ingredientName = "Whole Wheat Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-cake",
            ingredientName = "Cake Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-pastry",
            ingredientName = "Pastry Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-rye",
            ingredientName = "Rye Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-spelt",
            ingredientName = "Spelt Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-00",
            ingredientName = "00 Flour (Italian)",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-almond",
            ingredientName = "Almond Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-coconut",
            ingredientName = "Coconut Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-oat",
            ingredientName = "Oat Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-rice",
            ingredientName = "Rice Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-buckwheat",
            ingredientName = "Buckwheat Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-gluten-free",
            ingredientName = "Gluten-Free Flour Blend",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-semolina",
            ingredientName = "Semolina Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-corn",
            ingredientName = "Corn Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-chickpea",
            ingredientName = "Chickpea Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-self-rising",
            ingredientName = "Self-Rising Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-durum",
            ingredientName = "Durum Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flour-kamut",
            ingredientName = "Kamut Flour",
            category = "Flour",
            defaultUnit = "grams"
        ),

        // LIQUIDS (15 ingredients)
        Ingredient(
            id = "liquid-water",
            ingredientName = "Water",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-milk-whole",
            ingredientName = "Whole Milk",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-milk-skim",
            ingredientName = "Skim Milk",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-milk-2percent",
            ingredientName = "2% Milk",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-buttermilk",
            ingredientName = "Buttermilk",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-heavy-cream",
            ingredientName = "Heavy Cream",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-half-and-half",
            ingredientName = "Half and Half",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-coffee",
            ingredientName = "Coffee (brewed)",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-espresso",
            ingredientName = "Espresso",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-orange-juice",
            ingredientName = "Orange Juice",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-lemon-juice",
            ingredientName = "Lemon Juice",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-apple-cider",
            ingredientName = "Apple Cider",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-beer",
            ingredientName = "Beer",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-rum",
            ingredientName = "Rum",
            category = "Liquid",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "liquid-brandy",
            ingredientName = "Brandy",
            category = "Liquid",
            defaultUnit = "ml"
        ),

        // SWEETENERS (20 ingredients)
        Ingredient(
            id = "sugar-granulated",
            ingredientName = "Granulated Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-brown",
            ingredientName = "Brown Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-brown-dark",
            ingredientName = "Dark Brown Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-powdered",
            ingredientName = "Powdered Sugar (Confectioners)",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-caster",
            ingredientName = "Caster Sugar (Superfine)",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-demerara",
            ingredientName = "Demerara Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-turbinado",
            ingredientName = "Turbinado Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sugar-muscovado",
            ingredientName = "Muscovado Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sweetener-honey",
            ingredientName = "Honey",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sweetener-maple-syrup",
            ingredientName = "Maple Syrup",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-molasses",
            ingredientName = "Molasses",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-corn-syrup",
            ingredientName = "Corn Syrup",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-golden-syrup",
            ingredientName = "Golden Syrup",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-agave",
            ingredientName = "Agave Nectar",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-stevia",
            ingredientName = "Stevia",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sweetener-coconut-sugar",
            ingredientName = "Coconut Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sweetener-date-sugar",
            ingredientName = "Date Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "sweetener-malt-syrup",
            ingredientName = "Malt Syrup",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-rice-syrup",
            ingredientName = "Rice Syrup",
            category = "Sugar",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "sweetener-invert-sugar",
            ingredientName = "Invert Sugar",
            category = "Sugar",
            defaultUnit = "grams"
        ),

        // FATS (15 ingredients)
        Ingredient(
            id = "fat-butter-unsalted",
            ingredientName = "Unsalted Butter",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-butter-salted",
            ingredientName = "Salted Butter",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-butter-european",
            ingredientName = "European Butter",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-oil-vegetable",
            ingredientName = "Vegetable Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-olive",
            ingredientName = "Olive Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-olive-extra-virgin",
            ingredientName = "Extra Virgin Olive Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-canola",
            ingredientName = "Canola Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-coconut",
            ingredientName = "Coconut Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-avocado",
            ingredientName = "Avocado Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-shortening",
            ingredientName = "Vegetable Shortening",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-lard",
            ingredientName = "Lard",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-ghee",
            ingredientName = "Ghee",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-margarine",
            ingredientName = "Margarine",
            category = "Fat",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "fat-oil-sesame",
            ingredientName = "Sesame Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),
        Ingredient(
            id = "fat-oil-grapeseed",
            ingredientName = "Grapeseed Oil",
            category = "Fat",
            defaultUnit = "ml"
        ),

        // LEAVENING AGENTS (10 ingredients)
        Ingredient(
            id = "leavening-yeast-active-dry",
            ingredientName = "Active Dry Yeast",
            category = "Leavening",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "leavening-yeast-instant",
            ingredientName = "Instant Yeast",
            category = "Leavening",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "leavening-yeast-fresh",
            ingredientName = "Fresh Yeast (Cake Yeast)",
            category = "Leavening",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "leavening-sourdough-starter",
            ingredientName = "Sourdough Starter",
            category = "Leavening",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "leavening-baking-powder",
            ingredientName = "Baking Powder",
            category = "Leavening",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "leavening-baking-soda",
            ingredientName = "Baking Soda",
            category = "Leavening",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "leavening-cream-of-tartar",
            ingredientName = "Cream of Tartar",
            category = "Leavening",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "leavening-ammonium-carbonate",
            ingredientName = "Ammonium Carbonate (Baker's Ammonia)",
            category = "Leavening",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "leavening-poolish",
            ingredientName = "Poolish (Pre-ferment)",
            category = "Leavening",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "leavening-biga",
            ingredientName = "Biga (Pre-ferment)",
            category = "Leavening",
            defaultUnit = "grams"
        ),

        // DAIRY & EGGS (12 ingredients)
        Ingredient(
            id = "dairy-eggs-large",
            ingredientName = "Large Eggs",
            category = "Eggs",
            defaultUnit = "each"
        ),
        Ingredient(
            id = "dairy-egg-whites",
            ingredientName = "Egg Whites",
            category = "Eggs",
            defaultUnit = "each"
        ),
        Ingredient(
            id = "dairy-egg-yolks",
            ingredientName = "Egg Yolks",
            category = "Eggs",
            defaultUnit = "each"
        ),
        Ingredient(
            id = "dairy-cream-cheese",
            ingredientName = "Cream Cheese",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-ricotta",
            ingredientName = "Ricotta Cheese",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-mascarpone",
            ingredientName = "Mascarpone Cheese",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-sour-cream",
            ingredientName = "Sour Cream",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-yogurt",
            ingredientName = "Yogurt (Plain)",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-greek-yogurt",
            ingredientName = "Greek Yogurt",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-milk-powder",
            ingredientName = "Milk Powder (Dry Milk)",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-condensed-milk",
            ingredientName = "Sweetened Condensed Milk",
            category = "Dairy",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "dairy-evaporated-milk",
            ingredientName = "Evaporated Milk",
            category = "Dairy",
            defaultUnit = "ml"
        ),

        // SALT (5 ingredients)
        Ingredient(
            id = "salt-table",
            ingredientName = "Table Salt",
            category = "Salt",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "salt-kosher",
            ingredientName = "Kosher Salt",
            category = "Salt",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "salt-sea",
            ingredientName = "Sea Salt",
            category = "Salt",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "salt-flake",
            ingredientName = "Flake Salt (Maldon)",
            category = "Salt",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "salt-himalayan",
            ingredientName = "Himalayan Pink Salt",
            category = "Salt",
            defaultUnit = "tsp"
        ),

        // SPICES & FLAVORINGS (25 ingredients)
        Ingredient(
            id = "flavor-vanilla-extract",
            ingredientName = "Vanilla Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-vanilla-bean",
            ingredientName = "Vanilla Bean",
            category = "Flavoring",
            defaultUnit = "each"
        ),
        Ingredient(
            id = "flavor-almond-extract",
            ingredientName = "Almond Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-lemon-extract",
            ingredientName = "Lemon Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-orange-extract",
            ingredientName = "Orange Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-peppermint-extract",
            ingredientName = "Peppermint Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-cinnamon",
            ingredientName = "Ground Cinnamon",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-nutmeg",
            ingredientName = "Ground Nutmeg",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-ginger",
            ingredientName = "Ground Ginger",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-cloves",
            ingredientName = "Ground Cloves",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-cardamom",
            ingredientName = "Ground Cardamom",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-allspice",
            ingredientName = "Ground Allspice",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-pumpkin-pie",
            ingredientName = "Pumpkin Pie Spice",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-anise",
            ingredientName = "Anise Seeds",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-fennel",
            ingredientName = "Fennel Seeds",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "spice-caraway",
            ingredientName = "Caraway Seeds",
            category = "Spice",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-cocoa-powder",
            ingredientName = "Cocoa Powder (Unsweetened)",
            category = "Flavoring",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flavor-cocoa-dutch",
            ingredientName = "Dutch-Process Cocoa Powder",
            category = "Flavoring",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "flavor-espresso-powder",
            ingredientName = "Espresso Powder (Instant)",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-lemon-zest",
            ingredientName = "Lemon Zest",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-orange-zest",
            ingredientName = "Orange Zest",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-rose-water",
            ingredientName = "Rose Water",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-orange-blossom-water",
            ingredientName = "Orange Blossom Water",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-maple-extract",
            ingredientName = "Maple Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),
        Ingredient(
            id = "flavor-coconut-extract",
            ingredientName = "Coconut Extract",
            category = "Flavoring",
            defaultUnit = "tsp"
        ),

        // ADD-INS (30 ingredients)
        Ingredient(
            id = "addin-chocolate-chips",
            ingredientName = "Chocolate Chips (Semi-sweet)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-chocolate-chips-dark",
            ingredientName = "Dark Chocolate Chips",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-chocolate-chips-white",
            ingredientName = "White Chocolate Chips",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-chocolate-chunks",
            ingredientName = "Chocolate Chunks",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-walnuts",
            ingredientName = "Walnuts (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-pecans",
            ingredientName = "Pecans (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-almonds",
            ingredientName = "Almonds (sliced/chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-hazelnuts",
            ingredientName = "Hazelnuts (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-pistachios",
            ingredientName = "Pistachios (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-macadamia",
            ingredientName = "Macadamia Nuts (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-peanuts",
            ingredientName = "Peanuts (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-raisins",
            ingredientName = "Raisins",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-cranberries-dried",
            ingredientName = "Dried Cranberries",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-cherries-dried",
            ingredientName = "Dried Cherries",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-apricots-dried",
            ingredientName = "Dried Apricots (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-dates-chopped",
            ingredientName = "Dates (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-figs-dried",
            ingredientName = "Dried Figs (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-coconut-shredded",
            ingredientName = "Shredded Coconut (Sweetened)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-coconut-unsweetened",
            ingredientName = "Shredded Coconut (Unsweetened)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-sunflower-seeds",
            ingredientName = "Sunflower Seeds",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-pumpkin-seeds",
            ingredientName = "Pumpkin Seeds (Pepitas)",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-flax-seeds",
            ingredientName = "Flax Seeds",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-chia-seeds",
            ingredientName = "Chia Seeds",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-sesame-seeds",
            ingredientName = "Sesame Seeds",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-poppy-seeds",
            ingredientName = "Poppy Seeds",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-oats-rolled",
            ingredientName = "Rolled Oats",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-oats-quick",
            ingredientName = "Quick Oats",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-bran",
            ingredientName = "Wheat Bran",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-wheat-germ",
            ingredientName = "Wheat Germ",
            category = "Add-in",
            defaultUnit = "grams"
        ),
        Ingredient(
            id = "addin-crystallized-ginger",
            ingredientName = "Crystallized Ginger (chopped)",
            category = "Add-in",
            defaultUnit = "grams"
        ),

        // OTHER (special ingredient for custom entries)
        Ingredient(
            id = "other",
            ingredientName = "Other (Custom Ingredient)",
            category = "Other",
            defaultUnit = "grams"
        )
    )

    /**
     * Get ingredients by category
     */
    fun getByCategory(category: String): List<Ingredient> {
        return ALL_INGREDIENTS.filter { it.category == category }
    }

    /**
     * Get all unique categories
     */
    fun getAllCategories(): List<String> {
        return ALL_INGREDIENTS.map { it.category }.distinct().sorted()
    }
}
