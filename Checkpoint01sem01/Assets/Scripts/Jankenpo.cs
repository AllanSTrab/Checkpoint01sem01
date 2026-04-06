using UnityEngine;

public class Jankenpo : MonoBehaviour
{
    [Header("Escollha do Jogador")]
    [SerializeField] int escolhaJgdr;
    [Header("Escolha Cpu")]
    [SerializeField] int escolhaCpu;
    [Header("Pontos")]
    [SerializeField] int pontosJgdr = 0;
    [SerializeField] int pontosCpu = 0;
    void Start()
    {
        print("O jogo acaba quando um dos dois fizerem 3 pontos");
        print("Para jogar Pedra: digite 1; Papel: 2; E tesoura: 3");
        print("============================================");
    }

    void Update()
    {
        if (Input.anyKeyDown)
        {
            if(escolhaJgdr == 1)
            {
                print("Você escolheu Pedra");
                escolhaCpu = Random.Range(1, 4);
                if(escolhaCpu == 1)
                {
                    print("O computador escolheu Pedra");
                    print("Empate nenhum dos dois ganharam");
                }
                else if(escolhaCpu == 2)
                {
                    print("O computador escolheu Papel");
                    print("O computador Ganhou");
                    pontosCpu += 1;
                }
                else
                {
                    print("O computador escolheu Tesoura");
                    print("Você ganhou essa rodada");
                    pontosJgdr += 1;
                }
                print("Seus Pontos: " + pontosJgdr + " pontos, Os pontos do computador: " + pontosCpu + " pontos");
                print("============================================");
            }
            else if(escolhaJgdr == 2)
            {
                print("Você escolheu Papel");
                escolhaCpu = Random.Range(1, 4);
                if (escolhaCpu == 1)
                {
                    print("O computador escolheu Pedra");
                    print("Você ganhou essa rodada");
                    pontosJgdr += 1;
                }
                else if (escolhaCpu == 2)
                {
                    print("O computador escolheu Papel");
                    print("Empate nenhum dos dois ganharam");
                }
                else
                {
                    print("O computador escolheu Tesoura");
                    print("O computador Ganhou");
                    pontosCpu += 1;
                }
                print("Seus Pontos: " + pontosJgdr + " pontos, Os pontos do computador: " + pontosCpu + " pontos");
                print("============================================");
            }
            else if(escolhaJgdr == 3)
            {
                print("Você escolheu Tesoura");
                escolhaCpu = Random.Range(1, 4);
                if (escolhaCpu == 1)
                {
                    print("O computador escolheu Pedra");
                    print("O computador Ganhou");
                    pontosCpu += 1;
                }
                else if (escolhaCpu == 2)
                {
                    print("O computador escolheu Papel");
                    print("Você ganhou essa rodada");
                    pontosJgdr += 1;
                }
                else
                {
                    print("O computador escolheu Tesoura");
                    print("Empate nenhum dos dois ganharam");
                }
                print("Seus Pontos: " + pontosJgdr + " pontos, Os pontos do computador: " + pontosCpu + " pontos");
                print("============================================");
            }
            else
            {
                print("Por favor escolha um número dentro das opções");
            }



            if (pontosJgdr == 3)
            {
                print("Você ganhou!! Parabéns");
                print("O jogo acabou com você tendo: " + pontosJgdr + " Pontos, e o computador com: " + pontosCpu + " Pontos");
            }
            else if(pontosCpu == 3)
            {
                print("Você Perdeu :( mais sorte na prox vez");
                print("O jogo acabou com você tendo: " + pontosJgdr + " Pontos, e o computador com: " + pontosCpu + " Pontos");
            }
        }
    }
}
