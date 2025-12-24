using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace Edexa.Models;

public partial class PtxEdexaContext : DbContext
{
    public PtxEdexaContext()
    {
    }

    public PtxEdexaContext(DbContextOptions<PtxEdexaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<ObservacionPed> ObservacionPeds { get; set; }

    public virtual DbSet<Pedido> Pedidos { get; set; }

    public virtual DbSet<RelUsuariosCliente> RelUsuariosClientes { get; set; }

    public virtual DbSet<TblLogPlano> TblLogPlanos { get; set; }

    public virtual DbSet<TblPedidosSiesa> TblPedidosSiesas { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<VAllPedido> VAllPedidos { get; set; }

    public virtual DbSet<VClientesEdexa> VClientesEdexas { get; set; }

    public virtual DbSet<VClientesEdexaPedido> VClientesEdexaPedidos { get; set; }

    public virtual DbSet<VPedidosPortal> VPedidosPortals { get; set; }

    public virtual DbSet<VProductosEdexa> VProductosEdexas { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server=10.39.1.5;Database=PtxEdexa;User Id=sa;Password=Sa123456;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ObservacionPed>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Observac__3213E83F4A58149E");

            entity.ToTable("ObservacionPed");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.Observacion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("observacion");
            entity.Property(e => e.Pedido).HasColumnName("pedido");
        });

        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(e => e.IdRegistro).HasName("PK__Pedido__48155C1FD9D97DCE");

            entity.ToTable("Pedido");

            entity.Property(e => e.IdRegistro).HasColumnName("id_registro");
            entity.Property(e => e.Cantidad).HasColumnName("cantidad");
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.FallaEnvioSiesa).HasColumnName("falla_envio_siesa");
            entity.Property(e => e.FechaAprobacion)
                .HasColumnType("datetime")
                .HasColumnName("fecha_aprobacion");
            entity.Property(e => e.FechaEntrega)
                .HasColumnType("datetime")
                .HasColumnName("fecha_entrega");
            entity.Property(e => e.FechaEstado)
                .HasColumnType("datetime")
                .HasColumnName("fecha_estado");
            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdCentrocosto)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("id_centrocosto");
            entity.Property(e => e.IdEmpresa)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("id_empresa");
            entity.Property(e => e.IdProducto).HasColumnName("id_producto");
            entity.Property(e => e.IdUsuario).HasColumnName("id_usuario");
            entity.Property(e => e.IdUsuarioAprueba).HasColumnName("id_usuario_aprueba");
            entity.Property(e => e.ListaPrecio)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("listaPrecio");
            entity.Property(e => e.Observacion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("observacion");
            entity.Property(e => e.OrdenCompra)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.PedSiesa)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("ped_siesa");
            entity.Property(e => e.Pedido1).HasColumnName("pedido");
            entity.Property(e => e.ValorTotal)
                .HasColumnType("decimal(18, 2)")
                .HasColumnName("valor_total");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.Pedidos)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK_Usuario");
        });

        modelBuilder.Entity<RelUsuariosCliente>(entity =>
        {
            entity.HasKey(e => e.IdRel).HasName("PK__relUsuar__6ABE6F035FA1D728");

            entity.ToTable("relUsuariosCliente");

            entity.Property(e => e.IdRel).HasColumnName("id_rel");
            entity.Property(e => e.IdCeco)
                .HasMaxLength(10)
                .HasColumnName("idCeco");
            entity.Property(e => e.IdUsuario).HasColumnName("idUsuario");
            entity.Property(e => e.NitCliente)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("nitCliente");

            entity.HasOne(d => d.IdUsuarioNavigation).WithMany(p => p.RelUsuariosClientes)
                .HasForeignKey(d => d.IdUsuario)
                .HasConstraintName("FK__relUsuari__idUsu__3F466844");
        });

        modelBuilder.Entity<TblLogPlano>(entity =>
        {
            entity.HasKey(e => e.IdLog).HasName("PK__TBL_LOG___2DBE379DD19CDDC9");

            entity.ToTable("TBL_LOG_PLANO");

            entity.Property(e => e.IdLog).HasColumnName("ID_LOG");
            entity.Property(e => e.Detalle)
                .IsUnicode(false)
                .HasColumnName("DETALLE");
            entity.Property(e => e.Fecha)
                .HasColumnType("datetime")
                .HasColumnName("FECHA");
            entity.Property(e => e.Pedido).HasColumnName("PEDIDO");
        });

        modelBuilder.Entity<TblPedidosSiesa>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("TBL_PEDIDOS_SIESA");

            entity.Property(e => e.Ajustado)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("AJUSTADO");
            entity.Property(e => e.Bdsiesa)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("BDSIESA");
            entity.Property(e => e.Cantidad).HasColumnName("CANTIDAD");
            entity.Property(e => e.CantidadKilos).HasColumnName("CANTIDAD_KILOS");
            entity.Property(e => e.CantidadUnidad).HasColumnName("CANTIDAD_UNIDAD");
            entity.Property(e => e.Ceco)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CECO");
            entity.Property(e => e.Cliente)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("CLIENTE");
            entity.Property(e => e.CodigoCiudad)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGO_CIUDAD");
            entity.Property(e => e.CodigoDepartamento)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGO_DEPARTAMENTO");
            entity.Property(e => e.CodigoListaSiesa)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("CODIGO_LISTA_SIESA");
            entity.Property(e => e.ComentariosBodega)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("COMENTARIOS_BODEGA");
            entity.Property(e => e.ComentariosConductor)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("COMENTARIOS_CONDUCTOR");
            entity.Property(e => e.Consecutivo).HasColumnName("CONSECUTIVO");
            entity.Property(e => e.Desc1).HasColumnName("DESC_1");
            entity.Property(e => e.Desc2).HasColumnName("DESC_2");
            entity.Property(e => e.Desc3).HasColumnName("DESC_3");
            entity.Property(e => e.DireccionContacto)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("DIRECCION_CONTACTO");
            entity.Property(e => e.EmailContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMAIL_CONTACTO");
            entity.Property(e => e.Empresa)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("EMPRESA");
            entity.Property(e => e.FactorConversion)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FACTOR_CONVERSION");
            entity.Property(e => e.FactorDescripcion)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("FACTOR_DESCRIPCION");
            entity.Property(e => e.FechaCrea)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("FECHA_CREA");
            entity.Property(e => e.FechaEntrega)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_ENTREGA");
            entity.Property(e => e.FechaPago)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_PAGO");
            entity.Property(e => e.FechaPedido)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_PEDIDO");
            entity.Property(e => e.FechaProcesadoSiesa)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_PROCESADO_SIESA");
            entity.Property(e => e.FechaTransmision)
                .HasColumnType("datetime")
                .HasColumnName("FECHA_TRANSMISION");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(100)
                .HasColumnName("FORMA_PAGO");
            entity.Property(e => e.OrdenCompra)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("ORDEN_COMPRA");
            entity.Property(e => e.OrdenCompra1)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("OrdenCompra");
            entity.Property(e => e.Pedido)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("PEDIDO");
            entity.Property(e => e.PersonaContacto)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("PERSONA_CONTACTO");
            entity.Property(e => e.Procesado).HasColumnName("PROCESADO");
            entity.Property(e => e.ProcesadoSiesa).HasColumnName("PROCESADO_SIESA");
            entity.Property(e => e.Producto).HasColumnName("PRODUCTO");
            entity.Property(e => e.TelefonoContacto)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasColumnName("TELEFONO_CONTACTO");
            entity.Property(e => e.Tipo)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("TIPO");
            entity.Property(e => e.TotalPedido)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("TOTAL_PEDIDO");
            entity.Property(e => e.UmAdicional)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UM_ADICIONAL");
            entity.Property(e => e.UmInventario)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UM_INVENTARIO");
            entity.Property(e => e.UmVenta)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("UM_VENTA");
            entity.Property(e => e.UnidadNegocio)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("UNIDAD_NEGOCIO");
            entity.Property(e => e.ValorTotal)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("VALOR_TOTAL");
            entity.Property(e => e.ValorUnitario)
                .HasColumnType("numeric(18, 2)")
                .HasColumnName("VALOR_UNITARIO");
            entity.Property(e => e.Vendedor)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("VENDEDOR");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Usuarios__3214EC07B3768B39");

            entity.Property(e => e.Correo).HasMaxLength(300);
            entity.Property(e => e.FechaRegistro).HasColumnType("datetime");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.Password).HasMaxLength(510);
            entity.Property(e => e.TipoUsuario)
                .HasMaxLength(100)
                .HasColumnName("Tipo_Usuario");
        });

        modelBuilder.Entity<VAllPedido>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vAllPedidos");

            entity.Property(e => e.CantidadItems).HasColumnName("Cantidad_Items");
            entity.Property(e => e.Empresa)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Estado).HasColumnName("estado");
            entity.Property(e => e.FechaEstado)
                .HasColumnType("datetime")
                .HasColumnName("fecha_estado");
            entity.Property(e => e.FechaRegistro)
                .HasColumnType("datetime")
                .HasColumnName("fecha_registro");
            entity.Property(e => e.IdCentroCosto)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.IdEmpresa)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("id_empresa");
            entity.Property(e => e.Nombre).HasMaxLength(200);
            entity.Property(e => e.NombreCentroCosto)
                .HasMaxLength(60)
                .IsUnicode(false);
            entity.Property(e => e.Pedido).HasColumnName("pedido");
            entity.Property(e => e.PedidoSiesa)
                .HasMaxLength(30)
                .IsUnicode(false)
                .HasColumnName("pedido_siesa");
            entity.Property(e => e.TotalValor)
                .HasColumnType("decimal(38, 2)")
                .HasColumnName("Total_Valor");
        });

        modelBuilder.Entity<VClientesEdexa>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vClientes_Edexa");

            entity.Property(e => e.Nit)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("nit");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("razon_social");
        });

        modelBuilder.Entity<VClientesEdexaPedido>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vClientes_Edexa_Pedidos");

            entity.Property(e => e.Idsuc)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("idsuc");
            entity.Property(e => e.Nit)
                .HasMaxLength(25)
                .IsUnicode(false)
                .HasColumnName("nit");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("razon_social");
            entity.Property(e => e.Sucursal)
                .HasMaxLength(60)
                .IsUnicode(false)
                .HasColumnName("sucursal");
        });

        modelBuilder.Entity<VPedidosPortal>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("v_pedidosPortal");

            entity.Property(e => e.Codigoplataforma)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("CODIGOPLATAFORMA");
            entity.Property(e => e.DiasFacturacion).HasColumnName("DIAS FACTURACION");
            entity.Property(e => e.DiasRemision).HasColumnName("DIAS REMISION");
            entity.Property(e => e.DiasSinFacturar).HasColumnName("DIAS SIN FACTURAR");
            entity.Property(e => e.FPedido)
                .HasColumnType("datetime")
                .HasColumnName("F PEDIDO");
            entity.Property(e => e.FRemision)
                .HasColumnType("datetime")
                .HasColumnName("F REMISION");
            entity.Property(e => e.Factura).HasColumnName("FACTURA");
            entity.Property(e => e.FechaDePagoFactura)
                .HasColumnType("datetime")
                .HasColumnName("FECHA DE PAGO FACTURA");
            entity.Property(e => e.FechaFactura)
                .HasColumnType("datetime")
                .HasColumnName("FECHA FACTURA");
            entity.Property(e => e.Pedido).HasColumnName("PEDIDO");
            entity.Property(e => e.RazonSocial)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("RAZON SOCIAL");
            entity.Property(e => e.Remision).HasColumnName("REMISION");
        });

        modelBuilder.Entity<VProductosEdexa>(entity =>
        {
            entity
                .HasNoKey()
                .ToView("vProductos_Edexa");

            entity.Property(e => e.CantidadDisponible).HasColumnName("CANTIDAD DISPONIBLE");
            entity.Property(e => e.Categoria)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("CATEGORIA");
            entity.Property(e => e.DescripcionItem)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("DESCRIPCION ITEM");
            entity.Property(e => e.EstadoVenta)
                .HasMaxLength(19)
                .IsUnicode(false)
                .HasColumnName("ESTADO VENTA");
            entity.Property(e => e.FechaActivacion)
                .HasColumnType("datetime")
                .HasColumnName("FECHA ACTIVACION");
            entity.Property(e => e.FechaInactivacion)
                .HasColumnType("datetime")
                .HasColumnName("FECHA INACTIVACION");
            entity.Property(e => e.IdItem).HasColumnName("ID ITEM");
            entity.Property(e => e.Impuesto)
                .HasColumnType("money")
                .HasColumnName("IMPUESTO");
            entity.Property(e => e.Linea)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("LINEA");
            entity.Property(e => e.Lista)
                .HasMaxLength(3)
                .IsUnicode(false)
                .IsFixedLength();
            entity.Property(e => e.Precio)
                .HasColumnType("money")
                .HasColumnName("PRECIO");
            entity.Property(e => e.Subcategoria)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("SUBCATEGORIA");
            entity.Property(e => e.TipoDeItem)
                .HasMaxLength(40)
                .IsUnicode(false)
                .HasColumnName("TIPO DE ITEM");
            entity.Property(e => e.Total)
                .HasColumnType("money")
                .HasColumnName("TOTAL");
            entity.Property(e => e.Um)
                .HasMaxLength(4)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("UM");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
