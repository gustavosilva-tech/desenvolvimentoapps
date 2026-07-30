using RoupaShopDomain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Reflection.Emit;
using System.Text;

namespace RoupaShopInfraestrutura
{
    public class RoupaShopDBcontext : DbContext
    {
        public DbSet<Usuario> Users { get; set; }
        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Favoritos> favoritos { get; set; }
        public DbSet<Carrinho> Carrinhos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Fornecedor> Fornecedores { get; set; }

        public string DbPath { get; }
        // public object Database { get; internal set; }

        public RoupaShopDBcontext()
        {
            var folder = Environment.SpecialFolder.LocalApplicationData;
            var path = Environment.GetFolderPath(folder);
            DbPath = System.IO.Path.Combine(path, "lojadesapatosClassC.db");

        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
            => optionsBuilder.UseSqlite($"Data Source={DbPath}");
        protected override void OnModelCreating(ModelBuilder mb)
        {
            //User
            mb.Entity<Usuario>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Usuario>().Property(u => u.Nome).IsRequired().HasMaxLength(80);
            mb.Entity<Usuario>().Property(u => u.Password).IsRequired().HasMaxLength(10);
            mb.Entity<Usuario>().Property(u => u.Mail).IsRequired().HasMaxLength(255);
            mb.Entity<Usuario>().Property(u => u.Morada).IsRequired().HasMaxLength(60);
            mb.Entity<Usuario>().Property(u => u.Contacto).IsRequired().HasMaxLength(9);
            mb.Entity<Usuario>().Property(u => u.Localidade).IsRequired().HasMaxLength(45);
            mb.Entity<Usuario>().Property(u => u.CodigoPostal).IsRequired().HasMaxLength(8);

            //categoria
            mb.Entity<Categoria>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Categoria>().Property(u => u.tipo).IsRequired().HasMaxLength(70);

            //favoritos
            mb.Entity<Favoritos>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Favoritos>().HasOne(u => u.Produto).WithMany(ub => ub.favoritos).HasForeignKey(bu => bu.ProdutoId);
            mb.Entity<Favoritos>().HasOne(u => u.User).WithMany(ub => ub.favoritos).HasForeignKey(bu => bu.UserId);

            //Produto
            mb.Entity<Produto>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Produto>().Property(u => u.Nome).IsRequired().HasMaxLength(60);
            mb.Entity<Produto>().Property(u => u.Marca).IsRequired().HasMaxLength(40);
            mb.Entity<Produto>().HasIndex(u => u.Preco).IsUnique();

            //fornecedor
            mb.Entity<Fornecedor>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Fornecedor>().Property(u => u.nomedamarca).IsRequired().HasMaxLength(200);
            mb.Entity<Fornecedor>().Property(u => u.email).IsRequired().HasMaxLength(60);
            mb.Entity<Fornecedor>().Property(u => u.contacto).IsRequired().HasMaxLength(9);

            //carrinhodecompras
            mb.Entity<Carrinho>().HasIndex(u => u.Id).IsUnique();
            mb.Entity<Carrinho>().HasIndex(u => u.Quantidade).IsUnique();
            mb.Entity<Carrinho>().HasIndex(u => u.Total).IsUnique();

            //criar categorias predefinidas
            mb.Entity<Categoria>().HasData(new Categoria
            {
                Id = 1,
                tipo = "Sapatilhas de Homem",
            });
            mb.Entity<Categoria>().HasData(new Categoria
            {
                Id = 2,
                tipo = "Sapatilhas de Mulher",
            });

            // criar produtos predefinidos
            mb.Entity<Produto>().HasData(new Produto
            {
                Id = 1,
                Nome = "Nike Jordan 4",
                Marca = "Nike",
                Preco = 100,
            });
            mb.Entity<Produto>().HasData(new Produto
            {
                Id = 2,
                Nome = "c",
                Marca = "Nike",
                Preco = 75,
            });

            //Criar  Fornecedor

            mb.Entity<Fornecedor>().HasData(new Fornecedor
            {
                Id = 1,
                nomedamarca = "Nike",
                email = "nikeoficial@gmail.com",
                contacto = "938756366",



            });





        }








    }





}



