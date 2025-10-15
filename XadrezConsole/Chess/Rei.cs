using XadrezConsole.Board;

namespace XadrezConsole.Chess
{
    class Rei(Tabuleiro tab, Cor cor) : Peca(tab, cor )
    {
        public override string ToString()
        {
            return "R";
        }
    }
}
