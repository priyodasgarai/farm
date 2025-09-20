using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Farm.Models;
using Farm.Models.Identity;
//using Farm.Models.ListData;
//using AutoMapper;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Farm.Data
{
    public class ApplicationDBContext : IdentityDbContext<AppUser>
    {
        public ApplicationDBContext(DbContextOptions dbContextOptions) : base(dbContextOptions)
        {
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Brand> Brands { get; set; }
        public DbSet<Models.Attribute> Attributes { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }
        public DbSet<Models.Profile> Profiles { get; set; }
        public DbSet<Address> Address { get; set; }
        public DbSet<Cart> Carts { get; set; }
        public DbSet<OrderHeader> OrderHeaders { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<Slider> Slider { get; set; }   
        // public DbSet<ProductAttributeList> ProductAttributeList { get; set; }
        //  public DbSet<ProductList> ProductList { get; set; }
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);


            /**********User Role*************************/
            List<IdentityRole> roles =
                new List<IdentityRole> {
                    new IdentityRole {
                        Name = "Admin",
                        NormalizedName = "ADMIN"
                    },
                    new IdentityRole {
                        Name = "User",
                        NormalizedName = "USER" },
                    new IdentityRole {
                        Name = "Store",
                        NormalizedName = "STORE"
                    }
                };
            //builder.Entity<IdentityRole>().HasData(roles);
            ///**********User Role*************************/
            //List<IdentityUser> AppUser = 
            //   new List<IdentityUser> {
            //        new IdentityUser {
            //            //Name = "admin",
            //            Email = "admin@gmail.com",
            //            PasswordHash = "123456",
            //            UserName = "admin"
            //        }
            //   };
            //builder.Entity<IdentityUser>().HasData(AppUser);

            //builder.Entity<AspNetUsers>().HasData(new AppUser()
            //{               
            //    Name = "user",
            //    Email = "pdg@gmail.com",               
            //    PasswordHash = "123456",
            //    UserName = "priyodas"
            //});


            //builder.Entity<ProductAttributeList>()
            //    .HasNoKey()
            //    .ToView("ProductAttributeList");
            //builder.Entity<ProductList>()
            //   .HasNoKey()
            //   .ToView("ProductList");
        }


    }
}