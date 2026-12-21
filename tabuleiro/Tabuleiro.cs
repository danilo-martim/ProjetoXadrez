using projeto_xadrez;

namespace tabuleiro
{
    class Tabuleiro
    {
        public int linhas { get; set; }
        public int colunas { get; set; }
        private Peca[,] pecas;

        public Tabuleiro (int linhas, int colunas)
        {
            this.linhas = linhas;
            this.colunas = colunas;
            pecas = new Peca[linhas, colunas];
        }

        public Peca peca(int linha, int coluna)
        {
            return pecas[linha,coluna];
        }

        public Peca peca(Posicao pos)
        {
            return pecas[pos.linha, pos.coluna];
        }

        //Método para testar se existe uma peça em determinada posição. 
        //Mas só retorna se a posição for diferente de nulo. 
        //Mas antes disso, verifica-se se a posição em si é valida, por isso o ValidarPosicao
        //Pois pode ser que a posição esteja vazia, porém por ser inválida( ex.:9,9)
        //e se isso não for testado o programa vai aceitar como válida
        public bool existePeca(Posicao pos)
        {
            validarPosicao(pos);
            return peca(pos) != null;
        }

        public void colocarPeca(Peca p, Posicao pos)
        {
            if (existePeca(pos))
            {
                throw new TabuleiroException("Já existe uma peça nessa posição.");
            }
            pecas[pos.linha, pos.coluna] = p;
            p.posicao = pos;
        }

        //Método para validar a posição da peça. Se ela pode ser colocada em determinado lugar do Tabuleiro
        public bool posicaoValida(Posicao pos)
        {
            if (pos.linha<0 || pos.linha >=linhas || pos.coluna<0 || pos.coluna >= colunas)
            {
                return false;
            }
            return true;
        }

        // Validação da posição da peça. Do contrário sinaliza a exceção.
        public void validarPosicao(Posicao pos)
        {
            if (!posicaoValida(pos))
            {
                throw new TabuleiroException(" Posição Inválida!");
            }
        }
    }

}