public sealed class FiltroReescaneoCartal
{
    private int anterior = -1;
    private float tiempoFuera;

    public bool EsperandoSalida => anterior >= 0;
    public bool Bloquea(int nivel) => nivel == anterior;

    public void Comenzar(int nivelAnterior)
    {
        anterior = nivelAnterior;
        tiempoFuera = 0;
    }

    public void ActualizarPresencia(bool visible, float delta)
    {
        if (!EsperandoSalida) return;
        tiempoFuera = visible ? 0 : tiempoFuera + delta;
        if (tiempoFuera >= 0.30f) anterior = -1;
    }
}
