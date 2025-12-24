using System;
using System.Collections.Generic;

namespace Tork.Models;

public partial class PasswordResetToken
{
    public int Id { get; set; }

    public string UserId { get; set; } = null!;

    public string Token { get; set; } = null!;

    public DateTime Expiration { get; set; }

    public DateTime? CreatedAt { get; set; }
}
