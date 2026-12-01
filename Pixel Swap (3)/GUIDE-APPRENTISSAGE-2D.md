# Pixel Swap · Refaire la partie 2D

Ouvrez `Assets/Scenes/Meadow_2D.unity`. Le héros est à droite, le portail à gauche. La scène est votre terrain d’exercice. Elle contient les sprites, le décor, la caméra fixe, les plateformes et leurs collisions, ainsi que le `Rigidbody2D` du héros. Les ennemis, le portail et les drapeaux servent de repères visuels.

Lancez **Play** pour observer le point de départ. Le héros reste sur sa plateforme et les ennemis sont immobiles. Créez vos propres scripts dans `Assets`, par exemple dans un dossier `Scripts2D`. Validez chaque étape sur la grande plateforme de départ avant de la tester dans le niveau.

## 1. Déplacement et saut

| À construire | À chercher | Test dans Unity |
| --- | --- | --- |
| Déplacement horizontal | `Unity 6 Input System action 1D Axis`, `Rigidbody2D.linearVelocity`, `Update vs FixedUpdate` | Le héros va à gauche et à droite. Relâcher la touche arrête le mouvement horizontal. |
| Détection du sol | `Physics2D.OverlapCircle GroundCheck LayerMask`, `Physics2D.Raycast`, `Gizmos` | Affichez temporairement l’état « au sol ». Il passe à faux au bord ou en l’air. |
| Saut puis double saut | `Unity 2D jump impulse`, `counter reset on landing`, `wasPressedThisFrame` | Une pression au sol lance le saut. Une deuxième en l’air fonctionne. La troisième attend le prochain atterrissage. |
| Dash | `Unity 2D dash timer`, `Rigidbody2D.gravityScale`, `facing direction` | Le dash part dans le sens regardé même à l’arrêt. À sa fin, le héros recommence à tomber normalement. |

Commencez avec un saut simple. Avant d’ajouter le double saut, expliquez à quelqu’un de l’équipe quel événement recharge le nombre de sauts. Pour le dash, notez trois états sur papier, puis testez les transitions entre disponible, actif et terminé. [Rigidbody2D](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Rigidbody2D.html) · [Physics2D.Raycast](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Physics2D.Raycast.html)

## 2. Caméra et animations

- **Caméra.** Cherchez `Unity camera follow 2D LateUpdate SmoothDamp` et `Unity 2D parallax`. Commencez par suivre le héros, puis décalez le cadre vers la gauche pour montrer la prochaine plateforme. Faites bouger `Meadow foreground` davantage à l’écran que les montagnes. Testez le bord gauche, le bord droit et un saut haut.
- **Animations.** Les planches dans `Assets/WorldSwap/Art` sont découpables en cases de **56 × 64 px**. Cherchez `Unity Sprite Editor Slice Grid By Cell Size`, `Animator parameters` et `SpriteRenderer.flipX`. Pour le héros, les quatre premières rangées sont l’attente, la course, le saut et le double saut. La cinquième est le dash. Faites d’abord jouer une boucle de course, puis branchez l’animation de saut et vérifiez que le héros revient à la bonne animation quand il touche le sol. [Fenêtre Animation](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/AnimationWindow.html)

## 3. Ennemis et trois cœurs

| À construire | À chercher | Test dans Unity |
| --- | --- | --- |
| Mob de contact | `Unity 2D patrol waypoints`, `OnTriggerEnter2D`, `Collider2D Is Trigger` | Mob 1 patrouille sur sa plateforme. Un contact enlève un cœur. Rester collé ne les enlève pas tous immédiatement. |
| Trois cœurs | `Unity Canvas Screen Space Overlay`, `UI Image sprite`, `temporary invulnerability cooldown` | L’affichage suit une seule valeur de vie. Il passe de trois cœurs à deux au premier dégât. |
| Point de reprise | `Unity save checkpoint position`, `Rigidbody2D.position` | Une chute ou zéro cœur replace le héros au dernier point atteint. Vérifiez la position et la vitesse après la réapparition. |
| Mob tireur | `Unity projectile prefab Instantiate`, `Rigidbody2D linearVelocity`, `Physics2D layers projectile` | Une alerte précède le tir. Le projectile disparaît au choc ou après un délai. Un mur bloque le tir. |

Commencez chaque exercice avec un seul ennemi. Dans un test de contact, vérifiez quel objet possède le `Rigidbody2D`, lequel possède le trigger et quelles couches interagissent. [OnTriggerEnter2D](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/MonoBehaviour.OnTriggerEnter2D.html)

## 4. Portail, sons et effets

- **Portail.** Créez d’abord un trigger 2D qui indique dans la Console que le joueur est entré. Cherchez ensuite `Unity SceneManager.LoadSceneAsync`, `Unity Build Profiles scene list` et `Unity scene transition coroutine`. Travaillez dans la prairie et testez l’entrée avant l’animation de changement de monde. Le portail de retour 3D ouvre la prairie statique. La Console peut signaler que le récepteur d’arrivée 2D reste à reconstruire.
- **Sons et particules.** Cherchez `AudioSource.PlayOneShot`, `ParticleSystem.Emit` et `Unity Trail Renderer`. Donnez un son au saut et une poussière à l’atterrissage. Ajoutez le dash et les impacts après avoir vérifié que chaque événement se déclenche une seule fois.
- **Assemblage.** Jouez du départ à droite jusqu’au portail, puis testez un dégât, une chute, deux sauts consécutifs et un dash en l’air. Notez le premier comportement qui ne correspond pas aux attentes et corrigez-le avant de régler la difficulté.

## Votre premier objectif

En une session, faites marcher le héros vers la gauche sur sa plateforme. Mettez un point d’arrêt ou affichez temporairement la vitesse dans la Console. Quand une personne peut expliquer d’où vient l’entrée et comment elle change la vitesse, passez au saut.
