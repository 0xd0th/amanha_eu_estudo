# assets faltando

Lista viva. O jogo nunca depende de um sprite para rodar: cada item abaixo tem um placeholder (retângulo colorido, texto ou sprite padrão). A coluna "depende" diz o que acontece sem o arquivo.

Pastas de destino ficam dentro de `Assets/_game/art/`. Nomes em `snake_case`.

## fase 1 — fluxo e hub

| arquivo esperado | pasta de destino | tamanho sugerido | onde aparece | depende | hoje usa |
|---|---|---|---|---|---|
| `period_card_bg.png` | `art/ui/flow/` | 1920×1080 | cartão "Dia X — Período" (overlay do `GameRoot`) | só visual | retângulo preto 88% |
| `home_actions_button.png` | `art/ui/flow/` | 380×110 | botão "EM CASA" da `02_home` | só visual | retângulo azul com texto |
| `choice_list_panel.png` | `art/ui/flow/` | 1000×400 (9-slice) | lista de escolhas ("EM CASA" e manhã exausto) | só visual | retângulo azul-escuro |
| `end_burnout.png` | `art/screens/flow/` | 1920×1080 | painel de Burnout | só visual | retângulo escuro com texto |
| `end_final_day.png` | `art/screens/flow/` | 1920×1080 | painel do dia final (provisório até a fase do boss) | só visual | retângulo escuro com texto |
| `app_estudar.png`, `app_dormir.png`, `app_virar_noite.png` | `art/ui/hud/phone/` | 256×256 (como `app_*`) | só se a equipe decidir criar apps no telefone para `study`, `sleep_early`, `all_nighter` (hoje essas escolhas saem pelo botão "EM CASA") | só visual | não existem; sem app |
| fonte com travessão `—` | `art/fonts/` | — | cartão de período ("Dia 3 — Tarde"): `pressstart2p.ttf` pode não ter o glifo `—` | só visual (aparece um quadrado) | `pressstart2p.ttf`; trocar o texto em `PeriodCardText` se faltar |

## já existem e a fase 1 usa

`art/screens/home/cenario_casa_1.png` (3120×1755, fundo da `02_home`), `art/ui/hud/phone/app_*.png`, `opt_*.png`, `status_*.png`, `rounded_panel.png` (da Said).

## observação sobre os ícones do telefone

Os ícones dos apps e dos indicadores estavam aplicados só como ajustes de cena em `01_init_screen.unity`, não no prefab `phone_home.prefab`. O menu "3 - Criar cena 02_home" aplica os mesmos sprites por nome na instância da `02_home`. Se a Said fizer "Apply All" no prefab, essa etapa vira redundante (sem efeito colateral).

## fase 1 — como foi implementada (29/11)

Esta seção vale no lugar das tabelas acima, que são de um rascunho: não existem botão "EM CASA", lista de escolhas nem apps novos (dormir cedo e virar a noite saem pela seta "MAIS >" da noite). O travessão existe em `pressstart2p.ttf`.

| arquivo esperado | pasta (em `art/`) | tamanho | quadro | bloqueia? | hoje usa | como trocar |
|---|---|---|---|---|---|---|
| `botao_amarelo.png` | `ui/menus/title/` | 1000×366 | 08 | não, só visual | `rounded_panel` amarelo com contorno roxo | colocar o arquivo e rodar "2 - Criar GameRoot e telas" |
| `icone_engrenagem.png` (engrenagem branca) | `ui/menus/title/` | 256×256 | 07 | não, só visual | `opt_config.png` recortado em círculo | ajustar `SettingsIcon` no builder |
| `period_card_bg.png` | `ui/flow/` | 1920×1080 | — | não, só visual | preto 88% | ajustar `PeriodCard` no builder |
| `end_burnout.png`, `end_final_day.png` | `screens/flow/` | 1920×1080 | 60, 62 | não, só visual | fundo preto com o texto | fase das telas finais |

O botão amarelo existe em `Docs/storyboard/sprites/_textos_rasterizados/p08_018_1000x366.png` (é um botão, sem texto), mas essa pasta está marcada como "não usar". Falta decidir.

Importado pelo menu "Importar sprites do storyboard": `p07_016` → `ui/menus/title/icone_sair.png`. O resto é arte que já existia.
