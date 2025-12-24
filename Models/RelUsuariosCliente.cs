using System;
using System.Collections.Generic;

namespace Edexa.Models;

public partial class RelUsuariosCliente
{
    public int IdRel { get; set; }

    public int? IdUsuario { get; set; }

    public string? NitCliente { get; set; }

    public string? IdCeco { get; set; }

    public virtual Usuario? IdUsuarioNavigation { get; set; }
}
