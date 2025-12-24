using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class VAllPedido
{
    public int? Pedido { get; set; }

    public int? Estado { get; set; }

    public DateTime? FechaRegistro { get; set; }

    public DateTime? FechaEstado { get; set; }

    public string? PedidoSiesa { get; set; }

    public string? Empresa { get; set; }

    public int? CantidadItems { get; set; }

    public decimal? TotalValor { get; set; }

    public string IdCentroCosto { get; set; } = null!;

    public string? NombreCentroCosto { get; set; }

    public string Nombre { get; set; } = null!;

    public string? IdEmpresa { get; set; }
}
