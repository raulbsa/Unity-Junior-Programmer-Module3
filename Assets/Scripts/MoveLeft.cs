using UnityEngine;

public class MoveLeft : MonoBehaviour
{
    public float speed = 30;
    private PlayerController playerControllerScript;
    private float leftBound = -15;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Procura o GameObject chamado "Player" na cena e obtém o componente PlayerController associado a ele.
        // Isso permite que o SpawnManager acesse variáveis e métodos do script PlayerController, 
        // como verificar se o jogo acabou.
        playerControllerScript = GameObject.Find("Player").GetComponent<PlayerController>();
    }

    // Update is called once per frame
    void Update()
    {
        if (playerControllerScript.gameOver == false)
        {
            transform.Translate(Vector3.left * Time.deltaTime * speed);
        }
        // Verifica se o objeto se moveu além do limite esquerdo da tela (leftBound)
        // e se ele possui a tag "Obstacle". 
        // Isso garante que apenas obstáculos que saíram da tela sejam destruídos para liberar memória.
        if (transform.position.x < leftBound && gameObject.CompareTag("Obstacle"))
        {
            Destroy(gameObject);
        }
    }
}
