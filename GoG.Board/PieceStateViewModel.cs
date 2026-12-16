using System;
using FuegoLib;
using GoG.Infrastructure.Engine;
using Microsoft.Practices.Prism.Mvvm;

namespace GoG.Board
{
    public class PieceStateViewModel : ViewModel
    {
        public PieceStateViewModel(string position, string sequence, GoColor? color,
            bool isHint, bool isNewPiece, bool isNewCapture)
        {
            this.position = position;
            this.sequence = sequence;
            this.color = color;
            this.isHint = isHint;
            this.isNewPiece = isNewPiece;
            this.isNewCapture = isNewCapture;
        }

        public event EventHandler MultiplePropertiesChanged;

        readonly string position;
        public string Position 
        {
            get { return position; }
        }

        string sequence;
        public string Sequence
        {
            get { return sequence; }
            set { SetProperty(ref sequence, value); }
        }

        GoColor? color;
        public GoColor? Color
        {
            get { return color; }
            set { SetProperty(ref color, value); }
        }

        bool isHint;
        public bool IsHint
        {
            get { return isHint; }
            set { SetProperty(ref isHint, value); }
        }

        bool isNewPiece;
        public bool IsNewPiece
        {
            get { return isNewPiece; }
            set { SetProperty(ref isNewPiece, value); }
        }

        bool isNewCapture;
        public bool IsNewCapture
        {
            get { return isNewCapture; }
            set { SetProperty(ref isNewCapture, value); }
        }

        public void RaiseMultiplePropertiesChanged()
        {
            var e = MultiplePropertiesChanged;
            e?.Invoke(this, null);
        }
    }
}
