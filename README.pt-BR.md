# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

Versão 1.3.3

TaskbarStats é um monitor leve para Windows que mostra o uso da CPU, da memória e da GPU, além da atividade de disco e rede, no lado direito da barra de tarefas. Os indicadores são atualizados a cada segundo.

## Captura de tela

Gráficos da versão 1.3.3 com dados de exemplo. Ao passar o cursor sobre um indicador, apenas o gráfico desse indicador é aberto.

![Gráficos de exemplo de 60 segundos para CPU, RAM, GPU, VRAM, dois discos, LAN e Wi-Fi](docs/images/taskbarstats-v1.3.3-hover-example.png)

![TaskbarStats v1.3.2: gráfico de uso da CPU acima dos indicadores da barra de tarefas](docs/images/taskbarstats-v1.3.2.png)

Ao passar o cursor sobre o indicador da CPU, o painel mostra o uso nos últimos 60 segundos sem ocultar os indicadores da barra de tarefas.

## Download e primeiros passos

- Requisitos: Windows 10 ou 11, em um computador x64.
- Baixe o ZIP ou o EXE autônomo na seção **Assets** da página de [lançamentos](https://github.com/masacgt/taskbar-stats/releases). Se houver um arquivo `SHA256SUMS.txt`, compare o SHA-256 do arquivo baixado com o publicado.
- Se escolheu o ZIP, extraia todos os arquivos antes de abrir `TaskbarStats.exe`. O EXE autônomo pode ser aberto diretamente. Nenhum dos dois pacotes precisa de instalador nem de instalação separada do .NET 8 Runtime.
- Se o Windows SmartScreen aparecer, confira a origem e o nome do arquivo antes de executá-lo.

## Como usar

- Passe o cursor sobre o nome ou o valor de qualquer indicador visível na barra de tarefas para ver o valor atual e um gráfico dos últimos 60 segundos. CPU, RAM, GPU, VRAM e cada disco são exibidos em porcentagem; a velocidade de LAN e Wi-Fi, em Mbps. A linha tem lacunas nos intervalos sem medição. O gráfico é atualizado a cada segundo e fecha quando você afasta o cursor.
- Clique com o botão direito no ícone da área de notificação ou nos indicadores para ajustar o que aparece, manter o painel à frente de outras janelas, ativar a execução ao entrar no Windows ou sair. O histórico pode ser aberto pelo menu ou com um clique duplo e mostra cerca de cinco minutos de CPU, RAM, GPU e VRAM. Ele não é salvo ao sair.
- **CPU/RAM/GPU/VRAM** indicam o uso; **Disk1, Disk2…**, o tempo de atividade de cada disco físico; **LAN/WIFI**, a velocidade de transferência em Mbps (as interfaces desconectadas exibem **--**).
- Os indicadores de GPU dependem do hardware e do driver. Se nenhuma GPU compatível for detectada, os campos de GPU e VRAM exibem **-** ou **--**, e os demais indicadores continuam funcionando.

## Idioma da interface

A interface do aplicativo acompanha o idioma de exibição do Windows: japonês para `ja-*` e inglês para todos os outros idiomas. Este README em português não altera a interface.

## Se o aplicativo não abrir

Verifique no Gerenciador de Tarefas se o aplicativo já está aberto, se o ZIP foi extraído por completo e se o arquivo não foi colocado em quarentena. Se os indicadores não forem atualizados, consulte `%LOCALAPPDATA%\TaskbarStats\crash.log`. Se o problema persistir, abra uma [issue](https://github.com/masacgt/taskbar-stats/issues) com a versão do Windows, o nome do arquivo e o trecho relevante do log.

As instruções de compilação com o .NET 8 SDK estão no [README em inglês](README.en.md#build-for-developers).

## Licença

[MIT](LICENSE)
