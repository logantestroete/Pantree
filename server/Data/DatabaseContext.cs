using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using server.Pantree.Models.UserModels;
using server.Pantree.Models.DataModels;
using server.Pantree.Models.RecipeModels;

namespace Pantree.Data
{
    public class DatabaseContext : DbContext
    {
        public DatabaseContext(
            DbContextOptions<DatabaseContext> options)
            : base(options)
        {}

        // Set Tables
        public DbSet<User> Users => Set<User>();
        public DbSet<ExternalIssuers> ExternalIssuers => Set<ExternalIssuers>();
        public DbSet<UserPreferences> UserPreferences => Set<UserPreferences>();
        public DbSet<UserRecipeCollection> UserRecipeCollections => Set<UserRecipeCollection>();

        public DbSet<Recipe> Recipes => Set<Recipe>();
        public DbSet<Ingredient> Ingredients => Set<Ingredient>();
        public DbSet<UserCollectionRecipe> UserCollectionRecipes => Set<UserCollectionRecipe>();
        
        public DbSet<LookupItem> LookupMap => Set<LookupItem>();
        
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


        }
    }
}