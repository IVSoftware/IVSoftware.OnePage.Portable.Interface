using IVSoftware.OnePage.Portable.Interface.Clickables;
using IVSoftware.OnePage.Portable.Interface.Clickables.Events;
using IVSoftware.OnePage.Portable.Interface.Mappable;
using IVSoftware.OnePage.Portable.Interface.Mappable.Attributes;
using IVSoftware.OnePage.Portable.Interface.Mappable.PCI;
using IVSoftware.OnePage.Portable.Interface.NavSearchBar;
using IVSoftware.OnePage.Portable.Interface.Views;
using IVSoftware.OnePage.Portable.Interface.Views.Events;
using IVSoftware.Portable.Common.Exceptions;
using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.OnePage.Portable.Interface.Mappable.Events
{
    public class ConfigurationChangedEventArgs : EventArgs
    {
        public ConfigurationChangedEventArgs() { }
        public ConfigurationChangedEventArgs(Type? configuration) => Configuration = configuration;
        public ConfigurationChangedEventArgs(Enum preset)
        {
            Preset = preset;
            if (preset is null)
            {
                this.ThrowHard<ArgumentNullException>(nameof(preset));
            }
            else
            {
                if (preset.GetOnePageAttribute<OnePagePresetAttribute>()?.Value is { IsEnum: true } type)
                {
                    Configuration = type;
                }
                else
                {
                    Configuration = preset.GetType();
                }
            }
        }
        public Type? Configuration { get; } 
        public Enum? Preset { get; }
    }
}
