# Explicação do algoritmo matemático e funções utilizadas;

O RC4 é um algoritmo de criptografia de fluxo simétrico que opera através da geração de um fluxo pseudoaleatório de bytes (keystream) combinado com o texto original através da operação XOR. Sua estrutura matemática pode ser dividida em três componentes principais: inicialização do estado, permutação com a chave e geração do fluxo cifrante.

Inicialização do Estado (Array S)
O algoritmo inicia com um array de estado S de 256 bytes, preenchido linearmente com valores de 0 a 255. Esta configuração inicial representa a identidade, onde S[i] = i para todo i ∈ [0, 255]. Simultaneamente, é preparado um array temporário T que replica a chave do usuário ciclicamente até preencher todos os 256 bytes, garantindo que a influência da chave seja distribuída uniformemente pelo estado.

## Permutação com a Chave (Key-Scheduling Algorithm - KSA)
Nesta fase, o array S sofre uma permutação não linear controlada pela chave secreta. O processo itera mediante cada índice i de 0 a 255, calculando um índice j através da função:
j = (j + S[i] + T[i]) mod 256 onde j é inicializado em 0 e T[i] representa o i-ésimo byte da chave repetida. A cada iteração, os valores S[i] e S[j] são trocados (swap). Este embaralhamento determinístico assegura que o estado inicial seja único para cada chave, com a não linearidade introduzida pela adição modular e operações de troca.

## Geração do Fluxo Cifrante (Pseudo-Random Generation Algorithm - PRGA)
Para produzir cada byte do keystream, o algoritmo mantém dois contadores, i e j, inicializados em 0. Para cada byte requerido:
i é incrementado modularmente: i = (i + 1) mod 256
j é atualizado de forma não linear: j = (j + S[i]) mod 256
Os valores S[i] e S[j] são novamente trocados
O byte do keystream é extraído da posição: K = S[(S[i] + S[j]) mod 256]

## Operação de Cifra/Decifra
Cada byte do texto original P é combinado com o byte correspondente do keystream K através da operação XOR bit a bit:
C = P ⊕ K

Para decifrar, aplica-se a mesma operação com o mesmo keystream:
P = C ⊕ K

A reversibilidade é garantida pela propriedade fundamental do XOR: (A ⊕ B) ⊕ B = A. Como o processo de geração do keystream é determinístico e dependente apenas da chave, o receptor pode regenerar a mesma sequência para decifração.

# Segurança e Considerações
A segurança do RC4 depende criticamente da aleatoriedade do keystream gerado. Embora matematicamente elegante, o RC4 apresenta vulnerabilidades conhecidas como viés estatístico nos primeiros bytes e correlações entre a chave e o keystream, tornando-o inadequado para aplicações criptográficas modernas. Esta implementação educacional demonstra os princípios fundamentais de cifras de fluxo, mas deve ser utilizada apenas para fins didáticos.

A conversão para Base64 serve apenas para representação segura dos bytes cifrados em ambientes textuais, não afetando o processo criptográfico subjacente.

## Alunos:
- Daniel de Freitas Alvarenga Assis - RA: 252724
- Daniela Catarino Varela - RA: 253019
- Grasielly Ribeiro da Silva - RA: 255041
- Gustavo Kenzo De Barros Oshiro - RA: 252237
