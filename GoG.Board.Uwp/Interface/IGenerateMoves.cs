using GoG.Common.Engine;
using System;

namespace GoG.Board.Uwp.Interface
{
    public interface IGenerateMoves
    {
        event EventHandler<GoMoveResultEventArgs> GoMoveChangedEvent;
    }


    public class GoMoveResultEventArgs : EventArgs
    {
        public GoMoveResult MoveResult { get; set; }
    }
}
