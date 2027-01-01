using GoG.Common.Engine;
using Microsoft.Practices.Prism.Mvvm;

namespace GoG.WinRT.ViewModels
{
    public class PlayerViewModel : ViewModel
    {
        public PlayerViewModel(GoPlayer p, GoColor color)
        {
            Color = color;
            Name = p.Name;
            PlayerType = p.PlayerType;
            Level = p.Level;
            Score = p.Score;
        }

        #region MoveCount
        private int _moveCount;
        public int MoveCount
        {
            get { return _moveCount; }
            set { _moveCount = value; OnPropertyChanged("MoveCount"); }
        }
        #endregion MoveCount

        public string Name
        {
            get; set => SetProperty(ref field, value);
        }

        public PlayerType PlayerType
        {
            get; set => SetProperty(ref field, value);
        }

        public int Level
        {
            get; set => SetProperty(ref field, value);
        }

        public GoColor Color
        {
            get; set => SetProperty(ref field, value);
        }

        public decimal Score
        {
            get; set => SetProperty(ref field, value);
        }

        public int Prisoners
        {
            get; set => SetProperty(ref field, value);
        }

        public bool IsActive
        {
            get; set => SetProperty(ref field, value);
        }
    }
}
