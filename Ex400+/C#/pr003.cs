/*
3. Faca um programa que declare uma variavel real com precisao simples, atribua a essa variavel o valor do numero pi (3.1415) e mostre, para o usuario, o conteudo dessa variavel.
========================================================
- CONST: Garante imutabilidade. Forca o compilador a alocar o dado diretamente na ROM/Flash, poupando RAM e permitindo otimizacoes.
- VOID:  Representa ausencia de tipo/retorno.Em funcoes (ex: main(void)): elimina argumentos lixo e limpa a stack.Como ponteiro (void*): ponteiro generico para manipular memoria bruta.
- F: (ex: 12.890f): Forca o literal a ser tratado como float (32 bits) de imediato.Evita que o compilador o crie como double (64 bits) e faca conversao desnecessaria.    
*/

// --- Modo 1 (comente a classe Program abaixo para usar este) ---
// const float PI = 3.1415f;
// Console.WriteLine($"O valor de PI seria {PI}");

// ======================== Outro modo de fazer ========================

public class Program
{
    public float PI { get; set; } = 3.1415f;

    public void ApresentarValordePI()
    {
        Console.WriteLine($"O valor de Pi seria {PI}");
    }

    public static void Main()
    {
        Program p = new Program();
        p.ApresentarValordePI();
    }
}