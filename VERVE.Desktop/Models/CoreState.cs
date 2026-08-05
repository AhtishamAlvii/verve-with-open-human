using System;
using System.Collections.Generic;
using System.Text;

namespace VERVE.Desktop.Models;

public enum CoreState
{
    Idle,
    Listening,
    Thinking,
    Speaking,
    Working,
    Muted,
    Error
}
