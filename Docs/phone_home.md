# tela inicial do telefone

O prefab `Assets/_game/prefabs/ui/phone_home.prefab` reaproveita o sprite existente da mão com telefone. A tela contém três indicadores ilustrativos de 60%, seis aplicativos e três atalhos inferiores. As imagens dos aplicativos são placeholders com letras.

## editar o visual

Abra o prefab, selecione um objeto como `CollegeApp` e arraste o sprite para **Phone App Tile > Icon Sprite**. O placeholder de letras desaparece automaticamente. Os fundos, rótulos, posições e tamanho ficam editáveis na hierarquia do prefab. Nos indicadores superiores, os objetos `StatusPlaceholder` são mockups visuais; substitua a arte e remova o texto de placeholder quando tiver os ícones finais.

## disponibilidade por contexto

Crie um asset em **Create > Game > Phone > Availability Profile** e preencha `Available App Ids`. Tudo que não estiver na lista fica bloqueado. O perfil `first_morning` permite `college`, `settings`, `accessibility` e `exit`; `all_apps_preview` libera todos apenas para demonstração.

IDs: `college`, `gym`, `transport`, `instagram`, `tiktok`, `spark`, `settings`, `accessibility`, `exit`.

No `PhoneHomeController`, `Initial Profile` define o contexto inicial e `Unavailable Alpha` define a transparência dos indisponíveis. O CanvasGroup reduz a opacidade do cartão inteiro e o Button é desabilitado. A seleção também é validada pelo controlador, inclusive em chamadas diretas pelo código.

Para trocar de contexto durante a partida:

```csharp
phone.ApplyProfile(perfil);
phone.SetAvailableApps(new[] { "college", "settings" });
phone.SetAppAvailable("gym", false);
```

Os perfis não avançam turnos nem escolhem automaticamente o que liberar. O sistema de rotina/eventos deve aplicar o perfil correspondente às regras do dia.

## conectar ações e status

O evento `On App Selected` no Inspector e o evento C# `AppSelected` entregam o ID clicado. Os aplicativos, incluindo ajustes, acessibilidade e sair, estão preparados para receber essas ações; nesta entrega não carregam atividades nem encerram o jogo automaticamente.

`SetStatusPercentages(primeiro, segundo, terceiro)` atualiza os três valores, limitados entre 0 e 100. Os 60% iniciais são demonstrativos. Nenhum vínculo automático ao `GameManager` foi criado, pois seus atributos atuais não correspondem diretamente aos rótulos da referência. O consumidor deve mapear os indicadores ao modelo final.

O menu antigo permanece preservado, desativado na cena. Câmera e EventSystem existentes são reutilizados. O gerador `Tools > Game > Create Phone Home` se recusa a sobrescrever o prefab existente.
