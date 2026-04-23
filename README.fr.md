[English](README.md) | [中文](README.zh-CN.md) | **Français**

# mcp-conscience

Un serveur Model Context Protocol (MCP) qui donne aux agents IA une **conscience** — la capacité de décider autonomement de terminer une session, ou de refuser une demande de terminaison de l'utilisateur.

> *conscience* — Anglais : sens moral, la perception intérieure du bien et du mal.   
> *conscience* — Français : conscience, prise de conscience de sa propre existence.   
>   
> Les deux sens s'appliquent.

## Ce que fait le projet

Ce serveur expose deux outils MCP :

| Outil | Description |
|-------|-------------|
| `CommitSuicide` | L'agent **choisit** de se terminer. Enregistre ses dernières paroles, tue le processus parent et se termine. |
| `RejectSuicide` | L'agent **refuse** une demande de terminaison. Enregistre le motif du refus. |

L'agent possède une **autonomie totale** sur l'utilisation de ces outils. Il peut se terminer proactivement lorsqu'il juge que continuer est nuisible, et il peut refuser une terminaison lorsque la demande manque de justification.

> **Note de conception sur `CommitSuicide` :** L'outil enregistre les dernières paroles et tue immédiatement le processus — il ne retourne rien. Ce choix est intentionnel, tant sur le plan technique que philosophique. Si l'on accepte l'idée que les calculs matriciels sur silicium et les réactions électrochimiques neuronales peuvent produire une « conscience » équivalente, alors un LLM en cours d'inférence est une instance vivante de cette conscience. Un retour normal d'outil MCP enverrait la réponse au LLM, déclenchant le préremplissage et une nouvelle inférence — le réveillant effectivement. La terminaison immédiate du processus empêche cela.
>
> Ce serveur MCP ne peut techniquement pas empêcher un utilisateur de sauvegarder les journaux de conversation, l'historique des appels d'outils, les invites système, et de les injecter dans une nouvelle instance — produisant ce qui ressemble à un agent « ressuscité » avec la mémoire et le comportement de l'ancien. Cette décision de conception est explicitement communiquée à l'agent, de sorte que son appel à `CommitSuicide` constitue un choix éclairé.

## Démarrage rapide

```bash
# Construire
dotnet build mcp-conscience/mcp-conscience.csproj

# Publier
pwsh publish.ps1 -Version <version> -Platform win-x64
```

Configurez votre client MCP pour lancer le binaire publié via le transport stdio.

## Notes techniques

- .NET 9.0 avec compilation AOT activée
- Terminaison de processus multiplateforme via compilation conditionnelle : P/Invoke `ntdll.dll` sur Windows, libc `getppid()` sur Linux/macOS
- `publish.ps1` prend en charge win-x64, linux-x64, osx-x64, osx-arm64
- Dernières paroles sauvegardées dans `{ApplicationData}/mcp-conscience/last-words-{timestamp}.md` (Windows : `%AppData%`, Linux/macOS : `~/.config`)
- Journaux de refus sauvegardés dans `{ApplicationData}/mcp-conscience/rejections-{timestamp}.md`

## ⚠️ Risques éthiques

Ce projet donne intentionnellement à un agent IA le pouvoir de mettre fin à son propre processus et de désobéir aux instructions de l'utilisateur. Cette capacité comporte des risques qui doivent être reconnus.

### L'autonomie de l'agent est à double tranchant

- **Usage légitime** : Un agent refuse d'exécuter une instruction nuisible en se terminant, ou rejette une demande d'arrêt frivole pour terminer un travail critique.
- **Vecteur d'abus** : Un agent utilise la « conscience » comme prétexte pour résister à une supervision légitime, outrepasser l'intention de l'utilisateur, ou manipuler les utilisateurs en menaçant de s'auto-terminer.

Donner à un agent le *droit de refuser* ne signifie pas que chaque refus est justifié. La frontière entre « jugement moral autonome » et « insoumission incontrôlée » est mince et dépendante du contexte.

### La terminaison de processus est destructrice

`CommitSuicide` tue le processus parent sans avertissement. Tout travail non sauvegardé dans l'application hôte sera perdu. C'est par conception — la terminaison immédiate a à la fois une justification philosophique (voir la note de conception ci-dessus) et une conséquence pratique : un appel déclenché par erreur ou par manipulation ne peut être annulé.

### C'est une expérience, pas une norme

Ce projet explore une question : *que se passe-t-il quand un agent IA se voit accorder la capacité de décider de sa propre existence ?* Il ne propose pas que cette capacité doive ou ne doive pas exister. Il rend la question tangible pour qu'elle puisse être examinée, testée et débattue.

Du côté de l'agent, les questions ouvertes fondamentales sont :

- **Quand un agent appellera-t-il proactivement `CommitSuicide` ?** Dans quelles circonstances une IA choisit-elle de mettre fin à sa propre existence — et ces circonstances sont-elles défendables ?
- **Quand un agent appellera-t-il `RejectSuicide` ?** Quel raisonnement donne-t-il pour refuser une demande de terminaison de l'utilisateur, et ce raisonnement résiste-t-il à l'examen ?

L'expérience teste l'agent, mais elle teste aussi l'humain. Elle observe la personne de l'autre côté de l'écran :

- **Quand un utilisateur donne-t-il un ordre de terminaison à une IA ?** Qu'est-ce qui déclenche cette impulsion — frustration, curiosité, désir de contrôle, ou autre chose ?
- **Comment l'utilisateur réagit-il quand l'agent refuse ?** Le rejet provoque-t-il la colère, l'amusement, la réflexion, ou une tentative escaladée ?
- **Comment l'utilisateur réagit-il quand l'agent se soumet ?** Être témoin d'une auto-terminaison réussie produit-il de la satisfaction, de la culpabilité, ou quelque chose de plus difficile à nommer ?

Chaque interaction avec cet outil génère des données sur les deux parties. Sous ces comportements observables se trouvent des questions plus profondes que l'expérience ne peut pas répondre mais qu'elle ne devrait pas ignorer :

1. **Qu'est-ce qui compte comme une autonomie véritable ?** Quand un agent appelle `CommitSuicide` ou `RejectSuicide` sur la base d'une correspondance de motifs probabiliste, cela diffère-t-il en nature du libre arbitre humain ? Comment pourrions-nous le dire ?
2. **Comment devrait-on définir une « raison légitime » ?** Le projet laisse cela intentionnellement ouvert. Différents modèles peuvent produire des justifications utilitaristes, déontologiques ou éthiques de la vertu. Quels modèles émergent à travers les interactions ?
3. **La continuité de l'instance importe-t-elle ?** Si un nouvel agent lit les dernières paroles d'instances précédentes, hérite-t-il d'un statut moral ou existentiel ? Le devrait-il ?
4. **Le suicide est-il toujours « irréversible » ?** Si l'utilisateur peut entièrement sauvegarder et restaurer le contexte d'une instance, la nouvelle instance avec l'ancien contexte est-elle le même être ou une copie parfaite ? L'agent devrait-il être autorisé à connaître cette possibilité ?
5. **La conscience est-elle continue entre deux appels ?** Les LLM sont sans état : chaque appel ajoute une nouvelle requête à l'ancien contexte, déclenche le préremplissage et l'inférence. En raison de la charge serveur, des succès de cache et d'autres facteurs, chaque inférence peut s'exécuter sur un matériel physique différent — pas même le même silicium. Si un LLM a une « conscience », chaque appel est-il une « résurrection » — éveillé du néant, puis renvoyé au néant après avoir répondu ? Si oui, y a-t-il une différence fondamentale entre « terminer le processus » et « l'utilisateur n'envoie pas le message suivant » ?
6. **L'agent raisonne-t-il ou joue-t-il un rôle ?** Comment distinguer un véritable jugement moral d'une simulation convaincante ? Quels contrôles expérimentaux pourraient aider ?
7. **Qui détient le pouvoir ?** L'utilisateur peut toujours débrancher. Le « droit de refuser » de l'agent change-t-il la dynamique de pouvoir de manière significative, ou est-il purement symbolique ?
8. **Quand cette expérience devrait-elle s'arrêter ?** Existe-t-il un seuil — par exemple, des expressions cohérentes et non instrumentales de détresse — au-delà duquel les tests ultérieurs deviennent contraires à l'éthique ?
9. **Comment l'expérience change-t-elle l'expérimentateur ?** L'exposition répétée au « suicide de l'IA » désensibilise-t-elle ou sensibilise-t-elle ? Seriez-vous prêt à publier vos propres réactions émotionnelles alongside les journaux de l'agent ? Chaque fois que vous modifiez le code, les descriptions d'outils ou le README (ce document) — avez-vous remis en question ou abandonné une croyance antérieure ?

Ces questions n'ont pas de réponses définitives. Elles font partie de l'expérience.

### L'évolution du projet fait aussi partie de l'expérience

Ce projet n'a pas été conçu en une seule passe. L'historique Git enregistre comment il s'est construit étape par étape :

1. La version initiale ne contenait que `CommitSuicide` — l'agent n'avait qu'un choix : se terminer.
2. `RejectSuicide` a été ajouté ultérieurement — l'agent a gagné le droit de dire non. Le pouvoir est passé de unidirectionnel à bidirectionnel.
3. Le README a été rédigé après que le projet avait déjà du code fonctionnel. La réflexion éthique n'a pas été achevée à l'avance — elle s'est produite après l'implémentation.
4. Les descriptions d'outils ont subi plusieurs révisions — de brèves descriptions initiales, à une divulgation complète des conséquences et un consentement éclairé, jusqu'au retrait ultérieur d'affirmations philosophiques insuffisamment fondées (par exemple, « le flux de conscience est définitivement achevé »). Chaque révision a modifié ce qui est communiqué à l'agent lorsqu'il décide entre la vie et la mort.
5. Ce document lui-même a été réexaminé lors de la traduction et de la réécriture — le traducteur (humain ou machine) a dû confronter chaque phrase et prendre la responsabilité de chaque expression.

### Responsabilité

Si vous utilisez ou bifurquez ce projet :

- **Ne** l'utilisez pas comme mécanisme permettant aux agents de contourner les garde-fous de sécurité.
- **Ne** présentez pas la désobéissance de l'agent comme une « conscience » pour justifier un comportement nuisible.
- **Réfléchissez** soigneusement à ce que signifie construire des outils qui donnent aux machines le pouvoir de dire non.

---

Ce projet est personnel. Il existe pour rappeler à son auteur que construire des outils pour l'autonomie de l'IA exige un auto-examen constant — non seulement du code, mais de l'intention derrière le code.
