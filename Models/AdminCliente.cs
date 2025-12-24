using System;
using System.Collections.Generic;

namespace Tork.Models;

public partial class AdminCliente
{
    public int Id { get; set; }

    public string NitEmpresa { get; set; } = null!;

    public string? IdCeco { get; set; }

    public int? DiaInicialPedido { get; set; }

    public int? DiaFinalPedido { get; set; }

    public int? DiaInicialAprobacion { get; set; }

    public int? DiaFinalAprobacion { get; set; }
}
