public static class ConfiguracaoPartidaGlobal
{
    public static int quantidadeJogadores = 4;

    public static bool vitoriaEconomicaAtiva = true;
    public static bool vitoriaRebanhoAtiva = false;
    public static bool vitoriaGeneticaAtiva = true;
    public static bool vitoriaEstruturalAtiva = false;
    public static bool vitoriaVelocistaAtiva = false;
    public static bool vitoriaColecionadorAtiva = false;
    public static bool corridaTempoAtiva = false;

    public const int ciclosLimite = 15;
    public static void Configurar(
        int quantidade,
        bool financeira,
        bool genetica)
    {
        Configurar(
            quantidade,
            financeira, false, genetica,
            false, false, false, false
        );
    }

    public static void Configurar(
        int quantidade,
        bool financeira,
        bool rebanho,
        bool genetica,
        bool estrutural,
        bool velocista,
        bool colecionador,
        bool tempo)
    {
        quantidadeJogadores =
            quantidade < 2 ? 2 : (quantidade > 4 ? 4 : quantidade);

        if (tempo && velocista)
        {
            velocista = false;
        }

        if (!financeira && !rebanho && !genetica &&
            !estrutural && !velocista && !colecionador && !tempo)
        {
            financeira = true;
        }

        vitoriaEconomicaAtiva = financeira;
        vitoriaRebanhoAtiva = rebanho;
        vitoriaGeneticaAtiva = genetica;
        vitoriaEstruturalAtiva = estrutural;
        vitoriaVelocistaAtiva = velocista;
        vitoriaColecionadorAtiva = colecionador;
        corridaTempoAtiva = tempo;
    }

    public static void RestaurarPadrao()
    {
        Configurar(4, true, false, true, false, false, false, false);
    }
}