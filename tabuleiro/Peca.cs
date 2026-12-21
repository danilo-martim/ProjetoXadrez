namespace tabuleiro
{
    // A classe Peça, é um classe genérica, logo possui uma relação de Generalização- Especialização, uma vez que 
    // cada peça possui características comuns, porém, possui algumas características particulares. Logo, também
    // há uma relação de herança.
    class Peca
    {
        public Posicao posicao { get; set; }
        public Cor cor {get; protected set; }
        public int qteMovimentos { get; protected set; }
        public Tabuleiro tab { get; protected set; }
    

    public Peca (Tabuleiro tab, Cor cor)
        {
            //Na criação de uma nova peça ela não possui posição, quem defini/coloca a peça
            //é o próprio tabuleiro

            this.posicao = null;
            this.tab = tab;
            this.cor = cor;
            this.qteMovimentos = 0;
        }
    }
}