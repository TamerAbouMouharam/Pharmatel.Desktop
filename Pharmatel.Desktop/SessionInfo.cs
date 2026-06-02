using System.IO;
using Pharmatel.Desktop.Dto;

namespace Pharmatel.Desktop;

public record class SessionInfo
{
    public static AuthResponse? Session { get; set; }
}
