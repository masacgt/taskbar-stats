# TaskbarStats

[日本語](README.md) | [English](README.en.md) | [Português (Brasil)](README.pt-BR.md) | [Español](README.es.md) | [Русский](README.ru.md) | [Français](README.fr.md) | [한국어](README.ko.md) | [简体中文](README.zh-CN.md)

Version 1.3.3

TaskbarStats est un moniteur système léger pour Windows. Il affiche l’utilisation du processeur, de la mémoire et du GPU ainsi que l’activité des disques et du réseau à droite de la barre des tâches. Les indicateurs sont actualisés chaque seconde.

## Capture d’écran

Courbes de la version 1.3.3 avec des données d’exemple. Le survol d’un indicateur ouvre uniquement sa courbe.

![Exemples de courbes de 60 secondes pour le CPU, la RAM, le GPU, la VRAM, deux disques, le LAN et le Wi-Fi](docs/images/taskbarstats-v1.3.3-hover-example.png)

![TaskbarStats v1.3.2 : graphique d’utilisation du processeur au-dessus des indicateurs de la barre des tâches](docs/images/taskbarstats-v1.3.2.png)

Lorsque le pointeur survole l’indicateur CPU, le panneau affiche l’utilisation du processeur sur les 60 dernières secondes. Les indicateurs restent visibles dans la barre des tâches.

## Téléchargement et premier lancement

- Configuration requise : Windows 10 ou 11 sur un PC x64.
- Téléchargez le ZIP ou l’EXE autonome dans la section **Assets** de la page des [versions](https://github.com/masacgt/taskbar-stats/releases). Si le fichier `SHA256SUMS.txt` est disponible, comparez l’empreinte SHA-256 du fichier téléchargé à celle publiée.
- Si vous choisissez le ZIP, extrayez-en tous les fichiers avant d’ouvrir `TaskbarStats.exe`. L’EXE autonome se lance directement. Aucun des deux formats ne nécessite d’installateur ni d’installation séparée du runtime .NET 8.
- Si Windows SmartScreen affiche un avertissement, vérifiez la provenance et le nom du fichier avant de l’exécuter.

## Utilisation

- Survolez le nom ou la valeur d’un indicateur dans la barre des tâches pour voir sa valeur actuelle et sa courbe sur les 60 dernières secondes. Les valeurs du CPU, de la RAM, du GPU, de la VRAM et de chaque disque sont exprimées en pourcentage, et les débits LAN et Wi-Fi en Mbit/s. La courbe s’interrompt lorsqu’aucune mesure n’est disponible. Elle s’actualise chaque seconde et se ferme lorsque vous éloignez le pointeur.
- Faites un clic droit sur l’icône de la zone de notification ou sur les indicateurs pour choisir les éléments à afficher, garder le panneau au premier plan, activer le lancement à l’ouverture de session Windows ou quitter. L’historique, accessible par le menu ou par un double-clic, affiche environ cinq minutes d’activité CPU, RAM, GPU et VRAM. Il n’est pas conservé après la fermeture.
- **CPU/RAM/GPU/VRAM** indiquent l’utilisation ; **Disk1, Disk2…**, le temps d’activité de chaque disque physique ; **LAN/WIFI**, le débit en Mbit/s (**--** si l’interface est déconnectée).
- Les indicateurs GPU dépendent du matériel et du pilote. Si aucun GPU compatible n’est détecté, **-** ou **--** s’affiche pour GPU et VRAM ; les autres indicateurs restent disponibles.

## Langue de l’interface

La langue de l’application est déterminée par la langue d’affichage de Windows : japonais pour `ja-*`, anglais pour toutes les autres langues. Ce README en français ne modifie pas la langue de l’interface.

## Si l’application ne se lance pas

Vérifiez dans le Gestionnaire des tâches que l’application n’est pas déjà en cours d’exécution, que le ZIP a bien été extrait et que le fichier n’a pas été mis en quarantaine. Si les indicateurs ne sont pas actualisés, consultez `%LOCALAPPDATA%\TaskbarStats\crash.log`. Si le problème persiste, ouvrez un [ticket](https://github.com/masacgt/taskbar-stats/issues) avec la version de Windows, le nom du fichier et l’extrait pertinent du journal.

Les instructions de compilation avec le SDK .NET 8 figurent dans le [README en anglais](README.en.md#build-for-developers).

## Licence

[MIT](LICENSE)
