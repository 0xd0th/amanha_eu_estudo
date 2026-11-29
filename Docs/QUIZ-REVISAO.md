# perguntas do quiz para revisão

Gerado por `Tools > Amanhã eu estudo > Importar catálogo` a partir de `Assets/_game/data/catalog/perguntas_provisorias.json`. A resposta marcada como certa está em **negrito**.

## dia 1

`q01_1` (provisória) Qual etapa do pipeline gráfico converte primitivas em fragmentos?

- **Rasterização**
- Modelagem
- Projeção
- Recorte

`q01_2` (provisória) O que significa a sigla RGB?

- Raster, Grid, Bitmap
- **Red, Green, Blue**
- Render, Geometry, Buffer

## dia 2

`q02_1` (provisória) Qual destas é uma transformação geométrica básica?

- **Translação**
- Rasterização
- Iluminação
- Amostragem

`q02_2` (provisória) Para que servem as coordenadas homogêneas?

- Reduzir o número de vértices
- **Representar a translação como multiplicação de matrizes**
- Eliminar a etapa de projeção
- Armazenar a cor dos vértices

## dia 3

`q03_1` (provisória) Em 2D com coordenadas homogêneas, qual é o tamanho da matriz de transformação?

- 2x2
- 4x4
- **3x3**

`q03_2` (provisória) Trocar a ordem entre uma rotação e uma translação altera o resultado?

- Não, a ordem nunca importa
- Só quando o ângulo é zero
- **Sim, em geral matrizes não comutam**

## dia 4

`q04_1` (provisória) Para que serve o algoritmo de Bresenham?

- Calcular sombras
- Comprimir texturas
- Ordenar polígonos
- **Traçar retas usando aritmética inteira**

`q04_2` (provisória) Como se chama o serrilhado nas bordas de uma imagem rasterizada?

- Clipping
- Culling
- Shading
- **Aliasing**

## dia 5

`q05_1` (provisória) Qual técnica reduz o serrilhado?

- Back-face culling
- Teste de profundidade
- **Antialiasing**

`q05_2` (provisória) O que é um pixel?

- Um vetor normal
- **O menor elemento de uma imagem matricial**
- Uma matriz de projeção

## dia 6

`q06_1` (provisória) O que o Z-buffer guarda para cada pixel?

- A cor da fonte de luz
- **A profundidade do fragmento mais próximo**
- O vetor normal da câmera
- A coordenada de textura

`q06_2` (provisória) O que o back-face culling descarta?

- **Faces voltadas para longe da câmera**
- Faces com textura
- Vértices repetidos
- Pixels transparentes

## dia 7

`q07_1` (provisória) O algoritmo de Cohen-Sutherland é usado para:

- Sombreamento de faces
- Filtragem de texturas
- **Recorte de linhas**

`q07_2` (provisória) No recorte, o que acontece com a parte fora do volume de visualização?

- **É descartada**
- É espelhada para dentro
- É pintada de preto

## dia 8

`q08_1` (provisória) Na projeção perspectiva, objetos mais distantes:

- **Aparecem menores**
- Aparecem maiores
- Mantêm o mesmo tamanho na tela

`q08_2` (provisória) Em qual projeção as retas paralelas continuam sempre paralelas?

- Perspectiva com um ponto de fuga
- **Ortográfica**
- Perspectiva com dois pontos de fuga

## dia 9

`q09_1` (provisória) O produto escalar de dois vetores unitários fornece:

- **O cosseno do ângulo entre eles**
- Um vetor perpendicular aos dois
- A área de um triângulo

`q09_2` (provisória) O produto vetorial de duas arestas de um triângulo é usado para obter:

- A cor do vértice
- **A normal da face**
- A profundidade do pixel

## dia 10

`q10_1` (provisória) Na reflexão difusa de Lambert, a intensidade depende principalmente:

- **Do ângulo entre a normal e a direção da luz**
- Da posição do observador
- Da resolução da textura

`q10_2` (provisória) No modelo de Phong, qual componente cria o brilho concentrado?

- Ambiente
- Difusa
- **Especular**

## dia 11

`q11_1` (provisória) Qual sombreamento usa uma única cor por polígono?

- Gouraud
- **Flat**
- Phong

`q11_2` (provisória) O que o sombreamento de Gouraud interpola?

- As normais em cada pixel
- As posições das luzes
- **As cores calculadas nos vértices**

## dia 12

`q12_1` (provisória) Para que servem as coordenadas UV?

- Definir a posição da câmera
- **Mapear a textura na superfície**
- Calcular a profundidade

`q12_2` (provisória) O que o mipmapping utiliza?

- **Versões reduzidas da textura para objetos distantes**
- Várias luzes por pixel
- Um segundo buffer de profundidade

## dia 13

`q13_1` (provisória) Qual shader é executado para cada vértice?

- Fragment shader
- **Vertex shader**
- Compute shader

`q13_2` (provisória) O que o fragment shader calcula principalmente?

- A conectividade da malha
- **A cor de cada fragmento**
- A ordem das cenas

## dia 14

`q14_1` (provisória) Para que serve o double buffering?

- Dobrar a resolução da tela
- **Evitar exibir uma imagem desenhada pela metade**
- Guardar duas câmeras

`q14_2` (provisória) Quantos pontos de controle tem uma curva de Bézier cúbica?

- Dois
- Três
- **Quatro**
- Seis
