using System;

namespace Avionics.Core
{
    public class OverheatException : Exception
    {
        public OverheatException(string message) : base(message) { }
    }
}