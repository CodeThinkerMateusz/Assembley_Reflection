using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SharpArgs.Attributes
{
    [AttributeUsage(AttributeTargets.Property)]
    public class FlagAttribute : Attribute
    {
        public string Id { get; }
        public char Short { get; }
        public string? Long { get; }
        public string? Help { get; }
        public FlagAttribute(string _Id , char _Short, string? _Long = null, string? _Help = null)
        {
            Id = _Id;
            Short = _Short;
            Long = _Long;
            Help = _Help;
        }
    }
}
