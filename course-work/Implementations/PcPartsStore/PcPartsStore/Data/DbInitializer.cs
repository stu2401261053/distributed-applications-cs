using Microsoft.AspNetCore.Identity;
using PcPartsStore.Models;

namespace PcPartsStore.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(IServiceProvider serviceProvider)
        {
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<IdentityUser>>();
            var context = serviceProvider.GetRequiredService<ApplicationDbContext>();

            
            string[] roleNames = { "Admin", "User" };
            foreach (var roleName in roleNames)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    await roleManager.CreateAsync(new IdentityRole(roleName));
                }
            }

           
            var adminEmail = "admin@store.bg";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);
            if (adminUser == null)
            {
                adminUser = new IdentityUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(adminUser, "Admin123!");
                await userManager.AddToRoleAsync(adminUser, "Admin");
            }

            
            var regularEmail = "user@store.bg";
            var regularUser = await userManager.FindByEmailAsync(regularEmail);
            if (regularUser == null)
            {
                regularUser = new IdentityUser
                {
                    UserName = regularEmail,
                    Email = regularEmail,
                    EmailConfirmed = true
                };
                await userManager.CreateAsync(regularUser, "User123!");
                await userManager.AddToRoleAsync(regularUser, "User");
            }

            
            if (!context.Categories.Any())
            {
                var categories = new List<Category>
                {
                    new Category { Name = "Процесори (CPU)", Code = "CPU-01", Description = "Централни процесори за настолни компютри", IsActive = true },
                    new Category { Name = "Видеокарти (GPU)", Code = "GPU-02", Description = "Графични ускорители за игри и работа", IsActive = true },
                    new Category { Name = "Оперативна памет (RAM)", Code = "RAM-03", Description = "DDR4 и DDR5 памети", IsActive = true },
                    new Category { Name = "SSD Дискове", Code = "SSD-04", Description = "Бързи NVMe и SATA дискове", IsActive = true }
                };
                context.Categories.AddRange(categories);
                await context.SaveChangesAsync();

                var manufacturers = new List<Manufacturer>
                {
                    new Manufacturer { Name = "Intel", Country = "САЩ", Website = "https://www.intel.com", FoundedYear = 1968, IsOfficialPartner = true },
                    new Manufacturer { Name = "AMD", Country = "САЩ", Website = "https://www.amd.com", FoundedYear = 1969, IsOfficialPartner = true },
                    new Manufacturer { Name = "NVIDIA", Country = "САЩ", Website = "https://www.nvidia.com", FoundedYear = 1993, IsOfficialPartner = true },
                    new Manufacturer { Name = "Kingston", Country = "САЩ", Website = "https://www.kingston.com", FoundedYear = 1987, IsOfficialPartner = true },
                    new Manufacturer { Name = "Samsung", Country = "Южна Корея", Website = "https://www.samsung.com", FoundedYear = 1938, IsOfficialPartner = true }
                };
                context.Manufacturers.AddRange(manufacturers);
                await context.SaveChangesAsync();

                var components = new List<Component>
                {
                    new Component { Name = "Core i7-14700K", Sku = "INT-14700K", Specifications = "20 ядра, до 5.6 GHz, LGA1700", Price = 849.00m, StockQuantity = 12, CategoryId = categories[0].Id, ManufacturerId = manufacturers[0].Id },
                    new Component { Name = "Ryzen 7 7800X3D", Sku = "AMD-7800X3D", Specifications = "8 ядра, 96MB 3D V-Cache, AM5", Price = 799.00m, StockQuantity = 8, CategoryId = categories[0].Id, ManufacturerId = manufacturers[1].Id },
                    new Component { Name = "GeForce RTX 4070 Super", Sku = "NV-4070S", Specifications = "12GB GDDR6X, DLSS 3", Price = 1299.00m, StockQuantity = 5, CategoryId = categories[1].Id, ManufacturerId = manufacturers[2].Id },
                    new Component { Name = "Radeon RX 7800 XT", Sku = "AMD-7800XT", Specifications = "16GB GDDR6, 256-bit", Price = 1049.00m, StockQuantity = 7, CategoryId = categories[1].Id, ManufacturerId = manufacturers[1].Id },
                    new Component { Name = "Fury Beast 32GB DDR5", Sku = "KNG-32DDR5", Specifications = "2x16GB, 6000MHz, CL36", Price = 239.00m, StockQuantity = 20, CategoryId = categories[2].Id, ManufacturerId = manufacturers[3].Id },
                    new Component { Name = "990 PRO 2TB NVMe", Sku = "SAM-990PRO2T", Specifications = "PCIe 4.0 M.2, до 7450 MB/s", Price = 349.00m, StockQuantity = 15, CategoryId = categories[3].Id, ManufacturerId = manufacturers[4].Id }
                };
                context.Components.AddRange(components);
                await context.SaveChangesAsync();
            }
        }
    }
}