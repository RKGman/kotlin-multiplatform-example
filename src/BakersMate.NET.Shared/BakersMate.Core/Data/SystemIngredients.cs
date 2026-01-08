using System.Collections.Generic;
using System.Linq;
using BakersMate.Core.Models.Products;

namespace BakersMate.Core.Data;

/// <summary>
/// System-provided ingredient data
///
/// This class contains a comprehensive list of common baking ingredients
/// organized by category. These ingredients are available to all users
/// and do not require API calls to retrieve.
///
/// Total ingredients: 152
/// </summary>
public static class SystemIngredients
{
    /// <summary>
    /// Complete list of all system ingredients
    /// </summary>
    public static readonly List<Ingredient> AllIngredients = new List<Ingredient>
    {
        // FLOURS (20 ingredients)
        new Ingredient
        {
            Id = "flour-all-purpose",
            IngredientName = "All-Purpose Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-bread",
            IngredientName = "Bread Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-whole-wheat",
            IngredientName = "Whole Wheat Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-cake",
            IngredientName = "Cake Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-pastry",
            IngredientName = "Pastry Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-rye",
            IngredientName = "Rye Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-spelt",
            IngredientName = "Spelt Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-00",
            IngredientName = "00 Flour (Italian)",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-almond",
            IngredientName = "Almond Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-coconut",
            IngredientName = "Coconut Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-oat",
            IngredientName = "Oat Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-rice",
            IngredientName = "Rice Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-buckwheat",
            IngredientName = "Buckwheat Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-gluten-free",
            IngredientName = "Gluten-Free Flour Blend",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-semolina",
            IngredientName = "Semolina Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-corn",
            IngredientName = "Corn Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-chickpea",
            IngredientName = "Chickpea Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-self-rising",
            IngredientName = "Self-Rising Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-durum",
            IngredientName = "Durum Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flour-kamut",
            IngredientName = "Kamut Flour",
            Category = "Flour",
            DefaultUnit = "grams"
        },

        // LIQUIDS (15 ingredients)
        new Ingredient
        {
            Id = "liquid-water",
            IngredientName = "Water",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-milk-whole",
            IngredientName = "Whole Milk",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-milk-skim",
            IngredientName = "Skim Milk",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-milk-2percent",
            IngredientName = "2% Milk",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-buttermilk",
            IngredientName = "Buttermilk",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-heavy-cream",
            IngredientName = "Heavy Cream",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-half-and-half",
            IngredientName = "Half and Half",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-coffee",
            IngredientName = "Coffee (brewed)",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-espresso",
            IngredientName = "Espresso",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-orange-juice",
            IngredientName = "Orange Juice",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-lemon-juice",
            IngredientName = "Lemon Juice",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-apple-cider",
            IngredientName = "Apple Cider",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-beer",
            IngredientName = "Beer",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-rum",
            IngredientName = "Rum",
            Category = "Liquid",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "liquid-brandy",
            IngredientName = "Brandy",
            Category = "Liquid",
            DefaultUnit = "ml"
        },

        // SWEETENERS (20 ingredients)
        new Ingredient
        {
            Id = "sugar-granulated",
            IngredientName = "Granulated Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-brown",
            IngredientName = "Brown Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-brown-dark",
            IngredientName = "Dark Brown Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-powdered",
            IngredientName = "Powdered Sugar (Confectioners)",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-caster",
            IngredientName = "Caster Sugar (Superfine)",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-demerara",
            IngredientName = "Demerara Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-turbinado",
            IngredientName = "Turbinado Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sugar-muscovado",
            IngredientName = "Muscovado Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sweetener-honey",
            IngredientName = "Honey",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sweetener-maple-syrup",
            IngredientName = "Maple Syrup",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-molasses",
            IngredientName = "Molasses",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-corn-syrup",
            IngredientName = "Corn Syrup",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-golden-syrup",
            IngredientName = "Golden Syrup",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-agave",
            IngredientName = "Agave Nectar",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-stevia",
            IngredientName = "Stevia",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sweetener-coconut-sugar",
            IngredientName = "Coconut Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sweetener-date-sugar",
            IngredientName = "Date Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "sweetener-malt-syrup",
            IngredientName = "Malt Syrup",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-rice-syrup",
            IngredientName = "Rice Syrup",
            Category = "Sugar",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "sweetener-invert-sugar",
            IngredientName = "Invert Sugar",
            Category = "Sugar",
            DefaultUnit = "grams"
        },

        // FATS (15 ingredients)
        new Ingredient
        {
            Id = "fat-butter-unsalted",
            IngredientName = "Unsalted Butter",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-butter-salted",
            IngredientName = "Salted Butter",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-butter-european",
            IngredientName = "European Butter",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-oil-vegetable",
            IngredientName = "Vegetable Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-olive",
            IngredientName = "Olive Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-olive-extra-virgin",
            IngredientName = "Extra Virgin Olive Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-canola",
            IngredientName = "Canola Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-coconut",
            IngredientName = "Coconut Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-avocado",
            IngredientName = "Avocado Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-shortening",
            IngredientName = "Vegetable Shortening",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-lard",
            IngredientName = "Lard",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-ghee",
            IngredientName = "Ghee",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-margarine",
            IngredientName = "Margarine",
            Category = "Fat",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "fat-oil-sesame",
            IngredientName = "Sesame Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },
        new Ingredient
        {
            Id = "fat-oil-grapeseed",
            IngredientName = "Grapeseed Oil",
            Category = "Fat",
            DefaultUnit = "ml"
        },

        // LEAVENING AGENTS (10 ingredients)
        new Ingredient
        {
            Id = "leavening-yeast-active-dry",
            IngredientName = "Active Dry Yeast",
            Category = "Leavening",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "leavening-yeast-instant",
            IngredientName = "Instant Yeast",
            Category = "Leavening",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "leavening-yeast-fresh",
            IngredientName = "Fresh Yeast (Cake Yeast)",
            Category = "Leavening",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "leavening-sourdough-starter",
            IngredientName = "Sourdough Starter",
            Category = "Leavening",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "leavening-baking-powder",
            IngredientName = "Baking Powder",
            Category = "Leavening",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "leavening-baking-soda",
            IngredientName = "Baking Soda",
            Category = "Leavening",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "leavening-cream-of-tartar",
            IngredientName = "Cream of Tartar",
            Category = "Leavening",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "leavening-ammonium-carbonate",
            IngredientName = "Ammonium Carbonate (Baker's Ammonia)",
            Category = "Leavening",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "leavening-poolish",
            IngredientName = "Poolish (Pre-ferment)",
            Category = "Leavening",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "leavening-biga",
            IngredientName = "Biga (Pre-ferment)",
            Category = "Leavening",
            DefaultUnit = "grams"
        },

        // DAIRY & EGGS (12 ingredients)
        new Ingredient
        {
            Id = "dairy-eggs-large",
            IngredientName = "Large Eggs",
            Category = "Eggs",
            DefaultUnit = "each"
        },
        new Ingredient
        {
            Id = "dairy-egg-whites",
            IngredientName = "Egg Whites",
            Category = "Eggs",
            DefaultUnit = "each"
        },
        new Ingredient
        {
            Id = "dairy-egg-yolks",
            IngredientName = "Egg Yolks",
            Category = "Eggs",
            DefaultUnit = "each"
        },
        new Ingredient
        {
            Id = "dairy-cream-cheese",
            IngredientName = "Cream Cheese",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-ricotta",
            IngredientName = "Ricotta Cheese",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-mascarpone",
            IngredientName = "Mascarpone Cheese",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-sour-cream",
            IngredientName = "Sour Cream",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-yogurt",
            IngredientName = "Yogurt (Plain)",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-greek-yogurt",
            IngredientName = "Greek Yogurt",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-milk-powder",
            IngredientName = "Milk Powder (Dry Milk)",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-condensed-milk",
            IngredientName = "Sweetened Condensed Milk",
            Category = "Dairy",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "dairy-evaporated-milk",
            IngredientName = "Evaporated Milk",
            Category = "Dairy",
            DefaultUnit = "ml"
        },

        // SALT (5 ingredients)
        new Ingredient
        {
            Id = "salt-table",
            IngredientName = "Table Salt",
            Category = "Salt",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "salt-kosher",
            IngredientName = "Kosher Salt",
            Category = "Salt",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "salt-sea",
            IngredientName = "Sea Salt",
            Category = "Salt",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "salt-flake",
            IngredientName = "Flake Salt (Maldon)",
            Category = "Salt",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "salt-himalayan",
            IngredientName = "Himalayan Pink Salt",
            Category = "Salt",
            DefaultUnit = "tsp"
        },

        // SPICES & FLAVORINGS (25 ingredients)
        new Ingredient
        {
            Id = "flavor-vanilla-extract",
            IngredientName = "Vanilla Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-vanilla-bean",
            IngredientName = "Vanilla Bean",
            Category = "Flavoring",
            DefaultUnit = "each"
        },
        new Ingredient
        {
            Id = "flavor-almond-extract",
            IngredientName = "Almond Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-lemon-extract",
            IngredientName = "Lemon Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-orange-extract",
            IngredientName = "Orange Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-peppermint-extract",
            IngredientName = "Peppermint Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-cinnamon",
            IngredientName = "Ground Cinnamon",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-nutmeg",
            IngredientName = "Ground Nutmeg",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-ginger",
            IngredientName = "Ground Ginger",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-cloves",
            IngredientName = "Ground Cloves",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-cardamom",
            IngredientName = "Ground Cardamom",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-allspice",
            IngredientName = "Ground Allspice",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-pumpkin-pie",
            IngredientName = "Pumpkin Pie Spice",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-anise",
            IngredientName = "Anise Seeds",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-fennel",
            IngredientName = "Fennel Seeds",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "spice-caraway",
            IngredientName = "Caraway Seeds",
            Category = "Spice",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-cocoa-powder",
            IngredientName = "Cocoa Powder (Unsweetened)",
            Category = "Flavoring",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flavor-cocoa-dutch",
            IngredientName = "Dutch-Process Cocoa Powder",
            Category = "Flavoring",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "flavor-espresso-powder",
            IngredientName = "Espresso Powder (Instant)",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-lemon-zest",
            IngredientName = "Lemon Zest",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-orange-zest",
            IngredientName = "Orange Zest",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-rose-water",
            IngredientName = "Rose Water",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-orange-blossom-water",
            IngredientName = "Orange Blossom Water",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-maple-extract",
            IngredientName = "Maple Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },
        new Ingredient
        {
            Id = "flavor-coconut-extract",
            IngredientName = "Coconut Extract",
            Category = "Flavoring",
            DefaultUnit = "tsp"
        },

        // ADD-INS (30 ingredients)
        new Ingredient
        {
            Id = "addin-chocolate-chips",
            IngredientName = "Chocolate Chips (Semi-sweet)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-chocolate-chips-dark",
            IngredientName = "Dark Chocolate Chips",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-chocolate-chips-white",
            IngredientName = "White Chocolate Chips",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-chocolate-chunks",
            IngredientName = "Chocolate Chunks",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-walnuts",
            IngredientName = "Walnuts (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-pecans",
            IngredientName = "Pecans (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-almonds",
            IngredientName = "Almonds (sliced/chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-hazelnuts",
            IngredientName = "Hazelnuts (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-pistachios",
            IngredientName = "Pistachios (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-macadamia",
            IngredientName = "Macadamia Nuts (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-peanuts",
            IngredientName = "Peanuts (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-raisins",
            IngredientName = "Raisins",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-cranberries-dried",
            IngredientName = "Dried Cranberries",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-cherries-dried",
            IngredientName = "Dried Cherries",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-apricots-dried",
            IngredientName = "Dried Apricots (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-dates-chopped",
            IngredientName = "Dates (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-figs-dried",
            IngredientName = "Dried Figs (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-coconut-shredded",
            IngredientName = "Shredded Coconut (Sweetened)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-coconut-unsweetened",
            IngredientName = "Shredded Coconut (Unsweetened)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-sunflower-seeds",
            IngredientName = "Sunflower Seeds",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-pumpkin-seeds",
            IngredientName = "Pumpkin Seeds (Pepitas)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-flax-seeds",
            IngredientName = "Flax Seeds",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-chia-seeds",
            IngredientName = "Chia Seeds",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-sesame-seeds",
            IngredientName = "Sesame Seeds",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-poppy-seeds",
            IngredientName = "Poppy Seeds",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-oats-rolled",
            IngredientName = "Rolled Oats",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-oats-quick",
            IngredientName = "Quick Oats",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-bran",
            IngredientName = "Wheat Bran",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-wheat-germ",
            IngredientName = "Wheat Germ",
            Category = "Add-in",
            DefaultUnit = "grams"
        },
        new Ingredient
        {
            Id = "addin-crystallized-ginger",
            IngredientName = "Crystallized Ginger (chopped)",
            Category = "Add-in",
            DefaultUnit = "grams"
        },

        // OTHER (special ingredient for custom entries)
        new Ingredient
        {
            Id = "other",
            IngredientName = "Other (Custom Ingredient)",
            Category = "Other",
            DefaultUnit = "grams"
        }
    };

    /// <summary>
    /// Get ingredients by category
    /// </summary>
    /// <param name="category">Category name</param>
    /// <returns>List of ingredients in the specified category</returns>
    public static List<Ingredient> GetByCategory(string category)
    {
        return AllIngredients.Where(i => i.Category == category).ToList();
    }

    /// <summary>
    /// Get all unique categories
    /// </summary>
    /// <returns>Sorted list of category names</returns>
    public static List<string> GetAllCategories()
    {
        return AllIngredients.Select(i => i.Category).Distinct().OrderBy(c => c).ToList();
    }
}
