using DBLayer.Models;
using Microsoft.OData.Edm;
using Microsoft.OData.ModelBuilder;

namespace BackendLab1.OData
{
    public static class ODataConfigurator
    {
        public static IEdmModel GetEdmModel()
        {
            var builder = new ODataConventionModelBuilder();

            builder.EntitySet<Recipe>("Recipes");

            builder.EntitySet<Cuisine>("Cuisines");
            builder.EntitySet<Ingredient>("Ingredients");
            builder.EntitySet<Allergen>("Allergens");

            return builder.GetEdmModel();
        }
    }
}
