using UnityEngine;

public enum TipoCasaEspecial
{
    Sede,
    ExposicaoPecuaria,
    QuarentenaVeterinaria,
    FrigorificoLaticinioElite
}

public class CasaEspecial : MonoBehaviour
{
    public TipoCasaEspecial tipoEspecial;
}