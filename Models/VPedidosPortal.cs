using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class VPedidosPortal
{
    public string? RazonSocial { get; set; }

    public string Codigoplataforma { get; set; } = null!;

    public int Pedido { get; set; }

    public DateTime FPedido { get; set; }

    public int? Remision { get; set; }

    public DateTime? FRemision { get; set; }

    public int? Factura { get; set; }

    public DateTime? FechaFactura { get; set; }

    public DateTime? FechaDePagoFactura { get; set; }

    public int? DiasFacturacion { get; set; }

    public int? DiasRemision { get; set; }

    public int? DiasSinFacturar { get; set; }
}
