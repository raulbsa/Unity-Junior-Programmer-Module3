using UnityEngine;

public class RepeatBackground : MonoBehaviour
{
    private Vector3 startPos;
    private float repeatWidth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Guarda a posição inicial do objeto no momento em que o jogo começa.
        // Isso é importante para saber até onde o fundo pode se mover antes de "resetar".
        startPos = transform.position;
        // Calcula metade da largura do BoxCollider do objeto.
        // Isso define o ponto em que o fundo deve ser reposicionado para criar o efeito de repetição contínua.
        repeatWidth = GetComponent<BoxCollider>().size.x / 2;
    }

    // Update is called once per frame
    void Update()
    {
        // Verifica se o fundo se moveu uma distância maior que sua própria metade para a esquerda.
        // Quando isso acontece, significa que ele saiu parcialmente da tela e precisa ser reiniciado.
        if (transform.position.x < startPos.x - repeatWidth)
        {
            // Reposiciona o fundo de volta à posição inicial,
            // criando o efeito de um cenário infinito se movendo.
            transform.position = startPos;
        }
    }
}
