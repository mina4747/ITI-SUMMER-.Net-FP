using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;


namespace FP.Models
{
    public class MyContext : DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string connString = "Server=localhost;Database=FP;Trusted_Connection=True;TrustServerCertificate=true";
            optionsBuilder.UseSqlServer(connString);
        }

        public DbSet<User> Users { get; set; } 
        public DbSet<Category> categories { get; set; }
        public DbSet<Product> products { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            var Categories = new List<Category> {
              new Category{ CategoryId=1 , Name="Food" ,Description="All food related products from Beef Poultry Dairy to Vegetables and Fruits "},
              new Category{CategoryId=2 , Name=" Sports" , Description="Gym Equipment and Fitness&Sports related Products"},
              new Category{CategoryId=3 , Name="Kitchen" , Description=" Stoves Mixers Microwaves and all Kitchen Appliances"},
              new Category{CategoryId=4 , Name="MakeUp Products" , Description="All makeup related Products like brushes and LipSticks"},
              new Category{CategoryId=5 , Name="SmartPhones&Tablets" , Description="All SmartPhones and tablets related products"}
            
            };

            List<Product> Products = new List<Product>
            {
                new Product { ProductId=1, title="Wireless Mouse", Price=20.99m, Description="A sleek wireless mouse with ergonomic design.", Quantity=50, ImagePath="https://m.media-amazon.com/images/I/61LtuGzXeaL._AC_SL1500_.jpg", CategoryId=1 },

                new Product { ProductId=2, title="Mechanical Keyboard", Price=59.99m, Description="RGB backlit mechanical keyboard with blue switches.", Quantity=35, ImagePath="https://m.media-amazon.com/images/I/71cngLX2P5L._AC_SL1500_.jpg", CategoryId=1 },

                new Product { ProductId=3, title="Gaming Headset", Price=39.99m, Description="Surround sound gaming headset with noise-cancelling mic.", Quantity=40, ImagePath="https://m.media-amazon.com/images/I/71Z4kC2tG7L._AC_SL1500_.jpg", CategoryId=2 },

                new Product { ProductId=4, title="4K Monitor", Price=299.99m, Description="27-inch 4K UHD monitor with HDR support.", Quantity=20, ImagePath="https://m.media-amazon.com/images/I/81VL2sM0U0L._AC_SL1500_.jpg", CategoryId=3 },

                new Product { ProductId=5, title="External SSD", Price=89.99m, Description="1TB portable external SSD with fast USB-C connection.", Quantity=60, ImagePath="https://m.media-amazon.com/images/I/81qFyjJYKnL._AC_SL1500_.jpg", CategoryId=4 },

                new Product { ProductId=6, title="Smartphone Stand", Price=15.99m, Description="Adjustable aluminum stand for smartphones and tablets.", Quantity=75, ImagePath="https://m.media-amazon.com/images/I/61cT1VXh6RL._AC_SL1500_.jpg", CategoryId=5 },

                new Product { ProductId=7, title="Bluetooth Speaker", Price=49.99m, Description="Portable Bluetooth speaker with deep bass and 12h battery.", Quantity=45, ImagePath="https://m.media-amazon.com/images/I/81-vxTP1A9L._AC_SL1500_.jpg", CategoryId=2 },

                new Product { ProductId=8, title="USB-C Hub", Price=29.99m, Description="7-in-1 USB-C hub with HDMI, USB 3.0, and SD card reader.", Quantity=55, ImagePath="https://m.media-amazon.com/images/I/71dF21F8r1L._AC_SL1500_.jpg", CategoryId=4 }
            };


            List<User> Users = new List<User>
            {
                new User { Id=1, FName="John", LName="Doe", Email="john.doe@example.com", password="Password123!" },
                new User { Id=2, FName="Jane", LName="Smith", Email="jane.smith@example.com", password="SecurePass456!" },
                new User { Id=3, FName="Michael", LName="Johnson", Email="michael.johnson@example.com", password="MyPass789@" },
                new User { Id=4, FName="Emily", LName="Brown", Email="emily.brown@example.com", password="StrongPass321#" },
                new User { Id=5, FName="David", LName="Wilson", Email="david.wilson@example.com", password="WilsonPass654$" },
                new User { Id=6, FName="Sarah", LName="Taylor", Email="sarah.taylor@example.com", password="TaylorSecure987%" },
                new User { Id=7, FName="Chris", LName="Anderson", Email="chris.anderson@example.com", password="Anderson!234" },
                new User { Id=8, FName="Laura", LName="Martinez", Email="laura.martinez@example.com", password="LauraMartinez567*" }
            };


            modelBuilder.Entity<Category>().HasData(Categories);
            modelBuilder.Entity<Product>().HasData(Products);
            modelBuilder.Entity<User>().HasData(Users);
            base.OnModelCreating(modelBuilder);
        }


    }
}
