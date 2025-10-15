using XadrezConsole.Board;

namespace XadrezConsole.Chess
{
    class Torre(Tabuleiro tab, Cor cor) : Peca(tab, cor)
    {
        public override string ToString()
        {
            return "T";
        }
    }
}
