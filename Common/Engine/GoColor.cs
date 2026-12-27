using System.Runtime.Serialization;

namespace Common.Engine
{
    /// <summary>
    /// Stone color.  Black always goes first, but White gets a scoring edge called "Komi".
    /// </summary>
    public enum GoColor
    {
        Black,
        White
    }
}