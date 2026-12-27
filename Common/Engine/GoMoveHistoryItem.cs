using System.Runtime.Serialization;

namespace Common.Engine
{
    public class GoMoveHistoryItem
    {
        public GoMove Move { get; set; }
        public int Sequence { get; set; }
        public GoMoveResult Result { get; set; }
    }
}
