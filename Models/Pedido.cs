using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class Pedido
{
    internal int pedido;

    public int IdRegistro { get; set; }

    public int? Pedido1 { get; set; }

    public int? IdProducto { get; set; }

    public int? Cantidad { get; set; }

    public int? IdUsuario { get; set; }

    public string? IdEmpresa { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public int? IdUsuarioAprueba { get; set; }

    public DateTime? FechaAprobacion { get; set; }

    public int? Estado { get; set; }

    public string? IdCentrocosto { get; set; }

    public int? FallaEnvioSiesa { get; set; }

    public DateTime? FechaEntrega { get; set; }

    public string? OrdenCompra { get; set; }

    public string? ListaPrecio { get; set; }

    public decimal? ValorTotal { get; set; }

    public DateTime? FechaEstado { get; set; }

    public string? PedSiesa { get; set; }

    public string? Observacion { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
