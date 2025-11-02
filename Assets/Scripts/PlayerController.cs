using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody playerRb;
    private Animator playerAnim;
    private AudioSource playerAudio;
    public ParticleSystem explosionParticle;
    public ParticleSystem dirtParticle;
    public AudioClip jumpSound;
    public AudioClip crashSound;
    public float jumpForce = 10;
    public float gravityModifier;
    public bool isOnGround = true;
    public bool gameOver;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // Obtém e armazena o componente Rigidbody do jogador,
        // permitindo aplicar forças físicas (como pular ou se mover).
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();
        playerAudio = GetComponent<AudioSource>();
        // Multiplica a gravidade global pelo valor definido em gravityModifier,
        // ajustando o quão forte a gravidade afeta o jogador.
        Physics.gravity *= gravityModifier;
    }

    // Update is called once per frame
    void Update()
    {
        // Verifica se o jogador pressionou a tecla de espaço e está no chão.
        // Isso impede o jogador de pular repetidamente no ar.
        if (Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            // Aplica uma força instantânea para cima no Rigidbody,
            // fazendo o personagem pular.
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
            dirtParticle.Stop();
            playerAudio.PlayOneShot(jumpSound, 2.0f);
        }
    }

    // Método chamado automaticamente pelo Unity quando o collider deste objeto
    // entra em contato com outro collider. O parâmetro "collision" contém informações
    // sobre o objeto com o qual houve a colisão (como nome, tag e ponto de contato).
    private void OnCollisionEnter(Collision collision)
    {
        // Verifica se o jogador colidiu com um objeto com a tag "Ground".
        // Se sim, define que o jogador está novamente no chão.
        if (collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
            dirtParticle.Play();
        }
        // Caso colida com um objeto de tag "Obstacle", executa a lógica de fim de jogo.
        else if (collision.gameObject.CompareTag("Obstacle"))
        {
            Debug.Log("Game Over");
            gameOver = true;
            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
            explosionParticle.Play();
            dirtParticle.Stop();
            playerAudio.PlayOneShot(crashSound, 2.0f);
        }
    }
}
