using UnityEngine;

public class DiparoPlayer : MonoBehaviour
{
    private Armas arma;


    public void GuardarArma(Armas Newarma)
    {
        arma = Newarma;
    }

    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && arma != null)
        {
            arma.Disparo();
        }
    }
}
