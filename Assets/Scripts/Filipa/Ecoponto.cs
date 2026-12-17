using UnityEngine;

public enum CorEcoponto
{
    Azul,
    Amarelo,
    Verde
}

public class Ecoponto : MonoBehaviour
{
    [Header("Cor deste ecoponto")]
    public CorEcoponto cor;

    public bool Depositar(GameObject lixo)
    {
        if (lixo == null)
            return false;

        IdentificarLixo identificacao =
            lixo.GetComponentInChildren<IdentificarLixo>();

        if (identificacao == null)
        {
            identificacao =
                lixo.GetComponentInParent<IdentificarLixo>();
        }

        if (identificacao == null)
        {
            Debug.LogWarning("Lixo sem identificação!");
            return false;
        }

        bool correto = false;

        switch (cor)
        {
            case CorEcoponto.Azul:
                correto = identificacao.tipo == TipoLixo.Papel;
                break;

            case CorEcoponto.Amarelo:
                correto =
                    identificacao.tipo == TipoLixo.Plastico ||
                    identificacao.tipo == TipoLixo.Metal;
                break;

            case CorEcoponto.Verde:
                correto = identificacao.tipo == TipoLixo.Vidro;
                break;
        }

        if (correto)
        {
            Debug.Log("DEPOSITO CORRETO!");
            Destroy(lixo);
            return true;
        }

        Debug.Log("DEPOSITO ERRADO! O LIXO SERÁ DEVOLVIDO.");
        return false;
    }
}
