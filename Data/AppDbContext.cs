using Microsoft.EntityFrameworkCore;
using FoodFlowApi.Models;

namespace FoodFlowApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Cliente> Clientes { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Telefone> Telefones { get; set; }
        public DbSet<Endereco> Enderecos { get; set; }
        public DbSet<Municipio> Municipios { get; set; }
        public DbSet<Estado> Estados { get; set; }

        public DbSet<ItemCardapio> ItensCardapio { get; set; }
        public DbSet<Mesa> Mesas { get; set; }
        public DbSet<ParceiroApp> ParceirosApp { get; set; }
        public DbSet<Pedido> Pedidos { get; set; }
        public DbSet<Reserva> Reservas { get; set; }
        public DbSet<SugestaoChefe> SugestoesChefe { get; set; }

        public DbSet<Atendimento> Atendimentos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Usuario>().ToTable("usuario");
            modelBuilder.Entity<Cliente>().ToTable("cliente");
            modelBuilder.Entity<Administrador>().ToTable("administrador");

            modelBuilder.Entity<Atendimento>()
                .ToTable("atendimentos")
                .HasDiscriminator<string>("tipo_atendimento")
                .HasValue<AtendimentoPresencial>("PRESENCIAL")
                .HasValue<AtendimentoDeliveryProprio>("DELIVERY_PROPRIO")
                .HasValue<AtendimentoDeliveryAplicativo>("DELIVERY_APLICATIVO");

            modelBuilder.Entity<Pedido>()
                .HasMany(p => p.Itens)
                .WithMany()
                .UsingEntity(j => j.ToTable("pedido_item"));

            foreach (var property in modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetProperties())
                .Where(p => p.ClrType == typeof(decimal) || p.ClrType == typeof(decimal?)))
            {
                property.SetPrecision(18);
                property.SetScale(2);
            }
        }
    }
}