using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpArgs.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class OptionAttribute : Attribute
    {
        public string Id { get; }
        public char Short { get; }
        public string? Long { get; }
        public string? Default{get; }
        public bool Required { get; }
        public string? Help { get; }
        public OptionAttribute(string _Id, char _Short, string? _Long = null, string? _Default = null, bool _Required = true, string? _Help =null)
        {
            Id = _Id;
            Short = _Short;
            Long = _Long;
            Default = _Default;
            Required = _Required;
            Help = _Help;
        }
    }
}
