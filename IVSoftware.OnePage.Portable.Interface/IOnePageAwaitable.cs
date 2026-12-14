using IVSoftware.OnePage.Portable.Interface.Enums;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface
{
    [OnePageGuidance<Guidance>(Guidance.ExplicitPreferred)]
    public interface IOnePageAwaitable
    {
        TaskAwaiter GetAwaiter();
    }
}
