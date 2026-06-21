using Menu.Models;
using Microsoft.EntityFrameworkCore;

namespace Menu.Data
{
    public class MenuContext:DbContext
    {
        public MenuContext(DbContextOptions<MenuContext> options):base(options)
        {

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DishIngredient>().HasKey(di => new
            {
                di.IngredientId,
                di.DishId
            });
            modelBuilder.Entity<DishIngredient>().HasOne(d => d.Dish).WithMany(di => di.DishIngredients).HasForeignKey(id => id.DishId);
            modelBuilder.Entity<DishIngredient>().HasOne(i => i.Ingredient).WithMany(di => di.DishIngredients).HasForeignKey(i => i.IngredientId);

            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1 ,Name="Chiken",ImageUrl= "https://ichef.bbci.co.uk/food/ic/food_16x9_1600/recipes/dijon_mustard_roast_23740_16x9.jpg", price=20}
                );
            modelBuilder.Entity<Ingredient>().HasData(
               new Ingredient { Id = 1, Name = "Chili" },
               new Ingredient { Id = 2, Name = "Onion" }
               );
            modelBuilder.Entity<DishIngredient>().HasData(
               new DishIngredient { DishId=1,IngredientId=1},
               new DishIngredient { DishId = 1, IngredientId = 2 }

               );
            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Dish> Dishes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<DishIngredient> DishIngredients { get; set; }
    }
}
