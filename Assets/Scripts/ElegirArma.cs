using UnityEngine;

public class ElegirArma : MonoBehaviour
{
    [SerializeField] private DiparoPlayer player;
    private bool usandoPistola = true;

    private void Start()
    {
        player.GuardarArma(new Arco());
    }

    private void Update()
    {

        if (Input.GetKeyDown(KeyCode.F))
        {
            CambiarArma();
        }



    }

    private void CambiarArma()
    {
        if (usandoPistola)
        {
            player.GuardarArma(new Arco());
            usandoPistola = false;
            Debug.Log("Cambiando A Arco");

        }
        else
        {
            player.GuardarArma(new Pistola());
            usandoPistola = true;
            Debug.Log("Cambiando A Pistola");

        }
    }
}
